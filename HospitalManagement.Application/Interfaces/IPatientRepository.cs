
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces;

public interface IPatientRepository
{
    Task<List<Patient>> GetAllAsync();

    Task<Patient?> GetByIdAsync(int id);

    Task<Patient> AddAsync(Patient patient);

    Task<Patient?> UpdateAsync(int id, Patient patient);

    Task<bool> DeleteAsync(int id);
}
