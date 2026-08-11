/*
  SPEC STORED PROCEDURE: sp_MarkBookingCheckedIn
  DATABASE: SDMS (bukan WAB — JANGAN dieksekusi di database WAB)
  STATUS: SPESIFIKASI SAJA — untuk didiskusikan ke tim SDMS

  TUJUAN:
    Menandai status booking di SDMS sebagai sudah "hadir/check-in"
    setelah Security melakukan check-in kendaraan di WAB.
    Perlu dikonfirmasi apakah SDMS membutuhkan notifikasi ini
    atau cukup WAB yang menyimpan flag sudah check-in secara terpisah.

  NAMA SP YANG DIHARAPKAN:
    sp_MarkBookingCheckedIn  -- atau nama yang sudah ada di SDMS

  PARAMETER YANG DIBUTUHKAN:
    @SdmsBookingId   NVARCHAR(20)    -- ID booking yang sudah check-in
    @DealerCode      NVARCHAR(10)
    @CheckInTime     DATETIME2       -- Waktu check-in aktual di WAB

  RETURN / OUTPUT:
    @Success  BIT OUTPUT  -- 1 = berhasil, 0 = booking tidak ditemukan

  PERTANYAAN YANG PERLU DIKONFIRMASI KE TIM SDMS:
    1. Apakah SDMS perlu diupdate saat customer check-in di WAB?
    2. Kalau iya, apakah via SP langsung ke database SDMS, atau via API SDMS?
    3. Apakah ada mekanisme retry jika SDMS sedang down saat WAB melakukan check-in?
*/
