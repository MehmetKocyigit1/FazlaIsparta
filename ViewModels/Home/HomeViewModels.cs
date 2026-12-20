namespace FazlaISPARTA.ViewModels.Home
{
    public class AnnouncementViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
    }

    public class HomeViewModel
    {
        public List<AnnouncementViewModel> Announcements { get; set; } = new();
    }

    public class FaqViewModel
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }

    public class CategoryMenuItemViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    /// <summary>Etki sayacı (ImpactCounter) – tüm site için.</summary>
    public class ImpactStatsViewModel
    {
        public int CompletedPackages { get; set; }
        public decimal TotalSavings { get; set; }
        public decimal EstimatedKg { get; set; }
    }

    /// <summary>Kullanıcının kişisel etki sayfası ve rozetleri (ekstra özellik).</summary>
    public class UserImpactViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public ImpactStatsViewModel Stats { get; set; } = new();
        public List<BadgeViewModel> Badges { get; set; } = new();
        public int FavoriteCount { get; set; }
    }

    public class BadgeViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public bool Earned { get; set; }

        /// <summary>0–100 arası ilerleme yüzdesi.</summary>
        public int Progress { get; set; }
        public string ProgressText { get; set; } = string.Empty;
    }
}
