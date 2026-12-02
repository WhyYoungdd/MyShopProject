namespace WebApplication1.Validators
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T value);
    }
}