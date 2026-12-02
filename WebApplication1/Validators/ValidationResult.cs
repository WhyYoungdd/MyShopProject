namespace WebApplication1.Validators
{
    public class ValidationResult
    {
        public List<string> Errors { get; } = new();
        public bool IsValid => Errors.Count == 0;

        public void AddError(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
                Errors.Add(error);
        }

        public void Merge(ValidationResult other)
        {
            if (other == null) return;
            Errors.AddRange(other.Errors);
        }
    }
}