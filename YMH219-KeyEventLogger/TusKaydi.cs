namespace YMH219_KeyEventLogger
{
    public class TusKaydi
    {
        public DateTime Zaman { get; set; }
        public string OlayTipi { get; set; } = string.Empty;
        public string TusAdi { get; set; } = string.Empty;
        public int TusKodu { get; set; }

        public string SatirFormatinda()
        {
            return $"[{Zaman:yyyy-MM-dd HH:mm:ss.fff}] [{OlayTipi}] Tuş: {TusAdi} (Kod: {TusKodu})";
        }
    }
}
