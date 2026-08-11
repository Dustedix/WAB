using WAB.Backend.Models;

namespace WAB.Backend.Domain.Interfaces;

// Interface persiapan integrasi booking dari SDMS (lihat AGENTS.md bagian 6).
// Implementasi konkret akan memanggil stored procedure SDMS via linked server atau API perantara.
// Belum ada implementasi aktif — hanya kontrak untuk memastikan Service layer
// tidak bergantung langsung pada mekanisme akses data SDMS.
public interface IBookingRepository
{
    Task<IReadOnlyList<Booking>> GetByDealerAndDateAsync(string dealerCode, DateOnly serviceDate);
    Task MarkCheckedInAsync(string sdmsBookingId, string dealerCode);
}
