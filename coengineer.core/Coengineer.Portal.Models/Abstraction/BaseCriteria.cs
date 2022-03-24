using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class BaseCriteria
    {
        public Guid? Id { get; set; }

        public List<Guid> Ids { get; set; }

        public BaseCriteria()
        {
            Ids = new List<Guid>();
        }
    }
}
