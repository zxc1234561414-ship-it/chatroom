namespace IntraDeskApp.Services
{
    public class CKeywordViewModel
    {
        public string txtKeyword { get; set; }

        public int? ChatroomId { get; set; }//多加個房間id

        public int? id { get; set; } // 新增這個屬性

        public int? FUserId { get; set; }
    }
}
