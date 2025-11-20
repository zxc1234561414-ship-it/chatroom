<template>
  <div class="chat-container">
    <aside class="sidebar">
      <h2 class="sidebar-title">客服系統</h2>

      <div class="user-input">
        <input v-model="currentUser" placeholder="輸入暱稱..." />
        <button @click="connect">連線</button>
      </div>

      <div class="sidebar-section">
        <button @click="openCustomerChat" class="room-btn">
          開啟客服對話
        </button>
      </div>
    </aside>

    <main class="chat-main">
      <div class="chat-header">
        <h2 v-if="activeChatUser">與 {{ activeChatUser }} 對話中</h2>
        <h2 v-else>尚未開啟客服對話</h2>
      </div>

      <div class="chat-window" ref="chatWindow">
        <div
          v-for="m in messages"
          :key="m.id"
          :class="['chat-bubble', { mine: m.user === currentUser }]"
        >
          <div class="sender">{{ m.user }}</div>
          <div class="message-text">{{ m.text }}</div>
           <div class="timestamp">{{ m.date }}</div> <!-- 🕒 顯示時間 -->
        </div>
      </div>

      <div class="chat-input" v-if="activeChatUser">
        <input
          v-model="newMessage"
          placeholder="輸入訊息..."
          @keyup.enter="sendMessage"
        />
        <button @click="sendMessage">送出</button>
      </div>
    </main>
  </div>
</template>

<script setup>
/* -------------------------
  📦 匯入必要模組
-------------------------- */
import axios from "axios"; // 用於呼叫後端 Web API
import { ref, nextTick } from "vue"; // Vue 的響應式變數與 DOM 操作
import * as signalR from "@microsoft/signalr"; // SignalR 即時通訊套件

/* -------------------------
  🧠 聊天狀態變數（Vue 響應式）
-------------------------- */

// 使用者暱稱（預設為“使用者a”）
const currentUser = ref("使用者a");

// SignalR Hub 的連線端點（對應後端 ChatHub）
const hubBase = "https://localhost:7040/chathub"; 

let connection = null; // SignalR 的連線物件（非響應式）

// 聊天相關狀態
const activeChatUser = ref(null); // 正在對話的對象（例如客服）
const messages = ref([]);         // 聊天訊息列表（會顯示在畫面上）
const newMessage = ref("");       // 使用者輸入的新訊息文字
const chatWindow = ref(null);     // 聊天視窗 DOM 元素（用於捲動到底部）

// 設定後端 Web API 的基本 URL（用 axios 建立實例）
const api = axios.create({
  baseURL: "https://localhost:7040/api",
  headers: { "Content-Type": "application/json" }
});

/* -------------------------
  🔗 建立 SignalR 即時通訊連線
-------------------------- */
const connect = async () => {
  if (!currentUser.value.trim()) {
    alert("請輸入暱稱");
    return;
  }

  try {
    // 建立 SignalR 連線物件，並傳入使用者名稱作為參數
    connection = new signalR.HubConnectionBuilder()
      .withUrl(`${hubBase}?username=${encodeURIComponent(currentUser.value)}`)
      .withAutomaticReconnect() // 自動重連機制
      .build();

    // 設定接收訊息事件（從伺服器廣播 ReceivePrivateMessage）
    connection.on("ReceivePrivateMessage", (fromUser, message) => {
      messages.value.push({
        id: Date.now() + Math.random(), // 產生唯一 ID（避免重複）
        user: fromUser,                 // 發送者名稱
        text: message                   // 訊息內容
      });
      scrollToBottom(); // 捲動到底部
    });

    // 啟動連線
    await connection.start();
    console.log(`${currentUser.value} 已連線到 SignalR`);
  } catch (err) {
    console.error("❌ 連線失敗：", err);
    alert("SignalR 連線失敗，請確認伺服器是否啟動");
  }
};

/* -------------------------
  💬 開啟客服對話（建立或取得聊天室房間）
-------------------------- */
const openCustomerChat = async () => {
  if (!connection) await connect(); // 若尚未連線，先建立 SignalR 連線

  try {
    // 呼叫 Web API 建立或取得聊天室房間（後端會自動判斷是否已有房間）
    const response = await api.post("/ChatRoom/CreateRoom", {
      userName: currentUser.value
    });

    const roomData = response.data;
    console.log("✅ 房間取得成功：", roomData);

    // 將房間資訊儲存到 localStorage（供後續訊息儲存使用）
    localStorage.setItem("chatRoomId", roomData.roomId);
    localStorage.setItem("userId", roomData.userId);

    // 設定目前對話對象為「客服」
    activeChatUser.value = "客服";

    // 呼叫 Web API 撈取歷史訊息
    const messagesRes = await api.get(`/Message/History/${roomData.roomId}`);
    messages.value = messagesRes.data.map(m => ({
      id: Date.now() + Math.random(), // 唯一 ID
      user: m.fUserName,              // 發送者名稱
      text: m.fContent,               // 訊息內容
      date: m.fDate                   // 訊息時間（可用於顯示）
    }));

    // 顯示系統提示訊息（房間建立成功）
    messages.value.unshift({
      id: Date.now(),
      user: "系統",
      text: `已取得房間：${roomData.name}，房間ID已儲存。`
    });

    scrollToBottom(); // 捲動到底部
  } catch (error) {
    console.error("❌ 建立/取得房間失敗", error.response?.data || error);
    alert(`建立/取得房間失敗：${error.response?.data?.message || "請稍後再試"}`);
  }
};

/* -------------------------
  📤 傳送訊息（即時通訊 + 儲存資料庫）
-------------------------- */
const sendMessage = async () => {
  if (!connection) {
    alert("尚未連線");
    return;
  }
  if (!activeChatUser.value) {
    alert("請先開啟客服對話");
    return;
  }
  if (!newMessage.value.trim()) return; // 空訊息不送出

  const text = newMessage.value.trim();
  const roomId = localStorage.getItem("chatRoomId"); // 取得房間 ID

  if (!roomId) {
    alert("找不到房間 ID，請重新開啟客服對話！");
    return;
  }

  try {
    // 1️⃣ 即時傳送訊息給客服（透過 SignalR）
    await connection.invoke("SendToCustomerService", currentUser.value, text);

    // 2️⃣ 呼叫 Web API 將訊息寫入資料庫
    const postData = {
      chatRoomId: parseInt(roomId),
      userId: parseInt(localStorage.getItem("userId")), // 從 localStorage 取得使用者 ID
      userName: currentUser.value,
      content: text
    };
    await api.post("/Message/Send", postData);

    // 3️⃣ 清空輸入框
    newMessage.value = "";

    // 4️⃣ UI 不需手動更新，因為 SignalR 會自動廣播訊息
  } catch (err) {
    console.error("❌ 傳送訊息失敗：", err);
    alert("無法傳送訊息或寫入資料庫，請確認連線狀態。");
  }
};

/* -------------------------
  📜 捲動聊天視窗到底部（顯示最新訊息）
-------------------------- */
const scrollToBottom = () => {
  nextTick(() => {
    const el = chatWindow.value;
    if (el) el.scrollTop = el.scrollHeight;
  });
};
</script>


<style scoped>
/* === 🧱 整體布局 === */
.chat-container {
  display: flex;
  height: 100vh;
  font-family: "Segoe UI", sans-serif;
  background-color: #f5f7fa;
  color: #333;
}

/* === 📋 側邊欄 === */
.sidebar {
  width: 260px;
  background-color: #2f3640;
  color: #fff;
  padding: 20px;
  display: flex;
  flex-direction: column;
  box-shadow: 2px 0 8px rgba(0, 0, 0, 0.2);
}

.sidebar-title {
  font-size: 1.4rem;
  font-weight: bold;
  margin-bottom: 15px;
  text-align: center;
}

.user-input {
  display: flex;
  gap: 8px;
  margin-bottom: 15px;
}

.user-input input {
  flex: 1;
  padding: 6px 8px;
  border: none;
  border-radius: 4px;
}

.user-input button {
  padding: 6px 10px;
  background-color: #44bd32;
  border: none;
  color: white;
  border-radius: 4px;
  cursor: pointer;
}

.sidebar-section {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-bottom: 15px;
}

.room-btn {
  background-color: #40739e;
  border: none;
  color: white;
  padding: 8px;
  border-radius: 4px;
  cursor: pointer;
}
.room-btn:hover {
  background-color: #487eb0;
}

/* === 👥 使用者清單 === */
.user-list {
  list-style: none;
  padding: 0;
  margin: 0;
  overflow-y: auto;
  flex: 1;
}

.user-list li {
  padding: 6px 10px;
  cursor: pointer;
  border-radius: 4px;
  transition: background 0.2s;
}

.user-list li:hover {
  background-color: rgba(255, 255, 255, 0.1);
}
.user-list li.active {
  background-color: #718093;
}

/* === 💬 聊天主區 === */
.chat-main {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.chat-header {
  background-color: #dcdde1;
  padding: 10px 20px;
  border-bottom: 1px solid #ccc;
}

/* === 📜 聊天視窗 === */
.chat-window {
  flex: 1;
  overflow-y: auto;
  padding: 15px;
  background-color: #ecf0f1;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

/* === ✏️ 訊息輸入區 === */
.chat-input {
  display: flex;
  padding: 12px;
  background-color: #f5f6fa;
  border-top: 1px solid #ccc;
}

.chat-input input {
  flex: 1;
  padding: 10px;
  border-radius: 20px;
  border: 1px solid #ccc;
  outline: none;
}

.chat-input button {
  margin-left: 10px;
  padding: 10px 16px;
  background-color: #44bd32;
  border: none;
  color: #fff;
  border-radius: 20px;
  cursor: pointer;
}
.chat-input button:hover {
  background-color: #4cd137;
}

/* === 💬 聊天泡泡樣式 === */
.chat-bubble {
  max-width: 70%;
  padding: 8px 12px;
  background-color: #fff;
  border-radius: 12px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  align-self: flex-start;
}

.chat-bubble.mine {
  background-color: #4cd137;
  color: white;
  align-self: flex-end;
}

/* 🧑‍💬 發送者名稱 */
.sender {
  font-size: 0.8rem;
  font-weight: bold;
  margin-bottom: 2px;
  opacity: 0.8;
}

/* 💬 訊息文字 */
.message-text {
  font-size: 1rem;
  word-wrap: break-word;
}

/* 🕒 訊息時間顯示樣式 */
.timestamp {
  font-size: 0.75rem;
  color: #666;
  margin-top: 4px;
  text-align: right;
  opacity: 0.7;
}
</style>
