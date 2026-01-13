using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Initializer;
public static class ClaimInitializer_
{
    public enum UserRole
    {
        Admin = 1,
        Teacher = 2,
        Student = 3,
        Guest = 4
    }


    public static void InitializeClaims(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BaseDbContext>();

        var users = context.Users
       .Where(u => !u.DeletedDate.HasValue)
       .Select(u => new { u.Id, u.KullaniciRolu })
       .ToList();

        foreach (var user in users)
        {
            AssignClaimsByRole(
                context,
                user.Id,
                (UserRole)user.KullaniciRolu
            );
        }

    }
    public static class RoleClaimPolicy
    {
        public static IQueryable<OperationClaim> GetClaims(
            BaseDbContext context,
            UserRole role)
        {
            var claims = context.OperationClaims
                .Where(x => !x.DeletedDate.HasValue);

            return role switch
            {
                UserRole.Admin =>
                    claims, // HER ŞEY

                UserRole.Teacher =>
                    claims.Where(x =>
                        x.Name.StartsWith("Categories.") ||
                        x.Name.StartsWith("Courses.")// ||
                        //x.Name.StartsWith("Sections.") ||
                        //x.Name == "Enrollments.Create" ||
                        //x.Name == "Enrollments.Read"
                    ),

                UserRole.Student =>
                    claims.Where(x =>
                        x.Name == "Courses.Read" //||
                       // x.Name == "Sections.Read" ||
                       // x.Name == "Enrollments.Create" ||
                       // x.Name == "Enrollments.Read"
                    ),

                UserRole.Guest =>
                    claims.Where(x =>
                        x.Name == "Categories.Read"
                    ),

                _ => Enumerable.Empty<OperationClaim>().AsQueryable()
            };
        }
    }

    private static void AssignClaimsByRole(
    BaseDbContext context,
    Guid userId,
    UserRole role)
    {
        var existingClaimIds = context.UserOperationClaims
            .Where(x => x.UserId == userId)
            .Select(x => x.OperationClaimId)
            .ToList();

        var roleClaims = RoleClaimPolicy
            .GetClaims(context, role)
            .Where(x => !existingClaimIds.Contains(x.Id))
            .ToList();

        if (!roleClaims.Any())
            return;

        context.UserOperationClaims.AddRange(
            roleClaims.Select(claim => new UserOperationClaim
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OperationClaimId = claim.Id,
                CreatedDate = DateTime.UtcNow
            })
        );

        context.SaveChanges();
    }




}
