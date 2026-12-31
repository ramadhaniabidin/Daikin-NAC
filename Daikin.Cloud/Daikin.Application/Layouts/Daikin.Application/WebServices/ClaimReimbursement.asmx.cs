using Daikin.BusinessLogics.Apps.ClaimReimbursement.Controller;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Apps.Master.Controller;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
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
    public class ClaimReimbursement : WebService
    {
        private readonly ClaimReimbursementController ctrlGen = new ClaimReimbursementController();
        private readonly SharePointManager sp = new SharePointManager();
        private readonly CommonLogic func = new CommonLogic();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private readonly OptionController opt = new OptionController();
        private readonly AffiliateClaimController ac = new AffiliateClaimController();
        private readonly AffiliateNotClaimController anc = new AffiliateNotClaimController();
        private readonly string AD_DEPT_KEY = "department";
        private readonly string AD_OFFICE_KEY = "physicaldeliveryofficename";

        private string ThrowException(string message)
        {
            return serializer.Serialize(new
            {
                ProcessSuccess = false,
                InfoMessage = message
            });
        }

        [WebMethod]
        public string AffiliateClaimApproval(TaskActionModel Action, string Form_No, VendorBankModel Vendor_Bank, List<AffiliateClaimDetail> Details)
        {
            try
            {
                var responder = SPContext.Current.Web.CurrentUser.Email;
                ac.ExecuteApproval(Form_No, responder, Action, Vendor_Bank, Details);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (Exception ex)
            {
                return ThrowException(ex.Message);
            }
        }

        [WebMethod]
        public string AffiliateNotClaimApproval(TaskActionModel Action, string Form_No, List<AffiliateNotClaimDetail> Details, List<ServiceCostRemarks> Remarks)
        {
            try
            {
                var responder = SPContext.Current.Web.CurrentUser.Email;
                anc.ExecuteApproval(Form_No, responder, Action, Remarks, Details);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (Exception ex)
            {
                return ThrowException(ex.Message);
            }
        }

        [WebMethod]
        public string ListData(FilterHeaderSearchModel model)
        {
            try
            {
                model.PageSize = 10;
                int RecordCount = 0;
                decimal GrandTotal = 0;
                string CurrentLoginWithoutPattern = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, false);
                string CurrentLogin = "";
                CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                model.CurrentLogin = CurrentLogin;
                
                if (model.TableName.ToUpper() == "AffiliateClaimHeader".ToUpper() || model.TableName.ToUpper() == "AFFILIATENOTCLAIMHEADER")
                {
                    return ctrlGen.ReturnListDataAffiliateClaim(model);
                }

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
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    model
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string GetHistoryLog(string Form_No, string Module_Code)
        {
            try
            {
                var Logs = ctrlGen.GetHistoryLog(Form_No, Module_Code);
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
        public string GetHistoryLogByTransactionID(int Transaction_ID, string Module_Code)
        {
            try
            {
                var Logs = ctrlGen.GetHistoryLogByTransaction_ID(Transaction_ID, Module_Code);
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
        public string ModuleOptions(string ListName)
        {
            try
            {
                var items = ctrlGen.ModuleOptions(ListName);
                var listBranch = new CommonLogic().DropDownLists("MasterBusinessArea",1, "All","", "Code","Branches");
                SPUser user = SPContext.Current.Web.CurrentUser;
                int SPUserId = user.ID;

                //List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch");

                List<string> listBranchName = new Utility().GetMappingBranchCurrentLogin(user.LoginName);
                //var listApproverRole = sp.BindingMasterApproverSPListCondition(ListName);


                string Branch = "";
                if (listBranchName.Count > 0)
                {
                    //Branch = listBranchName[0];
                    Branch = listBranch[0].Name;
                }
                else
                {
                    Branch = new Utility().GetBranchCurrentLogin(user.LoginName);
                    if (!string.IsNullOrEmpty(Branch)) listBranch = listBranch.Where(w => w.Code == Branch).ToList();
                }

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    listBranch = listBranch,
                    Branch = Branch,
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
        public string GetPendingApprovalRole()
        {
            try
            {
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "All";
                data.Selected = true;

                var MasterRoleApproverCR = ctrlGen.GetMasterRoleApproverCR();
                MasterRoleApproverCR.Insert(0, data);


                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    MasterRoleApproverCR = MasterRoleApproverCR,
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
        public string GetRuleButtonExcel()
        {
            try
            {
                string currLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, true);
                bool show = CommonLogic.ShowButtonExcel(currLogin);
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = true,
                    Message = "OK",
                    Show = show
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false, Message = ex.Message
                });
            }
        }

        
        #region Affiliate claim
        [WebMethod]
        public string AffiliateClaimInitialLoad()
        {
            try
            {
                string userEmail = SPContext.Current.Web.CurrentUser.Email;
                var attr = func.GetAllAdAttributesByEmail(userEmail);
                var dropDowns = opt.AffiliateClaimOptions();
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    CurrentLoginName = SPContext.Current.Web.CurrentUser.Name,
                    CurrentLoginEmail = userEmail,
                    CurrentUser = SPContext.Current.Web.CurrentUser.LoginName,
                    CurrentUserLoginDept = attr[AD_DEPT_KEY].ToString(),
                    CurrentUserLoginBranch = attr[AD_OFFICE_KEY].ToString(),
                    ListBussPlace = dropDowns.ListBussPlace,
                    ListVendorAffiliate = dropDowns.ListVendor,
                    ListCustomer = dropDowns.ListCustomer,
                    ListVAT = dropDowns.ListVAT,
                    dropDowns.ListWHT,
                    ClaimCategories = dropDowns.ListClaimCategory,
                    ClaimTypes = dropDowns.ListClaimType
                });
            }
            catch(Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }


        [WebMethod]
        public string AffiliateClaimSave(AffiliateClaimHeaderModel header, List<AffiliateClaimDetail> details, List<AffiliateClaimAttachment> attachments)
        {
            string site_url = SPContext.Current.Web.Url;
            header.Requester_Email = sp.GetCurrentLoginEmail(site_url);
            header.Requester_Name = sp.GetCurrentLoginFullName(site_url);
            header.Requester_Account = sp.GetCurrentUserLogin(site_url, true);
            try
            {
                ac.Save(header, details, attachments);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InforMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetDataAffiliateClaim(string Form_No)
        {
            try
            {
                var transaction = ac.GetTransactionData(Form_No);
                var header = transaction.Header;
                var currentLoginEmail = sp.GetCurrentLoginEmail();
                var currentLoginName = sp.GetCurrentLoginFullName();
                bool isApprover = false;
                if (!string.IsNullOrEmpty(header.Pending_Approver_Email))
                {
                    isApprover = header.Pending_Approver_Email.ToUpperInvariant().Contains(currentLoginEmail.ToUpperInvariant());
                }
                var dropDowns = opt.AffiliateClaimOptions(header);

                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Header = header,
                    Detail = transaction.Details,
                    Attachments = transaction.Attachments,
                    IsRequestor = currentLoginEmail.ToUpperInvariant() == header.Requester_Email.ToUpperInvariant(),
                    IsCurrentApprover = isApprover,
                    IsDocumentReceiver = isApprover && header.Pending_Approver_Role_ID == 1,
                    IsFinanceVerifier = isApprover && header.Pending_Approver_Role_ID == 48,
                    IsDocumentReceived = header.Document_Received,
                    IsTaxVerifier = isApprover && header.Pending_Approver_Role_ID == 15,
                    CurrentLoginName = currentLoginName,
                    CurrentLoginAccount = sp.GetCurrentUserLoginWithPattern(),
                    CurrentLoginEmail = currentLoginEmail,
                    ListBussPlace = dropDowns.ListBussPlace,
                    ListVendorAffiliate = dropDowns.ListVendor,
                    ListCustomer = dropDowns.ListCustomer,
                    ListVendorBankAffiliate = dropDowns.ListVendorBank,
                    dropDowns.ListVAT,
                    dropDowns.ListWHT,
                    ClaimCategories = dropDowns.ListClaimCategory,
                    ClaimTypes = dropDowns.ListClaimType
                });
            }
            catch(Exception ex)
            {
                return ThrowException(ex.Message);
            }
        }

        #endregion


        #region Affiliate Not Claim
        [WebMethod]
        public string AffiliateNotCalimInitialLoad()
        {
            try
            {
                string userEmail = SPContext.Current.Web.CurrentUser.Email;
                var attr = func.GetAllAdAttributesByEmail(userEmail);
                var dropDowns = opt.AffiliateClaimOptions();
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    CurrentLoginName = SPContext.Current.Web.CurrentUser.Name,
                    CurrentLoginEmail = userEmail,
                    CurrentUser = SPContext.Current.Web.CurrentUser.LoginName,
                    CurrentUserLoginDept = attr[AD_DEPT_KEY].ToString(),
                    CurrentUserLoginBranch = attr[AD_OFFICE_KEY].ToString(),
                    ListBussPlace = dropDowns.ListBussPlace,
                    ClaimCategories = dropDowns.ListClaimCategory,
                    ClaimTypes = dropDowns.ListClaimType
                    //ListBussPlace = opt.GetMasterBussPlace(),
                    //ClaimCategories = opt.GetMasterClaimCategory(),
                    //ClaimTypes = opt.GetMasterClaimType()
                });
            }
            catch(Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }
        
        [WebMethod]
        public string AffiliateNotClaimSave(AffiliateNotClaimHeader Header, List<AffiliateNotClaimDetail> Details, List<AffiliateNotClaimAttachment> Attachments)
        {
            string siteUrl = SPContext.Current.Web.Url;
            Header.Requester_Email = sp.GetCurrentLoginEmail(siteUrl);
            Header.Requester_Name = sp.GetCurrentLoginFullName(siteUrl);
            Header.Requester_Account = sp.GetCurrentUserLogin(siteUrl, true);
            try
            {
                var response = anc.Save(Header, Details, Attachments);
                return serializer.Serialize(new
                {
                    ProcessSuccess = response.Success,
                    InfoMessage = response.Message,
                    Status = response.Status
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    Status = -2,
                    ex.StackTrace
                });
            }
        }
        
        [WebMethod]
        public string GetDataAffiliateNotClaim(string Form_No)
        {
            try
            {
                //var header = anc.GetHeaderDataAsync(Form_No).GetAwaiter().GetResult();
                var transaction = anc.GetTransactionData(Form_No);
                var header = transaction.Header;
                //var header = anc.GetHeaderData(Form_No);
                var currentLoginEmail = sp.GetCurrentLoginEmail();
                var currentLoginName = sp.GetCurrentLoginFullName();
                bool isApprover = false;
                if (!string.IsNullOrEmpty(header.Pending_Approver_Email))
                {
                    isApprover = header.Pending_Approver_Email.ToUpperInvariant().Contains(currentLoginEmail.ToUpperInvariant());
                }
                var dropDowns = opt.AffiliateClaimOptions();
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Header = header,
                    //Detail = anc.GetDetailData(header.ID),
                    Detail = transaction.Details,
                    //Attachments = anc.GetAttachmentsDataAsync(header.ID).GetAwaiter().GetResult(),
                    //Attachments = anc.GetAttachmentsData(header.ID),
                    Attachments = transaction.Attachments,
                    IsRequestor = currentLoginEmail.ToUpperInvariant() == header.Requester_Email.ToUpperInvariant(),
                    IsCurrentApprover = isApprover,
                    IsDocumentReceiver = isApprover && header.Pending_Approver_Role_ID == 1,
                    IsFinanceVerifier = isApprover && header.Pending_Approver_Role_ID == 48,
                    IsDocumentReceived = header.Document_Received,
                    IsTaxVerifier = isApprover && header.Pending_Approver_Role_ID == 15,
                    CurrentLoginName = currentLoginName,
                    CurrentLoginAccount = sp.GetCurrentUserLoginWithPattern(),
                    CurrentLoginEmail = currentLoginEmail,
                    ListBussPlace = dropDowns.ListBussPlace,
                    //ListRemarks = anc.GetRemarksData(header.ID),
                    ListRemarks = transaction.Remarks,
                    ClaimCategories = dropDowns.ListClaimCategory,
                    ClaimTypes = dropDowns.ListClaimType
                    //ListBussPlace = opt.GetMasterBussPlace(),
                    //ListRemarks = anc.GetRemarksDataAsync(header.ID).GetAwaiter().GetResult(),
                    //ClaimCategories = opt.GetMasterClaimCategory(),
                    //ClaimTypes = opt.GetMasterClaimType()
                });
            }
            catch (Exception ex)
            {
                return ThrowException(ex.Message);
            }
        }
        #endregion
    }
}
