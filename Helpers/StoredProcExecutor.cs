using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication1.Helpers
{
    public class StoredProcExecutor
    {
        private readonly string _connectionString;

        public StoredProcExecutor(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
        }

        public async Task<DataTable> ExecuteProcAsync(string procName, Dictionary<string, object?> parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                dt.Columns.Add("Error", typeof(string));
                dt.Rows.Add(ex.Message);
            }
            return dt;
        }


        // ✅ NEW: Execute Stored Proc that returns multiple result sets (DataSet)
        public async Task<DataSet> ExecuteProcDataSetAsync(string procName, Dictionary<string, object?> parameters)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds); // this automatically fills all result sets
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If exception, return a dataset with one error table
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("ErrorMessage", typeof(string));
                errorTable.Rows.Add(ex.Message);
                ds.Tables.Add(errorTable);
            }
            return ds;
        }



    }

}
