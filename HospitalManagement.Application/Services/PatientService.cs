
using HospitalManagement.Application.DTOs;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    // Get all patients
    public async Task<List<Patient>> GetAllPatientsAsync()
    {
        return await _patientRepository.GetAllAsync();
    }

    // Get patient by ID
    public async Task<Patient?> GetPatientByIdAsync(int id)
    {
        return await _patientRepository.GetByIdAsync(id);
    }

    // Add patient
    public async Task<Patient> AddPatientAsync(CreatePatientDto patientDto)
    {
        var patient = new Patient
        {
            Name = patientDto.Name,
            Age = patientDto.Age,
            Email = patientDto.Email,
            PhoneNumber = patientDto.PhoneNumber,
            Gender = patientDto.Gender
        };

        return await _patientRepository.AddAsync(patient);
    }

    // Update patient
    public async Task<Patient?> UpdatePatientAsync(
        int id,
        UpdatePatientDto patientDto)
    {
        var patient = new Patient
        {
            Name = patientDto.Name,
            Age = patientDto.Age,
            Email = patientDto.Email,
            PhoneNumber = patientDto.PhoneNumber,
            Gender = patientDto.Gender
        };

        return await _patientRepository.UpdateAsync(id, patient);
    }

    // Delete patient
    public async Task<bool> DeletePatientAsync(int id)
    {
        return await _patientRepository.DeleteAsync(id);
    }
}
