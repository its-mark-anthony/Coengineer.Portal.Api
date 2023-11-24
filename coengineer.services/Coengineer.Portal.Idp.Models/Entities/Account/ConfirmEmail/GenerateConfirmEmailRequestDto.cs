namespace Coengineer.Portal.Idp.Models
{
    public class GenerateConfirmEmailRequestDto
    {
        public string Email { get; set; }

        public string ConfirmEmailUrl { get; set; }

        public string StandardCaseEmail => Email?.ToLower();
    }
}
