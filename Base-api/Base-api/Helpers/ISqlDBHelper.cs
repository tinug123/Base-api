using System.Data;
using System.Data.SqlClient;

namespace Helpers
{
    public interface ISqlDBHelper
    {
        DataTable ExecuteSelectCommand(string CommandName, CommandType cmdType);
        DataTable ExecuteParamerizedSelectCommand(string CommandName, CommandType cmdType, SqlParameter[] param);
        bool ExecuteNonQuery(string CommandName, CommandType cmdType, SqlParameter[] pars);
        string ExecuteScalar(string CommandName, CommandType cmdType, SqlParameter[] pars);
        DataSet ExecuteMutipleSelectCommand(string CommandName, CommandType cmdType);
        DataSet ExecuteParamerizedMutipleSelectCommand(string CommandName, CommandType cmdType, SqlParameter[] param);
    }
}
