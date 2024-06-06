using System;
using System.Collections.Generic;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class InvoiceSplitSaveDto
    {
        public string InvoiceNo { get; set; }

        public IEnumerable<InvoiceSplitItemSaveDto> Items { get; set; }
    }

    public class InvoiceSplitItemSaveDto
    {
        public Guid ItemId { get; set; }

        public int Quantity { get; set; }
    }

    public class InvoiceSplitSaveDtoValidator : AbstractValidator<InvoiceSplitSaveDto>
    {
        public InvoiceSplitSaveDtoValidator()
        {
            RuleForEach(x => x.Items).SetValidator(x => new InvoiceSplitItemSaveDtoValidator());
        }
    }

    public class InvoiceSplitItemSaveDtoValidator : AbstractValidator<InvoiceSplitItemSaveDto>
    {
        public InvoiceSplitItemSaveDtoValidator()
        {
            RuleFor(x => x.ItemId).NotEmpty().NotNull().NotEqual(Guid.Empty);
            RuleFor(x => x.Quantity).GreaterThan(0);
        }
    }
}