using System.Globalization;
using FazlaISPARTA.Services.Interfaces;

namespace FazlaISPARTA.Services
{
    public class TimeService : ITimeService
    {
        private static readonly CultureInfo Tr = new("tr-TR");
        private readonly TimeZoneInfo _zone;

        public TimeService()
        {
            // Linux/macOS ve yeni Windows sürümlerinde IANA adı ("Europe/Istanbul"), eski Windows'ta Windows adı çalışır.
            if (!TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Istanbul", out var zone) &&
                !TimeZoneInfo.TryFindSystemTimeZoneById("Turkey Standard Time", out zone))
            {
                // Türkiye 2016'dan beri yıl boyu UTC+3 kullanıyor.
                zone = TimeZoneInfo.CreateCustomTimeZone("TR", TimeSpan.FromHours(3), "Türkiye", "Türkiye");
            }
            _zone = zone!;
        }

        public DateTime UtcNow => DateTime.UtcNow;

        public DateTime LocalNow => ToLocal(DateTime.UtcNow);

        public DateTime ToLocal(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), _zone);

        public DateTime ToUtc(DateTime local) =>
            TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), _zone);

        public (DateTime StartUtc, DateTime EndUtc) TodayRangeUtc()
        {
            var todayLocal = LocalNow.Date;
            return (ToUtc(todayLocal), ToUtc(todayLocal.AddDays(1)));
        }

        public string FormatTime(DateTime utc) => ToLocal(utc).ToString("HH:mm", Tr);

        public string FormatDateTime(DateTime utc) => ToLocal(utc).ToString("d MMM yyyy HH:mm", Tr);

        public string FormatPickupRange(DateTime startUtc, DateTime endUtc)
        {
            var start = ToLocal(startUtc);
            var end = ToLocal(endUtc);
            var today = LocalNow.Date;

            string day = start.Date == today ? "Bugün"
                       : start.Date == today.AddDays(1) ? "Yarın"
                       : start.ToString("d MMM", Tr);

            return $"{day} {start:HH:mm}–{end:HH:mm}";
        }
    }
}
