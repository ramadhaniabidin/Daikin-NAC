using Daikin.BusinessLogics.Apps.ClaimReimbursement.Controller;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Daikin.BusinessLogics.Apps.ReportApproval.Controller;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Xml.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Daikin.API.Areas.Common.Models;
using Daikin.APILogics.Common;
using System.IO;
using Daikin.BusinessLogics.Apps.Commercials.Controller;
using Daikin.BusinessLogics.Apps.NonCommercials.Controller;

namespace Daikin.Application.Layouts.WebServices {
    [WebService(Namespace = "http://spdev:3473/",
                Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class NACWebService : WebService
    {
        CommonLogic func = new BusinessLogics.Common.CommonLogic();
        ReportApprovalController ctrlGen = new ReportApprovalController();
        private readonly NintexCloudManager nintexCloudManager = new NintexCloudManager();
        private readonly SalesForceController sfc = new SalesForceController();
        private readonly JavaScriptSerializer js = new JavaScriptSerializer();
        private readonly SharePointManager sp = new SharePointManager();
        private static readonly HttpClient client = new HttpClient();

        [WebMethod]
        public string GetNACToken()
        {
            try
            {
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    Message = "OK",
                    Token = nintexCloudManager.GetToken()
                });
            }
            catch(Exception ex)
            {
                return js.Serialize(new
                {
                    ProcessSuccess = false,
                    Message = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetAttachmentFromSF(string poNumber, int itemID, string listName)
        {
            string output = string.Empty;
            string token = sfc.GetAttachmentToken();
            string url = $"https://daikin3--devservice.sandbox.my.salesforce.com/services/apexrest/POAttachment/{poNumber}";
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

            List<string> AttachmentURL_List = new List<string>();
            List<string> extensionList = new List<string>();
            List<string> fileNameList = new List<string>();
            List<string> docTypeList = new List<string>();

            foreach(var item in responseObject)
            {
                var extension = item["FileType"] != null ? item["FileType"].ToString() : "";
                var base64 = item["Base64"] != null ? item["Base64"].ToString() : "";
                string fileName = item["Title"] != null ? item["Title"].ToString() : "";
                string docType = item["se_doctype"] != null ? item["se_doctype"].ToString() : "";

                //#region NULL handling
                //extension = string.IsNullOrEmpty(extension) ? "" : extension;
                //base64 = string.IsNullOrEmpty(base64) ? "" : base64;
                //fileName = string.IsNullOrEmpty(fileName) ? "" : fileName;
                //docType = string.IsNullOrEmpty(docType) ? "" : docType;
                //#endregion

                UpdateAttachmentFromBase64String(listName, itemID, base64, fileName, extension);
                var attachUrl = $"{SPContext.Current.Site.Url}/Lists/{listName}/Attachments/{itemID.ToString()}/{fileName}.{extension}";
                AttachmentURL_List.Add(attachUrl);
                extensionList.Add(extension);
                fileNameList.Add(fileName);
                docTypeList.Add(docType);
            }

            var respBody = new
            {
                Success = true,
                Message = "OK",
                FileNames = fileNameList,
                Extensions = extensionList,
                AttachmentURLs = AttachmentURL_List,
                DocTypes = docTypeList
            };
            output = new JavaScriptSerializer().Serialize(respBody);

            return output;
        }

        [WebMethod]
        public string GetAttachmentFromSF_V2(string ListName, int ItemID, string AttachmentID, string FileName, string FileType)
        {
            try
            {
                sfc.UpdateAttachmentFromBase64String(ListName, ItemID, sfc.GetBase64(AttachmentID), FileName, FileType);
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = true, InfoMessage = "OK",
                    FileName, FileType
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false, Message = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetAttachmentFromSF_New(string poNumber, int itemID, string listName)
        {
            try
            {
                if (poNumber.ToUpper().Contains("TEST"))
                {
                    poNumber = poNumber.ToUpper().Replace("TEST", "").Trim();
                }
                List<Dictionary<string, object>> getAttachmentResponse = sfc.GetListAttachmentID(poNumber);
                List<string> fileNames = sfc.GetAttachmentAttributes(getAttachmentResponse, "Title");
                List<string> docTypes = sfc.GetAttachmentAttributes(getAttachmentResponse, "se_doctype");
                List<string> fileTypes = sfc.GetAttachmentAttributes(getAttachmentResponse, "FileType");
                List<string> ids = sfc.GetAttachmentAttributes(getAttachmentResponse, "AttachmentId");
                List<string> urls = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    sfc.UpdateAttachmentFromBase64String(listName, itemID, sfc.GetBase64(ids[i]), fileNames[i], fileTypes[i]);
                    urls.Add($"/Lists/{listName}/Attachments/{itemID.ToString()}/{fileNames[i]}.{fileTypes[i]}");
                }
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = true,
                    Message = "OK",
                    FileNames = fileNames,
                    Extensions = fileTypes,
                    DocTypes = docTypes,
                    AttachmentIDS = ids,
                    AttachmentURLs = urls
                });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }

        }

        [WebMethod]
        public string GetClientID()
        {
            string response = "";
            try
            {
                NintexCloudManager ntx = new NintexCloudManager();
                string client_id = ntx.GetNacInfo("client_id");
                string client_secret = ntx.GetNacInfo("client_secret");
                string grant_type = ntx.GetNacInfo("grant_type");
                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    ClienID = client_id,
                    ClientSecret = client_secret,
                    GrantType = grant_type
                };
                response = new JavaScriptSerializer().Serialize(respBody);
            }
            catch(Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = ex.Message
                };
                response = new JavaScriptSerializer().Serialize(respBody);
            }
            return response;
        }

        [WebMethod]
        public string GetSPUrl()
        {
            return SPContext.Current.Web.Url;
        }

        [WebMethod]
        public string UpdateListItem(CommonUpdateModel model)
        {
            bool success = false;
            string message = "";
            try
            {
                sp.UpdateListItem(model);
                success = true;
                message = "OK";
            }
            catch(Exception ex)
            {
                success = false;
                message = ex.Message;
            }
            return js.Serialize(new
            {
                ProcessSuccess = success,
                InfoMessage = message
            });
            #region commented-out code
            //try
            //{
            //    string SiteUrl = SPContext.Current.Web.Url;

            //    SPSecurity.RunWithElevatedPrivileges(() =>
            //    {
            //        using (SPSite site = new SPSite(SiteUrl))
            //        {
            //            using (SPWeb web = site.OpenWeb())
            //            {
            //                web.AllowUnsafeUpdates = true;
            //                SPList list = web.Lists[model.ListName];

            //                SPListItem oListItem = list.GetItemById(model.ListItemId);
            //                oListItem["Form_x0020_Status"] = model.FormStatus;
            //                oListItem["Workflow_x0020_Status"] = model.WorkflowStatus;
            //                oListItem["Approval_x0020_Status"] = model.ApprovalStatus;
            //                oListItem.Update();
            //                web.AllowUnsafeUpdates = false;

            //            }
            //        }
            //    });

            //    var result = new
            //    {
            //        ProcessSuccess = true,
            //        InfoMessage = "OK"
            //    };
            //    return new JavaScriptSerializer().Serialize(result);
            //}
            //catch (Exception ex)
            //{
            //    var result = new
            //    {
            //        ProcessSuccess = false,
            //        InfoMessage = ex.Message
            //    };
            //    return new JavaScriptSerializer().Serialize(result);
            //}
            #endregion
        }

        [WebMethod]
        public string CheckIsNonCommercial(string Module_Code)
        {
            string output = "";
            try
            {
                HashSet<string> NonCommModule = new HashSet<string> { "M015", "M016", "M017", "M018", "M014", "M020" };
                var response = new
                {
                    Success = true,
                    Message = "OK",
                    IsNonCommercial = NonCommModule.Contains(Module_Code)
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            return output;
        }

        [WebMethod]
        public string CheckSharePointListColumn(string listName, string columnName)
        {
            string output = "";
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPList list = web.Lists[listName];
                bool hasColumn = list.Fields.ContainsField(columnName);
                var response = new
                {
                    Success = true,
                    Message = "OK",
                    HasColumn = hasColumn
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    Success = false,
                    Message = ex.Message
                };
                output = new JavaScriptSerializer().Serialize(response);
            }
            return output;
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
            }

        }

        [WebMethod]
        public string TriggerNAC(string ModuleCode, string ListName, int ItemID, int HeaderID)
        {
            try
            {
                Task.Run(async () =>
                {
                    await nintexCloudManager.StartNWC(nintexCloudManager.GenerateNACPayload(HeaderID, ItemID, ModuleCode, ListName));
                }).Wait();
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK"
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InfoMessage = $"{ex.GetType().Name} : {ex.Message}"
                });
            }
        }

        [WebMethod]
        public string Call_GetAttachment_Workflow(string po_number, int item_id)
        {
            string response = "";
            try
            {
                var payload = nintexCloudManager.GenerateNACPayload(0, item_id, "M019-01", "", po_number);
                nintexCloudManager.TriggerWorkflow(payload);
                var respBody = new
                {
                    Success = true,
                    Message = "OK"
                };
                response = js.Serialize(respBody);
            }
            catch (Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = ex.Message
                };
                response = js.Serialize(respBody);
            }
            return response;
        }

        [WebMethod]
        public string GetLoginAttributes(string logon)
        {
            string output = "";
            try
            {
                SPSite site = new SPSite(SPContext.Current.Web.Url);
                SPWeb web = site.OpenWeb();
                SPUser user = web.EnsureUser(logon);

                string currentLogin = user.LoginName;
                string currentLoginName = user.Name;
                string currLoginEmail = user.Email;
                string currLoginDept = func.GetUserProfile(currentLogin, "Department");

                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    CurrLogin = currentLogin,
                    CurrLoginName = currentLoginName,
                    CurrLoginEmail = currLoginEmail,
                    Department = currLoginDept
                };
                output = new JavaScriptSerializer().Serialize(respBody);
            }
            catch (Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = ex.Message,
                };
                output = new JavaScriptSerializer().Serialize(respBody);
            }
            return output;
        }

        [WebMethod]
        public string SaveUpdateHeader(string ListName, int ItemID)
        {
            string query = "";
            SPListItem listItem = SPContext.Current.Web.Lists[ListName].GetItemById(ItemID);
            DataTable attributes = func.GetMappingAttributes(ListName);
            ListItemModel itemProperties = CommonLogic.GetListItemProperties(ListName, ItemID);
            string actionType = ((itemProperties.formStatus == "Start" || itemProperties.formStatus == "Draft") &&
                string.IsNullOrEmpty(itemProperties.approvalStatus)) ? "ItemAdded" : "ItemUpdated";
            try
            {
                int headerID = func.SaveUpdateHeader(listItem, attributes, itemProperties.transID, ListName, 
                    ItemID, itemProperties.formStatus, itemProperties.approvalStatus);
                func.InsertLog(new LogModel
                {
                    EventName = actionType, CompiledQuery = query, ListName = ListName, ListItemId = ItemID,
                    SysMessage = actionType == "ItemAdded" ? "Insert data success." : "Update data success."
                });
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InforMessage = "OK",
                    InsertedID = headerID
                });
            }
            catch(Exception ex)
            {
                query = CommonLogic.QuerySaveUpdateHeader(listItem, attributes, itemProperties.transID, ListName, 
                    ItemID, itemProperties.formStatus, itemProperties.approvalStatus);
                func.InsertLog(new LogModel
                {
                    EventName = actionType, CompiledQuery = query, ListName = ListName,
                    ListItemId = ItemID, SysMessage = ex.GetType().Name + " : " + ex.Message
                });
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false,
                    InforMessage = ex.Message,
                    CompiledQuery = query
                });
            }
        }

        [WebMethod]
        public string SaveUpdateDetail(string ListName, int ItemID, int HeaderID, string SPListDetailColumn)
        {
            try
            {
                DataTable attributeDetails = func.GetMappingAttributeDetails(ListName);
                SPListItem listItem = SPContext.Current.Web.Lists[ListName].GetItemById(ItemID);
                ListItemModel ItemProperties = CommonLogic.GetListItemProperties(ListName, ItemID);
                if (attributeDetails.Rows.Count > 0)
                {
                    List<string> listQueryDetails = CommonLogic.GenerateQueryDetails(attributeDetails, listItem, ItemProperties, ListName, ItemID, HeaderID, true, SPListDetailColumn);
                    func.ExecuteQueryDetail(listQueryDetails, ListName, ItemID);
                    return new JavaScriptSerializer().Serialize(new
                    {
                        ProcessSuccess = true,
                        InfoMessage = "OK"
                    });
                }
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    SysMessage = "There are no detail data"
                });
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = false, InfoMessage = ex.Message
                });
            }

        }

        [WebMethod]
        public string SaveAffiliateNotClaimAdditionalDetail(string ListName, int ItemID, int HeaderID, string SPListDetailColumn)
        {
            try
            {
                DataTable attributeDetails = func.GetMappingAttributeDetails(ListName);
                SPListItem listItem = SPContext.Current.Web.Lists[ListName].GetItemById(ItemID);
                ListItemModel ItemProperties = CommonLogic.GetListItemProperties(ListName, ItemID);
                if (attributeDetails.Rows.Count > 0)
                {
                    List<string> listQueryDetails = CommonLogic.GenerateQueryDetails(attributeDetails, listItem, ItemProperties, ListName, ItemID, HeaderID, false, SPListDetailColumn);
                    func.ExecuteQueryDetail(listQueryDetails, ListName, ItemID);
                    return new JavaScriptSerializer().Serialize(new
                    {
                        ProcessSuccess = true,
                        InfoMessage = "OK"
                    });
                }
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    SysMessage = "There are no detail data"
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

        [WebMethod]
        public string SaveUpdate_V2(string ListName, int ListItemID)
        {
            string fullQuery = string.Empty;
            List<string> queryDetails = new List<string>();
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPList list = web.Lists[ListName];
                SPListItem listItem = list.GetItemById(ListItemID);
                DataTable attributes = func.GetMappingAttributes(ListName);
                DataTable attributeDetails = func.GetMappingAttributeDetails(ListName);
                ListItemModel ItemProperties = CommonLogic.GetListItemProperties(ListName, ListItemID);
                int header_id = func.SaveUpdateHeader(listItem, attributes, ItemProperties.transID, ListName, ListItemID, ItemProperties.formStatus, ItemProperties.approvalStatus);
                if (attributeDetails.Rows.Count > 0)
                {
                    DataTable distinctValues = CommonLogic.GetDistinctMappings(attributeDetails);
                    DefaultAttrModel attr = CommonLogic.BuildDefaultAttrModel(listItem, distinctValues);
                    DataTable dtAttrDetailsFilter = CommonLogic.BuildFilteredMappingTable(attributeDetails);
                    attr.XMLString = CommonLogic.EnsureXmlHasIds(attr.XMLString, header_id);
                    List<string> listQueryDetails = XMLManager.ConvertDataTableToSQL(dtAttrDetailsFilter, attr, ItemProperties.vendorName);
                    queryDetails = listQueryDetails;
                    CommonLogic.DeleteExistingDetailRecords(attr.TableName, header_id);
                    func.ExecuteDetailQueries(listQueryDetails);
                }

                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    CompiledQuery = queryDetails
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
        public string SaveUpdate(string ListName, int ListItemID)
        {
            string fullQuery = string.Empty;
            int lastloop = 0;
            string lastcol = "";
            string tblType = "";
            int header_id = 0;
            string actionType = "";

            // temp var utk query Details yg sedang dijalankan
            var detailQuery = "";
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPList list = web.Lists[ListName];
                web.AllowUnsafeUpdates = true;

                SPListItem listItem = list.GetItemById(ListItemID);

                DataTable dt = func.GetMappingAttributes(ListName);
                DataTable dtAttrDetails = func.GetMappingAttributeDetails(ListName);

                //get form status && Approval Status
                string formStatus = (String)listItem["Form_x0020_Status"];
                string approvalStatus = (String)listItem["Approval_x0020_Status"];
                string workflowStatus = (String)listItem["Workflow_x0020_Status"];

                string transID = "0";
                if (ListName.ToUpper().Contains("QCF") || ListName.Contains("Purchase Request"))
                {
                    transID = (String)listItem["Transaction_x0020_ID"];
                }

                string currentLogin = Utility.GetSPUser(listItem, "Created By").LoginName;
                string currentLoginName = Utility.GetSPUser(listItem, "Created By").Name;

                listItem["Author"] = currentLogin;
                bool hasVendorName = list.Fields.ContainsField("Vendor_x0020_Name");
                string vendorName = hasVendorName ? (String)listItem["Vendor_x0020_Name"] : "";

                string sql = string.Empty;
                List<string> values = new List<string>();

                int i = 0;
                tblType = "Table Header";
                #region ItemAdded
                if ((formStatus == "Start" || formStatus == "Draft") && (approvalStatus == "" || approvalStatus == null))
                {
                    actionType = "ItemAdded";
                    foreach (DataRow row in dt.Rows)
                    {
                        lastloop = i;
                        lastcol = Utility.GetStringValue(row, "Sharepoint_Column_Name");

                        int SPColumnType = Utility.GetIntValue(row, "Sharepoint_Column_Type");
                        if (i == 0)
                        {
                            string SQLTableName = Utility.GetStringValue(row, "Table_Header");
                            sql = "insert into " + SQLTableName;
                            sql += "(" + Utility.GetStringValue(row, "Database_Column_Name");
                        }
                        else
                        {
                            sql += "," + Utility.GetStringValue(row, "Database_Column_Name");
                        }

                        values.Add(Utility.getColumnValue(SPColumnType, row, listItem));

                        i++;
                    }

                    sql += ", Approval_Status";
                    if (formStatus == "Start")
                    {
                        values.Add("2");
                    }
                    else if (formStatus == "Draft")
                    {
                        values.Add("8");
                    }

                    sql += ", PIC_Team";
                    values.Add("'" + currentLogin + "'");

                    sql += ")";

                    string combineValues = string.Join(",", values);

                    fullQuery = sql + " OUTPUT inserted.ID VALUES (" + combineValues + ")";
                }
                #endregion
                #region ItemUpdated
                else
                {
                    actionType = "ItemUpdated";
                    foreach (DataRow row in dt.Rows)
                    {
                        lastloop = i;
                        lastcol = Utility.GetStringValue(row, "Sharepoint_Column_Name");

                        int SPColumnType = Utility.GetIntValue(row, "Sharepoint_Column_Type");
                        if (i == 0)
                        {
                            string SQLTableName = Utility.GetStringValue(row, "Table_Header");
                            sql = "update " + SQLTableName;
                            sql += " set " + Utility.GetStringValue(row, "Database_Column_Name") + "=" + Utility.getColumnValue(SPColumnType, row, listItem);
                        }
                        else
                        {
                            sql += ", " + Utility.GetStringValue(row, "Database_Column_Name") + "=" + Utility.getColumnValue(SPColumnType, row, listItem);
                        }

                        i++;
                    }


                    //fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And Is_New = 1";
                    if (ListName.ToUpper().Contains("QCF") || ListName.Contains("Purchase Request"))
                    {
                        fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And ID = " + transID + " And Is_New = 1";
                    }
                    else
                    {
                        fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And Is_New = 1";
                    }
                }
                #endregion
                detailQuery = fullQuery;

                lastloop = 0;
                tblType = "Execute Query Header";
                if (i > 0)
                {
                    header_id = func.ExecQueryWithReturnID(fullQuery);
                }

                #region Save XMl Repeationg Section to Table Details
                tblType = "Generating Query Detail";
                i = 0;
                if (dtAttrDetails.Rows.Count > 0)
                {
                    DataView view = new DataView(dtAttrDetails);
                    DataTable distinctValues = view.ToTable(true, "Sharepoint_Column", "Database_Column", "Table_Detail"); //distint berdasarkan SPColumnName & TableName
                    DataTable dtAttrDetailsFilter = dtAttrDetails.Clone(); //clone table distint, nnti buat store data specific DetailCode

                    DefaultAttrModel attr = new DefaultAttrModel();
                    attr.code = listItem["Title"].ToString();
                    attr.item_id = listItem.ID;
                    attr.TableName = Utility.GetStringValue(distinctValues.Rows[1], "Table_Detail");
                    attr.SPColumnName = "Details";
                    attr.XMLString = listItem["Details"].ToString();

                    // dia ngematching di table mapping/filter berdasarkan defined data (TableName, SPColumnname)
                    DataRow[] matchingRows = dtAttrDetails.Select();
                    dtAttrDetailsFilter.Clear();

                    if (!dtAttrDetails.Columns.Contains("ID"))
                    {
                        dtAttrDetailsFilter.Rows.Add("", "ID", "ID");
                    }

                    if (!dtAttrDetails.Columns.Contains("Header_ID"))
                    {
                        dtAttrDetailsFilter.Rows.Add("", "Header_ID", "Header_ID");
                    }

                    //dtAttrDetailsFilter.
                    foreach (DataRow matchingRow in matchingRows)
                    {
                        // dimasukkin ke cloning table di atas, jd isi cloning table itu sama kaya table mappingan cuman udh filtern
                        dtAttrDetailsFilter.ImportRow(matchingRow);
                    }

                    XElement root = XElement.Parse(attr.XMLString);
                    foreach (var item in root.Descendants("Item"))
                    {
                        if (XMLManager.GetValue(item, "ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "ID", "");
                        }

                        if (XMLManager.GetValue(item, "Header_ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "Header_ID", header_id.ToString());
                        }

                        if (string.IsNullOrEmpty(XMLManager.GetValue(item, "ID")))
                        {
                            item.Element("ID").Value = Guid.NewGuid().ToString();
                        }
                    }

                    attr.XMLString = root.ToString();
                    List<string> listQueryDetails = XMLManager.ConvertDataTableToSQL(dtAttrDetailsFilter, attr, vendorName);
                    detailQuery = "DELETE " + attr.TableName + " WHERE Header_ID = " + header_id.ToString();
                    func.ExecQuery(detailQuery);

                    tblType = "Executing Query Detail";
                    foreach (string query in listQueryDetails)
                    {
                        lastloop = i;
                        detailQuery = query;
                        fullQuery = query; //Save Log
                        func.ExecQuery(query);

                        i++;
                        //perlu create log untuk simpen row detail mana yg fail 
                    }
                    detailQuery = "";
                }

                #endregion

                #region InsertAutoCodeBatch
                #region Submit pertama kali
                if (formStatus == "Start" && (approvalStatus == "" || approvalStatus == null || approvalStatus == "0"))
                {
                    func.AutoCodeBatch(ListName, ListItemID, header_id);
                    if (ListName.ToUpper().Contains("PURCHASE REQUEST"))
                    {
                        string comment = listItem["Purpose"].ToString();
                        func.InsertApprovalLog(ListName, ListItemID, 1, currentLogin, currentLoginName, "0", comment);
                    }
                    else
                    {
                        func.InsertApprovalLog(ListName, ListItemID, 1, currentLogin, currentLoginName, "0", "");
                    }
                }
                #endregion

                #region Submit Revise
                else if (formStatus.ToUpper() == "START" && approvalStatus == "5")
                {
                    string moduleCode = func.GetModuleCode(ListName);
                    #region Untuk modul-modul non commercial
                    HashSet<string> NonCommercials = new HashSet<string> { "M015", "M016", "M017", "M018", "M014", "M020" };
                    if (NonCommercials.Contains(moduleCode))
                    {
                        #region Better way to trigger workflow
                        nintexCloudManager.NonCommercial_StartWorkflow(ListItemID, header_id, moduleCode, ListName);
                        //Task.Run(async () =>
                        //{
                        //    await nintexCloudManager.NonCommercial_StartWorkflow_V2(ListItemID, header_id, moduleCode, ListName);
                        //}).Wait();
                        #endregion
                    }
                    string comment = listItem["Revise_x0020_Notes"].ToString();
                    if (ListName.ToUpper().Contains("QCF") || ListName.ToUpper().Contains("PO RELEASE"))
                    {
                        string currLogin = "";
                        string currLoginName = "";
                        string creator = listItem["Submitted_x0020_By"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 19, currLogin, currLoginName, "0", comment);
                    }
                    else
                    {
                        func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", comment);
                    }
                    #endregion
                }
                #endregion
                else if (formStatus == "Start")
                {
                    #region Start Workflow
                    var Module_Code = func.GetModuleCode(ListName);
                    HashSet<string> NonCommercials = new HashSet<string> { "M015", "M016", "M017", "M018", "M014", "M020" };
                    #region Modul-modul non commercial
                    if (NonCommercials.Contains(Module_Code))
                    {
                        nintexCloudManager.NonCommercial_StartWorkflow(ListItemID, header_id, Module_Code, ListName);
                        //Task.Run(async () =>
                        //{
                        //    await nintexCloudManager.NonCommercial_StartWorkflow_V2(ListItemID, header_id, Module_Code, ListName);
                        //}).Wait();
                    }
                    #endregion

                    else if(ListName.ToUpperInvariant().Contains("AFFILIATE"))
                    {
                        Task.Run(async () =>
                        {
                            await nintexCloudManager.StartNWC(nintexCloudManager.GenerateNACPayload(0, ListItemID, Module_Code, ListName));
                        }).Wait();
                    }

                    #region selain non commercial
                    else
                    {
                        StartData startData = new StartData();
                        startData.se_headerid = (int)ListItemID;
                        startData.se_tablename = Module_Code;

                        NWCParamModel nwcParamModel = new NWCParamModel();
                        nwcParamModel.startData = startData;
                        //string token = Aprroval.GetToken();
                        NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                        nwc.url = "https://au.nintex.io/workflows/v1/designs/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances";
                        //nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances?token=AMdaBAo6P3AEmS0pJ9ZAqw8l2Ieq3OjSMhTs8g0FJfYE6Vi8ztkqTyrsWQD1VERi9ycmUz";
                        nwc.param = nwcParamModel;

                        //StartWorkflowBySystemAccount(nwc);
                        Task.Run(async () => { await Aprroval.StartNWC(nwc); }).Wait();
                        func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", "");
                    }
                    #endregion
                    #endregion

                    #region Insert history log untuk modul-modul non commercial
                    string currLogin = "";
                    string currLoginName = "";
                    if (ListName.ToUpper() == "QCF GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Purpose"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "QCF MKT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Requisition_x0020_Purpose"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "PO GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Requestor_x0020_Notes"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "PO RELEASE GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", "");
                    }
                    #endregion
                }
                #endregion

                #region Update status on SPList
                try
                {
                    SPListItem UpdateList = list.GetItemById(ListItemID);

                    if (formStatus != "Draft" && formStatus != "Revise" && formStatus != "Reject")
                    {
                        UpdateList["Form_x0020_Status"] = "Workflow";
                        UpdateList["Transaction_x0020_ID"] = header_id.ToString();
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    }

                    else if (formStatus == "Draft")
                    {
                        UpdateList["Approval_x0020_Status"] = "0";
                        UpdateList["Transaction_x0020_ID"] = header_id.ToString();
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    }
                }
                catch (Exception ex)
                {
                    #region Catch Log Errors
                    var inner = ex.InnerException;
                    LogModel log = new LogModel();
                    log.EventName = actionType;
                    log.ListItemId = ListItemID;
                    log.ListName = ListName;
                    log.SysMessage = ex.GetType().Name + " : " + ex.Message + " | Error Occurred at Updating Form Status Column";
                    log.CompiledQuery = !string.IsNullOrWhiteSpace(detailQuery) ? detailQuery : fullQuery;

                    func.InsertLog(log);
                    return new JavaScriptSerializer().Serialize(log);

                    #endregion
                }
                #endregion


                var successLog = new LogModel()
                {
                    EventName = actionType,
                    ListItemId = ListItemID,
                    ListName = ListName,
                    SysMessage = actionType == "ItemAdded" ? ("Insert data success" + ((dtAttrDetails.Rows.Count > 0) ? ", with details." : ".")) : "Update data success",
                    CompiledQuery = ""
                };
                func.InsertLog(successLog);

                return new JavaScriptSerializer().Serialize(successLog);
            }
            catch (Exception ex)
            {
                #region Log EventReceivers
                var inner = ex.InnerException;
                LogModel log = new LogModel();
                log.EventName = actionType;
                log.ListItemId = ListItemID;
                log.ListName = ListName;
                log.SysMessage = ex.GetType().Name + " : " + ex.Message + " | Stopped at " + (tblType == "Table Header" ? ("column " + lastcol + " at ") : "") + tblType + " (loop: " + lastloop + ")";
                log.CompiledQuery = !string.IsNullOrWhiteSpace(detailQuery) ? detailQuery : fullQuery;

                func.InsertLog(log);
                #endregion
                throw ex;
            }
        }

        [WebMethod]
        public string SaveUpdateNonCommercials(string ListName, int ListItemID, int isMarketingTable)
        {
            string fullQuery = string.Empty;
            int lastloop = 0;
            string lastcol = "";
            string tblType = "";
            int header_id = 0;
            string actionType = "";

            var detailQuery = "";
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPList list = web.Lists[ListName];
                web.AllowUnsafeUpdates = true;
                SPListItem listItem = list.GetItemById(ListItemID);
                DataTable dt = func.GetMappingAttributes(ListName);
                DataTable dtAttrDetails = func.GetMappingAttributeDetails(ListName);
                DataTable dtAttrDetailsMarketing = func.GetMappingAttributeDetailsNonCom(ListName, isMarketingTable);

                //get form status && Approval Status
                string formStatus = (String)listItem["Form_x0020_Status"];
                string approvalStatus = (String)listItem["Approval_x0020_Status"];

                string currentLogin = Utility.GetSPUser(listItem, "Created By").LoginName;
                string currentLoginName = Utility.GetSPUser(listItem, "Created By").Name;
                int Transaction_ID = Convert.ToInt32(listItem["Transaction_x0020_ID"]);

                listItem["Author"] = currentLogin;
                bool hasVendorName = list.Fields.ContainsField("Vendor_x0020_Name");
                string vendorName = hasVendorName ? (String)listItem["Vendor_x0020_Name"] : "";

                string sql = string.Empty;
                List<string> values = new List<string>();
                int i = 0;
                tblType = "Table Header";
                #region ItemAdded
                if ((formStatus.ToUpper() == "START" || formStatus.ToUpper() == "DRAFT") && (approvalStatus == "" || approvalStatus == null))
                {
                    actionType = "ItemAdded";
                    foreach (DataRow row in dt.Rows)
                    {
                        lastloop = i;
                        lastcol = Utility.GetStringValue(row, "Sharepoint_Column_Name");

                        int SPColumnType = Utility.GetIntValue(row, "Sharepoint_Column_Type");
                        if (i == 0)
                        {
                            string SQLTableName = Utility.GetStringValue(row, "Table_Header");
                            sql = "insert into " + SQLTableName;
                            sql += "(" + Utility.GetStringValue(row, "Database_Column_Name");
                        }
                        else
                        {
                            sql += "," + Utility.GetStringValue(row, "Database_Column_Name");
                        }

                        values.Add(Utility.getColumnValue(SPColumnType, row, listItem));

                        i++;
                    }
                    sql += ", Approval_Status";
                    if (formStatus.ToUpper() == "START")
                    {
                        values.Add("2");
                    }
                    else if (formStatus.ToUpper() == "DRAFT")
                    {
                        values.Add("8");
                    }
                    sql += ", PIC_Team";
                    values.Add("'" + currentLogin + "'");
                    sql += ")";
                    string combineValues = string.Join(",", values);
                    fullQuery = sql + " OUTPUT inserted.ID VALUES (" + combineValues + ")";
                }
                #endregion
                #region ItemUpdated
                else
                {
                    actionType = "ItemUpdated";
                    foreach (DataRow row in dt.Rows)
                    {
                        lastloop = i;
                        lastcol = Utility.GetStringValue(row, "Sharepoint_Column_Name");

                        int SPColumnType = Utility.GetIntValue(row, "Sharepoint_Column_Type");
                        if (i == 0)
                        {
                            string SQLTableName = Utility.GetStringValue(row, "Table_Header");
                            sql = "update " + SQLTableName;
                            sql += " set " + Utility.GetStringValue(row, "Database_Column_Name") + "=" + Utility.getColumnValue(SPColumnType, row, listItem);
                        }
                        else
                        {
                            sql += ", " + Utility.GetStringValue(row, "Database_Column_Name") + "=" + Utility.getColumnValue(SPColumnType, row, listItem);
                        }

                        i++;
                    }
                    fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And Is_New = 1" + $" AND ID = {Transaction_ID}";
                }
                #endregion
                detailQuery = fullQuery;
                lastloop = 0;
                tblType = "Execute Query Header";
                if (i > 0)
                {
                    header_id = func.ExecQueryWithReturnID(fullQuery);
                }
                #region Save XMl Repeationg Section to Table Details
                tblType = "Generating Query Detail";
                i = 0;
                if (dtAttrDetails.Rows.Count > 0)
                {
                    DataView view = new DataView(dtAttrDetails);
                    DataTable distinctValues = view.ToTable(true, "Sharepoint_Column", "Database_Column", "Table_Detail"); //distint berdasarkan SPColumnName & TableName
                    DataTable dtAttrDetailsFilter = dtAttrDetails.Clone(); //clone table distint, nnti buat store data specific DetailCode

                    DefaultAttrModel attr = new DefaultAttrModel();
                    attr.code = listItem["Title"].ToString();
                    attr.item_id = listItem.ID;
                    attr.TableName = Utility.GetStringValue(distinctValues.Rows[1], "Table_Detail");
                    attr.SPColumnName = "Details";
                    attr.XMLString = listItem["Details"].ToString();

                    // dia ngematching di table mapping/filter berdasarkan defined data (TableName, SPColumnname)
                    DataRow[] matchingRows = dtAttrDetails.Select();
                    dtAttrDetailsFilter.Clear();

                    if (!dtAttrDetails.Columns.Contains("ID"))
                    {
                        dtAttrDetailsFilter.Rows.Add("", "ID", "ID");
                    }

                    if (!dtAttrDetails.Columns.Contains("Header_ID"))
                    {
                        dtAttrDetailsFilter.Rows.Add("", "Header_ID", "Header_ID");
                    }

                    //dtAttrDetailsFilter.
                    foreach (DataRow matchingRow in matchingRows)
                    {
                        // dimasukkin ke cloning table di atas, jd isi cloning table itu sama kaya table mappingan cuman udh filtern
                        dtAttrDetailsFilter.ImportRow(matchingRow);
                    }

                    XElement root = XElement.Parse(attr.XMLString);
                    foreach (var item in root.Descendants("Item"))
                    {
                        if (XMLManager.GetValue(item, "ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "ID", "");
                        }

                        if (XMLManager.GetValue(item, "Header_ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "Header_ID", header_id.ToString());
                        }

                        if (string.IsNullOrEmpty(XMLManager.GetValue(item, "ID")))
                        {
                            item.Element("ID").Value = Guid.NewGuid().ToString();
                        }
                    }

                    attr.XMLString = root.ToString();
                    List<string> listQueryDetails = XMLManager.ConvertDataTableToSQL(dtAttrDetailsFilter, attr, vendorName);
                    detailQuery = "DELETE " + attr.TableName + " WHERE Header_ID = " + header_id.ToString();
                    func.ExecQuery(detailQuery);

                    tblType = "Executing Query Detail";
                    foreach (string query in listQueryDetails)
                    {
                        lastloop = i;
                        detailQuery = query;
                        fullQuery = query; //Save Log
                        func.ExecQuery(query);

                        i++;
                        //perlu create log untuk simpen row detail mana yg fail 
                    }
                    detailQuery = "";
                }
                #endregion

                #region Save XMl Repeationg Section to Table Details Marketing
                tblType = "Generating Query Detail Marketing";
                i = 0;
                if (dtAttrDetailsMarketing.Rows.Count > 0)
                {
                    DataView view = new DataView(dtAttrDetailsMarketing);
                    DataTable distinctValues = view.ToTable(true, "Sharepoint_Column", "Database_Column", "Table_Detail"); //distint berdasarkan SPColumnName & TableName
                    DataTable dtAttrDetailsMKTFilter = dtAttrDetailsMarketing.Clone(); //clone table distint, nnti buat store data specific DetailCode

                    DefaultAttrModel attr = new DefaultAttrModel();
                    attr.code = listItem["Title"].ToString();
                    attr.item_id = listItem.ID;
                    attr.TableName = Utility.GetStringValue(distinctValues.Rows[1], "Table_Detail");
                    attr.SPColumnName = "MKT Details";
                    attr.XMLString = listItem["MKT Details"].ToString();

                    // dia ngematching di table mapping/filter berdasarkan defined data (TableName, SPColumnname)
                    DataRow[] matchingRows = dtAttrDetailsMarketing.Select();
                    dtAttrDetailsMKTFilter.Clear();

                    if (!dtAttrDetailsMarketing.Columns.Contains("ID"))
                    {
                        dtAttrDetailsMKTFilter.Rows.Add("", "ID", "ID");
                    }

                    if (!dtAttrDetailsMarketing.Columns.Contains("Header_ID"))
                    {
                        dtAttrDetailsMKTFilter.Rows.Add("", "Header_ID", "Header_ID");
                    }

                    //dtAttrDetailsFilter.
                    foreach (DataRow matchingRow in matchingRows)
                    {
                        // dimasukkin ke cloning table di atas, jd isi cloning table itu sama kaya table mappingan cuman udh filtern
                        dtAttrDetailsMKTFilter.ImportRow(matchingRow);
                    }

                    XElement root = XElement.Parse(attr.XMLString);
                    foreach (var item in root.Descendants("Item"))
                    {
                        if (XMLManager.GetValue(item, "ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "ID", "");
                        }

                        if (XMLManager.GetValue(item, "Header_ID") == "NOT EXISTS")
                        {
                            XMLManager.AddAttribute(item, "Header_ID", header_id.ToString());
                        }

                        if (string.IsNullOrEmpty(XMLManager.GetValue(item, "ID")))
                        {
                            item.Element("ID").Value = Guid.NewGuid().ToString();
                        }
                    }

                    attr.XMLString = root.ToString();
                    List<string> listQueryDetails = XMLManager.ConvertDataTableToSQL(dtAttrDetailsMKTFilter, attr, vendorName);
                    detailQuery = "DELETE " + attr.TableName + " WHERE Header_ID = " + header_id.ToString();
                    func.ExecQuery(detailQuery);

                    tblType = "Executing Query Detail";
                    foreach (string query in listQueryDetails)
                    {
                        lastloop = i;
                        detailQuery = query;
                        fullQuery = query; //Save Log
                        func.ExecQuery(query);

                        i++;
                        //perlu create log untuk simpen row detail mana yg fail 
                    }
                    detailQuery = "";
                }
                #endregion

                #region InsertAutoCodeBatch
                #region Submit pertama kali
                if (formStatus == "Start" && (approvalStatus == "" || approvalStatus == null || approvalStatus == "0"))
                {
                    func.AutoCodeBatch(ListName, ListItemID, header_id);
                    if (ListName.ToUpper().Contains("PURCHASE REQUEST"))
                    {
                        string comment = listItem["Purpose"].ToString();
                        func.InsertApprovalLog(ListName, ListItemID, 1, currentLogin, currentLoginName, "0", comment);
                    }
                    else
                    {
                        func.InsertApprovalLog(ListName, ListItemID, 1, currentLogin, currentLoginName, "0", "");
                    }

                }
                #endregion

                #region Submit revise
                else if (formStatus.ToUpper() == "START" && approvalStatus == "5")
                {
                    string moduleCode = func.GetModuleCode(ListName);
                    #region Untuk modul-modul non commercial
                    HashSet<string> NonCommercials = new HashSet<string> { "M015", "M016", "M017", "M018", "M014", "M020" };
                    if (NonCommercials.Contains(moduleCode))
                    {
                        nintexCloudManager.NonCommercial_StartWorkflow(ListItemID, header_id, moduleCode, ListName);
                        //Task.Run(async () =>
                        //{
                        //    await nintexCloudManager.NonCommercial_StartWorkflow_V2(ListItemID, header_id, moduleCode, ListName);
                        //}).Wait();
                    }
                    string comment = listItem["Revise_x0020_Notes"].ToString();
                    if (ListName.ToUpper().Contains("QCF") || ListName.ToUpper().Contains("PO RELEASE"))
                    {
                        string currLogin = "";
                        string currLoginName = "";
                        string creator = listItem["Creator"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 19, currLogin, currLoginName, "0", comment);
                    }
                    else
                    {
                        func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", comment);
                    }
                    #endregion
                }
                #endregion

                else if (formStatus == "Start")
                {
                    #region Start Workflow
                    var Module_Code = func.GetModuleCode(ListName);
                    HashSet<string> NonCommercials = new HashSet<string> { "M015", "M016", "M017", "M018", "M014", "M020" };
                    #region Modul-modul non commercial
                    if (NonCommercials.Contains(Module_Code))
                    {
                        nintexCloudManager.NonCommercial_StartWorkflow(ListItemID, header_id, Module_Code, ListName);
                        //Task.Run(async () =>
                        //{
                        //    await nintexCloudManager.NonCommercial_StartWorkflow_V2(ListItemID, header_id, Module_Code, ListName);
                        //}).Wait();
                    }
                    #endregion

                    #region selain non commercial
                    else
                    {
                        StartData startData = new StartData();
                        startData.se_headerid = (int)ListItemID;
                        startData.se_tablename = Module_Code;

                        NWCParamModel nwcParamModel = new NWCParamModel();
                        nwcParamModel.startData = startData;
                        //string token = Aprroval.GetToken();
                        NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                        nwc.url = "https://au.nintex.io/workflows/v1/designs/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances";
                        //nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/8a6eb64d-43b7-41f8-8ef8-ee7e5c90b2a4/instances?token=AMdaBAo6P3AEmS0pJ9ZAqw8l2Ieq3OjSMhTs8g0FJfYE6Vi8ztkqTyrsWQD1VERi9ycmUz";
                        nwc.param = nwcParamModel;

                        //StartWorkflowBySystemAccount(nwc);
                        Task.Run(async () => { await Aprroval.StartNWC(nwc); }).Wait();
                        func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", "");
                    }
                    #endregion
                    #endregion

                    #region Insert history log untuk modul-modul non commercial
                    string currLogin = "";
                    string currLoginName = "";
                    if (ListName.ToUpper() == "QCF GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Purpose"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "QCF MKT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Requisition_x0020_Purpose"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "PO GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        string comment = listItem["Requestor_x0020_Notes"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", comment);
                    }
                    else if (ListName.ToUpper() == "PO RELEASE GA IT")
                    {
                        string creator = listItem["Creator"].ToString();
                        SPWeb web1 = SPContext.Current.Web;
                        SPUser user = web.EnsureUser(creator);
                        currLogin = user.LoginName;
                        currLoginName = user.Name;
                        func.InsertApprovalLog(ListName, ListItemID, 1, currLogin, currLoginName, "0", "");
                    }
                    #endregion
                }

                else if (formStatus == "Draft")
                {
                    //if (ListName.ToUpper().Contains("PURCHASE REQUEST"))
                    //{
                    //    string comment = listItem["Purpose"].ToString();
                    //    func.InsertApprovalLog(ListName, ListItemID, 8, currentLogin, currentLoginName, "0", "Draft");
                    //}
                }

                #endregion
                try
                {
                    SPListItem UpdateList = list.GetItemById(ListItemID);

                    if (formStatus != "Draft" && formStatus != "Revise" && formStatus != "Reject")
                    {
                        UpdateList["Form_x0020_Status"] = "Workflow";
                        UpdateList["Transaction_x0020_ID"] = header_id.ToString();
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    }
                    else if (formStatus == "Draft")
                    {
                        UpdateList["Approval_x0020_Status"] = "0";
                        UpdateList["Transaction_x0020_ID"] = header_id.ToString();
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    }
                }
                catch (Exception ex)
                {
                    #region Catch Log Errors
                    var inner = ex.InnerException;
                    LogModel log = new LogModel();
                    log.EventName = actionType;
                    log.ListItemId = ListItemID;
                    log.ListName = ListName;
                    log.SysMessage = ex.GetType().Name + " : " + ex.Message + " | Error Occurred at Updating Form Status Column";
                    log.CompiledQuery = !string.IsNullOrWhiteSpace(detailQuery) ? detailQuery : fullQuery;

                    func.InsertLog(log);
                    return new JavaScriptSerializer().Serialize(log);

                    #endregion
                }

                var successLog = new LogModel()
                {
                    EventName = actionType,
                    ListItemId = ListItemID,
                    ListName = ListName,
                    SysMessage = actionType == "ItemAdded" ? ("Insert data success" + ((dtAttrDetails.Rows.Count > 0) ? ", with details." : ".")) : "Update data success",
                    CompiledQuery = ""
                };
                func.InsertLog(successLog);

                return new JavaScriptSerializer().Serialize(successLog);
            }
            catch (Exception ex)
            {
                #region Log EventReceivers
                var inner = ex.InnerException;
                LogModel log = new LogModel();
                log.EventName = actionType;
                log.ListItemId = ListItemID;
                log.ListName = ListName;
                log.SysMessage = ex.GetType().Name + " : " + ex.Message + " | Stopped at " + (tblType == "Table Header" ? ("column " + lastcol + " at ") : "") + tblType + " (loop: " + lastloop + ")";
                log.CompiledQuery = !string.IsNullOrWhiteSpace(detailQuery) ? detailQuery : fullQuery;

                func.InsertLog(log);
                #endregion
                throw ex;
            }
        }

        [WebMethod]
        public string ApproveRequest_V2(string ListName, int ItemID, string ApprovalOutcome, string InstanceID)
        {
            try
            {
                var listItem = CommonLogic.GetListItemProperties(ListName, ItemID);
                var taskResponder = CommonLogic.GetTaskResponder(ListName, ItemID);
                var TaskApprovalResponse = nintexCloudManager.GetTask_ByInstanceID_Async(InstanceID).GetAwaiter().GetResult();
                var task = TaskApprovalResponse.Tasks.FirstOrDefault(t => t.Name.Contains(listItem.formNo));
                var response = NintexCloudManager.ProcessNACTask(task, taskResponder.taskResponderEmail, ApprovalOutcome);
                return new JavaScriptSerializer().Serialize(response);
            }
            catch(Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [WebMethod]
        public string ApproveRequestNAC(string FormNo, string InstanceID, string Outcome, string Responder)
        {
            try
            {
                var TaskApprovalResponse = nintexCloudManager.GetTasks(InstanceID);
                var task = TaskApprovalResponse.Tasks.FirstOrDefault(t => t.Name.Contains(FormNo));
                var response = NintexCloudManager.ProcessNACTask(task, Responder, Outcome);
                return js.Serialize(response);
            }
            catch (Exception ex)
            {
                return js.Serialize(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [WebMethod]
        public string ApproveRequest(string approvalValue, string ListName, int ListItemID, string comments)
        {

            try
            {
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPWeb oWeb = SPContext.Current.Web;
                SPList list = oWeb.Lists[ListName];
                oWeb.AllowUnsafeUpdates = true;
                web.AllowUnsafeUpdates = true;
                SPListItem listItem = list.GetItemById(ListItemID);
                string CurrApproverLogin = "";
                string CurrApproverLoginName = "";

                string userEmail = "";
                string userName = "";
                //get UserEmail and User name
                CurrApproverLogin = listItem["Approver_x0020_Login_x0020_Accou"].ToString();
                CurrApproverLoginName = listItem["Approver_x0020_Login_x0020_Name"].ToString();
                userName = web.EnsureUser(CurrApproverLogin).Name;
                userEmail = web.EnsureUser(CurrApproverLogin).Email.ToLower();

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID(ListName, ListItemID, "");
                //var dataID = DataID[0];
                string NAC_Guid = resultDataID[0].NAC_Guid;
                string token = Aprroval.GetToken();
                var tasks = Aprroval.GetTasks(token, NAC_Guid);

                Console.WriteLine(js.Serialize(tasks));
                var task = tasks.FirstOrDefault(t => t["name"].Contains($"Item ID: {ListItemID}"));

                string task_id = Convert.ToString(task["id"]);
                IEnumerable<dynamic> assignments = task["taskAssignments"];

                var targetAssignment = assignments.FirstOrDefault(t => t["assignee"].ToLower().Contains(userEmail));

                string assignmentID = Convert.ToString(targetAssignment["id"]);

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var payload = new { outcome = approvalValue };
                var jsonPayload = js.Serialize(payload);
                var stringContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                string url = "https://au.nintex.io/workflows/v2/tasks/" + task_id + "/assignments/" + assignmentID;

                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = stringContent;

                var response = client.SendAsync(request).Result;

                var responseBody = response.Content.ReadAsStringAsync();

                #region Insert Log Data

                oWeb.AllowUnsafeUpdates = true;

                string currentLayer = listItem["Approval_x0020_Status"].ToString();
                //string currentLogin = oWeb.CurrentUser.LoginName;
                //string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;

                new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, CurrApproverLogin, CurrApproverLoginName, currentLayer, comments);
                #endregion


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
        public string ApproveRequestNonCom(string approvalValue, string ListName, int ListItemID, int HeaderID, string comments)
        {
            try
            {
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPWeb oWeb = SPContext.Current.Web;
                SPList list = oWeb.Lists[ListName];
                oWeb.AllowUnsafeUpdates = true;
                web.AllowUnsafeUpdates = true;
                SPListItem listItem = list.GetItemById(ListItemID);
                string CurrApproverLogin = "";
                string CurrApproverLoginName = "";

                string userName = "";
                string userEmail = "";
                if (ListName.ToUpper().Contains("CONTRACT"))            // Ini untuk form custom aspx
                {
                    userEmail = web.CurrentUser.Email.ToLower();
                    userName = web.CurrentUser.Name;
                    ListController.CustomFormUpdateApprover(HeaderID, ListName, oWeb.CurrentUser.LoginName, oWeb.CurrentUser.Name, comments);
                }

                else                                                    // Ini untuk nintex forms
                {
                    CurrApproverLogin = listItem["Approver_x0020_Login_x0020_Accou"].ToString();
                    CurrApproverLoginName = listItem["Approver_x0020_Login_x0020_Name"].ToString();

                    userName = web.EnsureUser(CurrApproverLogin).Name;
                    userEmail = web.EnsureUser(CurrApproverLogin).Email.ToLower();
                }
                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataIDByHeaderID_New(ListName, HeaderID);
                string NAC_Guid = resultDataID[0].NAC_Guid;
                string FormNo = resultDataID[0].Form_No;
                string token = nintexCloudManager.GetToken();
                var tasks = Aprroval.GetTasks(token, NAC_Guid);
                var task = tasks.FirstOrDefault(t => t["name"].Contains($"{FormNo}"));

                string task_id = Convert.ToString(task["id"]);
                IEnumerable<dynamic> assignments = task["taskAssignments"];

                var targetAssignment = assignments.FirstOrDefault(t => t["assignee"].ToLower().Contains(userEmail));

                string assignmentID = Convert.ToString(targetAssignment["id"]);

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var payload = new { outcome = approvalValue };
                var jsonPayload = js.Serialize(payload);
                var stringContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                string url = "https://au.nintex.io/workflows/v2/tasks/" + task_id + "/assignments/" + assignmentID;

                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = stringContent;

                var response = client.SendAsync(request).Result;

                var responseBody = response.Content.ReadAsStringAsync();

                #region insert Log data
                string currentLayer = listItem["Current Layer"].ToString();
                string currentLogin = oWeb.CurrentUser.LoginName;
                string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;
                else
                    ApprovalCode = 7;
                if (ListName != "PO Subcon")
                {
                    new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                }

                if (ListName.ToUpper().Contains("CONTRACT"))        // untuk form custom aspx
                {
                    func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, currentLogin, currentLoginName, currentLayer, comments);
                }
                else                                                // untuk nintex form
                {
                    func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, CurrApproverLogin, CurrApproverLoginName, currentLayer, comments);
                }
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    TaskCompletedBy = userName,
                    Outcome = approvalValue,
                    Comment = string.IsNullOrEmpty(comments) ? "" : comments
                };
                return new JavaScriptSerializer().Serialize(result);
                #endregion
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
        public string ApproveRequestBypass(string approvalValue, string ListName, int ListItemID, string comments, string email, string currentLogin, string currentLoginName)
        {

            try
            {

                //SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
                string userEmail = email;
                //string userName = web.CurrentUser.Name;

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID(ListName, ListItemID, currentLoginName);
                //var dataID = DataID[0];
                string NAC_Guid = resultDataID[0].NAC_Guid;

                string Form_No = resultDataID[0].Form_No;
                string token = Aprroval.GetToken();
                var tasks = Aprroval.GetTasks(token, NAC_Guid);

                Console.WriteLine(js.Serialize(tasks));
                var task = tasks.FirstOrDefault(t => t["name"].Contains(Form_No));

                string task_id = Convert.ToString(task["id"]);
                IEnumerable<dynamic> assignments = task["taskAssignments"];

                var targetAssignment = assignments.FirstOrDefault(t => t["assignee"].ToLower().Contains(userEmail));

                string assignmentID = Convert.ToString(targetAssignment["id"]);

                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var payload = new { outcome = approvalValue };
                var jsonPayload = js.Serialize(payload);
                var stringContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                string url = "https://au.nintex.io/workflows/v2/tasks/" + task_id + "/assignments/" + assignmentID;

                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = stringContent;

                var response = client.SendAsync(request).Result;

                var responseBody = response.Content.ReadAsStringAsync();

                #region Insert Log Data

                SPWeb oWeb = SPContext.Current.Web;
                SPList list = oWeb.Lists[ListName];
                oWeb.AllowUnsafeUpdates = true;

                SPListItem listItem = list.GetItemById(ListItemID);
                string currentLayer = listItem["Approval_x0020_Status"].ToString();
                //string currentLogin = oWeb.CurrentUser.LoginName;
                //string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;

                //new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, currentLogin, currentLoginName, currentLayer, comments);
                #endregion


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
        public string ApprovalAction(string ApprovalValue, string ResponderEmail, string InstanceID, string FormNo)
        {
            try
            {
                var task = nintexCloudManager.GetTaskAssignment(InstanceID, FormNo);
                var processTaskResponse = NintexCloudManager.ProcessNACTask(task.TaskAssignments, ResponderEmail, ApprovalValue);
                return new JavaScriptSerializer().Serialize(new
                {
                    ProsessSuccess = processTaskResponse.Success,
                    InforMessage = processTaskResponse.Message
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
        public string GetApprover(string ListName, int ListItemID)
        {
            var approver = new Utility().GetPendingApprover(ListName, ListItemID);
            return approver;
        }

        [WebMethod]
        public string GetHistoryLog2(string Form_No, int Transaction_ID, string Module_Code)
        {
            var Logs = func.GetHistoryLog(Form_No, Module_Code, Transaction_ID);
            return new JavaScriptSerializer().Serialize(Logs);
        }

        [WebMethod]
        public string GetAttachmentSelfie(int Item_ID)
        {
            var data = Attachment.GetAttachmentSelfie(Item_ID);
            var result = new
            {
                ProcessSuccess = true,
                InfoMessage = "OK",
                dataATC = data,

            };
            return new JavaScriptSerializer().Serialize(result);
        }

        [WebMethod]
        public string GETAuthorLogin(string ListName, int ItemID)
        {
            SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
            SPList list = web.Lists[ListName];
            web.AllowUnsafeUpdates = true;

            SPListItem Item = list.GetItemById(ItemID);

            SPUser user = Utility.GetSPUser(Item, "Created By");

            return user.LoginName;
        }

        [WebMethod]
        public string GetNACTask(string Instance_Id)
        {
            try
            {
                var task = nintexCloudManager.GetTasks(Instance_Id);
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Task = task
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
        public string GetNACTaskAssignment(string Instance_Id)
        {
            try
            {
                var task = Aprroval.GetTasks(Instance_Id);
                var assignments = task.Tasks[0].TaskAssignments;
                return js.Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Assignments = assignments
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
        public String CreateBatchFile(SAPBatchModel model)
        {
            try
            {
                SAPBatchLogic ctrl = new SAPBatchLogic();
                ctrl.CreateBatchFile(model.SAPFolderID, model.headerID, model.fileName);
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
        public string ListData(ListHeaderReportApproval model)
        {
            try
            {
                var items = ctrlGen.ListData(model);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items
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
        public string ListDataNonCommercials(ListHeaderReportApproval model)
        {
            try
            {
                var items = ctrlGen.ListDataNonCommercials(model);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items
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
        public string ListDataCommercials(ListHeaderReportApproval model)
        {
            try
            {
                var items = ctrlGen.ListDataCommercials(model);

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items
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
        public string SPDEV_ListDataApproval(ListHeaderReportApproval model)
        {
            try
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = ctrlGen.SPDEV_ListDataApproval(model)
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

        [WebMethod]
        public string StartNonCommWorkflow(int ItemID, int HeaderID, string ModuleCode, string ListName)
        {
            string response = "";
            bool success = true;
            var message = "";
            try
            {
                success = true;
                message = "OK";
                response = nintexCloudManager.NonCommercial_StartWorkflow(ItemID, HeaderID, ModuleCode, ListName);
            }
            catch (AggregateException ex)
            {
                success = false;
                var errorMessage = ex.Flatten().InnerExceptions.Select(e => e.Message).FirstOrDefault();
                response = ex.InnerException?.Message ?? "None";
            }
            catch (Exception ex)
            {
                success = false;
                message = ex.Message;
                response = ex.InnerException?.Message ?? "None";
            }
            return js.Serialize(new
            {
                Success = success,
                Message = message,
                Response = response
            });
        }

        [WebMethod]
        public string GetTaskApprovalData(string ListName, int ListItemID)
        {
            try
            {
                var resultDataID = Aprroval.GetListDataID_New(ListName, ListItemID);
                string NAC_Guid = resultDataID[0].NAC_Guid;
                string FormNo = resultDataID[0].Form_No;
                string token = Aprroval.GetToken();
                var tasks = Aprroval.GetTasks(token, NAC_Guid);
                var task = tasks.First(x => x["name"].ToString().Contains($"{FormNo}"));
                string task_id = Convert.ToString(task["id"]);
                IEnumerable<dynamic> assignments = task["taskAssignments"];
                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    TaskID = task_id,
                    Assignment = assignments
                    //Param = $"{FormNo}"
                };
                return new JavaScriptSerializer().Serialize(respBody);
            }
            catch (Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = ex.Message
                };
                return new JavaScriptSerializer().Serialize(respBody);
            }
        }

        [WebMethod]
        public string POSubconApprovalAction_V2(string approvalValue, string ListName, int ListItemID, string comments, string approverRole)
        {
            var transactionData = Aprroval.GetListDataID_New(ListName, ListItemID);
            var task = nintexCloudManager.POSubconGetTask(transactionData[0].NAC_Guid, transactionData[0].Form_No);
            if (task == null)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false,
                    Message = $"There are no task found for FormNo: {transactionData[0].Form_No}"
                });
            }
            var task_id = Convert.ToString(task["id"]);
            return "";
        }

        [WebMethod]
        public string POSubconApprovalAction(string approvalValue, string ListName, int ListItemID, string comments, string approverRole)
        {
            try
            {
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = web.Lists[ListName];
                web.AllowUnsafeUpdates = true;
                SPListItem listItem = list.GetItemById(ListItemID);
                //string userEmail = web.CurrentUser.Email.ToLower();
                //string userName = web.CurrentUser.Name;
                string CurrApproverLogin = listItem["Approver_x0020_Login_x0020_Accou"].ToString();
                string CurrApproverLoginName = listItem["Approver_x0020_Login_x0020_Name"].ToString();
                string userName = web.EnsureUser(CurrApproverLogin).Name;
                string userEmail = web.EnsureUser(CurrApproverLogin).Email.ToLower();
                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID_New(ListName, ListItemID);
                string NAC_Guid = resultDataID[0].NAC_Guid;
                string FormNo = resultDataID[0].Form_No;
                int TransactionID = resultDataID[0].ID;
                string token = Aprroval.GetToken();
                var tasks = Aprroval.GetTasks(token, NAC_Guid);

                Console.WriteLine(js.Serialize(tasks));
                var task = tasks.FirstOrDefault(t => t["name"].Contains($"{FormNo}"));
                string task_id = Convert.ToString(task["id"]);
                IEnumerable<dynamic> assignments = task["taskAssignments"];

                var targetAssignment = assignments.FirstOrDefault(t => t["assignee"].ToLower().Contains(userEmail));
                string assignmentID = Convert.ToString(targetAssignment["id"]);
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var payload = new { outcome = approvalValue };
                var jsonPayload = js.Serialize(payload);
                var stringContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                string url = "https://au.nintex.io/workflows/v2/tasks/" + task_id + "/assignments/" + assignmentID;
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
                request.Content = stringContent;
                var response = client.SendAsync(request).Result;
                var responseBody = response.Content.ReadAsStringAsync();

                #region Insert Log Data
                //SPWeb oWeb = SPContext.Current.Web;
                //SPList list = oWeb.Lists[ListName];
                //oWeb.AllowUnsafeUpdates = true;
                //SPListItem listItem = list.GetItemById(ListItemID);
                string currentLayer = listItem["Current_x0020_Layer"].ToString();
                string currentLogin = web.CurrentUser.LoginName;
                //string currentLoginName = oWeb.CurrentUser.Name;
                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;
                //func.POSubconInsertApprovalLog(ListName, TransactionID, ApprovalCode, CurrApproverLogin, CurrApproverLoginName, currentLayer, comments, approverRole);
                #endregion

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    TaskOutcome = approvalValue,
                    TaskCompletedBy = CurrApproverLoginName,
                    Comment = comments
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
        public string UpdateAttachmentFromBase64String(string List_Name, int Item_ID, string Base64, string File_Name, string Extension)
        {
            var outputString = "";
            try
            {
                string Url_Site = SPContext.Current.Site.Url;
                string File_Name_WithExt = File_Name + "." + Extension;
                //string Full_Path = Server.MapPath("~/Subcon/") + File_Name;
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {
                    using (SPSite site = new SPSite(Url_Site))
                    {
                        using (SPWeb web = site.OpenWeb())
                        {
                            web.AllowUnsafeUpdates = true;
                            SPList list = web.Lists[List_Name];
                            SPListItem item = list.GetItemById(Item_ID);
                            SPAttachmentCollection attchList = item.Attachments;
                            int countElem = attchList.Count;
                            if (countElem > 0)
                            {
                                for (int i = 0; i < countElem; i++)
                                {
                                    string currAttch = attchList[i];
                                    if (currAttch.ToUpper() == File_Name_WithExt.ToUpper())
                                    {
                                        attchList.Delete(File_Name_WithExt);
                                        break;
                                    }
                                }
                            }
                            byte[] contentData = Convert.FromBase64String(Base64);
                            item.Attachments.Add(File_Name_WithExt, contentData);

                            item.Update();
                            web.AllowUnsafeUpdates = false;
                            //System.Threading.Thread.Sleep(TimeSpan.FromSeconds(10));
                        }
                    }
                });

                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    AttachmentURL = Url_Site + "/Lists/" + List_Name + "/Attachments/" + Item_ID.ToString() + "/" + File_Name_WithExt
                };

                outputString = new JavaScriptSerializer().Serialize(respBody);
            }

            catch (Exception ex)
            {
                var respBody = new
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };

                outputString = new JavaScriptSerializer().Serialize(respBody);
            }
            return outputString;
        }

        [WebMethod]
        public string SPList_GetDetailsValue(string listName, int itemID, string xmlAttribute)
        {
            string output = "";
            try
            {
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = web.Lists[listName];
                SPListItem listItem = list.GetItemById(itemID);
                string xmlDetails = listItem["Details"].ToString();
                List<string> itemTextValue = CommonLogic.GetXMLAttributesValue(listName, itemID, xmlAttribute);
                var respBody = new
                {
                    Success = true,
                    Message = "OK",
                    AttributeValues = itemTextValue
                };
                output = new JavaScriptSerializer().Serialize(respBody);
            }
            catch (Exception ex)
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

        [WebMethod]
        public string GetBase64Attachment(string ListName, int ItemID, string FileName)
        {
            try
            {
                var getBase64response = new SharePointManager().RetrieveAttachmentBase64(Utility.SpSiteUrl, ListName, ItemID, FileName);
                if (!Convert.ToBoolean(getBase64response["Success"]))
                {
                    return new JavaScriptSerializer().Serialize(new
                    {
                        Success = false,
                        Message = getBase64response["Message"].ToString()
                    });
                }
                return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 }.Serialize(new
                {
                    Success = true,
                    Message = "OK",
                    base64 = getBase64response["Base64"].ToString()
                });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [WebMethod]
        public string GetTask_ByInstanceID(string InstanceID, string TransactionNo)
        {
            try
            {
                var TaskApprovalResponse = nintexCloudManager.GetTask_ByInstanceID_Async(InstanceID).Result;
                var task = TaskApprovalResponse.Tasks.FirstOrDefault(t => t.Name.Contains(TransactionNo));
                return new JavaScriptSerializer().Serialize(new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    TaskName = task.Name,
                    TaskID = task.Id,
                    Assignment = task.TaskAssignments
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
        public string SendEmail(string Requester_Name, string Receiver, int Item_ID, string PO_Number)
        {
            try
            {
                var base64Response = new SharePointManager().RetrieveAttachmentBase64(Utility.SpSiteUrl, "PO Subcon Sales Force", Item_ID, PO_Number);
                if (!Convert.ToBoolean(base64Response["Success"]))
                {
                    return new JavaScriptSerializer().Serialize(new
                    {
                        Success = false,
                        Message = base64Response["Message"].ToString()
                    });
                }

                func.SendEmail(Receiver, base64Response["Base64"].ToString(), PO_Number, Requester_Name);
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = true, InfoMessage = "OK" });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new { ProcessSuccess = false, InfoMessage = ex.Message });
            }
        }
    }
}
