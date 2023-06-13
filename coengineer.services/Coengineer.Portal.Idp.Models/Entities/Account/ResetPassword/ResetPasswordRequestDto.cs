namespace Coengineer.Portal.Idp.Models
{
    public class ResetPasswordRequestDto
    {
        public string Id { get; set; }

        public string Token { get; set; }

        public string NewPassword { get; set; }
    }
}
