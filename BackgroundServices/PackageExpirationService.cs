using FazlaISPARTA.Services.Interfaces;

namespace FazlaISPARTA.BackgroundServices
{
    /// <summary>
    /// Uygulama çalıştığı sürece arka planda 5 dakikada bir çalışır:
    /// teslim saati geçen paketleri kapatır, gelinmeyen rezervasyonları "Gelmedi" yapar ve gerekirse ban uygular.
    ///
    /// Neden IServiceScopeFactory? BackgroundService "Singleton" olarak tek bir kez oluşturulur ve uygulama boyunca yaşar.
    /// DbContext ise "Scoped"tur (her istek için yeni bir tane). Singleton bir sınıfa Scoped bir servis doğrudan
    /// enjekte edilemez (aynı DbContext saatlerce yaşar, takip ettiği nesneler birikir, thread-safe değildir).
    /// Bu yüzden her çalışmada yeni bir scope açıp DbContext'i (ve onu kullanan servisi) o scope'tan alıyoruz;
    /// iş bitince scope kapanır ve DbContext dispose edilir.
    /// </summary>
    public class PackageExpirationService : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PackageExpirationService> _logger;

        public PackageExpirationService(IServiceScopeFactory scopeFactory, ILogger<PackageExpirationService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);
            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var reservations = scope.ServiceProvider.GetRequiredService<IReservationService>();
                    var (closed, noShows) = await reservations.ProcessExpiredAsync(stoppingToken);

                    if (closed > 0 || noShows > 0)
                        _logger.LogInformation("Otomasyon: {Closed} paket kapatıldı, {NoShows} rezervasyon 'Gelmedi' yapıldı.", closed, noShows);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Bir hata arka plan görevini durdurmasın; bir sonraki turda tekrar denenir.
                    _logger.LogError(ex, "Otomasyon görevi çalışırken hata oluştu.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
