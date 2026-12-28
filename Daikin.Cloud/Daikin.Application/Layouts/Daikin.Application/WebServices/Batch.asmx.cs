using Daikin.BusinessLogics.Apps.Batch;
using Daikin.BusinessLogics.Apps.Batch.Controller;
using Daikin.BusinessLogics.Apps.Commercials.Controller;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/", Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class Batch : WebService
    {
        private readonly BatchController ctrl = new BatchController();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        private string ThrowExceptionMessage(string message)
        {
            return serializer.Serialize(new
            {
                ProcessSuccess = false,
                InfoMessage = message
            });
        }

        [WebMethod]
        public string CreateBatchReleaseSubcon(string Form_No)
        {
            try
            {
                ctrl.CreateBatchFileReleaseSubcon(Form_No);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return ThrowExceptionMessage(ex.Message);
            }
        }

        [WebMethod]
        public string CreateBatchPayment(string Form_No)
        {
            try
            {
                var file = ctrl.CreateBatchFile2(Form_No).GetAwaiter().GetResult();
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    File = file
                });
            }
            catch (Exception ex)
            {
                return ThrowExceptionMessage(ex.Message);
            }
        }

        [WebMethod]
        public string CreateBatchFileReport(string Folder_ID)
        {
            try
            {
                ctrl.CreateReportFile(Folder_ID);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true, InfoMessage = "OK"
                });
            }
            catch(FormatException)
            {
                return ThrowExceptionMessage("❌ The provided string is not a valid Base64 string.");
            }
            catch(Exception ex)
            {
                return ThrowExceptionMessage(ex.Message);
            }
        }


        [WebMethod]
        public string CreateReportFromBase64(string Report_Name, string Report_ID, string Extension)
        {
            try
            {
                ctrl.CreateReportFromBase64Async(Report_Name, Report_ID, Extension).GetAwaiter().GetResult();
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (FormatException)
            {
                return ThrowExceptionMessage("❌ The provided string is not a valid Base64 string.");
            }
            catch (Exception ex)
            {
                return ThrowExceptionMessage(ex.Message);
            }
        }


        [WebMethod]
        public string GetReportBase64String(string ReportID, string Extension)
        {
            try
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Base64 = ctrl.GetReportBase64(ReportID, Extension),
                    Endpoint = ConfigurationManager.AppSettings["SF_BaseURL"] + $"/services/data/v60.0/analytics/reports/{ReportID}?export=1&encod=UTF-8&xf={Extension}"
                });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }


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
                if(SAPFolderID == "15")
                {
                    ctrl.UpdatePOReleaseDetail(headerID);
                }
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
        public string CreateBatchFileTaxPayment(string SAPFolderID, int headerID, string fileName)
        {
            try
            {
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
        public string CreateBatchFileWithNo(string SAPFolderID, int headerID, string fileName, int no)
        {
            try
            {
                BatchController ctrl = new BatchController();
                ctrl.CreateBatchFileWithNo(SAPFolderID, headerID, fileName, no);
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
            return typeof(Batch).Assembly.FullName;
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

        [WebMethod]
        public string CreateBatchFileSC(string moduleCode, int headerID, int TotalItems, string basePath, string filePath, string fileName)
        {
            BatchController ctrl = new BatchController();
            List<string> targetFiles = new List<string>();
            var x = Path.Combine(basePath, filePath);
            try
            {
                if(moduleCode.ToUpperInvariant() == "M011")
                {
                    new ServiceCostController().SaveInbound(headerID);
                }
                for(var i = 1; i <= TotalItems; i++)
                {
                    ctrl.CreateBatchFileSC(i, moduleCode, headerID, basePath, filePath, fileName + "_" + i.ToString());
                    targetFiles.Add(fileName + "_" + i.ToString());
                }
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = true, InfoMessage = "OK", Files = targetFiles, x});
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }


        [WebMethod]
        public string CreateBatchFileAffiliate(string moduleCode, int headerID, int TotalJournal)
        {
            List<string> targetFiles = new List<string>();
            try
            {
                ctrl.CreateBatchFileAffiliate(moduleCode, headerID, TotalJournal);
                return serializer.Serialize(new { ProcessSuccess = true, InfoMessage = "OK", Files = targetFiles });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }
    }
}
