using Daikin.BusinessLogics.Apps.ClaimReimbursement.Controller;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Apps.Commercials.Controller;
using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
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
    public class Commercials : WebService
    {
        private readonly SharePointManager sp = new SharePointManager();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen =
            new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();
        private readonly ServiceCostController sc = new ServiceCostController();
        private readonly FOBController fob = new FOBController();
        private readonly PIBController pib = new PIBController();
        private readonly NintexCloudManager ntx = new NintexCloudManager();
        private readonly SalesForceController sf = new SalesForceController();
        private readonly JavaScriptSerializer js = new JavaScriptSerializer();
        private readonly POSubconController poSubcon = new POSubconController();

        [WebMethod]
        public string StartWorkflow(int Item_ID, int Header_ID, string Module_Code)
        {
            try
            {
                var payload = ntx.GenerateNACPayload(Header_ID, Item_ID, Module_Code, "");
                ntx.TriggerWorkflow(payload);
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = true, InfoMessage = "OK" });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string PAL_StartWorkflow(int Item_ID, string Module_Code)
        {
            try
            {
                var param = ntx.GenerateNACPayload(0, Item_ID, Module_Code, "");
                ntx.StartNWC(param).GetAwaiter().GetResult();
                //Task.Run(async () =>
                //{
                //    await new NintexCloudManager().PAL_StartWorkflow(Item_ID, Module_Code);
                //}).Wait();
                return js.Serialize(new { ProcessSuccess = true, InfoMessage = "OK" });
            }
            catch(Exception ex)
            {
                return js.Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string ApprovePOSubcon(int id, bool isConsumable)
        {
            try
            {
                poSubcon.Approve(id, isConsumable);
                return js.Serialize(new { ProcessSuccess = true, InfoMessage = "OK" });
            }
            catch (Exception ex)
            {
                return js.Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string POSubconListData(FilterHeaderSearchModel model)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                string CurrentLogin = "";
                CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                model.CurrentLogin = CurrentLogin;
                var items = poSubcon.ListData(model, out RecordCount, out GrandTotal);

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
        public string PIBListData(FilterHeaderSearchModel model)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                string CurrentLogin = "";
                CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
                model.CurrentLogin = CurrentLogin;
                var items = pib.ListData(model, out RecordCount, out GrandTotal);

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
        public string LoadDDL()
        {
            try
            {
                var listTradingPartner = fcGen.BindingMasterDatabase("MasterTradingPartner", "Title", "Combine", "Please Select");
                var listPlant = fcGen.BindingMasterDatabase("MasterPlant_", "Title", "Name", "Please Select");
                var listBussPlace = fcGen.BindingMasterDatabase("MasterBussPlace", "Title", "Name", "Please Select");
                var listExpenseType = fcGen.BindingMasterDatabase("MasterExpenseType", "Module", "Name", "Please Select");
                listExpenseType = listExpenseType.Where(x => x.Code == "SC").ToList();
                listExpenseType.Insert(0, new OptionModel() { Code = "", Name = "Please Select", Selected = true });
                var listPPJK = sc.BindingMasterSPListPPJK();
                var listConditionSC = sc.BindingMasterSPListCondition(false);
                var listWHT = sc.BindingMasterSPListWHT();
                var listVAT = sc.BindingMasterSPListVAT();
                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;
                string Val_Message = new Utility().CutOffInputSystem("M011");
                var listDueOn = sc.GetListDueOn();
                return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 }.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    listTradingPartner = listTradingPartner,
                    listDueOn = listDueOn,
                    listPlant = listPlant,
                    listBussPlace = listBussPlace,
                    listExpenseType = listExpenseType,
                    listPPJK = listPPJK,
                    listWHT = listWHT,
                    listVAT = listVAT,
                    listConditionSC = listConditionSC,
                    CurrentLoginEmail = CurrentLoginEmail,
                    CurrentLoginName = CurrentLoginName,
                    Val_Message = Val_Message,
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
        public string LoadDDLVendorLC(string expensetype)
        {
            try
            {
                var listMasterVendor = sc.BindingMasterSPListVendorLC(expensetype);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    listMasterVendor = listMasterVendor,
                });

            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                });
            }
        }

        [WebMethod]
        public string PopListReference(string Keywords, int PageIndex, string ReferenceType)
        {
            try
            {
                int RecordCount = 0;
                var items = sc.ListMasterReference(Keywords, PageIndex, ReferenceType, out RecordCount);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    PageIndex = PageIndex,
                    PageSize = 5,
                });

            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                });
            }
        }

        [WebMethod]
        public string GetDataByType(string ReferenceNo, string ReferenceType, string TradingPartnerCode, string PPJKCode)
        {
            try
            {
                var items = sc.GetDataByType(ReferenceNo, ReferenceType, TradingPartnerCode, PPJKCode);
                var result = new
                {
                    Items = items,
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
                    InfoMessage = ex.Message,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }

        [WebMethod]
        public string SaveSC(ServiceCostHeader h, List<ServiceCostDetail> listDetail)
        {
            try
            {
                string SiteUrl = SPContext.Current.Site.Url;
                h.Modified_By = sp.GetCurrentUserLogin(SiteUrl);
                h.Requester_Account = sp.GetCurrentUserLogin(SiteUrl);
                var saveSCResponse = sc.Save(h, listDetail, SiteUrl, Server.MapPath("~/Commercials/"));
                if (!saveSCResponse.Success)
                {
                    return new JavaScriptSerializer().Serialize(new
                    {
                        ProcessSuccess = false,
                        InfoMessage = saveSCResponse.Message
                    });
                }
                //int ID = sc.Save(h, listDetail, SiteUrl, Server.MapPath("~/Commercials/"));
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    ID = h.Form_No,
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
        public string GetDataSC(string Form_No)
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
                var Header = sc.GetDataHeader(Form_No);
                var Details = sc.GetDetail(Header.ID);
                var Remarks = sc.GetRemarks(Header.ID);
                #endregion

                var SCDropDowns = sc.GetSCDropDown();
                if (!SCDropDowns.Success)
                {
                    return new JavaScriptSerializer().Serialize(new
                    {
                        ProcessSuccess = false,
                        InfoMessage = SCDropDowns.Messsage
                    });
                }

                if (Header.Requester_Email.ToUpper() == sp.GetCurrentLoginEmail(SiteUrl).ToUpper())
                {
                    IsRequestor = true;
                }

                if(Header.Approval_Status == "4")
                {
                    IsCurrentApprover = NintexCloudManager.IsCurrentApprover(user.Name, "M011", Form_No);
                }

                if (Header.Pending_Approver_Role_ID == "15")
                {
                    IsTaxVerifier = true; //then show the Remarks Table
                }
                else if (Header.Pending_Approver_Role_ID == "22") //Receiver Docs LC
                {
                    IsReceiverDocs = true; //then show the checkbox of receiving doc
                }
                return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 }.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Header = Header,
                    Details = Details,
                    Remarks = Remarks,
                    IsRequestor = IsRequestor,
                    IsTaxVerifier = IsTaxVerifier,
                    IsReceiverDocs = IsReceiverDocs,
                    IsCurrentApprover = IsCurrentApprover,
                    //ddl Header
                    listTradingPartner = SCDropDowns.ListTradingPartner,
                    listPlant = SCDropDowns.ListPlant,
                    listBussPlace = SCDropDowns.ListBussPlace,
                    listExpenseType = SCDropDowns.ListExpenseType,
                    listPPJK = SCDropDowns.ListPPJK,
                    //ddl Detail
                    listConditionSC = SCDropDowns.ListConditionSC,
                    listWHT = SCDropDowns.ListWHT,
                    listMasterVendor = SCDropDowns.ListMasterVendor,
                    listVAT = SCDropDowns.ListVAT
                });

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
        public string SC_Approval(NintexApprovalModel ntx, List<ServiceCostRemarks> listRemarks, List<ServiceCostDetail> listDetail, bool IsDocumentReceived)
        {
            try
            {
                string CurrentLoginUserName = sp.GetCurrentLoginFullName(SPContext.Current.Site.Url);
                ntx.CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, false);
                #region Commented-out code
                //if (!IsDocumentReceived && ntx.Position_ID == "22") // Receiver Doc LC
                //{
                //    throw new Exception("Please tick if the physical document has been received. Then you can continue to approval.");
                //}
                //if (string.IsNullOrEmpty(listDetail.FirstOrDefault().WHT_Type_Name) && ntx.Position_ID == "15")
                //{
                //    throw new Exception("Please select WHT type!");
                //}

                //if (ntx.Position_ID == "15") //Tax Verification
                //{
                //    var response = sc.SaveDetail(listDetail, ntx, CurrentLoginUserName);
                //    if (!response.Success)
                //    {
                //        return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = response.Message });
                //    }
                //}

                //if (ntx.Position_ID == "16") //Finance Verif LC
                //{
                //    var response = sc.UpdateRemarks(listRemarks, CurrentLoginUserName);
                //    if (!response.Success) return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = response.Message });
                //}

                //if (ntx.Position_ID == "22") //Receiver Doc LC
                //{
                //    var response = new Utility().UpdateDocumentReceived(ntx.Transaction_ID.ToString(), "M011");
                //    if (!response.Success) return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = response.Message });
                //}
                #endregion
                var response = sc.ApprovalAction_ByPositionID(ntx, listRemarks, listDetail, IsDocumentReceived, CurrentLoginUserName);
                if (!response.Success) return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = response.Message });

                var ApprovalResponse = sc.ApprovalAction(ntx.OutcomeName, "Service Cost", "M011", ntx.FormNo, ntx.Item_ID, ntx.Transaction_ID, ntx.Comment);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = ApprovalResponse.Success,
                    InfoMessage = ApprovalResponse.Message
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

        #region FOB
        [WebMethod]
        public string SaveFOB(FOBHeaderModel h, List<FOBDetailModel> listDetail, List<FOBRemarksModel> listRemarks)
        {
            try
            {
                string SiteURL = SPContext.Current.Site.Url;
                h.Modified_By = sp.GetCurrentUserLogin(SiteURL);
                h.Requester_Account = sp.GetCurrentUserLogin(SiteURL);
                var saveResponse = fob.Save(SiteURL, h, listDetail, listRemarks, Server.MapPath("~/Commercials/"), SPContext.Current.Web);
                if (!saveResponse.Success) return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = saveResponse.Message });
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = true, InfoMessage = "OK", ID = h.Form_No });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = $"Error at SaveFOB method | {ex.Message}" });
            }
        }

        [WebMethod]
        public string GetDataFOB(string Form_No, int PageIndex)
        {
            try
            {
                int RecordCount = 0;
                bool IsRequestor = false;
                bool IsCurrentApprover = false;
                string SiteUrl = SPContext.Current.Site.Url;
                SPUser user = SPContext.Current.Web.CurrentUser;
                var Header = fob.GetData(Form_No);
                var Details = fob.ListDetail(Header.ID, PageIndex, 10, out RecordCount);
                var Remarks = fob.ListRemarks(Header.ID);
                if (Header.Requester_Email.ToUpperInvariant() == sp.GetCurrentLoginEmail(SiteUrl).ToUpperInvariant()) IsRequestor = true;
                if(Header.Approval_Status == "4") IsCurrentApprover = NintexCloudManager.IsCurrentApprover(user.Name, "M010", Form_No);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true, InfoMessage = "OK", Header = Header,
                    Details = Details, Remarks = Remarks, IsRequestor = IsRequestor,
                    IsCurrentApprover = IsCurrentApprover, TotalCurr = Details.Sum(s => s.Amount),
                    TotalLocalCurr = Details.Sum(s => s.Amount_In_Local_Curr),
                    RecordCount = RecordCount, PageIndex = PageIndex, PageSize = 10
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string FOBApproval(NintexApprovalModel ntx, List<FOBRemarksModel> listRemarks, bool IsDocumentReceived)
        {
            try
            {
                ntx.CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url, false);
                if (ntx.Position_ID == "23")
                {
                    if (!IsDocumentReceived && ntx.OutcomeName == "Approve") throw new Exception("Please tick to confirm that physical document has been well received");
                    new Utility().UpdateDocumentReceived(ntx.Transaction_ID.ToString(), "M010");
                }
                if (ntx.Position_ID == "24") fob.UpdateRemarks(listRemarks, ntx.CurrentLogin);
                var approvalResponse = fob.ApprovalAction(ntx.OutcomeName, "FOB", "M010", ntx.FormNo, ntx.Item_ID, ntx.Transaction_ID, ntx.Comment);
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = approvalResponse.Success, approvalResponse.Message });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string PIBApproval(string ApprovalOutcome, string Form_No, int Item_ID, int Header_ID, string Comment)
        {
            try
            {
                var approvalResponse = pib.ApprovalAction(ApprovalOutcome, "PIB", "M025", Form_No, Item_ID, Header_ID, Comment);
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = approvalResponse.Success, approvalResponse.Message });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        [WebMethod]
        public string PIBSubmitReviseLog(int Header_ID, string CurrentLogin, string CurrentLoginName, string Comment)
        {
            try
            {
                var response = pib.SubmitReviseLog(Header_ID, CurrentLogin, CurrentLoginName, Comment);
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = response.Success, InfoMessage = response.Message });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }

        #endregion

        #region PO Subcon
        [WebMethod]
        public string ListOutstandingAP(int PageIndex, string DueOn, string TradingPartnerCode, string Curr)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                var items = fob.ListOutstandingAP(PageIndex, DueOn, TradingPartnerCode, Curr, out RecordCount, out GrandTotal);
                var listCurrency = new List<OptionModel>();
                if (PageIndex == 1)
                {
                    listCurrency = fob.ListCurrency();
                }
                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email;
                string Val_Message = new Utility().CutOffInputSystem("M010");

                var listPlant = fcGen.BindingMasterDatabase("MasterPlant_", "Title", "Name", "Please Select");

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    items = items,
                    CurrentLogin = CurrentLoginName,
                    listCurrency = listCurrency,
                    listPlant = listPlant,
                    CurrentLoginEmail = CurrentLoginEmail,
                    RecordCount = RecordCount,
                    GrandTotal = GrandTotal,
                    PageIndex = PageIndex,
                    PageSize = 10,
                    Val_Message = Val_Message,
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
        public string GetSalesForceToken()
        {
            try
            {
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Token = sf.GetAttachmentToken()
                });
            }
            catch(Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetSalesForceAttachmentId(string PoNumber)
        {
            try
            {
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    AttachmentIDs = sf.GetListAttachmentID(PoNumber)
                });
            }
            catch(Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetSalesForceAccessToken()
        {
            try
            {
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Token = sf.GetAttachmentToken()
                });
            }
            catch (Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetSalesForceAttachmentBase64(string attachmentId)
        {
            try
            {
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Base64 = sf.GetBase64(attachmentId)
                });
            }
            catch(Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string UploadAttachmentFromSalesForce(int ItemID, string AttachmentID, string FileName, string FileType)
        {
            try
            {
                sf.UpdateAttachmentFromBase64String(ItemID, sf.GetBase64(AttachmentID), FileName, FileType);
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                });
            }
        }

        #endregion
    }
}
