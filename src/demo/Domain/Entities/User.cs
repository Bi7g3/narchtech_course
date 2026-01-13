using Domain.Enums;

namespace Domain.Entities;

public class User : NArchitecture.Core.Security.Entities.User<Guid>
{

    public int KullaniciRolu { get; set; } //1=Admin, 2=Öğretmen, 3=Öğrenci
    public string? Name { get; set; }
    public string? UserName { get; set; }
    public bool Status { get; set; } = true; // Aktif/Pasif durumu
    public virtual ICollection<UserOperationClaim> UserOperationClaims { get; set; } = default!;
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = default!;
    public virtual ICollection<OtpAuthenticator> OtpAuthenticators { get; set; } = default!;
    public virtual ICollection<EmailAuthenticator> EmailAuthenticators { get; set; } = default!;


    public virtual ICollection<Course> Courses { get; set; } = [];
    public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
}
