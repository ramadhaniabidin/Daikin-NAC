using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class POReleaseController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        NintexCloudManager nintexCloud = new NintexCloudManager();
        private readonly string MODULE_CODE = "M018";
        private readonly string LIST_NAME = "PO Release";

        //Workflow stopped after Accounting Manager approved, then scheduler send txt file
        //After get feedback release, resume Approval to Finance Receiver, Finance Verifier 1, Finance Verifier 2, Tax Verification
        public void ResumeApproval(int Item_ID)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = $"SELECT TOP 1 ID FROM dbo.POReleaseHeader WHERE Item_ID = {Item_ID} AND Is_New = 1";
                db.cmd.CommandType = System.Data.CommandType.Text;

                int HeaderID = 0;
                SqlDataReader reader = db.cmd.ExecuteReader();
                while (reader.Read())
                {
                    HeaderID = reader.GetInt32(0);
                }
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                #region Start NAC workflow
                #region New and better way
                Task.Run(async () =>
                {
                    await nintexCloud.NonCommercial_StartWorkflow_V2(Item_ID, HeaderID, "M018", "PO Release");
                }).Wait();
                #endregion
                #region Old and riskier way
                //StartData startData = new StartData();
                //startData.se_itemid = Item_ID;
                //startData.se_listname = "PO Release";
                //startData.se_headerid = HeaderID;
                //startData.se_modulecode = "M018";
                //NWCParamModel nwcParamModel = new NWCParamModel();
                //nwcParamModel.startData = startData;
                //NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                ////nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances?token=AMdaBAo6P3AEmS0pJ9ZAqw8l2Ieq3OjSMhTs8g0FJfYE6Vi8ztkqTyrsWQD1VERi9ycmUz";
                //nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/a8091cb6-6bd4-42e8-b8b9-be00e066574f/instances?token=GniSz54QFGNBeRa6c0suYL33oZkRFX44jF0hglrl6t5P55STREgkm1kvBG93IpY8MPxCCX";
                //nwc.param = nwcParamModel;
                //Task.Run(async () => { await StartNWC(nwc); }).Wait();
                #endregion
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ResumeApproval(string PO_No, SqlConnection Conn)
        {
            var ID = GetID(PO_No, Conn);
            if (ID.Header_ID > 0 && ID.Item_ID > 0)
            {
                var payload = nintexCloud.GenerateNACPayload(ID.Header_ID, ID.Item_ID, MODULE_CODE, LIST_NAME);
                nintexCloud.TriggerWorkflow(payload);
            }
        }

        public POReleaseIDModel GetID(string PO_No, SqlConnection _conn)
        {
            var IDs = new POReleaseIDModel { Item_ID = 0, Header_ID = 0 };
            string query = "SELECT TOP 1 ID, Item_ID FROM POReleaseHeader WHERE PO_No = @Form_No AND Approval_Status = 13";
            if (_conn.State == System.Data.ConnectionState.Closed)
            {
                _conn.Open();
            }
            using (var cmd = new SqlCommand(query, _conn))
            {
                cmd.CommandType = System.Data.CommandType.Text;
                db.AddInParameter(cmd, "Form_No", PO_No);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        IDs.Header_ID = r.IsDBNull(r.GetOrdinal("ID")) ? 0 : Convert.ToInt32(r["ID"]);
                        IDs.Item_ID = r.IsDBNull(r.GetOrdinal("Item_ID")) ? 0 : Convert.ToInt32(r["Item_ID"]);
                    }
                }
            }
            return IDs;
        }

        public void ResumeApproval8443(int Item_ID)
        {
            try
            {
                SPWeb web = new SPSite(Utility.OldSpSiteUrl).OpenWeb();
                SPList list = web.Lists["Non Commercials"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                if (Item_ID > 0)
                {
                    item = list.GetItemById(Item_ID);
                    item["Form Status"] = "Start";
                    item.Update();
                    web.AllowUnsafeUpdates = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int GetItemIDByFormNo(string FormNo)
        {
            try
            {
                using(var conn_ = new SqlConnection(Utility.GetSqlConnection()))
                {
                    conn_.Open();
                    var query = "SELECT Item_ID FROM POReleaseHeader WHERE Form_No = @Form_No";
                    using(var cmd = new SqlCommand(query, conn_))
                    {
                        cmd.CommandType = System.Data.CommandType.Text;
                        cmd.Parameters.AddWithValue("@Form_No", FormNo);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task StartNWC(NintexWorkflowCloud nwc)
        {

            string sBody = new JavaScriptSerializer().Serialize(nwc.param);

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(nwc.url);

            client.DefaultRequestHeaders
                .Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json")); //ACCEPT Header
            //string token = Program.GetToken();
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);

            request.Content = new StringContent(sBody, Encoding.UTF8, "application/json");

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                //return result; //instance guid
                Console.WriteLine("Trigger workflow success");
            }
            
        }

        public void GeneratePICTeam()
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POReleaseHeader_PICTeam";
                db.cmd.CommandType = System.Data.CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        //For PO Release
        public void UpdateVendorInfo(int Item_ID, string Vendor_Name, string Purch_Docs)
        {
            try
            {
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = web.Lists["Purchase Order"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                if (Item_ID > 0)
                {
                    item = list.GetItemById(Item_ID);
                    item["Purchasing Document"] = Purch_Docs;
                    item["Vendor Appointed"] = Vendor_Name;
                    item["Form Status"] = "";
                    item.Update();
                    web.AllowUnsafeUpdates = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateVendorInfo8443(int Item_ID, string Vendor_Name, string Purch_Docs)
        {
            SPWeb web = new SPSite(Utility.OldSpSiteUrl).OpenWeb();
            SPList list = web.Lists["Non Commercials"];
            web.AllowUnsafeUpdates = true;
            SPListItem item;

            if (Item_ID > 0)
            {
                item = list.GetItemById(Item_ID);
                item["Purchasing Document"] = Purch_Docs;
                item["Vendor Appointed"] = Vendor_Name;
                item["Form Status"] = "";
                item.Update();
                web.AllowUnsafeUpdates = false;
            }
        }

        //Check if PO Release already exists
        public int IsPOReleaseExists(string Form_No)
        {
            SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
            SPList list = web.Lists["Non Commercials"];
            var q = new SPQuery()
            {
                Query = @"<Where><Eq><FieldRef Name='Title' /><Value Type='Text'>" + Form_No + "</Value></Eq></Where>"
            };


            var r = list.GetItems(q);

            foreach (SPListItem item in r)
            {
                if (item["Title"].ToString().ToUpper() == Form_No.ToUpper())
                {
                    return item.ID;
                }
            }
            return 0;

        }

    }
}