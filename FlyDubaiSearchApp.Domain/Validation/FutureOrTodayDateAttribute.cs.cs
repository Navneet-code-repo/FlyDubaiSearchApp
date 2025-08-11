using System.ComponentModel.DataAnnotations;

namespace FlyDubaiSearchApp.Domain.Validation
{
    public class FutureOrTodayDateAttribute : ValidationAttribute
    {
        public FutureOrTodayDateAttribute()
        {
            ErrorMessage = "Date must be today or in the future";
        }

        public override bool IsValid(object value)
        {
            if (value is DateTime date)
            {
                return date.Date >= DateTime.Today;
            }
            return false;
        }
    }
}
