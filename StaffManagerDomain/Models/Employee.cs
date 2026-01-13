namespace StaffManagerDomain.Models
{

    public class Employee
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string Poste { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telephone { get; set; } = null!;
        public int ServiceId { get; set; }
        public string Role { get; set; } = "Employe"; // "AdminRH" ou "Employe"

        public Service? Service { get; set; }
        public ICollection<Presence>? Presences { get; set; }
    }
}
