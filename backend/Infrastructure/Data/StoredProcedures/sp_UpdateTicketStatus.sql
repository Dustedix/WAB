/*
  STORED PROCEDURE: sp_UpdateTicketStatus
  DATABASE: WAB
  DIPANGGIL DARI: SqlTicketRepository.Update() via UpdateStatus() (Phase 2)

  PARAMETER:
    @TicketId    UNIQUEIDENTIFIER
    @NewStatus   NVARCHAR(30)   -- Nilai dari enum TicketStatus
    @DealerCode  NVARCHAR(10)   -- Validasi multi-tenancy

  RETURN:
    0 = sukses, 1 = tiket tidak ditemukan, 2 = transisi status tidak valid

  TUJUAN:
    Update status tiket dengan validasi urutan transisi (lifecycle TicketStatus
    di AGENTS.md Bagian 3A). Menolak transisi yang skip status.
*/

CREATE OR ALTER PROCEDURE sp_UpdateTicketStatus
    @TicketId   UNIQUEIDENTIFIER,
    @NewStatus  NVARCHAR(30),
    @DealerCode NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentStatus NVARCHAR(30);
    SELECT @CurrentStatus = status
    FROM service_tickets
    WHERE ticket_id = @TicketId AND dealer_code = @DealerCode;

    IF @CurrentStatus IS NULL
    BEGIN
        RETURN 1; -- Tiket tidak ditemukan
    END

    -- TODO: Tambahkan validasi transisi status sesuai lifecycle di AGENTS.md 3A
    -- Contoh: CheckedIn -> Inspected valid, CheckedIn -> InService invalid
    -- RAISERROR jika transisi tidak valid, kembalikan kode 2

    UPDATE service_tickets
    SET
        status = @NewStatus,
        service_finish_time = CASE
            WHEN @NewStatus IN ('ServiceCompleted', 'HandoverCompleted', 'CheckedOut')
            THEN GETUTCDATE() ELSE service_finish_time END,
        check_out_time = CASE
            WHEN @NewStatus = 'CheckedOut'
            THEN GETUTCDATE() ELSE check_out_time END
    WHERE ticket_id = @TicketId AND dealer_code = @DealerCode;

    RETURN 0;
END;
