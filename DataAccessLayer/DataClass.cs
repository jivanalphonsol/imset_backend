using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DataAccessLayer
{
    /// <summary>SQL Server stored-procedure helper (same role and method names as Health_360's DataClass, MySQL -> SQL Server).</summary>
    internal class DataClass
    {
        private static readonly string SqlConnectionString =
            AppConfig.Configuration.GetConnectionString("Sqlconnection");

        private static SqlConnection GetConnection()
        {
            if (string.IsNullOrWhiteSpace(SqlConnectionString))
                throw new InvalidOperationException("ConnectionStrings:Sqlconnection is not configured.");
            return new SqlConnection(SqlConnectionString);
        }

        public static SqlParameter GetParameter(string parameterName, object value)
        {
            return new SqlParameter(parameterName, value);
        }

        /// <summary>Output parameter helper (used by the lead insert procedures).</summary>
        public static SqlParameter GetOutputParameter(string parameterName, SqlDbType type, int size = 0)
        {
            var p = size > 0 ? new SqlParameter(parameterName, type, size) : new SqlParameter(parameterName, type);
            p.Direction = ParameterDirection.Output;
            return p;
        }

        /// <summary>Caller must dispose the reader (CloseConnection closes the connection with it).</summary>
        public static SqlDataReader getreaderFromSPWithParm(List<SqlParameter> sqlParamList, string SP_Name)
        {
            SqlConnection conn = GetConnection();
            try
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(SP_Name, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    if (sqlParamList != null)
                    {
                        foreach (var param in sqlParamList)
                            cmd.Parameters.Add(param);
                    }
                    return cmd.ExecuteReader(CommandBehavior.CloseConnection);
                }
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public static SqlDataReader getreaderFromSP(string SP_Name)
        {
            return getreaderFromSPWithParm(null, SP_Name);
        }

        /// <summary>Runs a write procedure. Output parameters in the list are populated after the call.</summary>
        public static int ExecuteNonQuery(string SP_Name, List<SqlParameter> sqlParamList = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(SP_Name, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (sqlParamList != null)
                    {
                        foreach (var param in sqlParamList)
                            cmd.Parameters.Add(param);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string SP_Name, List<SqlParameter> sqlParamList = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(SP_Name, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (sqlParamList != null)
                    {
                        foreach (var param in sqlParamList)
                            cmd.Parameters.Add(param);
                    }
                    return cmd.ExecuteScalar();
                }
            }
        }
    }

    public class getConvertedData
    {
        /// <summary>Maps reader rows onto T by matching property names to column names (case-insensitive).</summary>
        public List<T> getdata<T>(SqlDataReader dr, bool closeReader = true) where T : new()
        {
            List<T> Returndata = new List<T>();
            try
            {
                Type type = typeof(T);
                PropertyInfo[] props = type.GetProperties();
                var fieldNames = Enumerable.Range(0, dr.FieldCount).Select(i => dr.GetName(i).ToUpper()).ToArray();

                while (dr.Read())
                {
                    T obj = new T();
                    foreach (var pi in props)
                    {
                        if (fieldNames.Contains(pi.Name.ToUpper()))
                        {
                            object val = dr[pi.Name];
                            if (val != DBNull.Value)
                            {
                                try
                                {
                                    Type targetType = Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType;
                                    if (targetType == typeof(string))
                                        pi.SetValue(obj, val.ToString());
                                    else if (val is IConvertible)
                                        pi.SetValue(obj, Convert.ChangeType(val, targetType));
                                    else
                                        pi.SetValue(obj, Convert.ChangeType(val.ToString(), targetType));
                                }
                                catch
                                {
                                }
                            }
                        }
                    }
                    Returndata.Add(obj);
                }
            }
            finally
            {
                if (closeReader)
                    dr.Close();
            }
            return Returndata;
        }

        /// <summary>For procedures whose columns are not fixed in code (lead listings): column name -> value.</summary>
        public List<Dictionary<string, object>> getrows(SqlDataReader dr, bool closeReader = true)
        {
            var rows = new List<Dictionary<string, object>>();
            try
            {
                while (dr.Read())
                {
                    var row = new Dictionary<string, object>(dr.FieldCount);
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        row[dr.GetName(i)] = dr.IsDBNull(i) ? null : dr.GetValue(i);
                    }
                    rows.Add(row);
                }
            }
            finally
            {
                if (closeReader)
                    dr.Close();
            }
            return rows;
        }
    }
}
