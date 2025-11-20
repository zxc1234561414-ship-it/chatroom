using IntraDeskApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace IntraDeskApp.Services
{
    public class SpeechFactory
    {
        //找到特定資訊如房間id或關鍵內容
        public IEnumerable<TSpeech> GetSpeeches(CKeywordViewModel vm)
        {
            AppdbContext db = new AppdbContext();
            IEnumerable<TSpeech> datas = null;

            if (vm.id != null) // 檢查id是否有值
            {
                // 如果id有值，就根據id篩選TSpeeches
                datas = db.TSpeeches.Where(p => p.FChatroomId == vm.id);
            }
            else
            {
                // 如果id沒有值，就列出所有資料
                datas = from p in db.TSpeeches
                        select p;
            }

            if (!string.IsNullOrEmpty(vm.txtKeyword))
            {
                datas = datas.Where(p => p.FUserName.Contains(vm.txtKeyword));
            }

            return datas.ToList();
        }
        //找出所有訊息
        public ResponseViewModel GetResponseViewModel(int id)
        {
            using (var db = new AppdbContext())
            {
                var messages = db.TMessages
                                 .Where(m => m.FChatroomId == id)
                                 .OrderBy(m => m.FUserName)
                                 .ToList();

                return new ResponseViewModel
                {
                    ChatroomId = id,
                    Messages = messages
                };
            }
        }

        // 邏輯方法：專門做軟刪除
        public TSpeech SoftDelete(int id)
        {
            using (var db = new AppdbContext())
            {
                var cust = db.TSpeeches.FirstOrDefault(p => p.FId == id);
                if (cust != null)
                {
                    cust.FState = !cust.FState;            // 切換狀態
                    cust.FAlterDate = DateTime.Now;        // 更新時間
                    db.Update(cust);
                    db.SaveChanges();
                }
                return cust;
            }
        }


        //這裡都是房間的部分
        // 修改 queryAll() 方法，讓它回傳 IEnumerable<TChatroom>
        public IEnumerable<TChatroom> queryAll()
        {
            AppdbContext db = new AppdbContext();
            IEnumerable<TChatroom> datas = from p in db.TChatrooms
                                           select p;
            return datas;
        }

        public void Delete(int id)
        {
            using (var db = new AppdbContext())
            {
                var cust = db.TChatrooms.FirstOrDefault(p => p.FId == id);
                if (cust != null)
                {
                    db.TChatrooms.Remove(cust);
                    db.SaveChanges();
                }
            }
        }
        //修改工廠
        public TChatroom Edit(int id)
        {
            using (var db = new AppdbContext())
            {
                return db.TChatrooms.FirstOrDefault(p => p.FId == id);
            }
        }
        //修改工廠儲存
      
        public void UpdateChatroom(TChatroom custUi)
        {
            using (var db = new AppdbContext())
            {
                var custDb = db.TChatrooms.FirstOrDefault(p => p.FId == custUi.FId);
                if (custDb != null)
                {
                    custDb.FChatroomName = custUi.FChatroomName;
                    db.SaveChanges();
                }
            }

        }
    }
}
