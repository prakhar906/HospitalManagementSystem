using Hospital.Domain.Common;
namespace Hospital.Domain.Entities;

public sealed class Patient : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public DateOnly DateOfBirth { get; private set; }
}