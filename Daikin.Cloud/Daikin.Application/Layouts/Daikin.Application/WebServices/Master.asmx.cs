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
using System.Configuration;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "https://sp3.daikin.co.id:3473/",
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
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 };

        [WebMethod]
        public string Quote(string PO_Number)
        {
            try
            {
                bool isContract = PO_Number.StartsWith("PC", StringComparison.OrdinalIgnoreCase);
                var quote = func.GetQuotationInfo(PO_Number);
                string qcfListName = quote.Procurement_Department.ToUpperInvariant().Contains("MARKETING") ? "QCF MKT" : "QCF GA";
                string contractListName = "Contract";
                int listItemID = isContract ? quote.CT_Item_ID : quote.QCF_Item_ID;
                string listName = isContract ? contractListName : qcfListName;
                var quoteBase64 = sp.RetrieveAttachmentBase64(Utility.SpSiteUrl, listName, listItemID, quote.Quote_Attachment);
                string doclibUrl = $"/DigiSign Docs1/NC/{quote.Branch}/{quote.Purchasing_Document}.pdf";
                var poBase64 = sp.RetrieveDocumentBase64(Utility.SpSiteUrl, doclibUrl);
                return serializer.Serialize(new
                {
                    ProcessSucces = true,
                    InfoMessage = "OK",
                    Quote = new
                    {
                        Purpose = quote.Quotation_Purpose,
                        Base64 = quoteBase64["Base64"].ToString(),
                        FileName = quote.Quote_Attachment
                    },
                    PO = new
                    {
                        CreatedDate = quote.Created_Date.ToString("yyyy-MM-dd HH:mm:ss"),
                        VendorName = quote.Vendor_Name,
                        VendorCode = quote.Vendor_Code,
                        PONumberSAP = quote.Purchasing_Document,
                        FileName = $"{quote.Purchasing_Document}.pdf",
                        Base64 = poBase64["Base64"].ToString(),
                        Status = quote.PO_Status,
                        Contract = new
                        {
                            ContractNumber = quote.Contract_No,
                            ContractPeriodStart = quote.Contract_Period_Start.ToString("yyyy-MM-dd"),
                            ContractPeriodEnd = quote.Contract_Period_End.ToString("yyyy-MM-dd")
                        }
                    }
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
        public string Invoice(string PO_Number)
        {
            try
            {
                var invoice = func.GetInvoiceInfo(PO_Number);
                var base64 = sp.RetrieveAttachmentBase64(Utility.SpSiteUrl, "PO Release", invoice.Item_ID, invoice.File_Name);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Invoice = new
                    {
                        InvoiceNo = invoice.Invoice_No,
                        Submitted_Date = invoice.Submitted_Date.ToString("yyyy-MM-dd HH:mm:ss"),
                        FileName = invoice.File_Name,
                        Base64 = base64["Base64"].ToString()
                    }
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
            catch(Exception ex)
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
                var items = ctrl.ModuleOptions(ListName);
                //var listBranch = fcGen.BindingMasterSPList("Master Business Area", "Title", "Title", "All");
                var listBranch = fcGen.BindingMasterDatabase("MasterBusinessArea", "Code", "Branches", "All");
                SPUser user = SPContext.Current.Web.CurrentUser;
                int SPUserId = user.ID;
                var listPlant = fcGen.BindingMasterDatabase("MasterPlant_", "Title", "Name", "All");
                List<string> listBranchName = new Utility().GetMappingBranchCurrentLogin(user.LoginName);
                var listApproverRole2 = new Utility().GetCommercialsPendingRoles();
                List<string> listStringBranchSubcon = new POSubconController().GetBranchCurrentLogin(user.LoginName); //Branch PO Subcon Creator

                List<OptionModel> listBranchSubcon = new List<OptionModel>();
                if (listStringBranchSubcon.Count > 0)
                {
                    foreach (string bs in listStringBranchSubcon)
                    {
                        OptionModel opt = new OptionModel();
                        opt.Code = bs;
                        opt.Name = bs;
                        listBranchSubcon.Add(opt);
                    }
                }

                string Branch = "";
                if (listBranchName.Count > 0)
                {
                    Branch = listBranchName[0];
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
                    listBranchSubcon = listBranchSubcon,
                    listPlant = listPlant,
                    listApproverRole2 = listApproverRole2,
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
                if(Module_Code == "M014" || Module_Code == "M020")          // untuk Contract dan PO Contract
                {
                    Transaction_ID = ctrlGen.GetTransactionIDByFormNo(Form_No, Module_Code);
                }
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
