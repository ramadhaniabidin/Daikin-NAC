using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Apps.NonCommercials.Controller;
using Daikin.BusinessLogics.Apps.NonCommercials.Model;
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
using System.Xml;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "https://sp3.daikin.co.id:3473/",
            Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class NonCommercials: WebService
    {
        SharePointManager sp = new SharePointManager();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen =
            new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();
        POContractController pocc = new POContractController();
        ContractController cc = new ContractController();
        private readonly ListController lc = new ListController();
        private readonly NintexCloudManager ntx = new NintexCloudManager();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        [WebMethod]
        public string TestGetConnectionString()
        {
            string output = "";
            try
            {
                var response = new
                {
                    Success = true,
                    Message = "OK",
                    ConnString = new Utility().GetSqlConnection()
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            catch(Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            return output;
        }

        [WebMethod]
        public string GetCTNumber(string Nintex_No)
        {
            try
            {
                string CT_Number = lc.GetCTNumber(Nintex_No).GetAwaiter().GetResult();
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    CT_Number
                });
            }
            catch(Exception ex)
            {
                var response = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return serializer.Serialize(response);
            }
        }

        [WebMethod]
        public string TestQueryXML(int Item_ID)
        {
            try
            {
                SPWeb prodWeb = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = prodWeb.Lists["PO Release"];
                SPListItem item = list.GetItemById(Item_ID);
                var xml = item["Details"].ToString();
                var results = new List<string>();
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);

                XmlNodeList nodes = doc.SelectNodes("//Items/Item/Item_Text");
                foreach (XmlNode node in nodes)
                {
                    results.Add(node.InnerText.Trim());
                }
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    results,
                    count = results.Count,
                    empty = results.Count == 0 && string.IsNullOrEmpty(results[0])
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
        public string ListsGetListById(string Form_No)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;
                #region Old ones, fetching data for drop down
                //var listMasterVendorNonCommercials = cc.BindingMasterSPList("Master Vendor Non Commercials", "Vendor_x0020_Number", "Title");
                //listMasterVendorNonCommercials.Insert(0, data);

                //var listMasterContractTypes = cc.BindingMasterSPList("Master Contract Type", "ID", "Title");
                //listMasterContractTypes.Insert(0, data);

                //var listMasterBranches = cc.BindingMasterSPList("Master Business Area", "Business_x0020_Area", "Title");
                //listMasterBranches.Insert(0, data);
                #endregion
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
        public string POWithContractGetBranches(string VendorCode, string ProcurementDepartment)
        {
            try
            {
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;

                var Branches = pocc.GetBranches(VendorCode, ProcurementDepartment);
                Branches.Insert(0, data);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Branches = Branches,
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
        public string POWithContractGetRemarks(string Vendor_Code, string Branch, string Procurement_Department)
        {
            try
            {
                var Remarks = pocc.GetContractRemarks(Vendor_Code, Branch, Procurement_Department);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Remarks = Remarks,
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
        public string POWithContractGetContract(string Vendor_Code, string Branch, string Contract_No, string Remarks_Contract, string Procurement_Department)
        {
            try
            {
                var Detail = pocc.GetContract(Vendor_Code, Branch, Contract_No, Remarks_Contract, Procurement_Department);

                var CostCenter = pocc.GetCostCenter(Branch);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Detail = Detail.Count > 0 ? Detail[0] : null,
                    //CostCenter = CostCenter,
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
        public string POWithContractSubmit(POContractHeader h, List<POContractDetail> d, string Form_Status, string Notes)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;

                var data = pocc.Save(h, d, SiteUrl, Server.MapPath("~/Commercials/"), Form_Status, Notes);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Header = data,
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
        public string StartWorkflowNAC(int Item_ID, int Header_ID, string Module_Code, string List_Name)
        {
            try
            {
                //var param = ntx.GenerateNACPayload(Header_ID, Item_ID, Module_Code, List_Name);
                //Task.Run(async () =>
                //{
                //    await ntx.StartNWC(param);
                //}).Wait();
                ntx.NonCommercial_StartWorkflow_V2(Item_ID, Header_ID, Module_Code, List_Name).GetAwaiter().GetResult();
                return serializer.Serialize(new { ProcessSuccess = true, InfoMessage = "OK" });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message, StackTrace = ex.StackTrace });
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

        [WebMethod]
        public string POWithContractGetDataById(string Form_No)
        {
            try
            {
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;

                #region Declaration Variables
                string SiteUrl = SPContext.Current.Site.Url;
                SPWeb oWeb = SPContext.Current.Web;
                SPUser user = SPContext.Current.Web.CurrentUser;
                int SPUserId = user.ID;
                bool IsRequestor = false;
                bool IsTaxVerifier = false;
                bool IsReceiverDocs = false;
                bool IsCurrentApprover = false;
                string CurrentUserLogin = oWeb.CurrentUser.Name;
                string CurrentUserName = oWeb.CurrentUser.LoginName;
                #endregion

                #region Get Data
                var Header = pocc.GetDataPOContractHeader(Form_No);
                var UserDepartment = cc.GetMasterUserProcDept();
                var Vendors = pocc.GetContractHeaderVendorByOption(Header.Vendor_Code);
                Vendors.Insert(0, data);

                var Branches = pocc.GetContractHeaderBranchByOption(Header.Vendor_Code);
                Branches.Insert(0, data);

                var Remarks = pocc.GetContractRemarksExist(Header.Vendor_Code, Header.Branch, Header.Procurement_Department);

                var MarketingCategories = pocc.GetMarketingCategories();
                MarketingCategories.Insert(0, data);

                var CostCenter = pocc.GetCostCenter(Header.Branch);

                if (Header.ID > 0)
                {
                    if (Header.Requester_Email.ToUpper() == sp.GetCurrentLoginEmail(SiteUrl).ToUpper())
                    {
                        IsRequestor = true;
                    }

                    if (Header.Pending_Approver_Role_ID == "15")
                    {
                        IsTaxVerifier = true; //then show the Remarks Table
                    }
                    else if (Header.Pending_Approver_Role_ID == "22") //Receiver Docs LC
                    {
                        IsReceiverDocs = true; //then show the checkbox of receiving doc
                    }

                    //if (Header.Approval_Status == "4")
                    //{
                    //    NintexManager ntx = new NintexManager();
                    //    string CurrentLoginWithoutPattern = sp.GetCurrentUserLogin(SiteUrl, false);
                    //    int TaskItemID = ntx.GetPendingTaskCommercialsByCurrentLogin(CurrentLoginWithoutPattern, Form_No);
                    //    if (TaskItemID > 0)
                    //    {
                    //        IsCurrentApprover = true;
                    //        IsRequestor = false;
                    //    }
                    //}
                    if (Header.Approval_Status == "4")
                    {
                        int TaskItemID = cc.GetAppointedTask(CurrentUserLogin, CurrentUserName, Form_No);
                        IsCurrentApprover = TaskItemID >= 1;
                    }
                }

                #endregion

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",

                    Header = Header,
                    Vendors = Vendors,
                    Branches = Branches,
                    Remarks = Remarks,
                    UserDepartment = UserDepartment,
                    MarketingCategories = MarketingCategories,
                    CurrentUserLogin,
                    CurrentUserName,
                    //CostCenter = CostCenter,

                    IsRequestor = IsRequestor,
                    IsTaxVerifier = IsTaxVerifier,
                    IsReceiverDocs = IsReceiverDocs,
                    IsCurrentApprover = IsCurrentApprover,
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
        public string ContractGetContractByID(string Form_No)
        {
            try
            {
                #region Declaration Variables
                string SiteUrl = SPContext.Current.Site.Url;
                SPWeb oWeb = SPContext.Current.Web;
                SPUser user = SPContext.Current.Web.CurrentUser;
                int SPUserId = user.ID;
                bool IsRequestor = false;
                bool IsTaxVerifier = false;
                bool IsReceiverDocs = false;
                bool IsCurrentApprover = false;
                #endregion

                #region Get Data
                var ContractHeader = cc.GetDataContractHeader(Form_No);
                var ContractDetail = cc.GetDataContractDetail(Form_No);
                var ContractAttachment = cc.GetDataContractAttachment(Form_No);

                var ContractTypes = cc.BindingMasterSPList("Master Contract Type", "ID", "Title");
                var InternalOrders = cc.BindingMasterSPList("Master Internal Order", "Title", "Description");
                var UserDepartment = cc.GetDepartments();
                var MaterialAnaplans = cc.BindingMasterSPList("Master Material Anaplan", "Title", "Material_x0020_Description");
                #endregion

                if (ContractHeader.Count > 0)
                {
                    if (ContractHeader[0].Requester_Email.ToUpper() == sp.GetCurrentLoginEmail(SiteUrl).ToUpper())
                    {
                        IsRequestor = true;
                    }

                    if (ContractHeader[0].Pending_Approver_Role_ID == "15")
                    {
                        IsTaxVerifier = true; //then show the Remarks Table
                    }
                    else if (ContractHeader[0].Pending_Approver_Role_ID == "22") //Receiver Docs LC
                    {
                        IsReceiverDocs = true; //then show the checkbox of receiving doc
                    }

                    if (ContractHeader[0].Approval_Status == "4")
                    {
                        string currLogin = oWeb.CurrentUser.Name;
                        string CurrentUsername = oWeb.CurrentUser.LoginName;
                        int TaskItemID = cc.GetAppointedTask(currLogin, CurrentUsername, Form_No);
                        IsCurrentApprover = TaskItemID > 0;
                    }

                    //if (ContractHeader[0].Approval_Status == "4")
                    //{
                    //    NintexManager ntx = new NintexManager();
                    //    string CurrentLoginWithoutPattern = sp.GetCurrentUserLogin(SiteUrl, false);
                    //    int TaskItemID = ntx.GetPendingTaskCommercialsByCurrentLogin(CurrentLoginWithoutPattern, Form_No);
                    //    if (TaskItemID > 0)
                    //    {
                    //        IsCurrentApprover = true;
                    //    }
                    //}
                }

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ContractHeader = ContractHeader.Count > 0 ? ContractHeader[0] : null,
                    ContractDetail = ContractDetail,
                    ContractAttachment = ContractAttachment,

                    ContractTypes = ContractTypes,
                    InternalOrders = InternalOrders,
                    UserDepartment = UserDepartment,
                    //MaterialAnaplans = MaterialAnaplans,

                    IsRequestor = IsRequestor,
                    IsTaxVerifier = IsTaxVerifier,
                    IsReceiverDocs = IsReceiverDocs,
                    IsCurrentApprover = IsCurrentApprover,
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
        public string GetMaterialAnaplanByID(string Form_No)
        {
            string output = "";
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            try
            {
                var MaterialAnaplans = cc.BindingMasterSPList("Master Material Anaplan", "Title", "Material_x0020_Description");
                var ContractDetail = cc.GetDataContractDetail(Form_No);

                var result = new
                {
                    ProcessSuccess = true,
                    Message = "OK",
                    //MaterialAnaplans = MaterialAnaplans,
                    ContractDetail = ContractDetail,
                };
                output = serializer.Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    Message = ex.Message,
                };
                output = new JavaScriptSerializer().Serialize(result);
            }
            return output;
        }

        [WebMethod]
        public string GetMaterialAnaplans()
        {
            string output = "";
            try
            {
                var MaterialAnaplans = cc.BindingMasterSPList("Master Material Anaplan", "Title", "Material_x0020_Description");
                var result = new
                {
                    ProcessSuccess = true,
                    Message = "OK",
                    MaterialAnaplans = MaterialAnaplans,
                };
                output = new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    Message = ex.Message,
                };
                output = new JavaScriptSerializer().Serialize(result);
            }
            return output;
        }

        [WebMethod]
        public string ContractGetContractDatas()
        {
            var serializer = new JavaScriptSerializer
            {
                MaxJsonLength = 999999999
            };
            try
            {
                var ContractTypes = cc.BindingMasterSPList("Master Contract Type", "ID", "Title");
                var MaterialAnaplans = cc.BindingMasterSPList("Master Material Anaplan", "Title", "Material_x0020_Description");
                var InternalOrders = cc.BindingMasterSPList("Master Internal Order", "Title", "Description");

                var FormNo = cc.GetDataHeaderFormNo("ContractHeader", "C");

                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ContractTypes = ContractTypes,
                    //MaterialAnaplans = MaterialAnaplans,
                    InternalOrders = InternalOrders,
                    FormNo = FormNo,
                    CurrentLoginName = CurrentLoginName,
                    CurrentLoginEmail = CurrentLoginEmail,
                };
                return serializer.Serialize(result);

            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    TargetSite = ex.TargetSite
                };
                return serializer.Serialize(result);
            }
        }

        [WebMethod]
        public string GetDepartments()
        {
            try
            {
                var Departments = cc.GetDepartments();

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    UserDepartment = Departments,
                };
                return new JavaScriptSerializer().Serialize(result);

            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    Exception = ex
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GetBranches()
        {
            try
            {
                var Branches = cc.GetBranches();

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Branches = Branches,
                };
                return new JavaScriptSerializer().Serialize(result);

            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    Exception = ex
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GetVendors()
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;

                var Vendors = cc.BindingMasterSPList("Master Vendor Non Commercials", "a4bg", "Title");

                Vendors = Vendors.Where(w => w.Active == "1").ToList();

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
                    Exception = ex
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string ContractSubmit(ContractHeader ch, List<ContractDetail> cd, List<ContractAttachment> ca, string dh, string dd, string da)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;

                var ContractHeader = cc.Save(ch, cd, ca, Server.MapPath("~/Commercials/"), dh, dd, da);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ContractHeader = ContractHeader,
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
        public string GetCurrentLogin(bool WithPattern)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;
                string currLogin = sp.GetCurrentUserLogin(SiteUrl, WithPattern);
                var respBody = new
                {
                    Success = true,
                    Message = $"OK",
                    CurreLogin = currLogin
                };
                return new JavaScriptSerializer().Serialize(respBody);
            }
            catch (Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = $"{ex.Message}"
                };
                return new JavaScriptSerializer().Serialize(respBody);
            }
        }

        [WebMethod]
        public string UpdateVendorBankNC(string vendor_code, string partner_bank_id, string port_site, string bank_key, string bank_account, string account_holder)
        {
            try
            {
                string url = port_site == "3473" ? Utility.SpSiteUrl : Utility.Old_SpSiteUrl;
                SPWeb web = new SPSite(url).OpenWeb();
                SPList list = web.Lists["Master Vendor Bank NC"];
                web.AllowUnsafeUpdates = true;

                var query = new SPQuery()
                {
                    Query = $@"
                            <Where>
                                <And>
                                    <Eq>
                                        <FieldRef Name='Vendor_x0020_Code' />
                                        <Value Type='Text'>{vendor_code}</Value>
                                    </Eq>
                                    <Eq>
                                        <FieldRef Name='Partner_x0020_Bank_x0020_ID' />
                                        <Value Type='Text'>{partner_bank_id}</Value>
                                    </Eq>
                                </And>
                            </Where>
                        "
                };
                string Bank_Name = lc.GetNonCommVendorBankName(bank_key);
                var items = list.GetItems(query);
                if (items.Count > 0)
                {
                    foreach (SPListItem item in items)
                    {
                        item["Bank_x0020_Key"] = bank_key;
                        item["Bank_x0020_Name"] = Bank_Name;
                        item["Bank_x0020_Account"] = bank_account;
                        item["Account_x0020_Holder"] = account_holder;
                        item.Update();
                    }

                    web.AllowUnsafeUpdates = false;
                }

                var response = new
                {
                    Success = true,
                    Message = "OK"
                };

                return new JavaScriptSerializer().Serialize(response);
            }

            catch(Exception ex)
            {

                var response = new
                {
                    Success = false,
                    Message = ex.Message
                };

                return new JavaScriptSerializer().Serialize(response);
            }

        }
    }
}
