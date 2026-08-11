/*
  STORED PROCEDURE: sp_CheckInVehicle
  DATABASE: WAB
  DIPANGGIL DARI: SqlTicketRepository.Add() (Phase 2)

  PARAMETER:
    @TicketId           UNIQUEIDENTIFIER
    @TicketNo           NVARCHAR(30)
    @SdmsBookingId      NVARCHAR(20)     NULL  -- NULL jika Walk-In
    @BookingCreatedAt   DATETIME2        NULL  -- untuk kalkulasi IsPriorityBooking (H-1)
    @LicensePlate       NVARCHAR(20)
    @VehicleModel       NVARCHAR(50)
    @ServiceType        NVARCHAR(50)
    @ArrivalPurpose     NVARCHAR(20)
    @CategoryPassComm   NVARCHAR(20)
    @DealerCode         NVARCHAR(10)
    @CheckInTime        DATETIME2

  OUTPUT:
    @QueueNumber        NVARCHAR(10) OUTPUT
    @IsPriorityBooking  BIT          OUTPUT

  TUJUAN:
    Satu transaksi atomik: generate nomor antrian + insert row ke service_tickets.
    Memanggil sp_GenerateQueueNumber secara internal.
*/

CREATE OR ALTER PROCEDURE sp_CheckInVehicle
    @TicketId           UNIQUEIDENTIFIER,
    @TicketNo           NVARCHAR(30),
    @SdmsBookingId      NVARCHAR(20)   = NULL,
    @BookingCreatedAt   DATETIME2      = NULL,
    @LicensePlate       NVARCHAR(20),
    @VehicleModel       NVARCHAR(50),
    @ServiceType        NVARCHAR(50),
    @ArrivalPurpose     NVARCHAR(20),
    @CategoryPassComm   NVARCHAR(20)   = 'Passenger',
    @DealerCode         NVARCHAR(10),
    @CheckInTime        DATETIME2,
    @QueueNumber        NVARCHAR(10)   OUTPUT,
    @IsPriorityBooking  BIT            OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    -- Generate nomor antrian
    DECLARE @IsBooking BIT = CASE WHEN @SdmsBookingId IS NOT NULL THEN 1 ELSE 0 END;
    EXEC sp_GenerateQueueNumber
        @ArrivalPurpose = @ArrivalPurpose,
        @IsBooking      = @IsBooking,
        @DealerCode     = @DealerCode,
        @QueueNumber    = @QueueNumber OUTPUT;

    -- Tentukan prioritas: H-1 jika booking dibuat minimal 1 hari sebelum check-in
    SET @IsPriorityBooking = 0;
    IF @SdmsBookingId IS NOT NULL AND @BookingCreatedAt IS NOT NULL
        AND DATEDIFF(DAY, CAST(@BookingCreatedAt AS DATE), CAST(@CheckInTime AS DATE)) >= 1
        SET @IsPriorityBooking = 1;

    -- TODO: INSERT ke tabel service_tickets setelah skema final disepakati
    -- INSERT INTO service_tickets (ticket_id, ticket_no, queue_number, ..., dealer_code)
    -- VALUES (@TicketId, @TicketNo, @QueueNumber, ..., @DealerCode);

    COMMIT TRANSACTION;
END;
