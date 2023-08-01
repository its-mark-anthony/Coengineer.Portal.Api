using NodaTime;
using System;

namespace Coengineer.Portal.Models
{
    public class WeekRangeDateDto
    {
        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }
    }
}
