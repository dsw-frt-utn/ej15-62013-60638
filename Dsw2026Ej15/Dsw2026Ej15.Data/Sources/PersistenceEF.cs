using Dsw2026Ej15.Domain.Entities;
using Dsw2026Ej15.Domain.Interface;

namespace Dsw2026Ej15.Data.Sources;

public class PersistenceEF : IPersistence
{
    private readonly Dsw2026Ej15DBContext _context;

    public PersistenceEF(Dsw2026Ej15DBContext context)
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
        return _context.Doctors.Where(d => d.IsActive).ToList();
    }

    public Doctor? GetDoctorById(Guid id)
    {
        return _context.Doctors.SingleOrDefault(d => d.Id == id);
    }

    public void DeactivateDoctor(Doctor doctor)
    {
        doctor.Deactivate();
        _context.SaveChanges();
    }
}