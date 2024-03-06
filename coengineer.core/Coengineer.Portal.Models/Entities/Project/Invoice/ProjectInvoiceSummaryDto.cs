namespace Coengineer.Portal.Models
{
    public class ProjectInvoiceSummaryDto
    {
        public decimal OriginalContractValue { get; set; }
        public decimal Variations { get; set; }
        public decimal AdjustedContractValue { get; set; }
        public decimal MaxRetention { get; set; }
        public decimal InvoiceToDate { get; set; }
        public decimal RemainingForInvoice { get; set; }
        public decimal RetainedAmount { get; set; }
        public decimal InvoicedPercentage => (InvoiceToDate == 0M || OriginalContractValue == 0M) ?
            0M : InvoiceToDate / OriginalContractValue * 100;
        public decimal RemainingInvoicePercentage => (RemainingForInvoice == 0M || OriginalContractValue == 0M) ?
            0M : RemainingForInvoice / OriginalContractValue * 100;
        public decimal MaxRetentionPercentage => (RetainedAmount == 0M || MaxRetention == 0M) ?
            0M : RetainedAmount / MaxRetention * 100;
    }
}