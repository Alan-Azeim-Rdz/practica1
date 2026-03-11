using System.ComponentModel.DataAnnotations;

namespace practica1.Models
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }

        // Se inicializan con null! para evitar advertencias de anulabilidad en C# moderno
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
