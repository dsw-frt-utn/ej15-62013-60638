using Dsw2026Ej15.Api.Models;
using Dsw2026Ej15.Domain.Entities;
using Dsw2026Ej15.Domain.Exceptions;
using Dsw2026Ej15.Domain.Interface;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Dsw2026Ej15.Api.Controllers;


public class DoctorsController : AppController
{
    private readonly IPersistence _persistence;
    public DoctorsController(IPersistence persistence)
    {
        _persistence = persistence;
    }


    [HttpPost("doctors")]
    public async Task<IActionResult> CreateDoctor(DoctorModel.Request request)
    {
        if(string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.LicenseNumber))
          {
            throw new ValidationException("Nombre y matrícula son requeridos");
        } 
        
        var speciality = _persistence.GetSpecialityById(request.SpecialityId);
        if (speciality == null)
        {
            throw new ValidationException("Especialidad inexistente");
        }

        var doctor = new Doctor(request.Name, request.LicenseNumber, speciality);
        _persistence.SaveDoctor(doctor);

        return Created();
    }

    [HttpGet("doctors")]
    public async Task<IActionResult> GetActiveDoctors()
    {
        var doctors = _persistence.GetActiveDoctors();

        var response = doctors.Select(d => new DoctorModel.Response(
            d.Id,
            d.Name,
            d.LicenseNumber,
            d.Speciality?.Name ?? string.Empty));

        return Ok(response);
    }

    [HttpGet("doctors/{id}")]
    public async Task<IActionResult> GetDoctorById(Guid id)
    {
        var doctor = _persistence.GetDoctorById(id);

        if (doctor == null || !doctor.IsActive)
        {
            return NotFound("Médico inexistente o inactivo");
        }

        var response = new DoctorModel.Response(
            doctor.Id,
            doctor.Name,
            doctor.LicenseNumber,
            doctor.Speciality?.Name ?? string.Empty);

        return Ok(response);
    }

    [HttpDelete("doctors/{id}")]
    public async Task<IActionResult> DeactivateDoctor(Guid id)
    {
        var doctor = _persistence.GetDoctorById(id);

        if (doctor == null || !doctor.IsActive)
        {
            return NotFound("Médico inexistente o inactivo");
        }

        _persistence.DeactivateDoctor(doctor);

        return NoContent();
    }
}
