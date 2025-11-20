using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace IntraDeskApp.Controllers
{
    public class chatroomController : Controller
    {
        // 模擬訊息清單
        private static List<string> _messages = new List<string>
    {
        "你好！", "歡迎進入聊天室。"
    };

        public IActionResult Index()
        {
            // 把訊息傳給 View
            return View(_messages);
        }

        [HttpPost]
        public IActionResult Send(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                _messages.Add(message);
            }
            // 再次回傳新的列表
            return RedirectToAction("Index");
        }
    }
}
