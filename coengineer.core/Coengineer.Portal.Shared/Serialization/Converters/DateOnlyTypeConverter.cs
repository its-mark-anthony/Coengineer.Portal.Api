using System;

namespace Coengineer.Portal.Shared
{
    public class DateOnlyTypeConverter : StringTypeConverterBase<DateOnly>
    {
        protected override DateOnly Parse(string s, IFormatProvider provider)
        {
            var isSuccess = DateOnly.TryParse(s, out var dateOnly);
            if (isSuccess)
                return dateOnly;
            else
                return DateOnlyUtility.ConvertStringToDateOnly(s);
        }
        

        protected override string ToIsoString(DateOnly source, IFormatProvider provider) => source.ToString("O", provider);
    }
}
