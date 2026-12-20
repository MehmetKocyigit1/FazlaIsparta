namespace FazlaISPARTA.Models.Enums
{
    /// <summary>Rezervasyonun durumu.</summary>
    public enum ReservationStatus
    {
        Pending = 0,    // Teslim bekleniyor
        Completed = 1,  // İşletme kodu doğruladı, paket teslim edildi
        Cancelled = 2,  // Kullanıcı iptal etti
        NoShow = 3      // Teslim saati geçti, kullanıcı gelmedi
    }
}
