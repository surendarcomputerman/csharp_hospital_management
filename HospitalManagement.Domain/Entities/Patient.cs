
namespace HospitalManagement.Domain.Entities;

public class Patient
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    // Links this patient record to an Identity user.
    public string? UserId { get; set; }
}
