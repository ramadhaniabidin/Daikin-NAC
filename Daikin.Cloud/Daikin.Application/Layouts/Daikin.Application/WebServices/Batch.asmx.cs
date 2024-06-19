using Daikin.BusinessLogics.Apps.Batch;
using Daikin.BusinessLogics.Apps.SubCon.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
            Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class Batch : WebService
    {
        [WebMethod]
        public string CreateBatchFileDynamic(string SP_Name, string SAPFolderID, int headerID, string fileName)
        {
            try
            {
                BatchController ctrl = new BatchController();
                ctrl.CreateBatchFileDynamic(SP_Name, SAPFolderID, headerID, fileName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GenerateTxtFile(string Content, string SAPFolderID, string FileName)
        {
            try
            {
                BatchController ctrl = new BatchController();
                ctrl.GenerateTxtFile(Content, SAPFolderID, FileName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string CreateBatchFileNew(string SAPFolderID, int headerID, string fileName)
        {
            try
            {
                BatchController ctrl = new BatchController();
                ctrl.CreateBatchFile(SAPFolderID, headerID, fileName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string HelloWorld()
        {
            var result = new
            {
                ProcessSuccess = true,
                InfoMessage = "This is Master Web Services",
            };
            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string CreateBatchFile(string moduleCode, int headerID,
            string basePath, string filePath, string fileName)
        {
            BatchController ctrl = new BatchController();
            try
            {
                ctrl.CreateBatchFile(moduleCode, headerID, basePath, filePath, fileName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }


    }
}
