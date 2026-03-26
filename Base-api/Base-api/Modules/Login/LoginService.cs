using Helpers;
using Model;
using System.Data;
using System.Data.SqlClient;

namespace js_autocast_msp_api.Modules.Login
{
    public class LoginService : ILoginService
    {
        private ISqlDBHelper _sqlDBHelper;
        public LoginService(ISqlDBHelper sqlDBHelper)
        {
            _sqlDBHelper = sqlDBHelper;
        }






        public DataSet GetEmployeeDetailsByUsername(AuthenticateModel model)
        {
            DateTime time  = DateTime.Now;
            SqlParameter[] paramters = new SqlParameter[]{
                new SqlParameter("@Username",model.Username),
                new SqlParameter("@CurrentDateTime",time),
            };
            return _sqlDBHelper.ExecuteParamerizedMutipleSelectCommand("Employee_GetEmployeeDetailsByUsername", CommandType.StoredProcedure, paramters);
        }
    }
}
