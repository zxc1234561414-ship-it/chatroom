namespace IntraDeskApp.Models
{
    public class ResponseViewModel
    {
        public int? ChatroomId { get; set; }
        public IEnumerable<TMessage> Messages { get; set; }
    }
}
