namespace Lab6.Domain.Rules;

public sealed class DomainValidationException : Exception
{
    public DomainValidationException(IEnumerable<string> errors)
        : base(string.Join(Environment.NewLine, errors))
    {
        Errors = errors.ToArray();
    }

    public IReadOnlyList<string> Errors { get; }
}
