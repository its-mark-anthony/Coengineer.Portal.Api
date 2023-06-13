namespace Coengineer.Portal.Idp.Models
{
    public class GenerateResetPasswordEmailRequestDto
    {
        public string Email { get; set; }

        public string ResetPasswordUrl { get; set; }
    }
}
