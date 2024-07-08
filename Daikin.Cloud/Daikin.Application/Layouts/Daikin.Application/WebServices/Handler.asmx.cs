using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;
using System.Web.Services;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
    Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class Handler : WebService
    {

    }
}
