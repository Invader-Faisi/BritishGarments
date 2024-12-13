namespace BritishGarments.Models
{
    public partial class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserAddress { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
        public bool UserType { get; set; } = true;
    }
}
