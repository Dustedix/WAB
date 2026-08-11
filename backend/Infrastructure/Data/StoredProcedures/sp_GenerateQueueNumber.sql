/*
  STORED PROCEDURE: sp_GenerateQueueNumber
  DATABASE: WAB (dieksekusi di database WAB sendiri)
  DIPANGGIL DARI: InMemoryTicketRepository.Add() → SqlTicketRepository.Add() (Phase 2)

  PARAMETER:
    @ArrivalPurpose   NVARCHAR(20)  -- 'Service' | 'Sales' | 'BodyRepair' | 'SparePart'
    @IsBooking        BIT           -- 1 = Booking SDMS, 0 = Walk-In
    @DealerCode       NVARCHAR(10)  -- Kode dealer (multi-tenancy)
    @QueueNumber      NVARCHAR(10)  OUTPUT -- Hasil nomor antrian yang di-generate

  TUJUAN:
    Generate nomor antrian atomik dengan locking untuk mencegah race condition
    ketika dua Security PC melakukan check-in bersamaan.
    Prefix: B-xxx untuk Booking, W-xxx untuk Walk-In.
*/

-- TODO: Buat tabel queue_counters(dealer_code, queue_date, booking_counter, walkin_counter)
-- sebelum SP ini bisa dieksekusi.

CREATE OR ALTER PROCEDURE sp_GenerateQueueNumber
    @ArrivalPurpose NVARCHAR(20),
    @IsBooking      BIT,
    @DealerCode     NVARCHAR(10),
    @QueueNumber    NVARCHAR(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ArrivalPurpose <> 'Service'
    BEGIN
        SET @QueueNumber = NULL;
        RETURN;
    END

    BEGIN TRANSACTION;

    -- UPDLOCK + HOLDLOCK mencegah dua transaksi concurrent membaca counter yang sama
    DECLARE @CurrentCounter INT;
    SELECT @CurrentCounter = CASE WHEN @IsBooking = 1 THEN booking_counter ELSE walkin_counter END
    FROM queue_counters WITH (UPDLOCK, HOLDLOCK)
    WHERE dealer_code = @DealerCode AND queue_date = CAST(GETDATE() AS DATE);

    IF @CurrentCounter IS NULL
    BEGIN
        -- Baris belum ada untuk hari ini — inisialisasi
        INSERT INTO queue_counters (dealer_code, queue_date, booking_counter, walkin_counter)
        VALUES (@DealerCode, CAST(GETDATE() AS DATE), 0, 0);
        SET @CurrentCounter = 0;
    END

    SET @CurrentCounter = @CurrentCounter + 1;

    IF @IsBooking = 1
    BEGIN
        UPDATE queue_counters
        SET booking_counter = @CurrentCounter
        WHERE dealer_code = @DealerCode AND queue_date = CAST(GETDATE() AS DATE);
        SET @QueueNumber = 'B-' + RIGHT('000' + CAST(@CurrentCounter AS NVARCHAR), 3);
    END
    ELSE
    BEGIN
        UPDATE queue_counters
        SET walkin_counter = @CurrentCounter
        WHERE dealer_code = @DealerCode AND queue_date = CAST(GETDATE() AS DATE);
        SET @QueueNumber = 'W-' + RIGHT('000' + CAST(@CurrentCounter AS NVARCHAR), 3);
    END

    COMMIT TRANSACTION;
END;
