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
using Daikin.BusinessLogics.Common.Model;
using System.Net.Http;
using System.Net.Http.Headers;
using Daikin.API.Areas.Common.Models;
using Daikin.APILogics.Common;
using System.IO;

namespace Daikin.Application.Layouts.WebServices {
    [WebService(Namespace = "http://spdev:3473/",
                Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class NACWebService: WebService {
        CommonLogic func = new BusinessLogics.Common.CommonLogic();
        ReportApprovalController ctrlGen = new ReportApprovalController();
        List<AttachmentURLModel> list_attachment = new List<AttachmentURLModel>();

        [WebMethod]
        public string GetSPUrl()
        {
            return SPContext.Current.Web.Url;
        }

        [WebMethod]
        public string HelloWorld(string user)
        {
            return $"Hello {user}";
        }

        [WebMethod]
        public string UpdateListItem(CommonUpdateModel model)
        {
            try
            {
                string SiteUrl = SPContext.Current.Web.Url;

                SPSecurity.RunWithElevatedPrivileges(() =>
                {
                    using (SPSite site = new SPSite(SiteUrl))
                    {
                        using (SPWeb web = site.OpenWeb())
                        {
                            web.AllowUnsafeUpdates = true;
                            SPList list = web.Lists[model.ListName];
                            SPListItem oListItem = list.GetItemById(model.ListItemId);
                            if (model.ListName == "PO Subcon Sales Force")
                            {
                                oListItem["Workflow_x0020_Status"] = model.WorkflowStatus;
                                oListItem["Approval_x0020_Status"] = model.ApprovalStatus;
                                oListItem["Approver_x0020_Name"] = model.ApproverName;
                                oListItem["Approver_x0020_Email"] = model.ApproverEmail;
                                oListItem["Approver_x0020_Role"] = model.ApproverRole;
                                oListItem["Status"] = model.FormStatus;
                            }
                            else
                            {
                                oListItem["Form_x0020_Status"] = model.FormStatus;
                                oListItem["Workflow_x0020_Status"] = model.WorkflowStatus;
                                oListItem["Approval_x0020_Status"] = model.ApprovalStatus;
                            }
                            oListItem.Update();
                            web.AllowUnsafeUpdates = false;

                        }
                    }
                });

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
        public string GenerateAttachmentXML(string po_number, List<string> attachmentArray, string url_site, string list_name)
        {
            var outputString = "";
            try
            {
                string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
                int i = 1;
                foreach (var att in attachmentArray)
                {
                    xml += "<Item><no type=\"System.Int32\">" + i.ToString() + "</no>";
                    xml += "<po_attach type=\"System.String\">" + att + "</po_attach>";
                    xml += "</Item>";
                    i++;
                }
                xml += "</Items></RepeaterData>";

                int item_id = func.GetItemID_ByPONumber(po_number);
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {
                    using (SPSite site = new SPSite(url_site))
                    {
                        using (SPWeb web = site.OpenWeb())
                        {
                            web.AllowUnsafeUpdates = true;
                            SPList list = web.Lists[list_name];
                            SPListItem item = list.GetItemById(item_id);
                            item["Link Attachment"] = xml;
                            item.Update();
                            web.AllowUnsafeUpdates = false;
                            System.Threading.Thread.Sleep(TimeSpan.FromSeconds(10));
                        }
                    }
                });

                var respBody = new
                {
                    Success = true,
                    Message = "OK"
                };
                outputString = new JavaScriptSerializer().Serialize(respBody);
            }
            catch(Exception ex)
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
        public string UpdateAttachmentFromBase64String(string List_Name, int Item_ID, string Base64, 
                                                       string File_Name, string Extension)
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
        public string UploadFileInCustomListFromBase64String(string List_Name, int item_ID, string Base64, string Url_Site, string File_Name)
        {
            var outputString = "";
            try
            {
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {
                    using(SPSite site = new SPSite(Url_Site))
                    {
                        using(SPWeb web = site.OpenWeb())
                        {
                            web.AllowUnsafeUpdates = true;
                            SPList list = web.Lists[List_Name];
                            SPListItem item = list.GetItemById(item_ID);
                            SPAttachmentCollection attchList = item.Attachments;
                            int countElem = attchList.Count;
                            if(countElem > 0)
                            {
                                for(int i = 0; i < countElem; i++)
                                {
                                    string currAttch = attchList[i];
                                    if(currAttch.ToUpper() == File_Name.ToUpper())
                                    {
                                        attchList.Delete(File_Name);
                                        break;
                                    }
                                }
                            }
                            byte[] contentData = Convert.FromBase64String(Base64);
                            item.Attachments.Add(File_Name, contentData);
                            web.AllowUnsafeUpdates = false;
                            System.Threading.Thread.Sleep(TimeSpan.FromSeconds(10));
                        }
                    }
                });

                var respBody = new
                {
                    Success = true,
                    Message ="OK"
                };

                outputString = new JavaScriptSerializer().Serialize(respBody);
            }

            catch(Exception ex)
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
        public string SaveUpdate(string ListName, int ListItemID)
        {
            
            //string form_status = "";
            //int ID = 0;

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

                string currentLogin = Utility.GetSPUser(listItem, "Created By").LoginName;
                string currentLoginName = Utility.GetSPUser(listItem, "Created By").Name;

                listItem["Author"] = currentLogin;

                string vendorName = "";
                if (ListName == "Purchase Request GA IT" || ListName == "Purchase Request MKT")
                {
                    vendorName = "";

                }
                else
                {
                    //vendorName = (String)listItem["Vendor_x0020_Name"];
                    vendorName = "";
                }

                string sql = string.Empty;
                List<string> values = new List<string>();

                int i = 0;
                tblType = "Table Header";
                if ((formStatus == "Start" || formStatus == "Draft") &&  (approvalStatus == "" || approvalStatus == null))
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
                    values.Add("'" + currentLogin +"'");

                    sql += ")";

                    string combineValues = string.Join(",", values);

                    fullQuery = sql + " OUTPUT inserted.ID VALUES (" + combineValues + ")";
                }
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
                    

                    fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And Is_New = 1";
                }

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
                if (formStatus == "Start" && (approvalStatus == "" || approvalStatus == null || approvalStatus == "0"))
                {
                    func.AutoCodeBatch(ListName, ListItemID, header_id);
                }
                else if (formStatus == "Start")
                {
                    #region Start Workflow

                    var Module_Code = func.GetModuleCode(ListName);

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
                    Task.Run(async () => { await new Aprroval().StartNWC(nwc); }).Wait();
                    #endregion

                    func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", "");
                }
                #endregion

                try
                {
                    SPListItem UpdateList = list.GetItemById(ListItemID);

                    if (formStatus != "Draft" && formStatus != "Revise" && formStatus != "Reject")
                    {
                        UpdateList["Form_x0020_Status"] = "Workflow";
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    } else if (formStatus == "Draft")
                    {
                        UpdateList["Approval_x0020_Status"] = "0";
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
        public string SaveUpdateNonCommercials(string ListName, int ListItemID, int isMarketingTable)
        {

            //string form_status = "";
            //int ID = 0;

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
                DataTable dtAttrDetailsMarketing = func.GetMappingAttributeDetailsNonCom(ListName, isMarketingTable);

                //get form status && Approval Status
                string formStatus = (String)listItem["Form_x0020_Status"];
                string approvalStatus = (String)listItem["Approval_x0020_Status"];

                string currentLogin = Utility.GetSPUser(listItem, "Created By").LoginName;
                string currentLoginName = Utility.GetSPUser(listItem, "Created By").Name;

                listItem["Author"] = currentLogin;

                string vendorName = "";


                string sql = string.Empty;
                List<string> values = new List<string>();

                int i = 0;
                tblType = "Table Header";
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


                    fullQuery = sql + " OUTPUT inserted.ID WHERE Item_ID = " + ListItemID + " And Is_New = 1";
                }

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
                if (formStatus == "Start" && (approvalStatus == "" || approvalStatus == null || approvalStatus == "0"))
                {
                    func.AutoCodeBatch(ListName, ListItemID, header_id);
                }
                else if (formStatus == "Start")
                {
                    #region Start Workflow

                    var Module_Code = func.GetModuleCode(ListName);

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
                    Task.Run(async () => { await new Aprroval().StartNWC(nwc); }).Wait();
                    #endregion

                    func.InsertApprovalLog(ListName, ListItemID, 19, currentLogin, currentLoginName, "0", "");
                }
                #endregion

                try
                {
                    SPListItem UpdateList = list.GetItemById(ListItemID);

                    if (formStatus != "Draft" && formStatus != "Revise" && formStatus != "Reject")
                    {
                        UpdateList["Form_x0020_Status"] = "Workflow";
                        UpdateList.Update();

                        web.AllowUnsafeUpdates = false;
                    }
                    else if (formStatus == "Draft")
                    {
                        UpdateList["Approval_x0020_Status"] = "0";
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
        public string ApproveRequest(string approvalValue, string ListName, int ListItemID, string comments)
        {
            try
            {

                SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
                string userEmail = web.CurrentUser.Email.ToLower();
                string userName = web.CurrentUser.Name;

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID(ListName, ListItemID);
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

                string url = "https://au.nintex.io/workflows/v2/tasks/"+task_id+"/assignments/"+assignmentID;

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
                string currentLogin = oWeb.CurrentUser.LoginName;
                string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;

                // PO subcon insert history log directly via workflow
                if (ListName != "PO Subcon")
                {
                    new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                    func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, currentLogin, currentLoginName, currentLayer, comments);
                }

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

                SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
                string userEmail = web.CurrentUser.Email.ToLower();
                string userName = web.CurrentUser.Name;

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataIDByHeaderID(ListName, HeaderID);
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

                SPWeb oWeb = SPContext.Current.Web;
                SPList list = oWeb.Lists[ListName];
                oWeb.AllowUnsafeUpdates = true;

                SPListItem listItem = list.GetItemById(ListItemID);
                string currentLayer = listItem["Approval_x0020_Status"].ToString();
                string currentLogin = oWeb.CurrentUser.LoginName;
                string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;

                if(ListName != "PO Subcon")
                {
                    new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                }
                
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
        public string POSubconApprovalAction(string approvalValue, string ListName, int ListItemID, string comments, string approverRole)
        {
            try
            {

                SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
                string userEmail = web.CurrentUser.Email.ToLower();
                string userName = web.CurrentUser.Name;

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID(ListName, ListItemID);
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
                ListName = ListName == "PO Subcon" ? "PO Subcon Sales Force" : ListName;
                SPWeb oWeb = SPContext.Current.Web;
                SPList list = oWeb.Lists[ListName];
                oWeb.AllowUnsafeUpdates = true;

                SPListItem listItem = list.GetItemById(ListItemID);
                string currentLayer = listItem["Approval_x0020_Status"].ToString();
                string currentLogin = oWeb.CurrentUser.LoginName;
                string currentLoginName = oWeb.CurrentUser.Name;

                int ApprovalCode = 0;
                if (approvalValue == "Approve")
                    ApprovalCode = 7;
                else if (approvalValue == "Revise")
                    ApprovalCode = 5;
                else if (approvalValue == "Reject")
                    ApprovalCode = 6;

                // PO subcon insert history log directly via workflow
                //if (ListName != "PO Subcon")
                //{
                //    new Utility().GetPendingApproverReplace(ListName, ListItemID, userName);
                //    func.InsertApprovalLog(ListName, ListItemID, ApprovalCode, currentLogin, currentLoginName, currentLayer, comments);
                //}

                func.POSubconInsertApprovalLog(ListName, ListItemID, ApprovalCode, currentLoginName, currentLayer, comments, approverRole);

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
        public string ApproveRequestBypass(string approvalValue, string ListName, int ListItemID, string comments, string email, string currentLogin, string currentLoginName)
        {

            try
            {

                //SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
                string userEmail = email;
                //string userName = web.CurrentUser.Name;

                JavaScriptSerializer js = new JavaScriptSerializer();
                var resultDataID = Aprroval.GetListDataID(ListName, ListItemID);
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
        public string GetApprover(string ListName, int ListItemID)
        {
            var approver = new Utility().GetPendingApprover(ListName, ListItemID);
            return approver;
        }

        [WebMethod]
        public string GetHistoryLog2(string Form_No)
        {
            var Logs = func.GetHistoryLog(Form_No, "");
            return new JavaScriptSerializer().Serialize(Logs);
        }

        [WebMethod]
        public string GetAttachmentSelfie(int Item_ID)
        {
            var data = new Attachment().GetAttachmentSelfie(Item_ID);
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
            SPWeb web = new SPSite(Utility.SpSiteUrl_DEV).OpenWeb();
            SPList list = web.Lists[ListName];
            web.AllowUnsafeUpdates = true;

            SPListItem Item = list.GetItemById(ItemID);

            SPUser user = Utility.GetSPUser(Item, "Created By");

            return user.LoginName;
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
    }
}
