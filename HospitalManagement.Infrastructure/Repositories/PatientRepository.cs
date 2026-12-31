using Microsoft.EntityFrameworkCore;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;

namespace HospitalManagement.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly HospitalDbContext _context;

    public PatientRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Patient>> GetAllAsync()
    {
        return await _context.Patients.ToListAsync();
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<Patient> AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);

        await _context.SaveChangesAsync();

        return patient;
    }

    public async Task<Patient?> UpdateAsync(
        int id,
        Patient updatedPatient)
    {
        var patient = await _context.Patients.FindAsync(id);

        if (patient == null)
        {
            return null;
        }

        patient.Name = updatedPatient.Name;
        patient.Age = updatedPatient.Age;
        patient.Email = updatedPatient.Email;
        patient.PhoneNumber = updatedPatient.PhoneNumber;
        patient.Gender = updatedPatient.Gender;

        await _context.SaveChangesAsync();

        return patient;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);

        if (patient == null)
        {
            return false;
        }

        _context.Patients.Remove(patient);

        await _context.SaveChangesAsync();

        return true;
    }
}