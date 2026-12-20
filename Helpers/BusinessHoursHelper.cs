using System.Globalization;
using FazlaISPARTA.Models.Entities;

namespace FazlaISPARTA.Helpers
{
    /// <summary>Açılış saatlerine göre "Şu an açık mı?" hesaplaması (ekstra özellik).</summary>
    public static class BusinessHoursHelper
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        public static string DayName(DayOfWeek day) => Tr.DateTimeFormat.GetDayName(day);

        /// <summary>Pazartesi'den başlayan gün sırası.</summary>
        public static readonly DayOfWeek[] WeekOrder =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        public static (bool IsOpen, string Text) GetStatus(IEnumerable<BusinessHour> hours, DateTime localNow)
        {
            var list = hours.ToList();
            if (list.Count == 0) return (false, "Çalışma saati belirtilmemiş");

            var today = list.FirstOrDefault(h => h.DayOfWeek == localNow.DayOfWeek);
            var time = localNow.TimeOfDay;

            if (today != null && !today.IsClosed && time >= today.OpenTime && time < today.CloseTime)
                return (true, $"Açık · {Format(today.CloseTime)}'de kapanır");

            if (today != null && !today.IsClosed && time < today.OpenTime)
                return (false, $"Kapalı · bugün {Format(today.OpenTime)}'de açılır");

            // Sonraki açık günü bul
            for (int i = 1; i <= 7; i++)
            {
                var day = localNow.AddDays(i).DayOfWeek;
                var next = list.FirstOrDefault(h => h.DayOfWeek == day && !h.IsClosed);
                if (next != null)
                {
                    var dayText = i == 1 ? "yarın" : DayName(day);
                    return (false, $"Kapalı · {dayText} {Format(next.OpenTime)}'de açılır");
                }
            }
            return (false, "Kapalı");
        }

        public static string Format(TimeSpan t) => $"{t.Hours:00}:{t.Minutes:00}";
    }
}
