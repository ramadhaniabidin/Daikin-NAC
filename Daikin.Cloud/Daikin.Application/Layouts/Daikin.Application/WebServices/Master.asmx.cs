using Daikin.BusinessLogics.Apps.Commercials.Controller;
using Daikin.BusinessLogics.Apps.Master.Controller;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Data;
using System.Security.Cryptography;
using Daikin.BusinessLogics.Common.Model;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
        Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class Master: WebService
    {
        OptionController ctrl = new OptionController();
        GeneralController ctrlGen = new GeneralController();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen = new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();
        CommonLogic func = new CommonLogic();
        private readonly SharePointManager sp = new SharePointManager();
        private readonly Utility ut = new Utility();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        [WebMethod]
        public string GetSasToken(string accountName, string base64Key, string containerName)
        {
            try
            {
                var now = DateTime.UtcNow;
                var start = now.ToString("yyyy-MM-ddTHH:mm:ssZ");
                var expiry = now.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ssZ");

                // ✅ SAS parameters
                string permissions = "rwdl";   // read + list
                string services = "b";       // blob
                string resourceTypes = "co"; // container + object
                string version = "2023-01-03";

                // ✅ Account SAS stringToSign (matches your JS exactly)
                string stringToSign =
                    accountName + "\n" +
                    permissions + "\n" +
                    services + "\n" +
                    resourceTypes + "\n" +
                    start + "\n" +
                    expiry + "\n" +
                    "" + "\n" +            // signedIP
                    "https" + "\n" +       // protocol
                    version + "\n" +
                    "" + "\n";             // encryption scope

                // ✅ Decode key
                byte[] keyBytes = Convert.FromBase64String(base64Key);

                // ✅ Sign
                using (var hmac = new HMACSHA256(keyBytes))
                {
                    byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign));
                    string signature = Convert.ToBase64String(hash);

                    // ✅ Build SAS (same as Postman)
                    string sasToken =
                        "sv=" + version +
                        "&ss=" + services +
                        "&srt=" + resourceTypes +
                        "&sp=" + permissions +
                        "&st=" + Uri.EscapeDataString(start) +
                        "&se=" + Uri.EscapeDataString(expiry) +
                        "&spr=https" +
                        "&sig=" + Uri.EscapeDataString(signature);

                    // ✅ Full URL (optional)
                    string fullUrl =
                        $"{sasToken}";

                    //return new JavaScriptSerializer().Serialize(new
                    //{
                    //    ProcessSuccess = true,
                    //    InfoMessage = "OK",
                    //    Token = sasToken
                    //});
                    return sasToken;
                }
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string ExecuteNonQuery(string query)
        {
            try
            {
                ctrlGen.ExecuteNonQuery(query);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {

                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GetListBranch()
        {
            try
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ListBranch = fcGen.BindingMasterSPList("Master Business Area", "Title", "Title", "All")
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetListItemProperties(string ListName, int ItemID)
        {
            try
            {
                var itemProperties = CommonLogic.GetListItemProperties(ListName, ItemID);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    itemProperties
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string ModuleOptions(string ListName)
        {
            try
            {
                var options = ctrl.CommercialOptions(ListName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = options.Modules,
                    listBranch = options.Branches,
                    listPlant = options.Plants,
                    listApproverRole2 = options.ApproverRoles,
                    listApprovalStatus = options.Statuses,
                    listSearchBy = options.Searchs,
                    listFilterBy = options.Filters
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
        public string GetHistoryLog(string Form_No, string Module_Code, int Transaction_ID)
        {
            try
            {
                var Logs = ctrlGen.GetHistoryLog(Form_No, Module_Code, Transaction_ID);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Logs = Logs
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GetConfigValue(string key)
        {
            try
            {
                string configValue = ut.GetConfigValue(key);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ConfigValue = configValue
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string ListData(FilterHeaderSearchModel model)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                string CurrentLoginWithoutPattern = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, false);
                string CurrentLogin = "";
                CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                model.CurrentLogin = CurrentLogin;
                var items = ctrlGen.ListData(model, out RecordCount, out GrandTotal);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    GrandTotal = GrandTotal,
                    PageIndex = model.PageIndex,
                    PageSize = 10,
                    CurrentLogin = CurrentLogin,
                    model = model,
                };
                return serializer.Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return serializer.Serialize(result);
            }
        }

        [WebMethod]
        public string BusinessPartner_ListData(FilterHeaderSearchModel model)
        {
            try
            {
                int RecordCount = 0;
                model.CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                var items = ctrlGen.SAPBusinssPartner_ListData(model, out RecordCount);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    CurrentLogin = model.CurrentLogin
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
        public string InserAutoCode(string ListName, int ItemID, int HeaderID)
        {
            try
            {
                SPListItem listItem = SPContext.Current.Web.Lists[ListName].GetItemById(ItemID);
                ListItemModel itemSubmitter = CommonLogic.GetItemSubmitter(ListName, ItemID);
                func.AutoCodeBatch(ListName, ItemID, HeaderID);
                string comment = ListName.ToUpperInvariant().Contains("PURCHASE REQUEST") ? listItem["Purpose"].ToString() : "";
                func.InsertApprovalLog(ListName, ItemID, 1, itemSubmitter.currentLogin, itemSubmitter.currentLoginName, "0", comment);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true, InfoMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }

        [WebMethod]
        public string InsertHistoryLog(string ListName, int ItemID, int ActionID, string PersonalAccount, string CurrentLayer, string Comment)
        {
            try
            {
                string PersonalName = SPContext.Current.Web.EnsureUser(PersonalAccount).Name;
                func.InsertApprovalLog(ListName, ItemID, ActionID, PersonalAccount, PersonalName, CurrentLayer, Comment);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }

        [WebMethod]
        public string GetAllADGroups()
        {
            try
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Groups = func.GetAllADGroups()
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }


        [WebMethod]
        public string GetUserGroups(string userAccount)
        {
            try
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Groups = func.GetUserGroups(userAccount)
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }

        [WebMethod]
        public string GetUserAccessGroups(string userAccount)
        {
            try
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Groups = func.GetUserAccessGroup(userAccount).GetAwaiter().GetResult()
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }

    }
}
