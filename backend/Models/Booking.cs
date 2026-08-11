namespace WAB.Backend.Models;

public enum UserRole
{
    Security,
    ServiceAdvisor,
    Foreman,
    Admin
}

// Model ini merepresentasikan data booking yang ditarik dari tabel SDMS BookingService.
// Nama property disesuaikan dengan kolom SDMS aktual.
public class Booking
{
    // BookingNo di SDMS, format 'BO410/25/000001'
    public string SdmsBookingId { get; set; } = string.Empty;

    // BranchCode di SDMS = kode cabang dealer
    public string BranchCode { get; set; } = string.Empty;

    // CompanyCode di SDMS = kode holding/perusahaan induk
    public string CompanyCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    // TelponNo di SDMS
    public string CustomerPhone { get; set; } = string.Empty;

    // PoliceRegNo di SDMS
    public string LicensePlate { get; set; } = string.Empty;

    // ReservasiDate di SDMS — tanggal (dan jam) servis yang dijanjikan
    public DateTime ReservasiDate { get; set; }

    // ReservasiTime di SDMS — format 'HH:mm', misal '09:00'
    public string BookingTime { get; set; } = string.Empty;

    // CreatedDate di SDMS — kapan booking ini dibuat; dipakai untuk H-1 priority detection
    // isPriority = (ReservasiDate.Date - CreatedDate.Date) >= 1
    public DateTime CreatedDate { get; set; }

    // JobType di SDMS — kode jenis pekerjaan, contoh 'PB10000'
    public string ServiceType { get; set; } = string.Empty;

    // JobTime di SDMS — estimasi durasi pekerjaan dalam menit
    public int JobTimeMinutes { get; set; }

    // AdditionalTime di SDMS — waktu tambahan yang sudah direncanakan
    public int AdditionalTimeMinutes { get; set; }

    // StallCode di SDMS — stall yang sudah direservasi (bisa null)
    public string? StallCode { get; set; }

    // GroupCode di SDMS — bisa dipakai untuk infer CategoryPassComm
    public string? GroupCode { get; set; }

    // Remark di SDMS
    public string? Remark { get; set; }

    // ServiceAdvisor di SDMS — kode/ID SA yang ditugaskan
    public string? ServiceAdvisorCode { get; set; }

    // ArrivalPurpose: semua row dari tabel BookingService dianggap 'Service'
    // kecuali ada konfirmasi kolom yang membedakan purpose dari SDMS
    public ArrivalPurpose ArrivalPurpose { get; set; } = ArrivalPurpose.Service;

    // VehicleModel belum ada di tabel BookingService — perlu konfirmasi tabel SDMS mana yang menyimpan ini
    public string VehicleModel { get; set; } = string.Empty;

    // CategoryPassComm — belum ada kolom eksplisit di SDMS, sementara default 'Passenger'
    // kemungkinan bisa diinfer dari GroupCode
    public string CategoryPassComm { get; set; } = "Passenger";

    // Flag yang dikalkulasi WAB (bukan dari SDMS) —
    // true jika (ReservasiDate.Date - CreatedDate.Date) >= 1 hari
    public bool IsPriorityBooking => (ReservasiDate.Date - CreatedDate.Date).TotalDays >= 1;

    // Flag apakah booking ini sudah di-check-in di WAB (disimpan WAB sendiri, bukan SDMS)
    public bool IsInspected { get; set; }
}
