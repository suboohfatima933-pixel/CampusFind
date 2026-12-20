
using System.ComponentModel.DataAnnotations;

namespace CampusFind.ViewModels
{
    public class PucitEmailAttribute : ValidationAttribute
    {
        public PucitEmailAttribute()
        {
            ErrorMessage = "Please use your official PUCIT email address (@pucit.edu.pk).";
        }

        public override bool IsValid(object? value)
        {
            if (value is not string email || string.IsNullOrWhiteSpace(email))
                return true;

            return email.Trim().EndsWith("@pucit.edu.pk", StringComparison.OrdinalIgnoreCase);
        }
    }
}
