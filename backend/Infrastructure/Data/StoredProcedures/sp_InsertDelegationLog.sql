/*
  STORED PROCEDURE: sp_InsertDelegationLog
  DATABASE: WAB
  DIPANGGIL DARI: DelegationService (Phase 2 — modul Delegasi Pekerjaan)

  PARAMETER:
    @LogId             UNIQUEIDENTIFIER
    @TicketId          UNIQUEIDENTIFIER
    @AssignerUserId    NVARCHAR(50)
    @AssignerRole      NVARCHAR(30)    -- 'Foreman' | 'ServiceAdvisor'
    @AssigneeUserId    NVARCHAR(50)
    @AssigneeRole      NVARCHAR(30)    -- 'Foreman' | 'Technician' | 'ServiceAdvisor'
    @DelegationType    NVARCHAR(30)    -- 'ForemanToForeman' | 'ForemanToTechnician' | 'SAtoSA' | 'SAtoForeman'
    @ReasonNotes       NVARCHAR(500)   NULL
    @DealerCode        NVARCHAR(10)

  TUJUAN:
    Insert log delegasi + update assignment di service_tickets secara atomic.
    Delegasi berjalan INSTAN (tidak ada workflow Pending/Accepted/Rejected —
    lihat AGENTS.md 3D).
*/

CREATE OR ALTER PROCEDURE sp_InsertDelegationLog
    @LogId          UNIQUEIDENTIFIER,
    @TicketId       UNIQUEIDENTIFIER,
    @AssignerUserId NVARCHAR(50),
    @AssignerRole   NVARCHAR(30),
    @AssigneeUserId NVARCHAR(50),
    @AssigneeRole   NVARCHAR(30),
    @DelegationType NVARCHAR(30),
    @ReasonNotes    NVARCHAR(500) = NULL,
    @DealerCode     NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    -- TODO: INSERT ke delegation_logs setelah skema tabel final
    -- INSERT INTO delegation_logs (log_id, ticket_id, assigner_user_id, assigner_role,
    --     assignee_user_id, assignee_role, delegation_type, reason_notes, created_at, dealer_code)
    -- VALUES (@LogId, @TicketId, @AssignerUserId, @AssignerRole,
    --     @AssigneeUserId, @AssigneeRole, @DelegationType, @ReasonNotes, GETUTCDATE(), @DealerCode);

    -- TODO: UPDATE service_tickets.assigned_to = @AssigneeUserId
    -- WHERE ticket_id = @TicketId AND dealer_code = @DealerCode;

    COMMIT TRANSACTION;
END;
