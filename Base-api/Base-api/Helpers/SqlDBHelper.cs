using Microsoft.Extensions.Options;
using Model;
using Serilog;
using System.Data;
using System.Data.SqlClient;

namespace Helpers
{

    public class SqlDBHelper : ISqlDBHelper
    {

        private readonly ILogger<SqlDBHelper> _logger;
        private readonly string _configSettings;

        public SqlDBHelper(ILogger<SqlDBHelper> logger, IOptions<ConfigSettingsSectionModel> ConfigSettings)
        {
            _logger = logger;
            _configSettings = ConfigSettings.Value.Connectionstring.ToString();
        }

        // This function will be used to execute R(CRUD) operation of parameterless commands
        public DataTable ExecuteSelectCommand(string CommandName, CommandType cmdType)
        {
            DataTable table = null;

            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            table = new DataTable();
                            da.Fill(table);
                        }

                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }

                    }
                }
            }

            return table;
        }


        // This function will be used to execute R(CRUD) operation of parameterized commands
        public DataTable ExecuteParamerizedSelectCommand(string CommandName, CommandType cmdType, SqlParameter[] param)
        {
            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(table);
                        }


                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return table;
        }

        // This function will be used to execute CUD(CRUD) operation of parameterized commands


        public bool ExecuteNonQuery(string CommandName, CommandType cmdType, SqlParameter[] pars)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(pars);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteNonQuery();

                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return (result > 0);
        }


        // This function will be used to execute CUD(CRUD) operation of parameterized commands
        public string ExecuteScalar(string CommandName, CommandType cmdType, SqlParameter[] pars)
        {
            string result = "";

            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(pars);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteScalar().ToString();

                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return result;
        }

        public DataSet ExecuteMutipleSelectCommand(string CommandName, CommandType cmdType)
        {
            DataSet dataset = null;
            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            dataset = new DataSet();
                            da.Fill(dataset);
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }
                }
            }
            return dataset;
        }

        public DataSet ExecuteParamerizedMutipleSelectCommand(string CommandName, CommandType cmdType, SqlParameter[] param)
        {
            DataSet dataset = new DataSet();

            using (SqlConnection con = new SqlConnection(_configSettings))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dataset);
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        Log.Error(sqlex.Message);
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        Log.Error(dataex.Message);
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                        throw ex;

                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }
                }
            }
            return dataset;
        }

    }
}
