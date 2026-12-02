using System.Text.RegularExpressions;

namespace WebApplication1.Validators
{
    public class EmailValidator : IValidator<string>
    {
        private static readonly Regex EmailRegex = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public ValidationResult Validate(string value)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(value))
            {
                result.AddError("Email не может быть пустым");
                return result;
            }

            if (!EmailRegex.IsMatch(value))
            {
                result.AddError("Неверный формат email (пример: name@example.com)");
            }

            return result;
        }
    }
}