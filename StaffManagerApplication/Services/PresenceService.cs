using StaffManagerInfrastructure.Data;
using StaffManagerDomain.Models;
using StaffManagerApplication.DTOs;
using Microsoft.EntityFrameworkCore;

namespace StaffManagerApplication.Services
{
    public class PresenceService
    {
        private readonly AppDbContext _db;
        public PresenceService(AppDbContext db) => _db = db;

        public async Task<List<PresenceResponseDto>> GetAllAsync()
        {
            return await _db.Presences
                .Include(p => p.Employee)
                .Select(p => new PresenceResponseDto
                {
                    Id = p.Id,
                    Date = p.Date,
                    HeureArrivee = p.HeureArrivee,
                    HeureDepart = p.HeureDepart,
                    EmployeeId = p.EmployeeId,
                    Nom = p.Employee!.Nom,
                    Prenom = p.Employee.Prenom,
                    Poste = p.Employee.Poste
                })
                .ToListAsync();
        }


        public async Task<Presence?> CreateAsync(int employeeId)
        {
            var today = DateTime.Today;

            bool exists = await _db.Presences.AnyAsync(p =>
                p.EmployeeId == employeeId && p.Date == today);

            if (exists) return null;

            var presence = new Presence
            {
                EmployeeId = employeeId,
                Date = today,
                HeureArrivee = DateTime.Now
            };

            _db.Presences.Add(presence);
            await _db.SaveChangesAsync();

            return presence;
        }


        public async Task<Presence?> CheckOutAsync(int id)
        {
            var presence = await _db.Presences.FindAsync(id);
            if (presence == null) return null;

            if (presence.HeureDepart != null)
                return null; // déjà check-out

            presence.HeureDepart = DateTime.Now;
            await _db.SaveChangesAsync();

            return presence;
        }
        public async Task<List<PresenceResponseDto>> GetTodayAsync()
        {
            var today = DateTime.Today;

            return await _db.Presences
                .Include(p => p.Employee)
                .Where(p => p.Date == today)
                .Select(p => new PresenceResponseDto
                {
                    Id = p.Id,
                    Date = p.Date,
                    HeureArrivee = p.HeureArrivee,
                    HeureDepart = p.HeureDepart,
                    EmployeeId = p.EmployeeId,
                    Nom = p.Employee!.Nom,
                    Prenom = p.Employee.Prenom,
                    Poste = p.Employee.Poste
                })
                .ToListAsync();
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var presence = await _db.Presences.FindAsync(id);
            if (presence == null) return false;

            _db.Presences.Remove(presence);
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<Presence?> GetTodayAsync(int employeeId)
        {
            var today = DateTime.Today;

            return await _db.Presences.FirstOrDefaultAsync(p =>
                p.EmployeeId == employeeId &&
                p.Date == today);
        }
        public async Task<Presence?> CheckoutAsync(int presenceId)
        {
            var presence = await _db.Presences.FindAsync(presenceId);
            if (presence == null) return null;

            if (presence.HeureDepart != null)
                return null;

            presence.HeureDepart = DateTime.Now;
            await _db.SaveChangesAsync();

            return presence;
        }
        public async Task<PresenceResponseDto?> GetMyTodayDtoAsync(int employeeId)
        {
            var today = DateTime.Today;

            return await _db.Presences
                .Where(p => p.EmployeeId == employeeId && p.Date == today)
                .Select(p => new PresenceResponseDto
                {
                    Id = p.Id,
                    Date = p.Date,
                    HeureArrivee = p.HeureArrivee,
                    HeureDepart = p.HeureDepart,
                    EmployeeId = p.EmployeeId,
                    Nom = p.Employee.Nom,
                    Prenom = p.Employee.Prenom,
                    Poste = p.Employee.Poste
                })
                .FirstOrDefaultAsync();
        }
        public async Task<List<PresenceResponseDto>> GetMyPresencesAsync(int employeeId)
        {
            return await _db.Presences
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.Date)
                .Select(p => new PresenceResponseDto
                {
                    Id = p.Id,
                    Date = p.Date,
                    HeureArrivee = p.HeureArrivee,
                    HeureDepart = p.HeureDepart,
                    EmployeeId = p.EmployeeId,
                    Nom = p.Employee.Nom,
                    Prenom = p.Employee.Prenom,
                    Poste = p.Employee.Poste
                })
                .ToListAsync();
        }



    }
}
