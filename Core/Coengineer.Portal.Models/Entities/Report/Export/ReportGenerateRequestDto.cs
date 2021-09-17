namespace Coengineer.Portal.Models
{
    public class ReportGenerateRequestDto : EntityBaseRequest
    {
        /// <summary>
        /// The dynamic request filter based on entity request
        /// </summary>
        public dynamic FilterRequest { get; set; }
    }
}
