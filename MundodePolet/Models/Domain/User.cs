using MundodePolet.Models.Enums;

namespace MundodePolet.Models.Domain;

/// <summary>
/// Usuario del sistema (Administrador)
/// </summary>
public class User
{
    /// <summary>
    /// Identificador único
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Correo electrónico único
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hash de la contraseña
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Nombre completo del usuario
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Rol del usuario
    /// </summary>
    public UserRole Role { get; set; } = UserRole.Admin;

    /// <summary>
    /// Indica si el usuario está activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de última actualización
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Fecha del último acceso
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Intentos de inicio de sesión fallidos
    /// </summary>
    public int LoginAttempts { get; set; } = 0;

    /// <summary>
    /// Indica si la cuenta está bloqueada
    /// </summary>
    public bool IsLockedOut { get; set; } = false;

    /// <summary>
    /// Fecha hasta cuando la cuenta está bloqueada
    /// </summary>
    public DateTime? LockoutEndTime { get; set; }

    // Relaciones
    public virtual ICollection<Appointment> AppointmentsManaged { get; set; } = new List<Appointment>();
    public virtual ICollection<Reservation> ReservationsManaged { get; set; } = new List<Reservation>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
