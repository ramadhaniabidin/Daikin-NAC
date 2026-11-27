using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.JobSchedulersLogic.Common
{
    public class NintexCloudManager
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        private readonly List<string> nonCommercials = new List<string> { "M014", "M015", "M016", "M017", "M018", "M020" };
        private readonly string NACBaseURL = ConfigurationManager.AppSettings["NAC_BASE_URL"];
        private readonly string NON_COMMERCIAL_WORKFLOW_ID = ConfigurationManager.AppSettings["NONCOMM_WORKFLOW_ID"];
        private readonly string COMMERCIAL_WORKFLOW_ID = ConfigurationManager.AppSettings["COMMERCIAL_WORKFLOW_ID"];
        private readonly string CLAIM_REIMBURSEMENT_WORKFLOW_ID = ConfigurationManager.AppSettings["CLAIM_REIMBURSEMENT_WORKFLOW_ID"];
        private readonly string AFFILIATE_CLAIM_WORKFLOW_ID = ConfigurationManager.AppSettings["AFFILIATE_CLAIM_WORKFLOW_ID"];
        private readonly string SCHEDULE_PAYMENT_WORKFLOW_ID = ConfigurationManager.AppSettings["SCHEDULE_PAYMENT_WORKFLOW_ID"];
        private readonly string PO_SUBCON_WORKFLOW_ID = ConfigurationManager.AppSettings["PO_SUBCON_WORKFLOW_ID"];
        private readonly string BP_WORKFLOW_ID = ConfigurationManager.AppSettings["BP_WORKFLOW_ID"];
        private readonly string GET_ATTACHMENT_WORKFLOW_ID = ConfigurationManager.AppSettings["GET_ATTACHMENT_WORKFLOW_ID"];
        private readonly string CONTENT_TYPE = "application/json";
        private readonly string HEADERS_AUTHORIZATION = "authorization";
        private readonly string TOKEN_TYPE = "Bearer";
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private readonly string TOKEN_ENDPOINT = ConfigurationManager.AppSettings["NAC_TOKEN_URL"];
        private readonly string CLIENT_ID = ConfigurationManager.AppSettings["NAC_CLIENT_ID"];
        private readonly string CLIENT_SECRET = ConfigurationManager.AppSettings["NAC_CLIENT_SECRET"];
        private readonly string GRANT_TYPE = ConfigurationManager.AppSettings["NAC_GRANT_TYPE"];
        private readonly string TASKS_ENDPOINT = ConfigurationManager.AppSettings["NAC_TASKS_URL"];

        public string GetToken()
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var requestBody = new
            {
                client_id = CLIENT_ID,
                client_secret = CLIENT_SECRET,
                grant_type = GRANT_TYPE
            };

            var jsonBody = serializer.Serialize(requestBody);
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonBody);

            var request = (HttpWebRequest)WebRequest.Create(TOKEN_ENDPOINT);
            request.Method = "POST";
            request.ContentType = CONTENT_TYPE;
            request.ContentLength = byteArray.Length;

            using (Stream dataStream = request.GetRequestStream())
            {
                dataStream.Write(byteArray, 0, byteArray.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                string responseJson = reader.ReadToEnd();
                var responseObject = serializer.Deserialize<dynamic>(responseJson);
                return responseObject["access_token"];
            }
        }

        public async Task NonCommercial_StartWorkflow(int Item_ID, int Header_ID, string Module_Code, string List_Name)
        {
            try
            {
                NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                nwc.param = new NWCParamModel();
                nwc.param.startData = new StartData();
                nwc.param.startData.se_itemid = Item_ID;
                nwc.param.startData.se_headerid = Header_ID;
                nwc.param.startData.se_modulecode = Module_Code;
                nwc.param.startData.se_listname = List_Name;

                //Ini url workflow development
                //nwc.url = "https://au.nintex.io/workflows/v1/designs/d6f0b3f9-50d1-46b6-abdc-46b8252dd3b7/instances";

                //Ini url workflow production
                nwc.url = "https://au.nintex.io.workflows/v1/designs/a8091cb6-6bd4-42e8-b8b9-be00e066574f/instances";
                string token = GetToken();
                Console.WriteLine(token);
                string requestBody = new JavaScriptSerializer().Serialize(nwc.param);
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(nwc.url);

                client.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    //return result; //instance guid
                }
                Console.WriteLine("Trigger workflow success");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task NonCommercial_StartWorkflow_V2(int Item_ID, int Header_ID, string Module_Code, string List_Name)
        {
            try
            {
                NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                nwc.param = new NWCParamModel();
                nwc.param.startData = new StartData();
                nwc.param.startData.se_itemid = Item_ID;
                nwc.param.startData.se_headerid = Header_ID;
                nwc.param.startData.se_modulecode = Module_Code;
                nwc.param.startData.se_listname = List_Name;

                //Ini url workflow development
                //nwc.url = "https://au.nintex.io";
                //string endpoint = "/workflows/v1/designs/d6f0b3f9-50d1-46b6-abdc-46b8252dd3b7/instances";

                //Ini url workflow production
                nwc.url = "https://au.nintex.io";
                string endpoint = "/workflows/v1/designs/a8091cb6-6bd4-42e8-b8b9-be00e066574f/instances";
                string token = GetToken();
                Console.WriteLine(token);
                string requestBody = new JavaScriptSerializer().Serialize(nwc.param);
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(nwc.url);

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    var message = !string.IsNullOrEmpty(result.Trim()) ? "OK" : "Empty Response from Nintex API!";
                    int statusCode = !string.IsNullOrEmpty(result.Trim()) ? 1 : -1;
                    StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, result, message, statusCode);
                    //return result; //instance guid
                }
                //Console.WriteLine("Trigger workflow success");
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Request error: {httpEx.Message}");
                StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, "-", httpEx.Message, -1);
                throw httpEx;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
                StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, "-", ex.Message, -1);
                throw ex;
            }
        }

        public async Task ClaimReimbursement_StartWorkflow(int headerID, string moduleCode)
        {
            try
            {
                NintexWorkflowCloud nwc = new NintexWorkflowCloud
                {
                    param = new NWCParamModel
                    {
                        startData = new StartData
                        {
                            se_headerid = (int)headerID,
                            se_tablename = moduleCode
                        }
                    },
                    url = "https://au.nintex.io"
                };
                //Ini endpoint workflow production
                string endpoint = "/workflows/v1/designs/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances";

                ////Ini endpoint workflow dev
                //string endpoint = "/workflows/v1/designs/e13eb321-e44c-4242-a21e-ae024e620017/published";
                string token = GetToken();

                string requestBody = new JavaScriptSerializer().Serialize(nwc.param);
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(nwc.url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = await response.Content.ReadAsStringAsync();
                    //return result; //instance guid
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Request error: {httpEx.Message}");
                throw httpEx;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
                throw ex;
            }

        }

        public void StartNAC_InsertLog(string Module_Code, int Item_ID, int Transaction_ID, string Instance_ID, string Sys_Message, int Trigger_Status)
        {
            using (var _conn = new SqlConnection(db.GetSQLConnectionString()))
            using (var cmd = new SqlCommand("usp_TriggerNAC_InsertLog", _conn))
            {
                _conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Module_Code", Module_Code);
                db.AddInParameter(cmd, "Item_ID", Item_ID);
                db.AddInParameter(cmd, "Transaction_ID", Transaction_ID);
                db.AddInParameter(cmd, "Instance_ID", Instance_ID);
                db.AddInParameter(cmd, "Sys_Message", Sys_Message);
                db.AddInParameter(cmd, "Trigger_Status", Trigger_Status);
                cmd.ExecuteNonQuery();
            }
        }

        //01Oct2025
        public async Task Commercial_StartWorkflow(int Item_ID, int Header_ID, string Module_Code, string NAC_Workflow_ID)
        {
            try
            {
                NintexWorkflowCloud nwc = new NintexWorkflowCloud
                {
                    param = new NWCParamModel
                    {
                        startData = new StartData
                        {
                            se_itemid = Item_ID,
                            se_headerid = Header_ID,
                            se_modulecode = Module_Code
                        }
                    },
                    url = "https://au.nintex.io"
                };
                string endpoint = "/workflows/v1/designs/" + NAC_Workflow_ID + "/instances";      // dev
                //string endpoint = "/";      // prod
                var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetToken());
                client.BaseAddress = new Uri(nwc.url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Content = new StringContent(new JavaScriptSerializer().Serialize(nwc.param), Encoding.UTF8, "application/json");
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                    }
                    else
                    {
                        string errorContent = response.Content.ReadAsStringAsync().Result;
                        StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, "-", errorContent, -1);
                    }
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Request error: {httpEx.Message}");
                StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, "-", httpEx.Message, -1);
                throw httpEx;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
                StartNAC_InsertLog(Module_Code, Item_ID, Header_ID, "-", ex.Message, -1);
                throw ex;
            }
        }

        public NintexWorkflowCloud GenerateNACPayload(int HeaderID, int ItemID, string ModuleCode, string ListName, string PoNumber = "")
        {
            if (nonCommercials.Contains(ModuleCode)) return NonCommNACPayload(HeaderID, ItemID, ModuleCode, ListName);
            else if (ModuleCode == "M019") return POSubconPayload(ItemID, ModuleCode);
            else if (ModuleCode == "M029" || ModuleCode == "M030") return BPPayload(ItemID, ModuleCode);
            else if ((ModuleCode == "M027" || ModuleCode == "M028")) return AffiliatePayload(ItemID, ModuleCode);
            else if (ModuleCode == "M019-01") return GetAttachmentPayload(ItemID, PoNumber);
            return ClaimReimbursementPayload(ItemID, ModuleCode);
        }

        private NintexWorkflowCloud NonCommNACPayload(int HeaderID, int ItemID, string ModuleCode, string ListName)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_headerid = HeaderID,
                        se_itemid = ItemID,
                        se_modulecode = ModuleCode,
                        se_listname = ListName
                    }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{NON_COMMERCIAL_WORKFLOW_ID}/instances"
            };
        }

        private NintexWorkflowCloud POSubconPayload(int ItemID, string ModuleCode)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_itemid = ItemID, se_modulecode = ModuleCode }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{PO_SUBCON_WORKFLOW_ID}/instances"
            };
        }

        private NintexWorkflowCloud BPPayload(int ItemID, string ModuleCode)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_itemid = ItemID, se_modulecode = ModuleCode }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{BP_WORKFLOW_ID}/instances"
            };
        }

        private NintexWorkflowCloud AffiliatePayload(int ItemID, string ModuleCode)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_headerid = ItemID, se_tablename = ModuleCode }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{AFFILIATE_CLAIM_WORKFLOW_ID}/instances"
            };
        }

        private NintexWorkflowCloud GetAttachmentPayload(int ItemID, string PoNumber)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_itemid = ItemID, se_ponumber = PoNumber }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{GET_ATTACHMENT_WORKFLOW_ID}/instances"
            };
        }

        private NintexWorkflowCloud ClaimReimbursementPayload(int ItemID, string ModuleCode)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_itemid = ItemID, se_tablename = ModuleCode }
                },
                url = NACBaseURL,
                endpoint = $"/workflows/v1/designs/{CLAIM_REIMBURSEMENT_WORKFLOW_ID}/instances"
            };
        }

        public void GetTasks1(string instanceId)
        {
            //string url = $"https://au.nintex.io/workflows/v2/tasks?from=2025-02-01&workflowInstanceId={instanceId}";
            string endpoint = $"{TASKS_ENDPOINT}?from=2025-02-01&workflowInstanceId={instanceId}";
            var request = (HttpWebRequest)WebRequest.Create(endpoint);
            request.Method = "GET";
            request.ContentType = CONTENT_TYPE;
            request.Accept = CONTENT_TYPE;
            request.Headers.Add(HttpRequestHeader.Authorization, $"{TOKEN_TYPE} {GetToken()}");
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                string responseJson = reader.ReadToEnd();
                var TaskResponse = new JavaScriptSerializer
                {
                    MaxJsonLength = Int32.MaxValue,
                    RecursionLimit = 100
                }.Deserialize<TaskResponse>(responseJson);
                Console.WriteLine("Task name: " + TaskResponse.Tasks[0].Name);
                Console.WriteLine("Task id: " + TaskResponse.Tasks[0].Id);
                //return TaskResponse;
            }
        }

        public void TriggerWorkflow(NintexWorkflowCloud Payload)
        {
            string result = "";
            string message = "";
            int status = 0;
            try
            {
                string endpoint = Payload.url.TrimEnd('/') + "/" + Payload.endpoint.TrimStart('/');
                string requestBody = serializer.Serialize(Payload.param);
                byte[] byteArray = Encoding.UTF8.GetBytes(requestBody);

                var request = (HttpWebRequest)WebRequest.Create(endpoint);
                request.Method = "POST";
                request.ContentType = CONTENT_TYPE;
                request.Accept = CONTENT_TYPE;
                request.Headers.Add(HttpRequestHeader.Authorization, $"{TOKEN_TYPE} {GetToken()}");
                request.ContentLength = byteArray.Length;

                using (var dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var reader = new StreamReader(responseStream))
                {
                    string responseBody = reader.ReadToEnd();
                    result = responseBody;
                    message = "OK";
                    status = 1;
                }
            }
            catch (WebException webEx)
            {
                status = -1;
                result = "-";

                if (webEx.Response != null)
                {
                    using (var errorStream = webEx.Response.GetResponseStream())
                    using (var reader = new StreamReader(errorStream))
                    {
                        string responseBody = reader.ReadToEnd();
                        var statusCode = (int)((HttpWebResponse)webEx.Response).StatusCode;
                        message = $"API Error ({statusCode}): {responseBody}";
                    }
                }
                else
                {
                    message = webEx.Message;
                }
                throw;
            }
            catch (Exception ex)
            {
                result = "-";
                message = ex.Message;
                status = -1;
                throw;
            }
            finally
            {
                StartNAC_InsertLog(Payload.param.startData.se_modulecode, Payload.param.startData.se_itemid,
                    Payload.param.startData.se_headerid, result, message, status);
            }
        }
    }
}
