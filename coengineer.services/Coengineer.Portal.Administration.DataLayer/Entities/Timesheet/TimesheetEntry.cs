using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public Guid TimesheetDailyId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid? TaskId { get; set; }

        public BillingType BillingType { get; set; }

        public string Comment { get; set; }

        [NotMapped]
        public decimal Hours => NodatimeUtility.GetHoursDuration(TimeIn, TimeOut);
    }
}
