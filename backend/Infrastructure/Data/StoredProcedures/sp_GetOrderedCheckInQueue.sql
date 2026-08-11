/*
  STORED PROCEDURE: sp_GetOrderedCheckInQueue
  DATABASE: WAB
  DIPANGGIL DARI: SqlTicketRepository.GetAll() dan GetByStatus(CheckedIn) (Phase 2)

  PARAMETER:
    @DealerCode  NVARCHAR(10)  -- Filter per dealer (multi-tenancy wajib)
    @QueueDate   DATE = NULL   -- NULL = hari ini

  RETURN:
    Baris dari service_tickets dengan status CheckedIn, terurut mengikuti
    prioritas 2:1 (2 Booking H-1 : 1 Walk-In / Booking Hari-H).

  TUJUAN:
    Menggantikan logika interleavePriorityQueue() di frontend/service layer
    dengan ordering yang dilakukan di level database — konsisten dan tidak
    bergantung pada client-side sorting.
*/

CREATE OR ALTER PROCEDURE sp_GetOrderedCheckInQueue
    @DealerCode  NVARCHAR(10),
    @QueueDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @QueueDate = ISNULL(@QueueDate, CAST(GETDATE() AS DATE));

    -- TODO: Implementasikan logika 2:1 interleaving menggunakan ROW_NUMBER() + NTILE()
    -- atau CTE recursive setelah skema tabel final disepakati.
    -- Sementara: return semua CheckedIn terurut by is_priority_booking DESC, check_in_time ASC

    SELECT *
    FROM service_tickets
    WHERE dealer_code = @DealerCode
      AND CAST(check_in_time AS DATE) = @QueueDate
      AND status = 'CheckedIn'
    ORDER BY
        is_priority_booking DESC,
        check_in_time ASC;
END;
