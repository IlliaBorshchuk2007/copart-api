namespace Application.Abstractions;
// Translates a database uniqueness race without leaking provider types into Application.
public sealed class DuplicateValueException(string constraint, Exception inner) : Exception("A unique value already exists.", inner)
{
    public string Constraint { get; } = constraint;
}
