using Azure;
using IntraDeskApp.Models;
using IntraDeskApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntraDeskApp.Controllers
{
    public class SpeechController : Controller
    {
        //依賴注入
        private SpeechFactory _speechFactory;
        //建構子
        public SpeechController(SpeechFactory sf)
        {
            _speechFactory = sf;
        }


        public IActionResult List(CKeywordViewModel vm)
        {
            var datas = _speechFactory.GetSpeeches(vm);  // 呼叫上面的邏輯
            return View(datas);
        }


        public IActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("List");

            var cust = _speechFactory.SoftDelete(id.Value);   // 呼叫邏輯方法

            if (cust == null)
                return RedirectToAction("List");

            // 刪除後帶回聊天室 id，讓 List 能篩選
            return RedirectToAction("List", new { id = cust.FChatroomId });
        }

        //=============================================================================
        //列出所有聊天訊息
        public IActionResult ResponseView(int id)
        {
            var viewModel = _speechFactory.GetResponseViewModel(id); // 呼叫邏輯方法
            return View(viewModel);
        }

        //===============================================================================
        //聊天室部分
        public IActionResult ChatroomView()
        {
            // 在這裡呼叫修改後的 queryAll() 方法
            IEnumerable<TChatroom> datas = _speechFactory.queryAll();

            // 將資料傳給 View
            return View(datas);
        }

        //修改
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("List");

            var cust = _speechFactory.Edit(id.Value); // 呼叫的方法

            if (cust == null)
                return RedirectToAction("List");

            return View(cust);
        }

        [HttpPost]
        public IActionResult Edit(TChatroom custUi)
        {
            _speechFactory.UpdateChatroom(custUi);   // 呼叫方法
            return RedirectToAction("ChatroomView");
        }

        //真刪除
        // 包裝成 IActionResult，負責檢查 id 與轉導
        public IActionResult RDelete(int? id)
        {
            if (id == null)
                return RedirectToAction("ChatroomView");

            _speechFactory.Delete(id.Value);  // 呼叫上面的方法

            return RedirectToAction("ChatroomView");
        }

    }

}

