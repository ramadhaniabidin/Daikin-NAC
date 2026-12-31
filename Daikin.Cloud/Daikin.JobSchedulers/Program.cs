using Daikin.JobSchedulers.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Script.Serialization;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Authenticators;
using Newtonsoft.Json;
using Daikin.JobSchedulersLogic.Controller;
using Daikin.JobSchedulersLogic.Common;

namespace Daikin.JobSchedulers
{
    class Program
    {
        private readonly static DatabaseManager db = new DatabaseManager();
        static SqlConnection conn = new SqlConnection();
        static SqlDataReader reader = null;
        static DataTable dt = new DataTable();
        private readonly static NintexCloudManager ntxManager = new NintexCloudManager();
        private readonly static SAPTaxPaymentController taxPaymentController = new SAPTaxPaymentController();
        private readonly static AutoCodeController autoCodeController = new AutoCodeController(db);

        public static string GetSiteURL()
        {
            try
            {
                return ConfigurationManager.AppSettings["SiteUrl"];
            }
            catch
            {
                return "http://sp3.daikin.co.id:3473";
            }
        }
        public static string GetFunctionCode()
        {
            try
            {
                return ConfigurationManager.AppSettings["FunctionCode"];
            }
            catch
            {
                return "0";
            }
        }

        public static void RegenerateBatchFile()
        {
            try
            {
                #region list data
                var formList = new List<Dictionary<string, string>>
                {
                    new Dictionary<string, string> { { "form_no", "UN25050024" }, { "ID", "9730" } },
                    new Dictionary<string, string> { { "form_no", "UN25050025" }, { "ID", "9731" } },
                    new Dictionary<string, string> { { "form_no", "UN25050026" }, { "ID", "9732" } },
                    new Dictionary<string, string> { { "form_no", "UN25050028" }, { "ID", "9734" } },
                    new Dictionary<string, string> { { "form_no", "UN25050030" }, { "ID", "9736" } },
                    new Dictionary<string, string> { { "form_no", "UN25050032" }, { "ID", "9738" } },
                    new Dictionary<string, string> { { "form_no", "UN25050036" }, { "ID", "9742" } },
                    new Dictionary<string, string> { { "form_no", "UN25050038" }, { "ID", "9744" } },
                    new Dictionary<string, string> { { "form_no", "UN25050039" }, { "ID", "9745" } },
                    new Dictionary<string, string> { { "form_no", "UN25050040" }, { "ID", "9746" } },
                    new Dictionary<string, string> { { "form_no", "UN25050041" }, { "ID", "9747" } },
                    new Dictionary<string, string> { { "form_no", "UN25050042" }, { "ID", "9748" } },
                    new Dictionary<string, string> { { "form_no", "UN25050043" }, { "ID", "9749" } },
                    new Dictionary<string, string> { { "form_no", "UN25050044" }, { "ID", "9750" } },
                    new Dictionary<string, string> { { "form_no", "UN25050045" }, { "ID", "9751" } },
                    new Dictionary<string, string> { { "form_no", "UN25050046" }, { "ID", "9752" } },
                    new Dictionary<string, string> { { "form_no", "UN25050047" }, { "ID", "9753" } },
                    new Dictionary<string, string> { { "form_no", "UN25050048" }, { "ID", "9754" } },
                    new Dictionary<string, string> { { "form_no", "UN25050049" }, { "ID", "9755" } },
                    new Dictionary<string, string> { { "form_no", "UN25050050" }, { "ID", "9756" } },
                    new Dictionary<string, string> { { "form_no", "UN25050051" }, { "ID", "9757" } },
                    new Dictionary<string, string> { { "form_no", "UN25050052" }, { "ID", "9758" } },
                    new Dictionary<string, string> { { "form_no", "UN25050053" }, { "ID", "9759" } },
                    new Dictionary<string, string> { { "form_no", "UN25050054" }, { "ID", "9760" } },
                    new Dictionary<string, string> { { "form_no", "UN25050055" }, { "ID", "9761" } },
                    new Dictionary<string, string> { { "form_no", "UN25050056" }, { "ID", "9762" } },
                    new Dictionary<string, string> { { "form_no", "UN25050057" }, { "ID", "9763" } },
                    new Dictionary<string, string> { { "form_no", "UN25050059" }, { "ID", "9765" } },
                    new Dictionary<string, string> { { "form_no", "UN25050061" }, { "ID", "9767" } },
                    new Dictionary<string, string> { { "form_no", "UN25050066" }, { "ID", "9771" } },
                    new Dictionary<string, string> { { "form_no", "UN25050068" }, { "ID", "9774" } },
                    new Dictionary<string, string> { { "form_no", "UN25050077" }, { "ID", "9783" } },
                    new Dictionary<string, string> { { "form_no", "UN25050078" }, { "ID", "9784" } },
                    new Dictionary<string, string> { { "form_no", "UN25050080" }, { "ID", "9786" } },
                    new Dictionary<string, string> { { "form_no", "UN25050081" }, { "ID", "9787" } },
                    new Dictionary<string, string> { { "form_no", "UN25050083" }, { "ID", "9789" } },
                    new Dictionary<string, string> { { "form_no", "UN25050097" }, { "ID", "9803" } },
                    new Dictionary<string, string> { { "form_no", "UN25050099" }, { "ID", "9805" } },
                    new Dictionary<string, string> { { "form_no", "UN25050100" }, { "ID", "9806" } },
                    new Dictionary<string, string> { { "form_no", "UN25050101" }, { "ID", "9807" } },
                    new Dictionary<string, string> { { "form_no", "UN25050102" }, { "ID", "9808" } },
                    new Dictionary<string, string> { { "form_no", "UN25050112" }, { "ID", "9818" } },
                    new Dictionary<string, string> { { "form_no", "UN25050113" }, { "ID", "9819" } },
                    new Dictionary<string, string> { { "form_no", "UN25050114" }, { "ID", "9820" } },
                    new Dictionary<string, string> { { "form_no", "UN25050115" }, { "ID", "9821" } },
                };
                #endregion
                foreach(var data in formList)
                {
                    Console.WriteLine($"Form No: {data["form_no"]}, ID: {data["ID"]}");
                    new BatchController().CreateBatchFile("M003", Convert.ToInt32(data["ID"]), "\\\\dbs1\\Nintex", "Batch 1\\Nintex", $"{data["form_no"]}.txt");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void Main(string[] args)
        {
            try
            {
                string F_Code = GetFunctionCode();
                Console.WriteLine(F_Code);


                if (F_Code == "0")
                {
                    //var siteURL = GetSiteURL();
                    var result = GenerateCode();

                    //WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Generate Code " + result + " items");
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Generate Code " + result);
                }
                else if(F_Code == "Update XML Subcon")
                {
                    string data = "8300214714;8300214721;8300214728;8300214730;8300214732;8300214738;8300214742;8300214837;8300214838;8300214840;8300214843;8300214844;8300214847;8300214848;8300214852;8300214853";
                    new SAPSubconController().Update_XML_Subcon(data);
                }
                else if (F_Code == "5")
                {
                    new SyncSharePointList().Sync("https://sp3.daikin.co.id:3473");
                }
                #region NON COMMERCIAL
                else if (F_Code == "9")
                {
                    //After get info success from SAP, continue to PO Release Process
                    new SAPController().ReadFeedbackPOCreate("2");
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read SAP Feedback PO Create");

                    //PO Data & Vendor Data Non Commercial then continue to DigiSign (F_Code == 14)
                    //Collect Vendor data first
                    new SAPController().ReadSAPVendorData("5");

                    //Inside this below logic will update vendor name each purchasing docs
                    new SAPController().ReadSAPPOData("4");
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read SAP PO & Vendor Data");
                }
                else if (F_Code == "14") //Non Comm DigiSign
                {
                    new SAPController().ProcessDigiSign("3"); //PO Data Print Out PDF
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully DigiSign Process PO Non Comm");
                }

                else if (F_Code == "8") //PO Non Comm MIRO
                {
                    new SAPController().ReadFeedbackMIRO("16");
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read SAP Feedback MIRO");
                }
                else if (F_Code == "17") //PO GR Data Non Commercial / MIGO GR
                {

                    //new SAPController().ReadSAPPOGR("13");
                    new SAPController().ReadSAPPOGR(13);
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read PO GR Data Non Commercials");
                }
                else if (F_Code == "18") //Read Feedback SAP PO Release 
                {
                    //(After accounting manager approve, workflow stop then nintex send release to sap)
                    //new SAPController().ReadFeedbackPORelease("17");
                    new SAPController().ReadFeedbackPORelease(17);
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read Feedback SAP PO Release");
                }
                else if (F_Code == "20")
                {
                    new POHeaderController().InsertVendorBankToSPList();
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Insert Vendor Bank to SP List");
                }
                else if(F_Code == "REPROCESS DIGISIGN")
                {
                    new SAPController().Reprocess_DigiSign();
                }
                #endregion

                #region COMMERCIAL SUBCON
                else if(F_Code == "6")
                {
                    // Read PO Subcon Vendor Data
                    new SAPController().ReadSAPVendorData("12");    // Folder ID = 34 for testing, 12 for production
                    WriteToFile(DateTime.Now.ToString("dd MM yyyy HH:mm:ss tt") + " - Successfully Read Commercial Subcon");

                    // Read PO Subcon Data
                    new SAPSubconController().ReadCommercialSubcon("10");   // Folder ID = 33 for testing, 10 for production
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read Commercial Subcon");

                }

                else if(F_Code == "7")
                {
                    // Save bulk SPList and trigger Get Attachment Workflow for the first time
                    new POSubconController().SaveBulkSPList();
                    WriteToFile(DateTime.Now.ToString("dd MM yyyy HH:mm:ss tt") + " - Successfully Save SP List Commercial Subcon");
                }

                else if(F_Code == "100")
                {
                    new POSubconController().BulkTriggerApprovalWorkflow();
                }

                else if(F_Code == "15")
                {
                    new SAPSubconController().SaveAttachmentPOSubcon();
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Save Attachment PO Subcon");
                }

                else if (F_Code == "16") //Subcon Feedback MIRO after Accounting Manager approve
                {
                    new JobSchedulersLogic.Controller.SAPSubconController().ReadFeedbackMIRO("6");      // Folder ID = 37 for testing, 6 for production
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read Feedback MIRO Subcon");
                }

                else if (F_Code == "13") //GR Data PO Subcon (MIGO), continue to Admin Service
                {
                    new JobSchedulersLogic.Controller.SAPSubconController().ReadCommercialSubconGR("11");      // Folder ID = 36 for testing, 11 for production
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read SAP Commercial Subcon GR");
                    //Task.Run(async () => { await Start_Approval_Workflow(); }).Wait();
                }

                else if (F_Code == "15")
                {
                    new SAPSubconController().SaveAttachmentPOSubcon();
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Save Attachment PO Subcon");
                }

                else if (F_Code == "16") //Subcon Feedback MIRO after Accounting Manager approve
                {
                    new JobSchedulersLogic.Controller.SAPSubconController().ReadFeedbackMIRO("6");      // Folder ID = 37 for testing, 6 for production
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Read Feedback MIRO Subcon");
                }
                #endregion

                else if (F_Code == "FIND FILE")
                {
                    string file_name = SAPPaymentVoucherController.GetFileName("1100029075", "DONE");
                    Console.WriteLine(file_name);
                    Console.WriteLine("DONE");
                    Console.ReadKey();
                    //WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - Successfully Payment Voucher Feedback Process");
                }

                else if(F_Code == "REGENERATE BATCH FILE")
                {
                    RegenerateBatchFile();
                }

                else if (F_Code == "30") //Payment Voucher Feedback
                {
                    SAPPaymentVoucherController.ReadAllLines();
                }

                else if (F_Code == "33") //Batch 1 Feedback 
                {
                    var count = 0;
                    var total = 0;
                    SAP2Controller ctrl = new SAP2Controller();
                    try
                    {
                        ctrl.ReadBatchFeedbacks(ref total, ref count);
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteToFile(ex.ToString());
                    }
                    finally
                    {
                        Utility.WriteToFile("Batch 1 - Successfully Read SAP Posting Feedbacks " + count + " of " + total + (total > 1 ? " files" : " file"));
                    }

                }
                else if (F_Code == "34") //Batch 2 Feedback
                {
                    SAP3Controller ctrl = new SAP3Controller();

                    var count = 0;
                    var total = 0;

                    try
                    {
                        ctrl.ReadBatchFeedbacks(ref total, ref count);
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteToFile(ex.ToString());
                    }
                    finally
                    {
                        Utility.WriteToFile("Batch 2 - Successfully Read SAP Feedbacks " + count + " of " + total + (total > 1 ? " files" : " file"));
                    }
                }
                else if (F_Code == "36") //PIB SAP Feedback
                {
                    try
                    {
                        new SAPPIBController().ReadFeedback_BM("22");
                        new SAPPIBController().ReadFeedback_Tax("23");
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteToFile("Failed to read PIB SAP Feedback " + ex.Message);

                    }
                }
                else if (F_Code == "37") // Tax Payment Feedback
                {
                    try
                    {
                        taxPaymentController.ReadFeedback(37);
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteToFile("Failed to read PIB SAP Feedback " + ex.Message);

                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - " + ex);
            }
            finally
            {
                //Console.ReadLine();
            }

        }

        public static List<AutoCodeBatch> GetListData()
        {
            dt = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                //db.cmd.CommandText = "usp_AutoCodeBatch_GetList"; //dev
                db.cmd.CommandText = "usp_NWC_AutoCodeBatch_GetList"; //prod
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                var list = Utility.ConvertDataTableToList<AutoCodeBatch>(dt);
                return list;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public static string GenerateCode()
        {
            try
            {
                string result = autoCodeController.GenerateCode();
                return result;
            }
            catch(Exception ex)
            {
                WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss") + " - " + ex.Message);
                throw;
            }
        }

        public static string GenerateCode(string SiteUrl)
        {
            var list = GetListData();
            var total = list.Count;
            var count = 0;
            foreach (var item in list)
            {
                var isError = false;
                var errorMessage = "";

                SPSite spSite = null;
                SPListItem spItem = null;

                var isTrans = true;
                try
                {
                    db.OpenConnection(ref conn, isTrans);
                    #region GenerateCode
                    db.cmd.CommandText = "usp_Utility_AutoCounter";
                    db.cmd.CommandType = CommandType.StoredProcedure;

                    db.cmd.Parameters.Clear();
                    db.AddInParameter(db.cmd, "FieldName", item.ColumnName);
                    db.AddInParameter(db.cmd, "TableName", item.TableName);
                    db.AddInParameter(db.cmd, "FieldCriteria", item.ColumnName);
                    db.AddInParameter(db.cmd, "ValueCriteria", item.Format);
                    db.AddInParameter(db.cmd, "LengthOfString", item.LengthOfString);
                    //db.AddOutParameter(db.cmd, "AutoCode", SqlDbType.VarChar);

                    reader = db.cmd.ExecuteReader();
                    dt = new DataTable();
                    dt.Load(reader);
                    db.CloseDataReader(reader);

                    string autoCode = Utility.ConvertDataTableToList<GeneratedCode>(dt)[0].AutoCode;
                    #endregion

                    #region Update AutoCodeBatch
                    db.cmd.CommandText = "usp_AutoCodeBatch_UpdateFlag";
                    db.cmd.CommandType = CommandType.StoredProcedure;

                    db.cmd.Parameters.Clear();
                    db.AddInParameter(db.cmd, "ID", item.ID);
                    db.AddInParameter(db.cmd, "Generated", 1);
                    db.AddInParameter(db.cmd, "SysMessage", "Generated");

                    db.cmd.ExecuteNonQuery();
                    #endregion

                    #region Update Item
                    db.cmd.CommandText = "usp_NWC_AutoCodeBatch_UpdateItem"; //prod
                    //db.cmd.CommandText = "usp_AutoCodeBatch_UpdateItem"; //dev
                    db.cmd.CommandType = CommandType.StoredProcedure;

                    db.cmd.Parameters.Clear();
                    db.AddInParameter(db.cmd, "TransID", item.TransID);
                    db.AddInParameter(db.cmd, "TableName", item.TableName);
                    db.AddInParameter(db.cmd, "DetailName", item.DetailName);
                    db.AddInParameter(db.cmd, "ColumnName", item.ColumnName);
                    db.AddInParameter(db.cmd, "AutoCode", autoCode);

                    db.cmd.ExecuteNonQuery();
                    #endregion

                    db.CloseConnection(ref conn, isTrans);


                    #region Update ListItem
                    SPSecurity.RunWithElevatedPrivileges(delegate () {
                        spSite = new SPSite(SiteUrl);
                        SPWeb spWeb = spSite.OpenWeb();
                        SPList spList = spWeb.Lists.TryGetList(item.ListName);

                        spWeb.AllowUnsafeUpdates = true;
                        spItem = spList.GetItemById(item.ItemID.Value);
                        spItem["Title"] = autoCode;
                        spItem["Request No"] = autoCode;
                        spItem["Approval Status"] = "Generated";
                        spItem["Approval Status ID"] = 3;
                        spItem["Workflow Status"] = "Approval";
                        spItem["Form Status"] = "Start";
                        spItem.Update();
                        spWeb.AllowUnsafeUpdates = false;
                    });
                    Console.WriteLine(autoCode);
                    #endregion

                    #region InsertHistoryLog
                    SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                    SPList listData = web.Lists[item.ListName];
                    web.AllowUnsafeUpdates = true;

                    SPListItem listItem = listData.GetItemById(item.ItemID.Value);

                    string CurrentLogin = listItem["Author"].ToString();
                    string CurrentLoginName = listItem["Requester_x0020_Name"].ToString();


                    HashSet<string> ModuleHL = new HashSet<string> { "M001", "M016", "M002", "M003", "M004", "M012" };

                    #region Untuk module selain Purchase Request
                    if (!ModuleHL.Contains(item.ModuleCode)) // Selain Module PR dan Claim Reimburse, karena untuk module PR dan modul2 non comm yg lain insert history log ada di web service save update
                    {
                        try
                        {
                            db.OpenConnection(ref conn);
                            db.cmd.CommandText = "[dbo].[usp_NWC_insertHistoryLog]";
                            db.cmd.CommandType = CommandType.StoredProcedure;
                            db.cmd.Parameters.Clear();

                            db.AddInParameter(db.cmd, "listName", item.ListName);
                            db.AddInParameter(db.cmd, "listItemID", item.ItemID.Value);
                            db.AddInParameter(db.cmd, "action", 1);
                            db.AddInParameter(db.cmd, "currentLogin", CurrentLogin);
                            db.AddInParameter(db.cmd, "currentLoginName", CurrentLoginName);
                            db.AddInParameter(db.cmd, "currentLayer", "0");

                            db.cmd.ExecuteNonQuery();
                            db.CloseConnection(ref conn);
                        }

                        catch (Exception ex)
                        {
                            db.CloseConnection(ref conn);
                            throw ex;
                        }
                    }
                    #endregion
                    #endregion

                    #region Start Workflow
                    StartWorkflowAfterGenerateCode(item.ModuleCode, (int)item.ItemID, (int)item.TransID, item.ListName, item.NAC_Workflow_ID);
                    #endregion


                    count++;
                }
                catch (Exception ex)
                {
                    isTrans = false;
                    WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss") + " - " + ex.Message);
                    WriteToFile("   " + SiteUrl + " - " + item.ListName + " - " + item.ItemID.Value);
                    WriteToFile("   " + item.TableName + " - " + item.DetailName + " - " + item.TransID);

                    isError = true;
                    errorMessage = ex.ToString();
                }
                finally
                {
                    db.CloseConnection(ref conn, isTrans);
                }

                if (isError)
                {
                    isTrans = true;
                    db.OpenConnection(ref conn, isTrans);
                    try
                    {
                        #region Update AutoCodeBatch if error
                        db.cmd.CommandText = "usp_AutoCodeBatch_UpdateFlag";
                        db.cmd.CommandType = CommandType.StoredProcedure;

                        db.cmd.Parameters.Clear();
                        db.AddInParameter(db.cmd, "ID", item.ID);
                        db.AddInParameter(db.cmd, "Generated", 2);
                        db.AddInParameter(db.cmd, "SysMessage", errorMessage);

                        db.cmd.ExecuteNonQuery();
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        isTrans = false;
                        WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss tt") + " - " + ex.Message);
                    }
                    finally
                    {
                        db.CloseConnection(ref conn, isTrans);
                    }
                }
                else
                {
                    #region Start Workflow
                    StartData startData = new StartData();
                    startData.se_headerid = (int)item.ItemID;
                    startData.se_tablename = item.TableName;

                    NWCParamModel nwcParamModel = new NWCParamModel();
                    nwcParamModel.startData = startData;

                    NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                    nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances?token=AMdaBAo6P3AEmS0pJ9ZAqw8l2Ieq3OjSMhTs8g0FJfYE6Vi8ztkqTyrsWQD1VERi9ycmUz";
                    nwc.param = nwcParamModel;
                    #endregion
                }

            }

            return count + " of " + total;
        }

        //public static string 

        public static void StartWorkflowAfterGenerateCode(string Module_Code, int Item_ID, int Transaction_ID, string List_Name, string Workflow_ID)
        {
            if (Module_Code == "M016") //Purchase Request
            {
                Task.Run(async () =>
                {
                    await ntxManager.NonCommercial_StartWorkflow_V2(Item_ID, Transaction_ID, Module_Code, List_Name);
                }).Wait();
            }
            else if (Module_Code == "M025") //PIB
            {
                Task.Run(async () =>
                {
                    await ntxManager.Commercial_StartWorkflow(Item_ID, Transaction_ID, Module_Code, Workflow_ID);
                }).Wait();
            }
            else //Claim Reimbursement
            {
                Task.Run(async () =>
                {
                    await ntxManager.ClaimReimbursement_StartWorkflow(Item_ID, Module_Code);
                }).Wait();
            }
        }


        public static void WriteToFile(string Message)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\SchedulerLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";
            if (!File.Exists(filepath))
            {
                using (StreamWriter sw = File.CreateText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
            else
            {
                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
        }

    }
}
