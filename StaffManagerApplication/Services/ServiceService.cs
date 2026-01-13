using StaffManagerInfrastructure.Data;
using StaffManagerDomain.Models;
using StaffManagerApplication.DTOs;
using Microsoft.EntityFrameworkCore;

namespace StaffManagerApplication.Services
{
    public class ServiceService
    {
        private readonly AppDbContext _db;
        public ServiceService(AppDbContext db) => _db = db;

        public async Task<List<Service>> GetAllAsync() => await _db.Services.ToListAsync();
        public async Task<Service?> GetByIdAsync(int id) => await _db.Services.FindAsync(id);

        public async Task<Service> CreateAsync(ServiceDto dto)
        {
            var service = new Service { Nom = dto.Nom, Description = dto.Description };
            _db.Services.Add(service);
            await _db.SaveChangesAsync();
            return service;
        }

        public async Task<Service?> UpdateAsync(int id, ServiceDto dto)
        {
            var service = await _db.Services.FindAsync(id);
            if (service == null) return null;

            service.Nom = dto.Nom;
            service.Description = dto.Description;

            await _db.SaveChangesAsync();
            return service;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var service = await _db.Services.FindAsync(id);
            if (service == null) return false;

            _db.Services.Remove(service);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
