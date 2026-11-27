using Daikin.BusinessLogics.Apps.FinanceMenu.Controller;
using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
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

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
        Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class FinanceMenu : WebService
    {
        OptionController ctrl = new OptionController();
        SharePointManager sp = new SharePointManager();
        BusinessLogics.Apps.Master.Controller.GeneralController ctrlGen = new BusinessLogics.Apps.Master.Controller.GeneralController();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen = new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 };
        private readonly TaxPaymentController taxPaymentController = new TaxPaymentController();
        private readonly CommonLogic func = new CommonLogic();
        private readonly OptionController optCtrl = new OptionController();

        [WebMethod]
        public string GetTaxTypeOptions(string category)
        {
            try
            {
                var options = optCtrl.GetTaxTypeOptions(category);
                return serializer.Serialize(new
                {
                    TaxTypeOptions = options,
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string GetTaxCodeOptions(int taxTypeId)
        {
            try
            {
                var options = optCtrl.GetTaxCodeOptions(taxTypeId);
                return serializer.Serialize(new
                {
                    TaxCodeOptions = options,
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string InsertToFinancePayment(string Module_ID, int Header_ID)
        {
            try
            {
                fcGen.InsertToFinancePayment(Module_ID, Header_ID);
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
                    InfoMessage = ex.Message
                });
            }
        }

        [WebMethod]
        public string ScheduledPaymentList(int PageIndex, string TransNo, string NintexNo)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                int PageSize = 10;
                var items = fcGen.ScheduledPaymentList(PageIndex, PageSize, TransNo, NintexNo, out RecordCount, out GrandTotal);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    Total = items.Sum(s => s.Amount),
                    GrandTotal = GrandTotal,
                    PageIndex = PageIndex,
                    PageSize = PageSize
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
        public string SubmitScheduleApproval(DateTime paymentDate, string branch, string bankName, string Type)
        {
            try
            {
                string TransNo = bankName + paymentDate.ToString("ddMMyyyy");
                int RecordCount = 0;
                decimal GrandTotal = 0;
                //var listData = fcGen.ScheduledPaymentList(1, 100000, TransNo, "", out RecordCount, out GrandTotal);
                int SPUserId = SPContext.Current.Web.CurrentUser.ID;
                //List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch");

                List<string> listBranchName = new Utility().GetMappingBranchCurrentLogin(SPContext.Current.Web.CurrentUser.LoginName);
                bool IsHQ = true;

                if (listBranchName.Count > 0)
                {
                    string value = "HEAD OFFICE";

                    if (listBranchName.Contains(value, StringComparer.OrdinalIgnoreCase))
                    {
                        IsHQ = true;
                    }
                    else
                    {
                        IsHQ = false;
                        branch = listBranchName[0];
                    }
                }

                if (IsHQ)
                {
                    branch = "Head Office";
                }


                //decimal GrandTotal = listData.Sum(s => s.Amount);
                fcGen.SubmitScheduleApproval(SPContext.Current.Site.Url,
                    paymentDate,
                    branch,
                    bankName,
                    GrandTotal,
                    Type
                    );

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
        public string GeneratePaymentVoucherAll(string SearchBy, string Keywords, string BranchName,
                                     string FinanceStatus, int DocNoFrom, int DocNoTo,
                                     string StartDate, string EndDate, string DueDate,
                                     string ProcurementDepartment)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                var items = fcGen.ListData(SearchBy, Keywords, BranchName, 1, 10000, DocNoFrom, DocNoTo, StartDate, EndDate,
                            SPContext.Current.Site.Url, "X2", "", DueDate, ProcurementDepartment,
                            out RecordCount, out GrandTotal);
                string Print_No = fcGen.GeneratePrintNumber(items, SPContext.Current.Web.CurrentUser.Name);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Print_No = Print_No,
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
        public string GeneratePaymentVoucher(List<FinanceMenuModel> listData)
        {
            try
            {
                string CurrentLoginName = SPContext.Current.Web.CurrentUser.Name;
                string Print_No = "";
                Print_No = fcGen.GeneratePrintNumber(listData, CurrentLoginName);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Print_No = Print_No,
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
        public string RescheduleApproval(List<FinanceMenuModel> listData)
        {
            try
            {
                fcGen.RescheduleApproval(listData);
                //string NintexNo = "";
                //foreach(FinanceMenuModel data in listData)
                //{
                //    NintexNo += ";" + data.Nintex_No;
                //}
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
        public string LoadDDLByCurrentLoginUser(string CurrentLogin)
        {
            try
            {
                SPUser user = SPContext.Current.Web.EnsureUser(CurrentLogin);
                int SPUserId = user.ID;
                var listIdentification = fcGen.BindingMasterSPList("Master Identification", "Title", "Title", "Please Select");
                var listBranch = fcGen.BindingMasterSPList("Master Business Area", "Title", "Title", "All");
                var listFinanceMenu = fcGen.GetMenuList(SPContext.Current.Web, SPUserId);
                List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch");
                string BranchName = "";
                bool IsHQ = true;
                if (listBranchName.Count > 0)
                {
                    string value = "HEAD OFFICE";

                    if (listBranchName.Contains(value, StringComparer.OrdinalIgnoreCase))
                    {
                        IsHQ = true;
                    }
                    else
                    {
                        IsHQ = false;
                    }
                }
                else
                {
                    IsHQ = false;
                    BranchName = "-";
                }

                foreach (string b in listBranchName)
                {
                    BranchName = b;
                    break;
                }

                //if (!string.IsNullOrEmpty(BranchName)) BranchName = BranchName.Split('#')[1];

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    listIdentification = listIdentification,
                    listBranch = listBranch,
                    IsHQ = IsHQ,
                    CurrentLoginBranch = BranchName,
                    listFinanceMenu = listFinanceMenu,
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
                int SPUserId = sp.GetCurrentUserId(SPContext.Current.Site.Url);
                var listIdentification = fcGen.BindingMasterSPList("Master Identification", "Title", "Title", "Please Select");
                //Notes.GroupBy(x => x.Author).Select(y => y.First());
                var listBranch = fcGen.BindingMasterSPList("Master Business Area", "Title", "Title", "All");
                var listFinanceMenu = fcGen.GetMenuList(SPContext.Current.Web, SPUserId);
                var listReimburse = fcGen.BindingMasterSPList("Master Reimbursement Type", "ID", "Title", "All");
                var listModule = new OptionController().ModuleTransactionList();
                var listProcDept = fcGen.BindingMasterSPList("Master Procurement Department", "ID", "Title", "All");
                var listMapBranch = fcGen.GetMappingBranchByUser(sp.GetCurrentUserLogin(Utility.SpSiteUrl));
                var listMapBranchCurrentUser = fcGen.GetMappingBranchByCurrentUser(sp.GetCurrentUserLogin(Utility.SpSiteUrl));

                listFinanceMenu = listFinanceMenu.GroupBy(x => x.Name).Select(y => y.First()).ToList();

                List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch");
                string BranchName = "";
                bool isSpecificUserBranch = true;
                bool IsHQ = true;
                if (listMapBranchCurrentUser.Count > 0)
                {
                    isSpecificUserBranch = true;
                }
                else
                {
                    isSpecificUserBranch = false;
                }
                if (listBranchName.Count > 0)
                {
                    string value = "HEAD OFFICE";

                    if (listBranchName.Contains(value, StringComparer.OrdinalIgnoreCase))
                    {
                        IsHQ = true;
                    }
                    else
                    {
                        IsHQ = false;
                    }
                }
                else
                {
                    IsHQ = false;
                    BranchName = "-";
                }

                foreach (string b in listBranchName)
                {
                    BranchName = b;
                    break;
                }


                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    listIdentification = listIdentification,
                    listProcDept = listProcDept,
                    listBranch = isSpecificUserBranch ? listMapBranchCurrentUser : IsHQ ? listBranch : listMapBranch,
                    IsHQ = IsHQ,
                    CurrentLoginBranch = BranchName,
                    listFinanceMenu = listFinanceMenu,
                    listReimburse = listReimburse,
                    listModule = listModule,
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
        //public string GeneratePDF(DateTime PaymentDate, string Branch, string BankName, int list_item_id, string RDLC_Name, string Report_DS, string Tipe)
        //{
        //    try
        //    {
        //        fcGen.GenerateRDLCBytesReport(PaymentDate, Branch, BankName, SPContext.Current.Site.Url, Server.MapPath("~"), list_item_id, RDLC_Name, Report_DS, Tipe);
        //        var result = new
        //        {
        //            ProcessSuccess = true,
        //            InfoMessage = "OK",
        //        };
        //        return new JavaScriptSerializer().Serialize(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        var result = new
        //        {
        //            ProcessSuccess = false,
        //            InfoMessage = ex.Message,
        //        };
        //        return new JavaScriptSerializer().Serialize(result);
        //    }
        //}

        [WebMethod]
        public string HelloWorld()
        {
            var result = new
            {
                ProcessSuccess = true,
                InfoMessage = Server.MapPath("~/"),
            };
            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string GetFinanceData(int PageIndex, string SearchBy, string Keywords, string BranchName,
                                     string FinanceStatus, int DocNoFrom, int DocNoTo,
                                     string StartDate, string EndDate, string ModuleId, string DueDate, string ProcurementDepartment)
        {
            WebModel<List<FinanceMenuModel>> result;
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                var items = fcGen.ListData(SearchBy, Keywords, BranchName,
                            PageIndex, 10, DocNoFrom, DocNoTo,
                            StartDate, EndDate,
                            SPContext.Current.Site.Url, FinanceStatus,
                            ModuleId, DueDate, ProcurementDepartment,
                            out RecordCount, out GrandTotal);

                result = WebModel<List<FinanceMenuModel>>.DefaultOk(items);
                result.CountItem = RecordCount;
                result.RecordCount = RecordCount;
                result.Total = items.Count > 0 ? items.Sum(s => s.Amount) : 0;
                result.GrandTotal = GrandTotal;
            }
            catch (Exception ex)
            {
                result = WebModel<List<FinanceMenuModel>>.DefaultError(ex.Message);
                result.CountItem = 0;
                result.RecordCount = 0;
                result.GrandTotal = 0;
                result.Total = 0;
            }

            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string GetFinanceConfirmation(int PageIndex, string Identification, string BankName, string PaymentDateFrom, string PaymentDateTo)
        {
            DateTime? pDateFrom = null, pDateTo = null;
            int RecordCount = 0;
            decimal GrandTotal = 0;
            WebModel<List<FinanceMenuModel>> result;

            /*if (String.IsNullOrEmpty(PaymentDateFrom))
                pDateFrom = Convert.ToDateTime(PaymentDateFrom);*/
            pDateFrom = String.IsNullOrEmpty(PaymentDateFrom) ? pDateFrom : Convert.ToDateTime(PaymentDateFrom);
            pDateTo = String.IsNullOrEmpty(PaymentDateTo) ? pDateTo : pDateTo = Convert.ToDateTime(PaymentDateTo);

            try
            {
                int UserId = sp.GetCurrentUserId(SPContext.Current.Site.Url);

                #region Branch Check
                List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, UserId, "Branch");

                string value = "Head Office";
                string BranchName = "";
                if (listBranchName.Contains(value, StringComparer.OrdinalIgnoreCase))
                {
                    BranchName = value;
                }
                else
                {
                    if (listBranchName.Count > 0)
                    {
                        BranchName = listBranchName[0];
                    }
                    else
                    {
                        BranchName = "";
                    }
                }
                #endregion

                var items = fcGen.GetFinanceConfirmation(PageIndex, Identification, BankName, pDateFrom, pDateTo, BranchName, 0, out RecordCount, out GrandTotal);

                result = WebModel<List<FinanceMenuModel>>.DefaultOk(items);
                result.CountItem = RecordCount;
                result.RecordCount = RecordCount;
                result.Total = items.Sum(s => s.Amount);
                result.GrandTotal = GrandTotal;
            }
            catch (Exception ex)
            {
                result = WebModel<List<FinanceMenuModel>>.DefaultError(ex.Message);
                result.CountItem = 0;
                result.RecordCount = 0;
                result.Total = 0;
                result.GrandTotal = 0;
                return new JavaScriptSerializer().Serialize(result);
            }

            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string GetFinanceMenuExcel()
        {
            WebModel<List<FinanceMenuExcelModel>> result;
            try
            {
                var items = fcGen.GetFinanceMenuExcel();
                result = WebModel<List<FinanceMenuExcelModel>>.DefaultOk(items);
            }
            catch (Exception ex)
            {
                result = WebModel<List<FinanceMenuExcelModel>>.DefaultError(ex.Message);
            }

            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string GetFinanceConfirmationExcel(string Identification, string BankName, string PaymentDateFrom, string PaymentDateTo)
        {
            DateTime? pDateFrom = null, pDateTo = null;
            WebModel<List<FinanceConfirmationExcelModel>> result;

            /*if (String.IsNullOrEmpty(PaymentDateFrom))
                pDateFrom = Convert.ToDateTime(PaymentDateFrom);*/
            pDateFrom = String.IsNullOrEmpty(PaymentDateFrom) ? pDateFrom : Convert.ToDateTime(PaymentDateFrom);
            pDateTo = String.IsNullOrEmpty(PaymentDateTo) ? pDateTo : pDateTo = Convert.ToDateTime(PaymentDateTo);

            try
            {
                var items = fcGen.GetFinanceConfirmationExcel(Identification, BankName, pDateFrom, pDateTo);
                result = WebModel<List<FinanceConfirmationExcelModel>>.DefaultOk(items);
            }
            catch (Exception ex)
            {
                result = WebModel<List<FinanceConfirmationExcelModel>>.DefaultError(ex.Message);
            }

            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public String ProcessPayment(List<FinanceMenuModel> IdList, string Identification, string BankName, string PaymentDate)
        {
            WebModel<String> result;
            int SPUserId = sp.GetCurrentUserId(SPContext.Current.Site.Url);
            string CurrentLogin = sp.GetCurrentUserLogin(SPContext.Current.Site.Url);
            string BranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch")[0];

            string CurrentLoginName = new SharePointManager().GetCurrentLoginFullName(SPContext.Current.Site.Url);
            if (IdList.Count < 1)
                result = WebModel<string>.DefaultError("Please select any Nintex No");
            else if (String.IsNullOrEmpty(Identification) || String.IsNullOrEmpty(BankName) || String.IsNullOrEmpty(PaymentDate))
                result = WebModel<string>.DefaultError("Identification, Bank Name, Payment date must be defined");
            else
            {
                DateTime payDate = Convert.ToDateTime(PaymentDate);
                result = fcGen.ProcessPayments2(IdList, Identification, BankName, payDate, SPContext.Current.Site.Url, CurrentLoginName, BranchName);
            }
            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string PaidAllOnce(string Identification, string BankName, string pDateFrom, string pDateTo)
        {
            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                #region Branch Check
                SPWeb oWeb = SPContext.Current.Web;
                SPUser oUser = oWeb.CurrentUser;
                List<string> listBranchName = sp.GetBranchFinance(oWeb, oUser.ID, "Branch");

                string value = "Head Office";
                string BranchName = "";
                if (listBranchName.Contains(value, StringComparer.OrdinalIgnoreCase))
                {
                    BranchName = value;
                }
                else
                {
                    if (listBranchName.Count > 0)
                    {
                        BranchName = listBranchName[0];
                    }
                    else
                    {
                        BranchName = "";
                    }
                }
                #endregion
                var items = fcGen.GetFinanceConfirmation(1, Identification, BankName, Convert.ToDateTime(pDateFrom), Convert.ToDateTime(pDateTo),
                    BranchName, 0, out RecordCount, out GrandTotal);
                if (items.Count > 0)
                    fcGen.ConfirmPayments(items, "7");
                else
                    throw new Exception("Not available transaction to be processed!");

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
        public String DecidePayment(string FinanceStatus, List<FinanceMenuModel> IdList)
        {
            object result;
            try
            {
                fcGen.ConfirmPayments(IdList, FinanceStatus);
                result = WebModel<string>.DefaultOk("Data Processed");
            }
            catch (Exception e)
            {
                result = WebModel<string>.DefaultError(e.Message);
            }
            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string ListData(FilterHeaderSearchModel model)
        {
            var ctrl = new BusinessLogics.Apps.Master.Controller.GeneralController();

            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                model.CurrentLogin = new SharePointManager().GetCurrentUserLogin(SPContext.Current.Site.Url);
                var items = ctrl.ListData(model, out RecordCount, out GrandTotal);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    RecordCount = RecordCount,
                    GrandTotal = GrandTotal,
                    PageIndex = model.PageIndex,
                    PageSize = 10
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
        public string TaxPaymentInitialLoad()
        {
            try
            {
                string userEmail = SPContext.Current.Web.CurrentUser.Email;
                var attr = func.GetAllAdAttributesByEmail(userEmail);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    CurrentLoginName = SPContext.Current.Web.CurrentUser.Name,
                    CurrentLoginEmail = userEmail,
                    CurrentLoginAccount = SPContext.Current.Web.CurrentUser.LoginName,
                    CurrentUser = SPContext.Current.Web.CurrentUser.LoginName,
                    CurrentUserLoginDept = attr["department"].ToString(),
                    CurrentUserLoginBranch = attr["physicaldeliveryofficename"].ToString()
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string TaxPaymentSubmit(TaxPaymentHeaderModel header, List<TaxPaymentDetailModel> details, List<TaxPaymentAttachmentModel> attachments)
        {
            try
            {
                taxPaymentController.Save(header, details, attachments);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string TaxPaymentListData(FilterHeaderSearchModel model)
        {
            try
            {
                int recordCount = 0;
                decimal allGrandTotal = 0;
                var items = taxPaymentController.ListData(model);
                if (items.Any())
                {
                    recordCount = items[0].Record_Count;
                    allGrandTotal = items[0].All_Grand_Total;
                }
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    items,
                    recordCount,
                    allGrandTotal,
                    pageIndex = model.PageIndex
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string TaxPaymentGetTransaction(int id)
        {
            try
            {
                var data = taxPaymentController.GetTransactionData(id);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Data = data,
                    TaxTypeOptions = optCtrl.GetTaxTypeOptions(data.Header.Tax_Category),
                    TaxCodeOptions = optCtrl.GetTaxCodeOptions(),
                    GLOptions = optCtrl.GetGLTaxPaymentOptions(),
                    CurrentLoginEmail = SPContext.Current.Web.CurrentUser.Email
                });
            }
            catch(Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [WebMethod]
        public string TaxPaymentApproval(string outcome, string comment, string responderEmail, string instanceId)
        {
            try
            {
                taxPaymentController.Approval(outcome, comment, responderEmail, instanceId);
                return serializer.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }
    }
}
