using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillSwap
{
    public class HelperClass
    {
        private string connectionString;

        public HelperClass(string connStr)
        {
            connectionString = connStr;
        }

        public DataTable GetStates()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT StateId, StateName FROM tblStates ORDER BY StateName";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetDistricts(int stateId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT DistrictId, DistrictName FROM tblDistricts WHERE StateId=@StateId ORDER BY DistrictName";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StateId", stateId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
