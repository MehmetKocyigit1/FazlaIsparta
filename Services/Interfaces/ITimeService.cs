namespace FazlaISPARTA.Services.Interfaces
{
    /// <summary>
    /// Veritabanında tarihler UTC tutulur; ekranda Türkiye saati gösterilir. Bu çevirinin tek yeri bu servistir.
    /// </summary>
    public interface ITimeService
    {
        DateTime UtcNow { get; }
        DateTime LocalNow { get; }
        DateTime ToLocal(DateTime utc);
        DateTime ToUtc(DateTime local);

        /// <summary>Türkiye saatine göre bugünün başlangıç ve bitişi (UTC olarak).</summary>
        (DateTime StartUtc, DateTime EndUtc) TodayRangeUtc();

        string FormatTime(DateTime utc);            // 19:30
        string FormatDateTime(DateTime utc);        // 20 Ara 2026 19:30
        string FormatPickupRange(DateTime startUtc, DateTime endUtc); // Bugün 19:00–20:30
    }
}
