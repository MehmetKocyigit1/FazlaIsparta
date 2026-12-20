namespace FazlaISPARTA.Infrastructure
{
    /// <summary>Rol adları tek yerde tutulur; [Authorize(Roles = AppRoles.Admin)] gibi yerlerde yazım hatası olmaz.</summary>
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Business = "Business";
        public const string User = "User";
    }

    public static class AppPolicies
    {
        /// <summary>Sadece admin tarafından onaylanmış işletmeler ilan açabilir.</summary>
        public const string ApprovedBusiness = "ApprovedBusiness";
    }
}
