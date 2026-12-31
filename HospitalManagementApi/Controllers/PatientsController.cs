
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using HospitalManagement.Application.DTOs;
using HospitalManagement.Application.Interfaces;

namespace HospitalManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    // GET: api/patients
    [HttpGet]
    public async Task<IActionResult> GetPatients()
    {
        var patients = await _patientService.GetAllPatientsAsync();
        return Ok(patients);
    }

    // GET: api/patients/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatientById(int id)
    {
        var patient = await _patientService.GetPatientByIdAsync(id);

        if (patient == null)
            return NotFound("Patient not found");

        return Ok(patient);
    }

    // POST: api/patients
    [HttpPost]
    public async Task<IActionResult> AddPatient(
        [FromBody] CreatePatientDto patientDto)
    {
        var patient = await _patientService.AddPatientAsync(patientDto);

        return CreatedAtAction(
            nameof(GetPatientById),
            new { id = patient.Id },
            patient
        );
    }

    // PUT: api/patients/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePatient(
        int id,
        [FromBody] UpdatePatientDto updatedPatient)
    {
        var patient = await _patientService.UpdatePatientAsync(
            id, updatedPatient
        );

        if (patient == null)
            return NotFound("Patient not found");

        return Ok(patient);
    }

    // DELETE: api/patients/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var deleted = await _patientService.DeletePatientAsync(id);

        if (!deleted)
            return NotFound("Patient not found");

        return NoContent();
    }
}
