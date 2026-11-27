using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class POSubconController
    {
        DataTable dt = new DataTable();
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        NintexCloudManager nintexCloudManager = new NintexCloudManager();
        private readonly string NACBaseURL = "https://au.nintex.io";
        private readonly string Approval_workflowURL = "/workflows/v1/designs/a7ac3e92-528c-43ce-b9bd-4ad9ce32e378/instances";
        private readonly string GetAttachment_workflowURL = "/workflows/v1/designs/91ad22e2-f7bc-4853-864f-0720a2b7eb19/instances";

        public string GetToken_DaikinNAC()
        {
            try
            {
                string url = "https://au.nintex.io/authentication/v1/token";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpClient client = new HttpClient();


                var requestBody = new
                {
                    client_id = "dcc05cd6-10d7-4af1-8b68-0f0ac7dd77f5",
                    client_secret = "sLQKQtRSsNtRUsLROI2HtTsQLtTsO2GsPOJK2HsRRtWsQtPsMLItTRsNRtVsFRtTsNtUsFMOtUsOFtRsQRJFtTUsPtUsItRsOtSVsO2N",
                    grant_type = "client_credentials"
                };

                var jsonBody = new JavaScriptSerializer().Serialize(requestBody);
                var HttpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var response = client.PostAsync(url, HttpContent).Result;
                var responseJson = response.Content.ReadAsStringAsync().Result;
                var responseObject = new JavaScriptSerializer().Deserialize<dynamic>(responseJson);
                string accessToken = responseObject["access_token"];


                return accessToken;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task Trigger_Workflow(NintexWorkflowCloud nwcModel, string WorkflowType)
        {
            try
            {
                string workflowURL = WorkflowType.ToUpper() == "APPROVAL" ? Approval_workflowURL : GetAttachment_workflowURL;
                string token = GetToken_DaikinNAC();
                string requestBody = serializer.Serialize(nwcModel.param);
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(nwcModel.url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, workflowURL);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Result: {result}");
                    string message = !string.IsNullOrEmpty(result.Trim()) ? "OK" : "Empty response from Nintex API!";
                    int statusCode = !string.IsNullOrEmpty(result.Trim()) ? 1 : -1;
                    nintexCloudManager.StartNAC_InsertLog("M019", nwcModel.param.startData.se_itemid, 0, result, message, statusCode);
                }
            }
            catch(Exception ex)
            {
                nintexCloudManager.StartNAC_InsertLog("M019", nwcModel.param.startData.se_itemid, 0, "", ex.Message, -1);
            }
        }

        public void CallWorkflow_GetAttachment(int item_id, string po_number)
        {
            NintexWorkflowCloud nwc = new NintexWorkflowCloud();
            nwc.param = new NWCParamModel();
            nwc.param.startData = new StartData();
            nwc.param.startData.se_itemid = item_id;
            nwc.param.startData.se_ponumber = po_number;
            nwc.url = NACBaseURL;
            Task.Run(async () =>
            {
                await Trigger_Workflow(nwc, "Attachment");
            }).Wait();
        }

        public void CallWorkflow_Approval(string form_no)
        {
            int item_id = POSubconHeader_GetItemID(form_no);
            NintexWorkflowCloud nwc = new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_itemid = item_id,
                        se_modulecode = "M019"
                    }
                },
                url = NACBaseURL
            };
            Task.Run(async () =>
            {
                await Trigger_Workflow(nwc, "Approval");
            }).Wait();

        }

        public List<VendorSubconModel> ListVendor(int PageIndex, string Keywords, out int RecordCount)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialVendorData_PopListData";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "PageIndex", PageIndex);
                db.AddInParameter(db.cmd, "Keywords", Keywords);
                db.AddOutParameter(db.cmd, "@RecordCount", SqlDbType.Int);
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                RecordCount = Convert.ToInt32(db.cmd.Parameters["@RecordCount"].Value);

                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<VendorSubconModel>(dt);

            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<BulkTriggerWorkflowModel> GetListPendingTriggerWorkflow()
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POSubcon_GetPendingTriggerApproval";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<BulkTriggerWorkflowModel>(dt);
            }
            catch(Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<POSubconModel> ListPendingData()
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialPOSubconHeader_ListPending";
                //db.cmd.CommandText = "[usp_SAPCommercialPOSubconHeader_TestData_ListPending]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<POSubconModel>(dt);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public bool IsThereWorkflowRunning(int ListItemId)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POSubconHeader_CheckRunningWorkflow";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "ListItemId", ListItemId);

                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                foreach (DataRow row in dt.Rows)
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void UpdateNeedSyncToZero(string Vendor_Code, string Partner_Bank_ID, int Item_ID)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.[usp_SAPCommercialVendorBankData_UpdateSync]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Vendor_Code", Vendor_Code);
                db.AddInParameter(db.cmd, "Partner_Bank_ID", Partner_Bank_ID);
                db.AddInParameter(db.cmd, "Item_ID", Item_ID);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public void SyncUpdateVendorBankSubcon()
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.[usp_SAPCommercialVendorBankData_PendingSync]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                foreach (DataRow row in dt.Rows)
                {
                    SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                    SPList list = web.Lists["Master Vendor Subcon"];
                    web.AllowUnsafeUpdates = true;
                    int ListItemId = Utility.GetIntValue(row, "Item_ID");
                    try
                    {
                        SPListItem item;

                        if (ListItemId == 0)
                        {
                            item = list.Items.Add();
                        }
                        else
                        {
                            item = list.GetItemById(ListItemId);
                        }
                        item["Title"] = Utility.GetStringValue(row, "Vendor_Name");
                        item["Code"] = Utility.GetStringValue(row, "Vendor_Code");
                        item["Vendor_x0020_PIC"] = Utility.GetStringValue(row, "Vendor_PIC");
                        item["Bank_x0020_Key_x0020_ID"] = Utility.GetStringValue(row, "Bank_Key");
                        item["Bank_x0020_Key_x0020_Name"] = Utility.GetStringValue(row, "Bank_Key_Name");
                        item["Bank_x0020_Account"] = Utility.GetStringValue(row, "Bank_Account");
                        item["Partner_x0020_Bank_x0020_ID"] = Utility.GetStringValue(row, "Partner_Bank_ID");
                        item["Account_x0020_Holder"] = Utility.GetStringValue(row, "Account_Holder");
                        item.Update();

                        UpdateNeedSyncToZero(Utility.GetStringValue(row, "Vendor_Code"), Utility.GetStringValue(row, "Partner_Bank_ID"), item.ID);
                    }
                    catch (Exception ex)
                    {
                        db.CloseConnection(ref conn);
                        throw ex;
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }

            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public int UpdateXML_List_New(string xml, int itemID, bool isNew)
        {
            string siteURL = isNew ? Utility.SpSiteUrl : Utility.OldSpSiteUrl;
            string listName = isNew ? "PO Subcon" : "Commercials";
            SPWeb web = new SPSite(siteURL).OpenWeb();
            SPList list = web.Lists[listName];
            web.AllowUnsafeUpdates = true;
            try
            {
                SPListItem item;
                item = list.GetItemById(itemID);
                item["Notify"] = "X";
                if (!isNew)
                {
                    item["Status"] = IsThereWorkflowRunning(itemID) ? "Already Running" : "1";
                }
                item["Lap"] = 0;
                item["Allow Edit"] = "0";
                item["Approval Type"] = "2"; //Admin Service (Show Mandatory& Optional Attachment)
                item["Details"] = xml;
                item.Update();
                Console.WriteLine("Succes update SPList column");
                return item.ID;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
            finally
            {
                web.AllowUnsafeUpdates = false;
            }
        }

        //TriggerWorkflow and notif to Admin Service to submit documents
        public int UpdateXML_List(string xml, int ListItemId)
        {
            SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
            SPList list = web.Lists["PO Subcon"];
            web.AllowUnsafeUpdates = true;
            try
            {
                SPListItem item;
                item = list.GetItemById(ListItemId);
                item["Notify"] = "X";
                //item["Status"] = IsThereWorkflowRunning(ListItemId) ? "Already Running" : "1";
                item["Lap"] = 1;
                item["Allow Edit"] = "0";
                item["Approval Type"] = "2"; //Admin Service (Show Mandatory& Optional Attachment)
                item["Details"] = xml;
                item.Update();
                Console.WriteLine("Succes update SPList column");
                return item.ID;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
            finally
            {
                web.AllowUnsafeUpdates = false;
            }
        }

        public int UpdateXML_List_Fixing(string xml, int ListItemId)
        {
            SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
            SPList list = web.Lists["Commercials"];
            web.AllowUnsafeUpdates = true;
            try
            {
                SPListItem item;

                item = list.GetItemById(ListItemId);
                item["Details"] = xml;
                item.Update();

                return item.ID;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                web.AllowUnsafeUpdates = false;
            }
        }

        public int POSubconHeader_GetItemID(string form_no)
        {
            Console.WriteLine($"Get Item ID of POSubconHeader with Form_No = {form_no}");
            string connString = Utility.GetSqlConnection();
            using(SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using(SqlCommand command = new SqlCommand("usp_SAPCommercialPOSubconHeader_GetItemId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Purchasing_Document", form_no);
                    int Item_ID = Convert.ToInt32(command.ExecuteScalar());
                    Console.WriteLine($"Item ID = {Item_ID}");
                    return Item_ID;
                }
            }
        }

        public void Resume_Commercial_Workflow(string form_no)
        {
            int Item_ID = POSubconHeader_GetItemID(form_no);
            NintexWorkflowCloud nwc = new NintexWorkflowCloud();
            nwc.param = new NWCParamModel();
            nwc.param.startData = new StartData();
            nwc.param.startData.se_itemid = Item_ID;
            nwc.param.startData.se_modulecode = "M019";
            nwc.url = NACBaseURL;
            Task.Run(async () =>
            {
                await Trigger_Workflow(nwc, "Approval");
            }).Wait();
        }

        public async Task Resume_Approval_Workflow(string form_no)
        {
            try
            {
                int item_id = 0;
                Console.WriteLine($"Get item ID based on {form_no}");
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "[usp_SAPCommercialPOSubconHeader_GetItemId]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", form_no);
                item_id = Convert.ToInt32(db.cmd.ExecuteScalar());
                db.CloseConnection(ref conn);
                Console.WriteLine($"item_id = {item_id}");
                System.Threading.Thread.Sleep(2000);

                Console.WriteLine("Begin retriggering stopped approval workflow");
                NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                nwc.param = new NWCParamModel();
                nwc.param.startData = new StartData();
                nwc.param.startData.se_itemid = item_id;
                nwc.param.startData.se_modulecode = "M026";
                nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/2be57d03-f75d-43c4-86f0-5ca07b20e97d/instances?token=98Ot7bTkwv2Rrzwk0SYe3iWU5kpKL2MXuNnKfwVC0CbICCCs8V3UnX5R7RFEoItRNpJ8jp";

                string sBody = new JavaScriptSerializer().Serialize(nwc.param);
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(nwc.url);

                client.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json")); //ACCEPT Header

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);

                request.Content = new StringContent(sBody, Encoding.UTF8, "application/json");

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    //return result; //instance guid
                }
                Console.WriteLine("Trigger Workflow Success");
                System.Threading.Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                Console.Write(ex.Message);
                System.Threading.Thread.Sleep(1000);
            }
        }


        public void ResumeApproval8443(int Item_ID, string Allow_Edit, string Notify)
        {
            try
            {
                SPWeb web = new SPSite(Utility.OldSpSiteUrl).OpenWeb();
                SPList list = web.Lists["Commercials"];
                web.AllowUnsafeUpdates = true;
                SPListItem item;
                if (Item_ID > 0)
                {
                    item = list.GetItemById(Item_ID);
                    item["Status"] = "1";
                    item["Allow Edit"] = Allow_Edit;
                    item["Notify"] = Notify;
                    if (Notify == "2") //Notif PO Release
                    {
                        item["Released"] = true;
                    }
                    item["Approval Type"] = "x"; //Admin Service Team submit document. Jika 1 tidak muncul
                    item.Update();
                    web.AllowUnsafeUpdates = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int SaveSPList_3473(string SiteUrl, POSubconModel h, string xml)
        {
            try
            {
                Console.WriteLine("Begin inserting data to 3473 SharePoint site...");
                SPWeb web = new SPSite(SiteUrl).OpenWeb();
                SPList list = web.Lists["PO Subcon"];
                web.AllowUnsafeUpdates = true;
                SPListItem item;
                item = list.Items.Add();
                item["Title"] = h.Form_No;
                item["Date Process"] = DateTime.Now;
                item["Requester Name"] = h.Requester_Name;
                item["Requester Email"] = h.Requester_Email;
                item["Requester Account"] = h.Requester_Account;
                item["Requester Branch"] = h.Requester_Branch;
                item["Vendor Number"] = h.Vendor_Number;
                item["Vendor Name"] = h.Vendor_Name;
                item["Vendor Account Number"] = h.Account_Number;
                item["Vendor Account Name"] = h.Bank_Account_Name;
                item["Vendor Bank"] = h.Bank_Key_Name;
                item["Document Date"] = h.Document_Date;
                item["Tax Invoice No"] = h.Tax_Invoice_No;
                item["Nintex No"] = h.Form_No;
                item["PO Number Sales Force"] = h.PO_Number_Sales_Force;
                item["Remarks1"] = h.Remarks1;
                item["Remarks2"] = h.Remarks2;
                item["Remarks3"] = h.Remarks3;
                item["Remarks4"] = h.Remarks4;
                item["Details"] = xml;
                item["Status"] = "Submitted";
                item["Allow Edit"] = "1";
                item["Current Layer"] = 0;
                item["Grand Total"] = h.Grand_Total;
                item["Approval Type"] = "1"; //for PO Subcon Requestor
                item["Notify"] = "3"; //Info to Admin Service Team that PO Subcon has been generated
                item["SVO No"] = h.SVO_No;
                item["Purch Group"] = h.Purchasing_Group;
                item["Subcon Category"] = h.Subcon_Category_Name;
                if (h.ID > 0) item["Transaction ID"] = h.ID;
                item.Update();
                int ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;
                Console.WriteLine($"Insert Data success");
                return ListItemId;
            }
            catch(Exception e)
            {
                Console.WriteLine($"Error updating/inserting data to SharePoint List : {e.Message}\n");
                throw e;
            }
        }

        public int SaveSPList_8443(string SiteUrl, POSubconModel h, string xml, string xml_rs_atc_mandatory, string xml_rs_atc_optional)
        {
            Console.WriteLine("Begin inserting data to 8443 SharePoint site");
            SPWeb web = new SPSite(SiteUrl).OpenWeb();
            SPList list = web.Lists["Commercials"];
            web.AllowUnsafeUpdates = true;
            SPListItem item;
            item = list.Items.Add();
            item["Title"] = h.Form_No;
            item["Date Process"] = DateTime.Now;
            item["Requester Name"] = h.Requester_Name;
            item["Requester Email"] = h.Requester_Email;
            item["Requester Account"] = h.Requester_Account;
            item["Requester Branch"] = h.Requester_Branch;
            item["Vendor Number"] = h.Vendor_Number;
            item["Vendor Name"] = h.Vendor_Name;
            item["Vendor Account Number"] = h.Account_Number;
            item["Vendor Account Name"] = h.Bank_Account_Name;
            item["Vendor Bank"] = h.Bank_Key_Name;
            item["Document Date"] = h.Document_Date;
            item["Form Type"] = "SUBCON";
            item["Nintex No"] = h.Form_No;
            item["Details"] = xml;
            item["Mandatory Attachment"] = xml_rs_atc_mandatory;
            item["Detail Attachments"] = xml_rs_atc_optional;
            item["Status"] = "Draft";
            item["Allow Edit"] = "1";
            item["Current Layer"] = 0;
            item["Grand Total"] = h.Grand_Total;
            item["Approval Type"] = "1"; //for PO Subcon Requestor
            item["Notify"] = "3"; //Info to Admin Service Team that PO Subcon has been generated
            item["SVO No"] = h.SVO_No;
            item["Purch Group"] = h.Purchasing_Group;
            item["Subcon Category"] = h.Subcon_Category_Name;
            if (h.ID > 0) item["Transaction ID"] = h.ID;
            item.Update();
            int ListItemId = item.ID;
            web.AllowUnsafeUpdates = false;
            Console.WriteLine("Insert data success");
            return ListItemId;
        }

        public int SaveSPList(string SiteUrl, POSubconModel h, string xml)
        {
            try
            {
                int ListItemId = 0;
                SPWeb web = new SPSite(SiteUrl).OpenWeb();
                SPList list = web.Lists["PO Subcon"];
                //SPList list = web.Lists["PO Subcon Sales Force"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                if (ListItemId == 0)
                {
                    Console.WriteLine("Begin Inserting data to SharePoint list PO Subcon");
                    item = list.Items.Add();
                    item["Title"] = h.Form_No;
                    item["Date Process"] = DateTime.Now;
                    item["Requester Name"] = h.Requester_Name;
                    item["Requester Email"] = h.Requester_Email;
                    item["Requester Account"] = h.Requester_Account;
                    item["Requester Branch"] = h.Requester_Branch;
                    item["Vendor Number"] = h.Vendor_Number;
                    item["Vendor Name"] = h.Vendor_Name;
                    item["Vendor Account Number"] = h.Account_Number;
                    item["Vendor Account Name"] = h.Bank_Account_Name;
                    item["Vendor Bank"] = h.Bank_Key_Name;
                    item["Document Date"] = h.Document_Date;
                    item["Tax Invoice No"] = h.Tax_Invoice_No;
                    //item["Form Type"] = "SUBCON";
                    item["Nintex No"] = h.Form_No;
                    item["PO Number Sales Force"] = h.PO_Number_Sales_Force;
                    item["Remarks1"] = h.Remarks1;
                    item["Remarks2"] = h.Remarks2;
                    item["Remarks3"] = h.Remarks3;
                    item["Remarks4"] = h.Remarks4;

                    item["Details"] = xml;
                    //item["Mandatory Attachment"] = xml_rs_atc_mandatory;
                    //item["Detail Attachments"] = xml_rs_atc_optional;

                    item["Status"] = "Submitted";
                    item["Allow Edit"] = "1";
                    item["Current Layer"] = 0;
                    item["Grand Total"] = h.Grand_Total;
                    item["Approval Type"] = "1"; //for PO Subcon Requestor
                    item["Notify"] = "3"; //Info to Admin Service Team that PO Subcon has been generated
                    item["SVO No"] = h.SVO_No;

                    item["Purch Group"] = h.Purchasing_Group;
                    item["Subcon Category"] = h.Subcon_Category_Name;

                    if (h.ID > 0) item["Transaction ID"] = h.ID;
                }
                else
                {
                    Console.WriteLine("Begin Updating data to SharePoint list PO Subcon");
                    item = list.GetItemById(ListItemId);
                    item["Transaction ID"] = h.ID;
                    item["Details"] = xml;
                    item["Status"] = "";
                    item["Notify"] = "0"; //Sending EMail to Requestor after submit
                    item["Grand Total"] = h.Grand_Total;
                    item["Document Date"] = h.Document_Date;
                }
                item.Update();
                ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;

                Console.WriteLine("Success updating/inserting data to SharePoint List");
                return ListItemId;

            }
            catch (Exception e)
            {
                Console.WriteLine($"Error updating/inserting data to SharePoint List : {e.Message}\n");
                Thread.Sleep(5000);
                throw e;
            }


        }

        public List<POSubconAttachmentModel> listAttachmentType(string mandatory, int subcon_category_id)
        {
            try
            {
                DataTable dtx = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "[dbo].[usp_MasterDocumentSubcon_List]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Mandatory", mandatory);
                db.AddInParameter(db.cmd, "Subcon_Category_ID", subcon_category_id);
                reader = db.cmd.ExecuteReader();
                dtx.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<POSubconAttachmentModel>(dtx);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public string GenerateXML_RS_AttachmentMandatory(List<POSubconAttachmentModel> idList)
        {
            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
            int seq = 1;
            foreach (POSubconAttachmentModel data in idList)
            {
                xml += "<Item><m_description type=\"System.String\">" + data.Title + "</m_description>";
                xml += "<m_atc type=\"System.String\" ></m_atc>";
                xml += "</Item>";
                seq++;
            }

            xml += "</Items></RepeaterData>";

            return xml;
        }

        public string GenerateXML_RS_AttachmentOptional(List<POSubconAttachmentModel> idList)
        {
            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
            int seq = 1;
            foreach (POSubconAttachmentModel data in idList)
            {
                xml += "<Item><d_description type=\"System.String\">" + data.Title + "</d_description>";
                xml += "<d_atc type=\"System.String\" ></d_atc>";
                xml += "</Item>";
                seq++;
            }

            xml += "</Items></RepeaterData>";

            return xml;
        }

        public string GenerateXML_RS(List<POSubconDetailModel> idList, bool IsNew)
        {
            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
            int seq = 1;
            if (IsNew)
            {
                foreach (POSubconDetailModel data in idList)
                {

                    xml += "<Item><no type=\"System.String\">" + seq.ToString() + "</no>";
                    xml += "<item_code type=\"System.String\" >" + data.Item_Code + "</item_code>";
                    xml += "<item_text type=\"System.String\" >" + SecurityElement.Escape(data.Item_Text) + "</item_text>";
                    xml += "<delivery_date type=\"System.DateTime\">" + data.Delivery_Date + "</delivery_date>";
                    xml += "<uom type=\"System.String\">" + data.UoM + "</uom>";
                    xml += "<material_code type=\"System.String\">" + data.Material_Code + "</material_code>";
                    xml += "<po_qty type=\"System.Double\" >" + data.PO_Qty.ToString() + "</po_qty>";
                    xml += "<wht_amount type=\"System.Double\" >0</wht_amount>";
                    xml += "<base_amount type=\"System.Double\">" + data.Base_Amount.ToString() + "</base_amount>";
                    xml += "<net_price type=\"System.Double\">" + data.Net_Price.ToString() + "</net_price>";
                    xml += "<ddl_VAT type=\"System.String\">" + data.DDL_VAT + "</ddl_VAT>";
                    xml += "<vat_amount type=\"System.String\">" + data.VAT_Amount.ToString() + "</vat_amount>";
                    xml += "<vat type=\"System.String\">" + data.VAT_Amount.ToString() + "</vat>";
                    xml += "</Item>";
                    seq++;
                }
            }
            else
            {

                foreach (POSubconDetailModel data in idList)
                {

                    xml += "<Item><no type=\"System.String\">" + seq.ToString() + "</no>";
                    xml += "<item_code type=\"System.String\" >" + data.Item_Code + "</item_code>";
                    xml += "<item_text type=\"System.String\" >" + SecurityElement.Escape(data.Item_Text) + "</item_text>";
                    xml += "<delivery_date type=\"System.DateTime\">" + data.Delivery_Date + "</delivery_date>";
                    xml += "<uom type=\"System.String\">" + data.UoM + "</uom>";
                    xml += "<material_code type=\"System.String\">" + data.Material_Code + "</material_code>";
                    xml += "<po_qty type=\"System.Double\" >" + data.PO_Qty.ToString() + "</po_qty>";

                    xml += "<ddl_WHT type=\"System.String\">" + data.DDL_WHT + "</ddl_WHT>";
                    xml += "<WHT_Amount type=\"System.Double\">" + data.WHT_Amount.ToString() + "</WHT_Amount>";
                    xml += "<wht_percent type=\"System.String\">" + data.WHT_Percent + "</wht_percent>";
                    xml += "<WHT_Description type=\"System.String\">" + SecurityElement.Escape(data.WHT_Description) + "</WHT_Description>";


                    xml += "<base_amount type=\"System.Double\">" + data.Base_Amount.ToString() + "</base_amount>";
                    xml += "<net_price type=\"System.Double\">" + data.Net_Price.ToString() + "</net_price>";
                    xml += "<ddl_VAT type=\"System.String\">" + data.DDL_VAT + "</ddl_VAT>";
                    xml += "<vat_percentage type=\"System.String\">" + data.VAT_Percentage + "</vat_percentage>";
                    xml += "<vat_code type=\"System.String\">" + data.VAT_Code + "</vat_code>";
                    xml += "<vat_id type=\"System.Int32\">" + data.VAT_ID.ToString() + "</vat_id>";
                    xml += "<vat_amount type=\"System.String\">" + data.VAT_Amount.ToString() + "</vat_amount>";
                    xml += "<cv_SuperNetAmount type=\"System.Double\">" + data.Net_Price.ToString() + "</cv_SuperNetAmount>";

                    xml += "</Item>";
                    seq++;
                }

            }

            xml += "</Items></RepeaterData>";

            return xml;
        }

        public void GetAllNintexNeedsUpdateWHT()
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POSubconDetail_ListNoWHTAmount";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                foreach (DataRow row in dt.Rows)
                {
                    string pd = Utility.GetStringValue(row, "Form_No");
                    int Item_ID = Utility.GetIntValue(row, "Item_ID");
                    List<POSubconDetailModel> listDetail = new POSubconController().listDetailByNintexNo(pd);
                    Console.WriteLine(pd);

                    string xmlDetails = FixingXMLRS(listDetail);
                    UpdateXML_List_Fixing(xmlDetails, Item_ID);

                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public string FixingXMLRS(List<POSubconDetailModel> idList)
        {
            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
            int seq = 1;
            foreach (POSubconDetailModel data in idList)
            {

                xml += "<Item><no type=\"System.String\">" + seq.ToString() + "</no>";
                xml += "<item_code type=\"System.String\" >" + data.Item_Code + "</item_code>";
                xml += "<item_text type=\"System.String\" >" + SecurityElement.Escape(data.Item_Text).Replace("&nbsp;", "") + "</item_text>";
                xml += "<delivery_date type=\"System.DateTime\">" + data.Delivery_Date + "</delivery_date>";
                xml += "<uom type=\"System.String\">" + data.UoM + "</uom>";
                xml += "<material_code type=\"System.String\">" + data.Material_Code + "</material_code>";
                xml += "<po_qty type=\"System.Int32\" >" + data.PO_Qty.ToString() + "</po_qty>";
                xml += "<wht_amount type=\"System.Double\" >0</wht_amount>";
                xml += "<base_amount type=\"System.Double\">" + data.Base_Amount.ToString() + "</base_amount>";
                xml += "<net_price type=\"System.Double\">" + data.Net_Price.ToString() + "</net_price>";
                xml += "<ddl_VAT type=\"System.String\">" + data.DDL_VAT + "</ddl_VAT>";
                xml += "<vat_percentage type=\"System.String\">" + data.VAT_Percentage + "</vat_percentage>";
                xml += "<vat_code type=\"System.String\">" + data.VAT_Code + "</vat_code>";
                xml += "<vat_id type=\"System.Int32\">" + data.VAT_ID.ToString() + "</vat_id>";
                xml += "<vat_amount type=\"System.String\">" + data.VAT_Amount.ToString() + "</vat_amount>";


                xml += "<ddl_WHT type=\"System.String\">" + data.DDL_WHT + "</ddl_WHT>";
                xml += "<WHT_Amount type=\"System.Double\">" + data.WHT_Amount.ToString() + "</WHT_Amount>";
                xml += "<WHT_Percent type=\"System.String\">" + data.WHT_Percent + "</WHT_Percent>";
                xml += "<WHT_Description type=\"System.String\">" + data.WHT_Description + "</WHT_Description>";

                xml += "<cv_SuperNetAmount type=\"System.Double\">" + data.Net_Price.ToString() + "</cv_SuperNetAmount>";


                xml += "</Item>";
                seq++;
            }

            xml += "</Items></RepeaterData>";

            return xml;
        }

        public List<POSubconDetailModel> listDetailByNintexNo(string Nintex_No)
        {
            //usp_POSubconDetail_ListByNintexNo
            db.OpenConnection(ref conn);
            db.cmd.CommandText = "usp_POSubconDetail_ListByNintexNo";
            //db.cmd.CommandText = "SAP.usp_POSubconDetail_ListByNintexNo";
            db.cmd.CommandType = CommandType.StoredProcedure;
            db.cmd.Parameters.Clear();
            db.AddInParameter(db.cmd, "Nintex_No", Nintex_No);
            reader = db.cmd.ExecuteReader();
            dt = new DataTable();
            dt.Load(reader);
            db.CloseDataReader(reader);
            db.CloseConnection(ref conn);
            return Utility.ConvertDataTableToList<POSubconDetailModel>(dt);
        }

        public List<string> GetBranchCurrentLogin(string CurrentLogin)
        {
            List<string> listBranch = new List<string>();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_MasterPOSubconCreator_GetBranchByCurrentLogin";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "CurrentLogin", CurrentLogin);
                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);

                db.CloseConnection(ref conn);
                foreach (DataRow row in dt.Rows)
                {
                    listBranch.Add(Utility.GetStringValue(row, "Branch_Name"));
                }
                return listBranch;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public int GetItemId(string pd)
        {
            try
            {
                DataTable dtx = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialPOSubconHeader_GetItemId";
                //db.cmd.CommandText = "SAP.usp_SAPCommercialPOSubconHeader_GetItemId";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Purchasing_Document", pd);
                reader = db.cmd.ExecuteReader();
                dtx.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                int ListItemId = 0;
                foreach (DataRow r in dtx.Rows)
                {
                    ListItemId = Utility.GetIntValue(r, "Item_ID");
                }
                return ListItemId;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }

        }
        
        public void POSubcon_UpdateNACGuid(string Form_No, string NAC_Guid)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POSubconHeader_UpdateNACGuid";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Form_No", Form_No);
                db.AddInParameter(db.cmd, "NAC_Guid", NAC_Guid);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch(Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void UpdateTriggerApprovalStatus(string Form_No)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "UPDATE POSubconHeader SET Trigger_Approval_Status = @status WHERE Form_No = @Form_No";
                db.cmd.CommandType = CommandType.Text;
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@status", "OK");
                db.cmd.Parameters.AddWithValue("@Form_no", Form_No);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch(Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void BulkTriggerApprovalWorkflow()
        {
            try
            {
                var listData = GetListPendingTriggerWorkflow();
                foreach(var data in listData)
                {
                    Console.WriteLine(data.Form_No);
                    CallWorkflow_Approval(data.Form_No);
                    //UpdateTriggerApprovalStatus(data.Form_No);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveBulkSPList()
        {
            try
            {
                List<POSubconModel> list = ListPendingData();
                foreach (POSubconModel data in list)
                {
                    Console.WriteLine(data.Form_No);
                    List<POSubconDetailModel> listDetail = listDetailByNintexNo(data.Purchasing_Document);
                    if (data.Form_No.StartsWith("300"))   // Insert to 8443 site
                    {
                        // Process data to 8443
                        Console.WriteLine("Data lama, masuk ke 8443");
                        POSubcon_ProcessTo8443(data, listDetail);
                    }
                    else
                    {
                        // Process data to 3473 and Nintex Automation Cloud
                        Console.WriteLine("Data baru, masuk ke 3473");
                        POSubcon_ProcessTo3473(data, listDetail);
                    }
                }

            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void POSubcon_ProcessTo3473(POSubconModel headerData, List<POSubconDetailModel> detailsData)
        {
            string xml_RS = GenerateXML_RS(detailsData, true);
            int Item_ID = SaveSPList_3473(Utility.SpSiteUrl, headerData, xml_RS);
            POSubconHeader_UpdateItemID(headerData.Purchasing_Document, Item_ID);
            //CallWorkflow_GetAttachment(Item_ID, headerData.Purchasing_Document);
            //new SAPSubconController().SaveAttachmentPOSubcon(headerData.Form_No, Item_ID);
        }

        public void POSubcon_ProcessTo8443(POSubconModel headerData, List<POSubconDetailModel> detailsData)
        {
            string xml_RS = GenerateXML_RS(detailsData, true);
            string xml_RS_Atc_Mandatory = GenerateXML_RS_AttachmentMandatory(listAttachmentType("1", headerData.Subcon_Category_ID));
            string xml_RS_Atc_Optional = GenerateXML_RS_AttachmentOptional(listAttachmentType("0", headerData.Subcon_Category_ID));
            int Item_ID = SaveSPList_8443(Utility.OldSpSiteUrl, headerData, xml_RS, xml_RS_Atc_Mandatory, xml_RS_Atc_Optional);
            POSubconHeader_UpdateItemID(headerData.Purchasing_Document, Item_ID);
            //new SAPSubconController().SaveAttachmentPOSubcon(headerData.Form_No, Item_ID);
        }

        public void POSubconHeader_UpdateItemID(string purchasingDocument, int itemID)
        {
            try
            {
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.usp_POSubconHeader_UpdateItemId", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("Purchasing_Document", purchasingDocument);
                        cmd.Parameters.AddWithValue("Item_ID", itemID);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }


                //db.OpenConnection(ref conn);
                //db.cmd.CommandText = "dbo.usp_POSubconHeader_UpdateItemId";
                //db.cmd.CommandType = CommandType.StoredProcedure;
                //db.cmd.Parameters.Clear();
                //db.AddInParameter(db.cmd, "Purchasing_Document", purchasingDocument);
                //db.AddInParameter(db.cmd, "Item_ID", itemID);
                //db.cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                throw ex;
            }
            //finally
            //{
            //    db.CloseConnection(ref conn);
            //}
        }

        public async static Task CallWF_AttachmentSF(int item_id = 2, string po_number = "M019")
        {
            Console.WriteLine("Begin Trigger Workflow");
            try
            {

                NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                nwc.param = new NWCParamModel();
                nwc.param.startData = new StartData();
                nwc.param.startData.se_itemid = item_id;
                nwc.param.startData.se_ponumber = po_number;
                nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/7b256802-b3cf-4a65-a184-7bb069b79259/instances?token=BNjvPZeRcGjBwL4OI3H4iy3VuO5JEJkfc0J35XdH3Rg3XuifQUmjliYtidNAJ9L0sqlUwb";

                string sBody = new JavaScriptSerializer().Serialize(nwc.param);
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(nwc.url);

                client.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json")); //ACCEPT Header

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);

                request.Content = new StringContent(sBody, Encoding.UTF8, "application/json");

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    //return result; //instance guid
                }
                Console.WriteLine("Trigger Workflow Success");
                System.Threading.Thread.Sleep(5000);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                System.Threading.Thread.Sleep(5000);
            }


        }

        public static async Task GetAttachmentFromSalesForce(GetAttachmentFromSF model)
        {
            try
            {
                string requestBody = new JavaScriptSerializer().Serialize(model.param);
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(model.url);
                client.DefaultRequestHeaders.Accept
                    .Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, model.url);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<POSubconModel> ListData(FilterHeaderSearchModel model, out int RecordCount, out decimal GrandTotal)
        {
            //usp_POSubconHeader_ListData
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POSubconHeader_ListData";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "PageIndex", model.PageIndex);
                db.AddInParameter(db.cmd, "PageSize", 10);
                db.AddInParameter(db.cmd, "FilterBy", model.FilterBy);
                db.AddInParameter(db.cmd, "StartDate", model.StartDate);
                db.AddInParameter(db.cmd, "EndDate", model.EndDate);
                db.AddInParameter(db.cmd, "SearchBy", model.SearchBy);
                db.AddInParameter(db.cmd, "Keywords", model.Keywords);
                db.AddInParameter(db.cmd, "PaymentStatus", model.PaymentStatus);
                db.AddInParameter(db.cmd, "PostingStatus", model.PostingStatus);
                db.AddInParameter(db.cmd, "BranchName", model.BranchName);
                db.AddInParameter(db.cmd, "PendingApproverRoleID", model.PendingApproverRoleID);

                db.AddInParameter(db.cmd, "CurrentLogin", model.CurrentLogin);
                db.AddOutParameter(db.cmd, "@RecordCount", SqlDbType.Int);
                db.AddOutParameter(db.cmd, "@GrandTotal", SqlDbType.Decimal);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                RecordCount = Convert.ToInt32(db.cmd.Parameters["@RecordCount"].Value);
                GrandTotal = Convert.ToDecimal(db.cmd.Parameters["@GrandTotal"].Value);
                return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<POSubconModel>(dt) : new List<POSubconModel>();
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }

        }

    }
}
