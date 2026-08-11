/*
  SPEC STORED PROCEDURE: sp_GetBookingsByDealerAndDate
  DATABASE: SDMS (bukan WAB — JANGAN dieksekusi di database WAB)
  STATUS: SPESIFIKASI — sudah diverifikasi dengan skema tabel SDMS aktual

  NAMA TABEL SDMS: [dbo].[BookingService] (atau nama tabel yang sesuai — konfirmasi ke tim SDMS)

  TUJUAN:
    Mengambil daftar booking yang dijadwalkan untuk tanggal tertentu di dealer tertentu.
    Dipanggil WAB backend saat halaman "List Booking SDMS" dibuka oleh Security atau SA.

  KOLOM SDMS AKTUAL (diverifikasi dari data sample):
    CompanyCode     INT / NVARCHAR   -- Kode perusahaan (group/holding)
    BranchCode      INT / NVARCHAR   -- Kode cabang dealer = dealer_code di WAB
    BookingNo       NVARCHAR         -- ID unik booking, format 'BO410/25/000001' → sdmsBookingId di WAB
    ReservasiDate   DATETIME         -- Tanggal & jam booking dibuat atau tanggal servis? (konfirmasi)
    ReservasiTime   NVARCHAR(5)      -- Jam servis yang dijanjikan, format 'HH:mm' → bookingTime di WAB
    StallCode       NVARCHAR         -- Stall yang sudah direservasi di SDMS (opsional, bisa NULL)
    BookingSource   NVARCHAR         -- 'NEW' | ... (sumber booking, bisa untuk filter)
    CustomerName    NVARCHAR         -- Nama customer → customerName di WAB
    TelponNo        NVARCHAR         -- Nomor telepon customer → customerPhone di WAB
    PoliceRegNo     NVARCHAR         -- Plat nomor kendaraan → licensePlate di WAB
    GroupCode       NVARCHAR         -- Kode grup kendaraan (contoh: DR412) — mungkin untuk CategoryPassComm
    Odometer        INT              -- Odometer saat booking
    JobType         NVARCHAR         -- Kode jenis pekerjaan (contoh: 'PB10000') → serviceType di WAB
    JobTime         INT              -- Estimasi durasi pekerjaan dalam menit
    AdditionalTime  INT              -- Waktu tambahan yang sudah direncanakan di SDMS
    FinishJobTime   NVARCHAR(5)      -- Estimasi selesai pekerjaan, format 'HH:mm'
    FinishTime      NVARCHAR(5)      -- Estimasi selesai total (termasuk admin), format 'HH:mm'
    ServiceRequest  BIT / INT        -- Flag ada/tidaknya permintaan servis khusus
    Remark          NVARCHAR         -- Catatan booking (boleh NULL)
    ServiceAdvisor  NVARCHAR         -- ID / kode SA yang ditugaskan di SDMS
    ForemanID       NVARCHAR         -- NULL jika belum ditugaskan
    MechanicID      NVARCHAR         -- NULL jika belum ditugaskan
    CreatedBy       NVARCHAR         -- Format '58529-VERONICA' (ID-Nama)
    CreatedDate     DATETIME         -- *** PENTING: kapan booking dibuat di SDMS ***
                                     -- Dipakai WAB untuk kalkulasi H-1 Priority:
                                     -- isPriority = (ReservasiDate.Date - CreatedDate.Date) >= 1 hari
    UpdatedBy       NVARCHAR
    UpdatedDate     DATETIME

  NAMA SP YANG DIHARAPKAN (konfirmasikan ke tim SDMS):
    sp_GetBookingsByDealerAndDate

  PARAMETER YANG DIBUTUHKAN:
    @BranchCode    NVARCHAR atau INT  -- Kode cabang dealer (= BranchCode di tabel SDMS)
    @ServiceDate   DATE               -- Filter berdasarkan tanggal dari ReservasiDate

  KOLOM YANG DIHARAPKAN DI RESULT SET (alias yang dipakai WAB):
    BookingNo       AS sdms_booking_id
    CustomerName    AS customer_name
    TelponNo        AS customer_phone
    PoliceRegNo     AS license_plate
    JobType         AS service_type
    ReservasiTime   AS booking_time
    CreatedDate     AS booking_created_at    -- untuk kalkulasi H-1
    ReservasiDate   AS reservasi_date        -- tanggal servis
    JobTime         AS job_time_minutes
    StallCode       AS stall_code
    Remark          AS remark
    ServiceAdvisor  AS sa_code
    BranchCode      AS branch_code

  FIELD YANG BELUM ADA DI TABEL INI (perlu dikonfirmasi ke tim SDMS):
    - vehicle_model (merk/model kendaraan seperti 'Suzuki XL7') — dari tabel mana?
    - arrival_purpose ('Service' | 'Sales' | 'BodyRepair' | 'SparePart') — semua booking service = 'Service'?
    - category_pass_comm ('Passenger' | 'Commercial') — bisa diinfer dari GroupCode?

  CONTOH QUERY DASAR (belum final — diskusikan dengan tim SDMS):

    SELECT
        BookingNo       AS sdms_booking_id,
        CustomerName    AS customer_name,
        TelponNo        AS customer_phone,
        PoliceRegNo     AS license_plate,
        JobType         AS service_type,
        ReservasiTime   AS booking_time,
        CreatedDate     AS booking_created_at,
        ReservasiDate   AS reservasi_date,
        JobTime         AS job_time_minutes,
        StallCode       AS stall_code,
        Remark          AS remark,
        ServiceAdvisor  AS sa_code,
        BranchCode      AS branch_code
    FROM [dbo].[BookingService]  -- ganti dengan nama tabel SDMS yang benar
    WHERE BranchCode = @BranchCode
      AND CAST(ReservasiDate AS DATE) = @ServiceDate
    ORDER BY ReservasiTime ASC;
*/
