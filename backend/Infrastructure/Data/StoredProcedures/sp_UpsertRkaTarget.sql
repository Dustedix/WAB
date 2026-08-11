/*
  STORED PROCEDURE: sp_UpsertRkaTarget
  DATABASE: WAB
  DIPANGGIL DARI: RkaService (Phase 3 — modul RKA CCM)

  PARAMETER:
    @DealerCode    NVARCHAR(10)
    @Year          INT
    @Month         INT             -- 1-12
    @RkaType       NVARCHAR(30)    -- 'BookingSroRatio' | 'UnitIntakeRatio' | 'BookingConversionRatio'
    @TargetValue   DECIMAL(10,2)   -- Nilai target yang diinput manual oleh CCM

  TUJUAN:
    UPSERT target RKA bulanan per dealer.
    Actual & rasio (%) TIDAK diinput manual — dikalkulasi otomatis via
    vw_rka_monthly_performance (lihat AGENTS.md 3E).
*/

CREATE OR ALTER PROCEDURE sp_UpsertRkaTarget
    @DealerCode  NVARCHAR(10),
    @Year        INT,
    @Month       INT,
    @RkaType     NVARCHAR(30),
    @TargetValue DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    -- TODO: MERGE ke tabel rka_targets setelah skema final
    -- MERGE rka_targets AS target
    -- USING (VALUES (@DealerCode, @Year, @Month, @RkaType)) AS src (dealer_code, year, month, rka_type)
    -- ON target.dealer_code = src.dealer_code AND target.year = src.year
    --    AND target.month = src.month AND target.rka_type = src.rka_type
    -- WHEN MATCHED THEN
    --     UPDATE SET target_value = @TargetValue, updated_at = GETUTCDATE()
    -- WHEN NOT MATCHED THEN
    --     INSERT (dealer_code, year, month, rka_type, target_value, created_at)
    --     VALUES (@DealerCode, @Year, @Month, @RkaType, @TargetValue, GETUTCDATE());

    PRINT 'TODO: implementasikan setelah skema rka_targets final';
END;
