using System.Security.Claims;
using FazlaISPARTA.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Infrastructure
{
    /// <summary>"ApprovedBusiness" policy'sinin şartı: kullanıcı Business rolünde ve işletmesi admin tarafından onaylanmış olmalı.</summary>
    public class ApprovedBusinessRequirement : IAuthorizationRequirement
    {
    }

    /// <summary>
    /// Şartı kontrol eden handler. Onay durumu cookie'de değil veritabanında tutulduğu için her istekte veritabanına bakılır;
    /// böylece admin onayladığı anda işletme tekrar giriş yapmadan ilan açabilir.
    /// </summary>
    public class ApprovedBusinessHandler : AuthorizationHandler<ApprovedBusinessRequirement>
    {
        private readonly AppDbContext _db;

        public ApprovedBusinessHandler(AppDbContext db)
        {
            _db = db;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ApprovedBusinessRequirement requirement)
        {
            if (!context.User.IsInRole(AppRoles.Business)) return;

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return;

            if (await _db.Businesses.AnyAsync(b => b.OwnerUserId == userId && b.IsApproved))
                context.Succeed(requirement);
        }
    }
}
