using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.BusinessLogics.Common
{
    public static class Aprroval
    {
        static DatabaseManager db = new DatabaseManager();
        static SqlConnection conn = new SqlConnection();
        private static readonly HttpClient client = new HttpClient();
        private static readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private static string taskUrl = ConfigurationManager.AppSettings["NAC_TASKS_URL"];

        public static string GetToken()
        {
            try
            {
                string url = ConfigurationManager.AppSettings["NAC_TOKEN_URL"];
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var requestBody = new
                {
                    client_id = ConfigurationManager.AppSettings["NAC_CLIENT_ID"],
                    client_secret = ConfigurationManager.AppSettings["NAC_CLIENT_SECRET"],
                    grant_type = ConfigurationManager.AppSettings["NAC_GRANT_TYPE"]
                };
                var jsonBody = serializer.Serialize(requestBody);
                var httpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                return Task.Run(async () =>
                {
                    var response = await client.PostAsync(url, httpContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Token API failed with status: {response.StatusCode}");
                    }
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var responseObject = serializer.Deserialize<dynamic>(responseJson);
                    return (string)responseObject["access_token"];
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve token: " + ex.Message);
            }
        }

        public static List<ListDataID> GetListDataID(string ListName, int ItemID, string currentLoginName)
        {
            DataTable dt = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_NWC_GetDataByItemID";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "ListName", ListName);
                db.AddInParameter(db.cmd, "ItemID", ItemID);
                db.AddInParameter(db.cmd, "CurrenLoginName", currentLoginName);
                var reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);

                var list = Utility.ConvertDataTableToList<ListDataID>(dt);
                return list;
            }
            catch (Exception)
            {
                db.CloseConnection(ref conn);
                throw;
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

        public static IEnumerable<dynamic> GetTasks(string token, string NAC_Guid)
        {
            string queryParam = $"?from=2024-01-01&workflowInstanceId={NAC_Guid}";
            string url = $"{ConfigurationManager.AppSettings["NAC_TASKS_URL"]}?from=2024-01-01&workflowInstanceId={NAC_Guid}";
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            var response = client.GetAsync(url);
            var responseJson = response.Result.Content.ReadAsStringAsync().Result;
            dynamic responseObject = new JavaScriptSerializer().Deserialize<dynamic>(responseJson);
            var tasks = responseObject["tasks"];
            return tasks;
        }

        public static TaskResponse GetTasks(string NAC_Guid)
        {
            string queryParam = $"?from=2025-02-01&workflowInstanceId={NAC_Guid}";
            string taskUrl = ConfigurationManager.AppSettings["NAC_TASKS_URL"];
            string url = $"{taskUrl}{queryParam}";
            return Task.Run(async () =>
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GetToken());
                    using(var response = await client.SendAsync(request))
                    {
                        if(!response.IsSuccessStatusCode)
                        {
                            throw new HttpRequestException($"Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                        }
                        string responseJson = await response.Content.ReadAsStringAsync();
                        var taskResponse = serializer.Deserialize<TaskResponse>(responseJson);
                        return taskResponse;
                    }
                }
            }).GetAwaiter().GetResult();
        }

        public static async Task StartNWC(NintexWorkflowCloud nwc)
        {
            string sBody = new JavaScriptSerializer().Serialize(nwc.param);
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(nwc.url);
            string token = Aprroval.GetToken();
            client.DefaultRequestHeaders
                .Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json")); //ACCEPT Header
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); 
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);
            request.Content = new StringContent(sBody, Encoding.UTF8, "application/json");
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
            }
        }

        public static List<ListDataID> GetListDataIDByHeaderID(string ListName, int ID)
        {
            DataTable dt = new DataTable();
            db.CloseConnection(ref conn);
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_NWC_GetDataByHeaderID";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "ListName", ListName);
                db.AddInParameter(db.cmd, "HeaderID", ID);
                var reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                var list = Utility.ConvertDataTableToList<ListDataID>(dt);
                return list;
            }
            catch (Exception)
            {
                db.CloseConnection(ref conn);
                throw;
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

        public static ListDataID GetListDataIDByHeaderID(string ListName, int ID, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NWC_GetDataByHeaderID", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(db.AddInParameter("ListName", ListName));
                cmd.Parameters.Add(db.AddInParameter("HeaderID", ID));
                using (var _reader = cmd.ExecuteReader())
                {
                    var dTable = new DataTable();
                    dTable.Load(_reader);
                    return Utility.ConvertDataTableToList<ListDataID>(dTable)[0];
                }
            }
        }

        public static async Task<ListDataID> GetListDataByHeaderIDAsync(string ListName, int ID)
        {
            using(var Conn = new SqlConnection(Utility.GetSqlConnection()))
            {
                await Conn.OpenAsync().ConfigureAwait(false);
                using (var cmd = new SqlCommand("usp_NWC_GetDataByHeaderID", Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(db.AddInParameter("ListName", ListName));
                    cmd.Parameters.Add(db.AddInParameter("HeaderID", ID));
                    using (var r = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        var list = await Utility.MapReaderToListAsync<ListDataID>(r).ConfigureAwait(false);
                        return list.Count > 0 ? list[0] : null;
                    }
                }
            }
        }


        public static List<ListDataID> GetListDataID_New(string ListName, int ItemID)
        {
            DataTable dt = new DataTable();
            string connString = Utility.GetSqlConnection();
            using(SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using(SqlCommand command = new SqlCommand("usp_NWC_GetDataByItemID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ListName", ListName);
                    command.Parameters.AddWithValue("@ItemID", ItemID);
                    using(SqlDataReader dataReader = command.ExecuteReader())
                    {
                        dt.Load(dataReader);
                    }
                }
            }
            var list = Utility.ConvertDataTableToList<ListDataID>(dt);
            return list;
        }

        public static List<ListDataID> GetListDataIDByHeaderID_New(string ListName, int ID)
        {
            DataTable dt = new DataTable();
            string connString = Utility.GetSqlConnection();
            using(SqlConnection _conn = new SqlConnection(connString))
            {
                _conn.Open();
                using(SqlCommand cmd = new SqlCommand("usp_NWC_GetDataByHeaderID", _conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("@ListName", ListName);
                    cmd.Parameters.AddWithValue("@HeaderID", ID);

                    using (SqlDataReader dataReader = cmd.ExecuteReader())
                    {
                        dt.Load(dataReader);
                    }
                }
            }
            var list = Utility.ConvertDataTableToList<ListDataID>(dt);
            return list;
        }
    }
}
