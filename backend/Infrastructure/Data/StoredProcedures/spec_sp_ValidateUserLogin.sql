/*
  SPEC STORED PROCEDURE: sp_ValidateUserLogin
  DATABASE: SDMS (bukan WAB — JANGAN dieksekusi di database WAB)
  STATUS: SPESIFIKASI SAJA — untuk didiskusikan ke tim SDMS

  TUJUAN:
    Validasi kredensial login user melalui database SDMS.
    WAB tidak menyimpan tabel user sendiri — autentikasi sepenuhnya
    didelegasikan ke SDMS (lihat AGENTS.md Bagian 5 & 6).

  NAMA SP YANG DIHARAPKAN:
    sp_ValidateUserLogin  -- atau nama yang sudah ada di SDMS

  PARAMETER YANG DIBUTUHKAN:
    @Username    NVARCHAR(50)
    @Password    NVARCHAR(100)   -- Pastikan sudah hashed sebelum dikirim ke SP
    @DealerCode  NVARCHAR(10)

  KOLOM YANG DIHARAPKAN DI RESULT SET (satu baris atau kosong):
    user_id      NVARCHAR(50)    -- ID unik user di SDMS
    full_name    NVARCHAR(100)
    role         NVARCHAR(30)    -- 'Security' | 'ServiceAdvisor' | 'Foreman' | 'Admin' | 'DRH' | 'CCM'
    dealer_code  NVARCHAR(10)    -- Cross-check dengan parameter @DealerCode
    is_active    BIT

  CATATAN:
    - Result set kosong = login gagal (username/password salah atau user tidak aktif)
    - dealer_code di result wajib sama dengan @DealerCode untuk keamanan
      (mencegah user satu dealer login ke dealer lain)
    - WAB akan generate JWT sendiri setelah validasi sukses, bukan mengembalikan token dari SDMS
*/
