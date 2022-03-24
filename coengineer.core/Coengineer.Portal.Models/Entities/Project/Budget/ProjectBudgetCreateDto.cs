using System.ComponentModel.DataAnnotations;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDto : ProjectBudgetUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public BudgetType Type { get; set; }
    }
}
