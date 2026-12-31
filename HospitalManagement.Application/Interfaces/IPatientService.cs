
using HospitalManagement.Application.DTOs;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces;

public interface IPatientService
{
    Task<List<Patient>> GetAllPatientsAsync();

    Task<Patient?> GetPatientByIdAsync(int id);

    Task<Patient> AddPatientAsync(CreatePatientDto patientDto);

    Task<Patient?> UpdatePatientAsync(int id, UpdatePatientDto patientDto);

    Task<bool> DeletePatientAsync(int id);
}
