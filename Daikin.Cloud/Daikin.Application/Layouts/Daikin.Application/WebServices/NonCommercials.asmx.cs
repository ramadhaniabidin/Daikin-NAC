using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Apps.NonCommercials.Controller;
using Daikin.BusinessLogics.Apps.NonCommercials.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
                Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class NonCommercials : WebService
    {
        SharePointManager sp = new SharePointManager();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen =
            new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();
        POContractController pocc = new POContractController();
        ContractController cc = new ContractController();
        ListController lc = new ListController();

        [WebMethod]
        public string ListsGetListById(string Form_No)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;

                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;
                //var listMasterVendorNonCommercials = cc.BindingMasterSPList("Master Vendor Non Commercials", "Vendor_x0020_Number", "Title");
                //listMasterVendorNonCommercials.Insert(0, data);

                //var listMasterContractTypes = cc.BindingMasterSPList("Master Contract Type", "ID", "Title");
                //listMasterContractTypes.Insert(0, data);

                //var listMasterBranches = cc.BindingMasterSPList("Master Business Area", "Business_x0020_Area", "Title");
                //listMasterBranches.Insert(0, data);

                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;

                var Branches = cc.GetMasterUserProcDept();

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Branches = Branches[0],
                    CurrentLoginName = CurrentLoginName,
                    CurrentLoginEmail = CurrentLoginEmail,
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
        public string ListGetListData()
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;
                var Modules = lc.GetModules("Non Commercials");

                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;

                var Branches = cc.BindingMasterSPList("Master Business Area", "Business_x0020_Area", "Title");
                int indexBranches = Branches.FindIndex(s => s.Name == "Please Select");
                if (indexBranches != -1)
                {
                    Branches[indexBranches].Code = "";
                    Branches[indexBranches].Name = "All";
                }


                var Departments = cc.BindingMasterSPList("Master Procurement Department", "ID", "Title");
                int indexDepartments = Departments.FindIndex(s => s.Name == "Please Select");
                if (indexDepartments != -1)
                {
                    Departments[indexDepartments].Code = "";
                    Departments[indexDepartments].Name = "All";
                }

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Departments = Departments,
                    Modules = Modules,
                    Branches = Branches,
                    CurrentLoginName = CurrentLoginName,
                    CurrentLoginEmail = CurrentLoginEmail,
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

        //[WebMethod]
        //public string FinalizeCreateHeader(int ListItemID, int DBHeaderID, string ListName, string ModuleCode)
        //{
        //    string returnedOutput = "";
        //    try
        //    {
                
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return returnedOutput;
        //}

        [WebMethod]
        public string ListData(FilterHeaderSearchModel model)
        {
            var lc = new ListController();

            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                string CurrentLoginWithoutPattern = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, false);
                string CurrentLogin = "";
                CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                model.CurrentLogin = CurrentLogin;
                string UserLogin = CurrentLogin.Replace(@"\\", @"\");

                var items = lc.ListData(model, out RecordCount, out GrandTotal);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    GrandTotal = GrandTotal,
                    PageIndex = model.PageIndex,
                    PageSize = model.PageSize,
                    CurrentLogin = CurrentLogin,
                    UserLogin = UserLogin,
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
        public string LoadApproverRoles(string Module_ID)
        {
            try
            {
                var listApproverRole = new ListController().GetPendingApproverRoles(Module_ID);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    listApproverRole = listApproverRole,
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
        public string ListsGetListsCreateNewForm(int Procurement_Department_ID, string Code)
        {
            try
            {
                var datas = lc.CreateNewFormGetUrl(Procurement_Department_ID, Code);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ProcDept = datas,
                    Procurement_Department_ID = Procurement_Department_ID,
                    Code = Code,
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
        public string POWithContractGetData()
        {
            try
            {
                var UserProcDepts = cc.GetMasterUserProcDept();

                OptionModel contractdata = new OptionModel();
                contractdata.Code = "";
                contractdata.Name = "Please Select";
                contractdata.Selected = true;
                var ContractUserProcDepts = pocc.GetContractUserProcDepts();
                ContractUserProcDepts.Insert(0, contractdata);

                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    CurrentLoginName = CurrentLoginName,
                    CurrentLoginEmail = CurrentLoginEmail,
                    UserProcDepts = UserProcDepts,
                    ContractUserProcDepts = ContractUserProcDepts,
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
        public string POWithContractGetVendor(string ProcurementDepartment)
        {
            try
            {
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;

                var Vendors = pocc.GetVendor(ProcurementDepartment);
                Vendors.Insert(0, data);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Vendors = Vendors,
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
        public string POWithContractGetMarketingCategory()
        {
            try
            {
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;

                var MarketingCategories = pocc.GetMarketingCategories();
                MarketingCategories.Insert(0, data);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    MarketingCategories = MarketingCategories,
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
    }
}
