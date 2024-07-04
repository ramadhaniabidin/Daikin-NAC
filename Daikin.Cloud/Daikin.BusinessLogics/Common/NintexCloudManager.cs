using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.BusinessLogics.Common
{
    public class NintexCloudManager
    {
        public string GetToken()
        {
            try
            {
                string url = System.Configuration.ConfigurationManager.AppSettings["NAC:token_url"].ToString();
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpClient client = new HttpClient();

                var requestBody = new
                {
                    client_id = System.Configuration.ConfigurationManager.AppSettings["NAC:client_id"].ToString(),
                    client_secret = System.Configuration.ConfigurationManager.AppSettings["NAC:client_secret"].ToString(),
                    grant_type = System.Configuration.ConfigurationManager.AppSettings["NAC:grant_type"].ToString()
                };

                var jsonBody = new JavaScriptSerializer().Serialize(requestBody);
                var HttpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var response = client.PostAsync(url, HttpContent).Result;
                var responseJson = response.Content.ReadAsStringAsync().Result;
                var responseObject = new JavaScriptSerializer().Deserialize<dynamic>(responseJson);
                string accessToken = responseObject.access_token;


                return accessToken;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public IEnumerable<dynamic> GetTasks()
        {
            try
            {
                string url = System.Configuration.ConfigurationManager.AppSettings["NAC:task_url"].ToString();
                string token = GetToken();
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var response = client.GetAsync(url).Result;

                var responseJson = response.Content.ReadAsStringAsync().Result;

                dynamic responseObject = new JavaScriptSerializer().Deserialize<dynamic>(responseJson);

                var tasks = responseObject.tasks;

                return tasks;

            }
            catch (Exception ex)
            {
                throw ex;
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

                nwc.url = System.Configuration.ConfigurationManager.AppSettings["NonCommWokrflowURL"].ToString();
                string token = GetToken();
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
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public string ApproveRequest(string approval_value, string task_id, string assignment_id)
        {

            try
            {
                string token = GetToken();
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var payload = new { outcome = approval_value };
                var jsonPayload = new JavaScriptSerializer().Serialize(payload);
                var stringContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                string url = $"https://us.nintex.io/workflows/v2/tasks/{task_id}/assignments/{assignment_id}";


                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = stringContent;

                var response = client.SendAsync(request).Result;


                var responseBody = response.Content.ReadAsStringAsync();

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

    }
}
