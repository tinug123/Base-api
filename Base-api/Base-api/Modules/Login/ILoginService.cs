using Model;
using System.Data;

namespace js_autocast_msp_api.Modules.Login
{
    public interface ILoginService
    {
        DataSet GetEmployeeDetailsByUsername(AuthenticateModel model);
    }
}
