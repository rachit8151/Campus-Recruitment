namespace FinalCRS.Models
{
    public class ResetPassword
    {
        public string Email { get; set; }
        public string Role { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
