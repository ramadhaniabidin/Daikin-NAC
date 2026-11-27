using Daikin.BusinessLogics.Apps.ScheduledPayment.Controller;
using Daikin.BusinessLogics.Apps.ScheduledPayment.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
    public class ScheduledPayment: WebService
    {
        ScheduledPaymentController spc = new ScheduledPaymentController();

        [WebMethod]
        public string ListData(FilterHeader model)
        {
            string outputString = "";

            try
            {
                int RecordCount = 0;
                decimal GrandTotal = 0;
                var items = spc.ListData_ScheduledPayment(model, out RecordCount, out GrandTotal);

                var resullt = new
                {
                    Success = true,
                    Message = "OK",
                    Items = items,
                    RecordCount,
                    GrandTotal,
                    PageIndex = model.PageIndex,
                    PageSize = model.PageSize,
                    model
                };

                outputString = new JavaScriptSerializer().Serialize(resullt);
            }
            catch(Exception ex)
            {
                var resullt = new
                {
                    Success = false,
                    Message = $"{ex.Message}",
                };

                outputString = new JavaScriptSerializer().Serialize(resullt);
            }
            return outputString;
        }

        [WebMethod]
        public string TestGetListAttachment()
        {
            string output = "";
            string siteUrl = "https://sp3.daikin.co.id:8443";
            string soapServiceUrl = $"{siteUrl}/_vti_bin/lists.asmx";
            string soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf - 8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" 
                             xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" 
                             xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>          
                  <GetAttachmentCollection xmlns=""http://schemas.microsoft.com/sharepoint/soap/"">           
                     <listName>Scheduled Payment</listName>              
                     <listItemID>271</listItemID>
                  </GetAttachmentCollection>              
                </soap12:Body>
            </soap12:Envelope>";

            try
            {
                var response = SendSoapRequestAsync(soapServiceUrl, soapEnvelope);
                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    Response = response
                };
                output = new JavaScriptSerializer().Serialize(respBody);
            }
            catch(Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = ex.Message
                };
                output = new JavaScriptSerializer().Serialize(respBody);
            }


            return output;
        }


        public static async Task<string> SendSoapRequestAsync(string url, string soapRequest)
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                Credentials = new System.Net.NetworkCredential("daikin\\LRosandy", "Aircon123")
            };

            using(HttpClient client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Add("SOAPAction", "http://schemas.microsoft.com/sharepoint/soap/");
                HttpContent content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");

                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}
