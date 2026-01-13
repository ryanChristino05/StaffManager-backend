using Microsoft.EntityFrameworkCore;
using StaffManagerApplication.DTOs;
using StaffManagerDomain.Models;
using StaffManagerInfrastructure.Data;
using System;

namespace StaffManagerApplication.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _db;
        public EmployeeService(AppDbContext db) => _db = db;

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees=await _db.Employees.
                Include(e => e.Service).
                ToListAsync();
            var dtos=employees.Select(e=>new EmployeeDto
            {
                Id = e.Id,
                Nom =e.Nom,
                Prenom=e.Prenom,
                Poste=e.Poste,
                Email=e.Email,
                Telephone=e.Telephone,
                ServiceId=e.ServiceId,
                Role=e.Role,
                ServiceNom=e.Service?.Nom??""
            }).ToList();
            return dtos;
        }

        public async Task<Employee?> GetByIdAsync(int id) =>
            await _db.Employees.Include(e => e.Service).FirstOrDefaultAsync(e => e.Id == id);
        //pour générer un mot de passe temporaire
        public string GenerateTemporaryPassword(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<(Employee employee,string tempPassword)> CreateAsync(EmployeeDto dto)
        {
            var employee = new Employee
            {
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Poste = dto.Poste,
                Email = dto.Email,
                Telephone = dto.Telephone,
                ServiceId = dto.ServiceId,
                Role = dto.Role
            };
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
            // Générer un mot de passe temporaire
            var tempPassword = GenerateTemporaryPassword();
            //crée le compte user associé
            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword),
                Role = employee.Role,
                EmployeeId = employee.Id,
                MustChangePassword = true

            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            //retourne l'employé créé avec le mot de passe temporaire
            return (employee,tempPassword);

        }

        public async Task<Employee?> UpdateAsync(int id, EmployeeDto dto)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null) return null;

            employee.Nom = dto.Nom;
            employee.Prenom = dto.Prenom;
            employee.Poste = dto.Poste;
            employee.Email = dto.Email;
            employee.Telephone = dto.Telephone;
            employee.ServiceId = dto.ServiceId;
            employee.Role = dto.Role;

            await _db.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null) return false;
            //Supprimer le User associé si existant
            var user= await _db.Users.FirstOrDefaultAsync(u => u.EmployeeId == id);
            if(user!=null)_db.Users.Remove(user);
            {
                _db.Users.Remove(user);
            }
            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
