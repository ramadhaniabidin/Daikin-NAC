using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.BusinessLogics.Apps.Commercials.Controller
{
    public class SalesForceController
    {
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100};
        private static readonly HttpClient client = new HttpClient();
        private readonly string OAUTH_ENDPOINT = ConfigurationManager.AppSettings["SF_OAuthURL"];
        private readonly string SF_BASE_URL = ConfigurationManager.AppSettings["SF_BaseURL"];
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();

        public string GetAttachmentToken()
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var postData = "username=" + Uri.EscapeDataString(ConfigurationManager.AppSettings["SF_Username"] ?? "") +
                               "&password=" + Uri.EscapeDataString(ConfigurationManager.AppSettings["SF_Password"] ?? "") +
                               "&grant_type=password" +
                               "&client_id=" + Uri.EscapeDataString(ConfigurationManager.AppSettings["SF_ClientID"] ?? "") +
                               "&client_secret=" + Uri.EscapeDataString(ConfigurationManager.AppSettings["SF_ClientSecret"] ?? "");

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);

            var request = (HttpWebRequest)WebRequest.Create(OAUTH_ENDPOINT);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;

            using (var dataStream = request.GetRequestStream())
            {
                dataStream.Write(byteArray, 0, byteArray.Length);
            }

            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var reader = new StreamReader(responseStream))
                {
                    var responseJson = reader.ReadToEnd();
                    var responseObject = serializer.Deserialize<dynamic>(responseJson);
                    return (string)responseObject["access_token"];
                }
            }
            catch (WebException webEx)
            {
                string errorDetails = string.Empty;
                if (webEx.Response != null)
                {
                    using (var errorStream = webEx.Response.GetResponseStream())
                    using (var reader = new StreamReader(errorStream))
                    {
                        errorDetails = reader.ReadToEnd();
                    }
                }
                throw new Exception($"Token API failed with status: {webEx.Status} | Details: {errorDetails}", webEx);
            }
        }

        public List<Dictionary<string, object>> GetListAttachmentID(string poNumber)
        {
            #region commented-out code
            //try
            //{
            //    string token = GetAttachmentToken();
            //    string url = $"https://daikinindonesia--dev.sandbox.my.salesforce.com/services/apexrest/POContentVersion/{poNumber}";
            //    HttpClient client = new HttpClient();
            //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            //    client.BaseAddress = new Uri(url);
            //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
            //    request.Content = new StringContent("");
            //    var formData = new Dictionary<string, string>
            //    {
            //    };
            //    var response = client.PostAsync(url, new FormUrlEncodedContent(formData)).Result;
            //    var responseJson = response.Content.ReadAsStringAsync().Result;
            //    var base64Serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 };
            //    var responseObject = base64Serializer.Deserialize<List<Dictionary<string, object>>>(responseJson);
            //    return responseObject;
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            #endregion
            string token = GetAttachmentToken();
            string queryParam = $"/services/apexrest/POContentVersion/{poNumber}";
            string endpoint = $"{SF_BASE_URL}{queryParam}";
            using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Content = new FormUrlEncodedContent(new Dictionary<string, string>());
                using (var response = client.SendAsync(request).GetAwaiter().GetResult())
                {
                    var responseJson = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    return serializer.Deserialize<List<Dictionary<string, object>>>(responseJson);
                }
            }
        }

        public List<string> GetAttachmentAttributes(List<Dictionary<string, object>> list, string type)
        {
            List<string> attributes = new List<string>();
            foreach (var item in list)
            {
                var att = item[type] != null ? CleanXMLString(item[type].ToString()) : "";
                attributes.Add(att);
            }
            return attributes;
        }

        public string CleanXMLString(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            string cleaned = new string(input.Where(c =>
                c == '\t' || c == '\n' || c == '\r' || (c >= 32 && c <= 126)).ToArray());
            return SecurityElement.Escape(cleaned);
        }

        public string GetBase64(string id)
        {
            string token = GetAttachmentToken();
            string endpoint = $"{SF_BASE_URL}/services/data/v54.0/sobjects/ContentVersion/{id}/VersionData";

            var request = (HttpWebRequest)WebRequest.Create(endpoint);
            request.Method = "GET";
            request.Headers.Add(HttpRequestHeader.Authorization, $"Bearer {token}");

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new WebException($"Failed to fetch Salesforce data. Status: {response.StatusCode}");
                }
                using (var responseStream = response.GetResponseStream())
                using (var memoryStream = new MemoryStream())
                {
                    responseStream.CopyTo(memoryStream);
                    byte[] fileBytes = memoryStream.ToArray();
                    return Convert.ToBase64String(fileBytes);
                }
            }

            #region Commented out code
            //string token = GetAttachmentToken();
            //string endpoint = $"{SF_BASE_URL}/services/data/v54.0/sobjects/ContentVersion/{id}/VersionData";
            //using (var request = new HttpRequestMessage(HttpMethod.Get, endpoint))
            //{
            //    using (var response = client.SendAsync(request).GetAwaiter().GetResult())
            //    {
            //        response.EnsureSuccessStatusCode();
            //        byte[] fileBytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            //        return Convert.ToBase64String(fileBytes);
            //    }
            //}
            #endregion
        }

        public void UpdateAttachmentFromBase64String(string listName, int itemID, string base64, string fileName, string extension)
        {
            try
            {
                string siteURL = Utility.SpSiteUrl;
                string fileNameWithExtension = $"{fileName}.{extension}";
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {
                    using (SPSite site = new SPSite(siteURL))
                    {
                        using (SPWeb web = site.OpenWeb())
                        {
                            web.AllowUnsafeUpdates = true;
                            SPList list = web.Lists[listName];
                            SPListItem item = list.GetItemById(itemID);
                            SPAttachmentCollection attachmentList = item.Attachments;
                            int attachmentCount = attachmentList.Count;
                            if (attachmentCount > 0)
                            {
                                for (int i = 0; i < attachmentCount; i++)
                                {
                                    string currentAttachment = attachmentList[i];
                                    if (currentAttachment.ToUpper() == fileNameWithExtension.ToUpper())
                                    {
                                        attachmentList.Delete(fileNameWithExtension);
                                        break;
                                    }
                                }
                            }
                            byte[] contentData = Convert.FromBase64String(base64);
                            item.Attachments.Add(fileNameWithExtension, contentData);
                            item.Update();
                            web.AllowUnsafeUpdates = false;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateAttachmentFromBase64String(int itemId, string base64, string fileName, string extension)
        {
            Guid siteId = SPContext.Current.Site.ID;
            Guid webId = SPContext.Current.Web.ID;
            string fileNameWithExtension = $"{fileName}.{extension}";
            SPSecurity.RunWithElevatedPrivileges(delegate ()
            {
                using (SPSite site = new SPSite(siteId))
                using (SPWeb web = site.OpenWeb(webId))
                {
                    try
                    {
                        web.AllowUnsafeUpdates = true;
                        SPList list = web.Lists[ConfigurationManager.AppSettings["PO_SUBCON_LIST_NAME"]];
                        SPListItem item = list.GetItemById(itemId);
                        if(item.Attachments.Cast<string>().Any(a => a.Equals(fileNameWithExtension, StringComparison.OrdinalIgnoreCase)))
                        {
                            item.Attachments.Delete(fileNameWithExtension);
                        }
                        byte[] contentData = Convert.FromBase64String(base64);
                        item.Attachments.Add(fileNameWithExtension, contentData);
                        item.Update();
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }
            });
        }

        public List<Dictionary<string, object>> GetAttachmentResponse(string poNumber)
        {
            try
            {
                string token = GetAttachmentToken();
                string url = $"https://daikinindonesia.my.salesforce.com/services/apexrest/POAttachment/{poNumber}";
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = new StringContent("");
                var formData = new Dictionary<string, string>
                {
                };
                var response = client.PostAsync(url, new FormUrlEncodedContent(formData)).Result;
                var responseJson = response.Content.ReadAsStringAsync().Result;
                var base64Serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 };
                var responseObject = base64Serializer.Deserialize<List<Dictionary<string, object>>>(responseJson);
                return responseObject;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void SalesForce_UpdateAttachment_InsertLog(int itemID, string fileName, string extension, int status, string message)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SalesForce_UpdateAttachment_InsertLog";
                db.cmd.CommandType = System.Data.CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Item_ID", itemID);
                db.AddInParameter(db.cmd, "File_Name", fileName);
                db.AddInParameter(db.cmd, "Extension", extension);
                db.AddInParameter(db.cmd, "Status", status);
                db.AddInParameter(db.cmd, "Message", message);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch(Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void SalesForce_UpdateAttachment_InsertLog(int itemID, string fileName, string extension, int status, string message, SqlConnection _conn, SqlTransaction _trans)
        {
            using (var cmd = new SqlCommand("usp_SalesForce_UpdateAttachment_InsertLog", _conn, _trans))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(db.AddInParameter("Item_ID", itemID));
                cmd.Parameters.Add(db.AddInParameter("File_Name", fileName));
                cmd.Parameters.Add(db.AddInParameter("Extension", extension));
                cmd.Parameters.Add(db.AddInParameter("Status", status));
                cmd.Parameters.Add(db.AddInParameter("Message", message));
                cmd.ExecuteNonQuery();
            }
        }
    }
}
