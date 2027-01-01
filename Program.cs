using Microsoft.Data.Sqlite;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var cn = new SqliteConnection("Data Source=HoaDon.db");
cn.Open();

TaoDuLieu();
void TaoDuLieu()
{
    using var cmd = cn.CreateCommand();

    cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS HoaDon(
            MaHD TEXT NOT NULL,
            TenSP TEXT NOT NULL,
            SoLuong INTEGER NOT NULL CHECK (SoLuong > 0),
            TGMua TEXT NOT NULL,
            Gia INTEGER NOT NULL CHECK (Gia > 0),
            ThanhTien INTEGER NOT NULL CHECK (ThanhTien > 0),
            PRIMARY KEY (MaHD, TenSP)
        );

        INSERT OR IGNORE INTO HoaDon
        (MaHD, TenSP, SoLuong, TGMua, Gia, ThanhTien)
        VALUES
        ('HD01', 'SP01', 5, '2026-10-01 08:00:00', 25000, 125000),
        ('HD01', 'SP02', 3, '2026-10-01 08:00:00', 30000, 90000),
        ('HD02', 'SP01', 1, '2026-10-01 08:00:00', 25000, 25000),
        ('HD03', 'SP02', 2, '2026-10-01 08:00:00', 30000, 60000),
        ('HD04', 'SP01', 1, '2026-10-01 08:00:00', 25000, 25000),
        ('HD04', 'SP02', 1, '2026-10-01 08:00:00', 30000, 30000),
        ('HD04', 'SP03', 1, '2026-10-01 08:00:00', 27000, 27000);
        """;

    cmd.ExecuteNonQuery();
}