using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public abstract class EntityBaseDto
    {
        public Guid Id { get; set; }
    }
}
