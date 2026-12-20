using FazlaISPARTA.ViewModels.Reservations;
using FazlaISPARTA.ViewModels.Shared;

namespace FazlaISPARTA.Services.Interfaces
{
    public interface IReservationService
    {
        Task<ReserveResultViewModel> ReserveAsync(string userId, int packageId);
        Task<ServiceResult> CancelAsync(string userId, int reservationId);
        Task<MyReservationsViewModel> GetMyReservationsAsync(string userId);
        Task<ActiveReservationSummaryViewModel> GetActiveSummaryAsync(string userId);
        Task<ServiceResult> AddReviewAsync(string userId, ReviewFormViewModel model);

        Task<PickupVerifyResultViewModel> VerifyPickupCodeAsync(int businessId, string code);
        Task<DataTablesResponse<ReservationRow>> GetBusinessTableAsync(int businessId, DataTablesRequest request);
        Task<DataTablesResponse<ReservationRow>> GetAdminTableAsync(DataTablesRequest request);
        Task<List<ReservationRow>> GetTodaysForBusinessAsync(int businessId);

        /// <summary>BackgroundService tarafından çağrılır: süresi geçen paketleri kapatır, gelinmeyen rezervasyonları işler.</summary>
        Task<(int ClosedPackages, int NoShows)> ProcessExpiredAsync(CancellationToken cancellationToken = default);
    }
}
