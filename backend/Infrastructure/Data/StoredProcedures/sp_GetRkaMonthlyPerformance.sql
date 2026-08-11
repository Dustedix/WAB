/*
  STORED PROCEDURE: sp_GetRkaMonthlyPerformance
  DATABASE: WAB
  DIPANGGIL DARI: RkaService (Phase 3 — modul RKA CCM)

  PARAMETER:
    @DealerCode  NVARCHAR(10)
    @Year        INT
    @Month       INT

  RETURN:
    Gabungan target RKA (dari rka_targets) dan pencapaian aktual (dari
    view vw_rka_monthly_performance) untuk 3 jenis RKA yang valid.

  CATATAN:
    Rasio aktual dikalkulasi dari view, bukan diinput manual.
    Setiap kolom wajib filter @DealerCode (multi-tenancy — AGENTS.md 5).
*/

CREATE OR ALTER PROCEDURE sp_GetRkaMonthlyPerformance
    @DealerCode NVARCHAR(10),
    @Year       INT,
    @Month      INT
AS
BEGIN
    SET NOCOUNT ON;

    -- TODO: Query setelah vw_rka_monthly_performance dibuat
    -- SELECT
    --     t.rka_type,
    --     t.target_value,
    --     p.actual_value,
    --     CASE WHEN t.target_value > 0
    --          THEN ROUND(p.actual_value * 100.0 / t.target_value, 2)
    --          ELSE 0 END AS achievement_ratio_pct
    -- FROM rka_targets t
    -- LEFT JOIN vw_rka_monthly_performance p
    --     ON p.dealer_code = t.dealer_code AND p.year = t.year
    --     AND p.month = t.month AND p.rka_type = t.rka_type
    -- WHERE t.dealer_code = @DealerCode AND t.year = @Year AND t.month = @Month;

    PRINT 'TODO: implementasikan setelah view vw_rka_monthly_performance dibuat';
END;
