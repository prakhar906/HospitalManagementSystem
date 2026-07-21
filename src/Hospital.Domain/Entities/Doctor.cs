using Hospital.Domain.Common;
namespace Hospital.Domain.Entities;

public sealed class Doctor : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Specialization { get; private set; } = string.Empty;

    public Guid DepartmentId { get; private set; }
    public Department? Department { get; private set; }
}