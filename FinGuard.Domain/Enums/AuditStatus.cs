namespace FinGuard.Domain.Enums
{
    public enum AuditStatus
    {
        Pending = 1,  // AI henüz incelemedi
        Cleared = 2,  // AI inceledi, sorun yok (Temiz)
        Flagged = 3,   // AI şüpheli buldu (Kırmızı Bayrak)
        Rejected = 4,  // Personel tarafından iptal edildi
        Investigating = 5 // Seviye 2 (L2) Vaka Ekibi tarafından detaylı inceleniyor
    }
}