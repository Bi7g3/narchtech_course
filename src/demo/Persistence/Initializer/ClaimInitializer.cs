using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Initializer;
public class ClaimInitializer
{
    public enum KullaniciRolu
    {
        Admin = 1,
        Ogretmen = 2,
        Ogrenci = 3
    }

    public static void InitializeClaims(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BaseDbContext>();



      


        // 1️⃣ Admin kullanıcıları
        var adminUsers = context.Users
            .Where(u => u.KullaniciRolu == (int)KullaniciRolu.Admin && !u.DeletedDate.HasValue)
            .Select(u => u.Id)
            .ToList();

        foreach (var adminUserId in adminUsers)
        {
            InitializeAdminClaims(context, adminUserId);
        }

        var ogretmen = context.Users
        .Where(u => u.KullaniciRolu == (int)KullaniciRolu.Ogretmen && !u.DeletedDate.HasValue)
        .Select(u => u.Id)
        .ToList();

        foreach (var userId in ogretmen)
        {
            InitializeOgretmenClaims(context, userId);
        }



        // 3️⃣ Öğrenciler
        var ogrenciler = context.Users
            .Where(u => u.KullaniciRolu == (int)KullaniciRolu.Ogrenci && !u.DeletedDate.HasValue)
            .Select(u => u.Id)
            .ToList();

        foreach (var userId in ogrenciler)
        {
            InitializeOgrenciClaims(context, userId);
        }

    }

    private static void InitializeAdminClaims(BaseDbContext context, Guid adminUserId)
    {
        var existingClaims = context.UserOperationClaims
            .Where(uoc => uoc.UserId == adminUserId)
            .Select(uoc => uoc.OperationClaimId)
            .ToList();

        // Admin: tüm tabloların Read ve Write claim'leri
        var adminTables = new[] { "Categories", "Courses", "Section", "Enrollment", "Lesson", "User" };
        var adminClaimTypes = new[] { ".Read", ".Write" };

        var allClaims = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && adminTables.Any(t => oc.Name.StartsWith(t) && adminClaimTypes.Any(suffix => oc.Name.EndsWith(suffix)))
                && !existingClaims.Contains(oc.Id))
            .ToList();

        if (allClaims.Any())
        {
            var userOperationClaims = allClaims.Select(claim => new UserOperationClaim
            {
                Id = Guid.NewGuid(),
                UserId = adminUserId,
                OperationClaimId = claim.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

            context.UserOperationClaims.AddRange(userOperationClaims);
            context.SaveChanges();
        }
    }
    private static void InitializeOgretmenClaims(BaseDbContext context, Guid ogretmenUserId)
    {
        var existingClaims = context.UserOperationClaims
            .Where(uoc => uoc.UserId == ogretmenUserId)
            .Select(uoc => uoc.OperationClaimId)
            .ToList();

        // Öğretmen: section, enrollment, lesson tablolarının Read ve Write claim'leri
        var ogretmenTables = new[] { "Section", "Enrollment", "Lesson" };
        var ogretmenClaimTypes = new[] { ".Read", ".Write" };

        var claimsToAdd = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && ogretmenTables.Any(t => oc.Name.StartsWith(t) && ogretmenClaimTypes.Any(suffix => oc.Name.EndsWith(suffix)))
                && !existingClaims.Contains(oc.Id))
            .ToList();

        if (claimsToAdd.Any())
        {
            var userOperationClaims = claimsToAdd.Select(claim => new UserOperationClaim
            {
                Id = Guid.NewGuid(),
                UserId = ogretmenUserId,
                OperationClaimId = claim.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

            context.UserOperationClaims.AddRange(userOperationClaims);
            context.SaveChanges();
        }
    }

    private static void InitializeOgrenciClaims(BaseDbContext context, Guid ogrenciUserId)
    {
        var existingClaims = context.UserOperationClaims
            .Where(uoc => uoc.UserId == ogrenciUserId)
            .Select(uoc => uoc.OperationClaimId)
            .ToList();

        // Öğrenci: section, enrollment, lesson tablolarının sadece Read claim'leri
        var ogrenciTables = new[] { "Section", "Enrollment", "Lesson" };

        var claimsToAdd = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && ogrenciTables.Any(t => oc.Name.StartsWith(t) && oc.Name.EndsWith(".Read"))
                && !existingClaims.Contains(oc.Id))
            .ToList();

        if (claimsToAdd.Any())
        {
            var userOperationClaims = claimsToAdd.Select(claim => new UserOperationClaim
            {
                Id = Guid.NewGuid(),
                UserId = ogrenciUserId,
                OperationClaimId = claim.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

            context.UserOperationClaims.AddRange(userOperationClaims);
            context.SaveChanges();
        }
    }

}
