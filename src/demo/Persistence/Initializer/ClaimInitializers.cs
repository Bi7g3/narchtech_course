using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Initializer;
public static class ClaimInitializers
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
            .Where(u => u.KullaniciRolu==(int)KullaniciRolu.Admin && !u.DeletedDate.HasValue)
            .Select(u => u.Id)
            .ToList();

        foreach (var adminUserId in adminUsers)
        {
            InitializeAdminClaims(context, adminUserId);
        }
        // Admin kullanıcısına tüm claim'leri ata
     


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
            .ToList();

        if (!existingClaims.Any())
        {
            // TÜM claim'leri al (Admin, Read, Write, Create, Update, Delete, vb.)
            var allClaims = context.OperationClaims
                .Where(oc => !oc.DeletedDate.HasValue)
                .ToList();

            // Admin kullanıcısına tüm claim'leri ata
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
        else
        {
            // Eğer claim'ler varsa, eksik olanları ekle (güncelleme durumu için)
            var existingClaimIds = existingClaims.Select(ec => ec.OperationClaimId).ToList();
            var allClaims = context.OperationClaims
                .Where(oc => !oc.DeletedDate.HasValue && !existingClaimIds.Contains(oc.Id))
                .ToList();

            if (allClaims.Any())
            {
                var newUserOperationClaims = allClaims.Select(claim => new UserOperationClaim
                {
                    Id = Guid.NewGuid(),
                    UserId = adminUserId,
                    OperationClaimId = claim.Id,
                    CreatedDate = DateTime.UtcNow
                }).ToList();

                context.UserOperationClaims.AddRange(newUserOperationClaims);
                context.SaveChanges();
            }
        }
    }

    private static void InitializeOgretmenClaims(BaseDbContext context, Guid okulKutuphaneYoneticisiUserId)
    {
        var existingClaims = context.UserOperationClaims
            .Where(uoc => uoc.UserId == okulKutuphaneYoneticisiUserId)
            .ToList();

        var existingClaimIds = existingClaims.Select(ec => ec.OperationClaimId).ToList();

       
        // Read claim'leri (tüm modüller için)
        var requiredReadClaims = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && oc.Name.EndsWith(".Read")
                && !existingClaimIds.Contains(oc.Id))
            .ToList();

        // Admin claim'leri (tüm modüller için) - GetListByDynamic query'leri için gerekli
        var requiredAdminClaims = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && oc.Name.EndsWith(".Admin")
                && !existingClaimIds.Contains(oc.Id))
            .ToList();

     
        // Not: Claim adı "Categories.Create" olmalı
        var katalogTalepleriCreateClaim = context.OperationClaims
            .Where(oc => !oc.DeletedDate.HasValue
                && (oc.Name == "Categories.Create" || oc.Name == "Categories.Create")
                && !existingClaimIds.Contains(oc.Id))
            .FirstOrDefault();

        var claimsToAdd = new List<OperationClaim>();
        claimsToAdd.AddRange(requiredReadClaims);
        claimsToAdd.AddRange(requiredAdminClaims);
        if (katalogTalepleriCreateClaim != null)
        {
            claimsToAdd.Add(katalogTalepleriCreateClaim);
        }

        if (claimsToAdd.Any())
        {
            var okulKutuphaneYoneticisiClaims = claimsToAdd.Select(claim => new UserOperationClaim
            {
                Id = Guid.NewGuid(),
                UserId = okulKutuphaneYoneticisiUserId,
                OperationClaimId = claim.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

            context.UserOperationClaims.AddRange(okulKutuphaneYoneticisiClaims);
            context.SaveChanges();
        }
    }

    private static void InitializeOgrenciClaims(BaseDbContext context, Guid userId)
    {
        var existingClaimIds = context.UserOperationClaims
            .Where(uoc => uoc.UserId == userId)
            .Select(uoc => uoc.OperationClaimId)
            .ToList();

        var readClaims = context.OperationClaims
            .Where(oc =>
                oc.Name.EndsWith(".Read") &&
                !existingClaimIds.Contains(oc.Id) &&
                !oc.DeletedDate.HasValue)
            .ToList();

        if (!readClaims.Any())
            return;

        var userClaims = readClaims.Select(claim => new UserOperationClaim
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            OperationClaimId = claim.Id,
            CreatedDate = DateTime.UtcNow
        }).ToList();

        context.UserOperationClaims.AddRange(userClaims);
        context.SaveChanges();
    }

}
