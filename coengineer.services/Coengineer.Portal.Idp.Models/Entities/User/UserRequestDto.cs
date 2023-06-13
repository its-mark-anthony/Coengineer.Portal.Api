namespace Coengineer.Portal.Idp.Models
{
    public class UserRequestDto : GenerateConfirmEmailRequestDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }
    }
}
