namespace FazlaISPARTA.Models.Enums
{
    /// <summary>Paket ilanının durumu.</summary>
    public enum PackageStatus
    {
        Active = 0,   // Rezerve edilebilir
        SoldOut = 1,  // Stok bitti
        Closed = 2    // Teslim saati geçti ya da işletme kapattı
    }
}
