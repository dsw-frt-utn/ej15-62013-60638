using Dsw2026Ej15.Data;
using Dsw2026Ej15.Domain.Entities;
using Dsw2026Ej15.Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dsw2026Ej15.Data.Sources;

public class PersistenceEf : IPersistence
{
    private readonly Dsw2026Ej15DbContext _context;

    public PersistenceEf(Dsw2026Ej15DbContext context)
    {
        _context = context;
    }

    public Speciality? GetSpecialityById(Guid id)
    {
        return _context.Specialities.SingleOrDefault(e => e.Id == id);
    }

    public void SaveDoctor(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        _context.SaveChanges();
    }

    public IEnumerable<Doctor> GetActiveDoctors()
    {
        return _context.Doctors
            .Include(d => d.Speciality)
            .Where(d => d.IsActive)
            .ToList();
    }

    public Doctor? GetDoctorById(Guid id)
    {
        return _context.Doctors
            .Include(d => d.Speciality)
            .SingleOrDefault(d => d.Id == id);
    }

    public void DeactivateDoctor(Doctor doctor)
    {
        doctor.Deactivate();
        _context.SaveChanges();
    }
}