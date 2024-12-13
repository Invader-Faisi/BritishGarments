namespace BritishGarments.Models
{
    public partial class Message
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string MessageContent { get; set; } = string.Empty;

        // Navigation properties
        public User? User { get; set; }
    }

}
