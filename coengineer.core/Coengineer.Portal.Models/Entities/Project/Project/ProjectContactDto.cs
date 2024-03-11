namespace Coengineer.Portal.Models
{
    public class ProjectContactDto : EntityBaseDto
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
    }
}