namespace FazlaISPARTA.ViewModels.Shared
{
    /// <summary>
    /// jQuery DataTables'ın "serverSide: true" modunda gönderdiği parametreler. Tüm tablolar bu ortak modeli kullanır.
    /// İstek JSON olarak gelir (panel.js içindeki fiDataTable fonksiyonu böyle gönderir).
    /// </summary>
    public class DataTablesRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; } = 10;
        public DataTablesSearch? Search { get; set; }
        public List<DataTablesOrder> Order { get; set; } = new();
        public List<DataTablesColumn> Columns { get; set; } = new();

        /// <summary>Arama kutusuna yazılan metin (boşsa null).</summary>
        public string? SearchValue => string.IsNullOrWhiteSpace(Search?.Value) ? null : Search!.Value!.Trim();

        /// <summary>Sıralanan sütunun "data" adı. Örn: "createdAt"</summary>
        public string? OrderColumn =>
            Order.Count > 0 && Order[0].Column >= 0 && Order[0].Column < Columns.Count ? Columns[Order[0].Column].Data : null;

        public bool OrderDescending => Order.Count > 0 && string.Equals(Order[0].Dir, "desc", StringComparison.OrdinalIgnoreCase);

        /// <summary>Sayfa boyutunu güvenli aralıkta tutar (kötü niyetli length=100000 isteğine karşı).</summary>
        public int SafeLength => Length <= 0 ? 10 : Math.Min(Length, 100);
    }

    public class DataTablesSearch
    {
        public string? Value { get; set; }
        public bool Regex { get; set; }
    }

    public class DataTablesOrder
    {
        public int Column { get; set; }
        public string? Dir { get; set; }
    }

    public class DataTablesColumn
    {
        public string? Data { get; set; }
        public string? Name { get; set; }
        public bool Searchable { get; set; }
        public bool Orderable { get; set; }
    }

    /// <summary>DataTables'ın beklediği cevap biçimi.</summary>
    public class DataTablesResponse<T>
    {
        public int Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    }
}
