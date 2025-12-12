using Npgsql;
using System.Data;

namespace responsi
{
    public class DatabaseHelper
    {
        // Adjust connection string as needed
        private static string connectionString = "Host=localhost;Port=5432;Database=responsi;Username=melvino;Password=melvino";

        public static DataTable GetDevelopers()
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        d.id_dev, 
                        d.nama_dev, 
                        d.status_kontrak, 
                        d.fitur_selesai, 
                        d.jumlah_bug, 
                        p.nama_proyek,
                        d.id_proyek
                    FROM developer d
                    LEFT JOIN proyek p ON d.id_proyek = p.id_proyek";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static DataTable GetProjects()
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT id_proyek, nama_proyek FROM proyek";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static void AddDeveloper(Developer dev)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
                    VALUES (@nama, @status, @fitur, @bug, @proyek)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", dev.Name);
                    cmd.Parameters.AddWithValue("@status", dev.StatusKontrak);
                    cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
                    cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
                    cmd.Parameters.AddWithValue("@proyek", dev.IdProyek);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateDeveloper(Developer dev)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    UPDATE developer 
                    SET nama_dev = @nama, 
                        status_kontrak = @status, 
                        fitur_selesai = @fitur, 
                        jumlah_bug = @bug, 
                        id_proyek = @proyek
                    WHERE id_dev = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", dev.Name);
                    cmd.Parameters.AddWithValue("@status", dev.StatusKontrak);
                    cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
                    cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
                    cmd.Parameters.AddWithValue("@proyek", dev.IdProyek);
                    cmd.Parameters.AddWithValue("@id", dev.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteDeveloper(string idDev)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM developer WHERE id_dev = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idDev);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
