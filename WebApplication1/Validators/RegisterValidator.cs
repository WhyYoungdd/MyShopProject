namespace WebApplication1.Validators
{
    public class RegisterValidator
    {
        private readonly EmailValidator _emailValidator = new();
        private readonly PasswordValidationRule _passwordValidator = new();

        public ValidationResult Validate(string email, string password, string? confirmPassword = null)
        {
            var result = new ValidationResult();

            // Email
            result.Merge(_emailValidator.Validate(email));

            // Пароль
            result.Merge(_passwordValidator.Validate(password));

            // Подтверждение пароля
            if (confirmPassword != null && password != confirmPassword)
            {
                result.AddError("Пароли не совпадают");
            }

            return result;
        }
    }
}