using System;
using System.Data;
using System.Data.SqlClient;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_XemLichThiSV
    {
        private string connectionString =
            "Data Source=MSI;Initial Catalog=QL_TRAC_NGHIEM_CLEAN;User ID=sa;Password=123;TrustServerCertificate=True";


        public DataTable LoadLichThi()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetLichThiFull", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LoadLichThiByMonHoc(string maMH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetLichThiByMonHoc", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMH", maMH);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
