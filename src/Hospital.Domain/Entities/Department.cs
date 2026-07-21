using Hospital.Domain.Common;
namespace Hospital.Domain.Entities;

public sealed class Department : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ICollection<Doctor> Doctors { get; private set; } = new List<Doctor>();
}