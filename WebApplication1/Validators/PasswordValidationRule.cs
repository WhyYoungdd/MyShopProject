using System.Text.RegularExpressions;

namespace WebApplication1.Validators
{
    public class PasswordValidationRule : IValidator<string>
    {
        private const int MinLength = 6;

        public ValidationResult Validate(string value)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(value))
            {
                result.AddError("Пароль не может быть пустым");
                return result;
            }

            if (value.Length < MinLength)
                result.AddError($"Пароль должен содержать минимум {MinLength} символов");

            if (!Regex.IsMatch(value, @"[A-Za-z]"))
                result.AddError("Пароль должен содержать хотя бы одну букву");

            if (!Regex.IsMatch(value, @"\d"))
                result.AddError("Пароль должен содержать хотя бы одну цифру");

            return result;
        }
    }
}