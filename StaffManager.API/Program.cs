using Microsoft.EntityFrameworkCore;
using StaffManagerApplication.DTOs;
using StaffManagerApplication.Services;
using StaffManagerDomain.Models;
using StaffManagerInfrastructure.Data;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;



var builder = WebApplication.CreateBuilder(args);

// -------------------- DbContext --------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// -------------------- Services --------------------
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<PresenceService>();
builder.Services.AddScoped<AuthService>();

//Token:on dit à l'API d'ututiliser JWT pour l'authentification

var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,       // simplifié pour test
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});
builder.Services.AddAuthorization();
// -------------------- Swagger (optionnel) --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


app.UseAuthentication();//permet de lire le token JWt dans chaque requête 
app.UseAuthorization();//permet de vérifier les rôles et les politiques définies sur les endpoints




using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Vérifie si aucun AdminRH n'existe
    if (!context.Users.Any(u => u.Role == "AdminRH"))
    {
        var admin = new User
        {
            Email = "admin@staffmanager.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123"),
            Role = "AdminRH",
            MustChangePassword = false // 🔥 IMPORTANT
        };

        context.Users.Add(admin);
        context.SaveChanges();
    }

}


app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// -------------------- Employee Endpoints --------------------
//aythenication
app.MapPost("/auth/login", (UserLoginDto dto, AuthService authService) =>
{
    var token = authService.Login(dto.Email, dto.Password);
    if (token == null)
        return Results.Unauthorized();

    return Results.Ok(new { token });
});

// POST change password
app.MapPost("/auth/change-password", [Authorize(Roles = "Employe,AdminRH")] async
(ChangePasswordDto dto, AuthService authService, HttpContext httpContext) =>
{
    // Récupère l'EmployeeId depuis le token
    var userIdClaim = httpContext.User.FindFirst("UserId")?.Value;
    if (string.IsNullOrEmpty(userIdClaim))
        return Results.BadRequest("Utilisateur non trouvé dans le token");

    if (!int.TryParse(userIdClaim, out var userId))
        return Results.BadRequest("Id utilisateur invalide");

    var success = await authService.ChangePasswordAsync(userId, dto.OldPassword, dto.NewPassword);
    return success ? Results.Ok("Mot de passe changé") : Results.BadRequest("Mot de passe actuel incorrect");
});



// GET all employees
app.MapGet("/employees", [Authorize(Roles ="AdminRH")] async (EmployeeService service) =>
{
    var employees = await service.GetAllAsync();
    return Results.Ok(employees);
});

// GET employee by Id
app.MapGet("/employees/{id:int}", [Authorize(Roles ="AdminRH")]async (int id, EmployeeService service) =>
{
    var employee = await service.GetByIdAsync(id);
    return employee is null ? Results.NotFound("Employee not found") : Results.Ok(employee);
});

// POST create employeeput
app.MapPost("/employees", [Authorize(Roles = "AdminRH")] async (EmployeeDto dto, EmployeeService service) =>
{
    var (employee, tempPassword) = await service.CreateAsync(dto);
    return Results.Created($"/employees/{employee.Id}", new { employee, tempPassword });
});


// PUT update employee
app.MapPut("/employees/{id:int}", [Authorize(Roles = "AdminRH")] async (int id, EmployeeDto dto, EmployeeService service) =>
{
    var updated = await service.UpdateAsync(id, dto);
    return updated is null ? Results.NotFound("Employee not found") : Results.Ok(updated);
});

// DELETE employee
app.MapDelete("/employees/{id:int}", [Authorize(Roles = "AdminRH")] async (int id, EmployeeService service) =>
{
    var success = await service.DeleteAsync(id);
    return success ? Results.Ok($"Employee {id} deleted") : Results.NotFound("Employee not found");
});
//liste des employes par service
app.MapGet("/reports/employees-by-service", [Authorize(Roles = "AdminRH")] async (AppDbContext db) =>
{
    var result = await db.Services
    .Include(s => s.Employees)
    .Select(s => new
    {
        Service = s.Nom,
        Employee = s.Employees.Select(e => new { e.Id, e.Nom, e.Poste, e.Email })

    }).ToListAsync();
    return Results.Ok(result);
});
//recherche d'un employee par id
app.MapGet("/reports/presences-by-employee/{employeeId:int}", [Authorize(Roles = "AdminRH")] async (int employeeId, AppDbContext db) =>
{
    var presences = await db.Presences
        .Where(p => p.EmployeeId == employeeId)
        .Select(p => new
        {
            p.Date,
            p.HeureArrivee,
            p.HeureDepart
        })
        .ToListAsync();

    return Results.Ok(presences);
});
app.MapGet("/reports/presences-by-period", [Authorize(Roles = "AdminRH")] async (DateTime start, DateTime end, AppDbContext db) =>
{
    var presences = await db.Presences
        .Where(p => p.Date >= start && p.Date <= end)
        .Select(p => new
        {
            p.EmployeeId,
            p.Date,
            p.HeureArrivee,
            p.HeureDepart
        })
        .ToListAsync();

    return Results.Ok(presences);
});

// -------------------- Service Endpoints --------------------

// GET all services
app.MapGet("/services", [Authorize(Roles = "AdminRH")] async (ServiceService service) =>
{
    var services = await service.GetAllAsync();
    return Results.Ok(services);
});

// GET service by Id
app.MapGet("/services/{id:int}", [Authorize(Roles = "AdminRH")] async (int id, ServiceService service) =>
{
    var s = await service.GetByIdAsync(id);
    return s is null ? Results.NotFound("Service not found") : Results.Ok(s);
});

// POST create service
app.MapPost("/services", [Authorize(Roles = "AdminRH")] async (ServiceDto dto, ServiceService service) =>
{
    var s = await service.CreateAsync(dto);
    return Results.Created($"/services/{s.Id}", s);
});

// PUT update service
app.MapPut("/services/{id:int}", [Authorize(Roles = "AdminRH")] async (int id, ServiceDto dto, ServiceService service) =>
{
    var updated = await service.UpdateAsync(id, dto);
    return updated is null ? Results.NotFound("Service not found") : Results.Ok(updated);
});

// DELETE service
app.MapDelete("/services/{id:int}", [Authorize(Roles = "AdminRH")] async (int id, ServiceService service) =>
{
    var success = await service.DeleteAsync(id);
    return success ? Results.Ok($"Service {id} deleted") : Results.NotFound("Service not found");
});

// -------------------- Presence Endpoints --------------------

// GET all presences
app.MapGet("/presences", [Authorize(Roles = "AdminRH")] async (PresenceService service) =>
{
    var presences = await service.GetAllAsync();
    return Results.Ok(presences);
});

// POST create presence (check-in)
app.MapPost("/presences",
[Authorize(Roles = "Employe,AdminRH")]
async (HttpContext http, PresenceService service) =>
{
    var employeeIdClaim = http.User.FindFirst("EmployeeId")?.Value;

    if (string.IsNullOrEmpty(employeeIdClaim))
        return Results.Unauthorized();

    int employeeId = int.Parse(employeeIdClaim);

    var presence = await service.CreateAsync(employeeId);

    return presence == null
        ? Results.BadRequest("Présence déjà enregistrée pour aujourd'hui")
        : Results.Created($"/presences/{presence.Id}", presence);
});


// PUT update presence (check-out)
app.MapPut("/presences/{id}/checkout",
[Authorize(Roles = "Employe,AdminRH")]
async (int id, PresenceService service) =>
{
    var presence = await service.CheckOutAsync(id);
    return presence == null
        ? Results.BadRequest("Check-out impossible")
        : Results.Ok(presence);
});


// DELETE presence
app.MapDelete("/presences/{id:int}", async (int id, PresenceService service) =>
{
    var success = await service.DeleteAsync(id);
    return success ? Results.Ok($"Presence {id} deleted") : Results.NotFound("Presence not found");
});

app.MapGet("/presences/today",
[Authorize(Roles = "AdminRH")]
async (PresenceService service) =>
{
    var result = await service.GetTodayAsync();
    return Results.Ok(result);
});

app.MapGet("/presences/me/today",
[Authorize(Roles = "Employe,AdminRH")]
async (HttpContext http, PresenceService service) =>
{
    var employeeIdClaim = http.User.FindFirst("EmployeeId")?.Value;

    if (string.IsNullOrEmpty(employeeIdClaim))
        return Results.Unauthorized();

    int employeeId = int.Parse(employeeIdClaim);

    var presence = await service.GetMyTodayDtoAsync(employeeId);

    return Results.Ok(presence);
});

app.MapGet("/presences/me",
[Authorize(Roles = "Employe,AdminRH")]
async (HttpContext http, PresenceService service) =>
{
    var employeeIdClaim = http.User.FindFirst("EmployeeId")?.Value;
    if (string.IsNullOrEmpty(employeeIdClaim))
        return Results.Unauthorized();

    int employeeId = int.Parse(employeeIdClaim);

    var presences = await service.GetMyPresencesAsync(employeeId);
    return Results.Ok(presences);
});

// ADMIN - Reset password utilisateur
app.MapPost("/auth/admin/reset-password/{userId:int}",
[Authorize(Roles = "AdminRH")]
async (int userId, AuthService authService) =>
{
    var tempPassword = await authService.ResetPasswordByAdminAsync(userId);

    if (tempPassword == null)
        return Results.NotFound("Utilisateur introuvable");

    return Results.Ok(new
    {
        message = "Mot de passe réinitialisé",
        tempPassword // ⚠️ DEV ONLY
    });
});
//ADMIN DASHBOARD
app.MapGet("/admin/dashboard",
[Authorize(Roles = "AdminRH")]
async (AppDbContext db) =>
{
    var today = DateTime.Today;

    var totalEmployees = await db.Employees.CountAsync();
    var totalServices = await db.Services.CountAsync();

    var presentToday = await db.Presences
        .Where(p => p.Date == today)
        .Select(p => p.EmployeeId)
        .Distinct()
        .CountAsync();

    var absentToday = totalEmployees - presentToday;

    return Results.Ok(new
    {
        totalEmployees,
        totalServices,
        presentToday,
        absentToday
    });
});



app.Run();
