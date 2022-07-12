using System;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class AssetCreateDto : AssetUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ProjectId { get; set; }
    }
}