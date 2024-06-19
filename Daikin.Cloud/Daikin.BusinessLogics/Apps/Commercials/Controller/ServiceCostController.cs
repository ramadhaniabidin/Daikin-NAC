using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Commercials.Controller
{
    public class ServiceCostController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();
        SharePointManager sp = new SharePointManager();
        public string SPList = "Commercials";

        public void SaveInbound(int Header_ID)
        {
            //usp_ServiceCostInbounds_SaveUpdate
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_ServiceCostInbounds_SaveUpdate";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public List<OptionModel> BindingMasterSPListVendorLC(string ExpenseType)
        {
            try
            {
                List<OptionModel> listOption = new List<OptionModel>();
                SPWeb web = SPContext.Current.Web;
                SPList list = web.Lists[new Guid("85466adb-06d0-4b95-a8d0-1ecdc475f3ea")];
                var q = new SPQuery()
                {
                    Query = @"<Where><Eq><FieldRef Name='Criteria_x003a_Title' /><Value Type='Lookup'>" +
                                ExpenseType.ToUpper() + "</Value></Eq></Where>"
                };

                var r = list.GetItems(q);
                dt = new DataTable();
                dt = r.GetDataTable();
                OptionModel data = new OptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = true;
                listOption.Add(data);


                foreach (DataRow row in dt.Rows)
                {
                    data = new OptionModel();
                    data.Code = Utility.GetStringValue(row, "Title");
                    data.Name = Utility.GetStringValue(row, "Combine");
                    listOption.Add(data);
                }
                return listOption;

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public List<ServiceCostRemarks> GetRemarks(int Header_ID)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_ServiceCostRemarks_ListByID";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                return Utility.ConvertDataTableToList<ServiceCostRemarks>(dt);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<ServiceCostDetail> GetDetail(int Header_ID)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_ServiceCostDetail_ListByID";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                return Utility.ConvertDataTableToList<ServiceCostDetail>(dt);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public ServiceCostHeader GetDataHeader(string Form_No)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_ServiceCostHeader_GetData";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Form_No", Form_No);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                if (dt.Rows.Count > 0)
                {
                    return Utility.ConvertDataTableToList<ServiceCostHeader>(dt)[0];
                }
                else
                {
                    return new ServiceCostHeader();
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public int SaveSPList(string SiteUrl, ServiceCostHeader h, int TotalItems, string Status)
        {
            int ListItemId = h.Item_ID;
            SPWeb web = new SPSite(SiteUrl).OpenWeb();
            SPList list = web.Lists[SPList];
            web.AllowUnsafeUpdates = true;

            SPListItem item;

            if (ListItemId == 0)
            {
                item = list.Items.Add();
                item["Title"] = h.Form_No;
                item["Date Process"] = DateTime.Now;
                item["Requester Name"] = h.Requester_Name;
                item["Requester Email"] = h.Requester_Email;
                item["Requester Account"] = h.Requester_Account;
                item["Requester Branch"] = h.Branch;
                item["Form Type"] = "SC";
                item["Status"] = Status;
                item["Current Layer"] = 0;
                item["Total Items"] = TotalItems;
                item["Grand Total"] = h.Grand_Total;
            }
            else
            {
                item = list.GetItemById(ListItemId);
                if (h.ID > 0) item["Transaction ID"] = h.ID;
                item["Status"] = Status;
                item["Grand Total"] = h.Grand_Total;
            }
            item.Update();
            ListItemId = item.ID;
            web.AllowUnsafeUpdates = false;

            return ListItemId;
        }

        public void NotifAccountingMIRO(int ListItemId, string MiroNo, string NintexNo)
        {
            string SiteUrl = new Utility().GetConfigValue("SiteUrl");
            SPWeb web = new SPSite(SiteUrl).OpenWeb();
            SPList list = web.Lists[SPList];
            web.AllowUnsafeUpdates = true;

            SPListItem item;
            item = list.GetItemById(ListItemId);
            item["Status"] = "1";
            item["Notify"] = "2";
            item["MIRO No"] = MiroNo;
            item["Nintex No"] = NintexNo;

            item.Update();
            ListItemId = item.ID;
            web.AllowUnsafeUpdates = false;

        }

        public List<WHTOptionModel> BindingMasterSPListWHT()
        {
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {

                    SPList list = web.Lists["Master WHT"];
                    SPListItemCollection items = list.Items;
                    dt = new DataTable();
                    dt = items.GetDataTable();
                });
                List<WHTOptionModel> listOption = new List<WHTOptionModel>();
                WHTOptionModel data = new WHTOptionModel();
                int ct = 0;
                foreach (DataRow row in dt.Rows)
                {
                    data = new WHTOptionModel();
                    data.Code = Utility.GetStringValue(row, "Title");
                    data.Name = Utility.GetStringValue(row, "Name");
                    data.Percentage = Utility.GetDecimalValue(row, "Percentage");
                    if (ct == 0)
                    {
                        data.Selected = true;
                    }
                    else
                    {
                        data.Selected = false;
                    }
                    listOption.Add(data);
                    ct++;
                }
                return listOption;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<VATOptionModel> BindingMasterSPListVAT()
        {
            List<VATOptionModel> listOption = new List<VATOptionModel>();
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {

                    SPList list = web.Lists["Master VAT"];
                    SPListItemCollection items = list.Items;
                    dt = new DataTable();
                    dt = items.GetDataTable();
                });


                VATOptionModel data = new VATOptionModel();

                foreach (DataRow row in dt.Rows)
                {
                    data = new VATOptionModel();
                    data.Code = Utility.GetStringValue(row, "Title");
                    data.Name = Utility.GetStringValue(row, "Name");
                    data.VAT_Percent = Utility.GetStringValue(row, "Percentage");
                    data.Order_x0020_Id = Utility.GetIntValue(row, "Order_x0020_Id");
                    if (data.Order_x0020_Id == 1)
                    {
                        data.Selected = true;
                    }
                    else
                    {
                        data.Selected = false;
                    }
                    listOption.Add(data);
                }
                return listOption.OrderBy(o => o.Order_x0020_Id).ToList();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PPJKOptionModel> BindingMasterSPListPPJK()
        {
            List<PPJKOptionModel> listOption = new List<PPJKOptionModel>();
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {

                    SPList list = web.Lists["Master PPJK"];
                    SPListItemCollection items = list.Items;
                    dt = new DataTable();
                    dt = items.GetDataTable();
                });


                PPJKOptionModel data = new PPJKOptionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Curr = "";
                data.Category = "";
                data.Bank_Account_No = "";
                data.Bank_Key = "";
                data.Bank_Name = "";
                listOption.Add(data);


                foreach (DataRow row in dt.Rows)
                {
                    data = new PPJKOptionModel();
                    data.Code = Utility.GetStringValue(row, "Code");
                    data.Name = data.Code + " - " + Utility.GetStringValue(row, "Bank_x0020_Account_x0020_Name");
                    data.Curr = Utility.GetStringValue(row, "Curr");
                    data.Category = Utility.GetStringValue(row, "Category");
                    data.Bank_Account_No = Utility.GetStringValue(row, "Title");
                    data.Bank_Key = Utility.GetStringValue(row, "Bank_x0020_Key");
                    listOption.Add(data);
                }
                return listOption;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<ServiceCostConditionModel> BindingMasterSPListCondition(bool isSelected)
        {
            List<ServiceCostConditionModel> listOption = new List<ServiceCostConditionModel>();
            try
            {
                SPWeb web = SPContext.Current.Web;
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {

                    SPList list = web.Lists["Master Service Cost Condition"];
                    SPListItemCollection items = list.Items;
                    dt = new DataTable();
                    dt = items.GetDataTable();
                });


                ServiceCostConditionModel data = new ServiceCostConditionModel();
                data.Code = "";
                data.Name = "Please Select";
                data.Selected = isSelected;
                data.Title = "";
                data.ID = "0";
                listOption.Add(data);


                foreach (DataRow row in dt.Rows)
                {
                    data = new ServiceCostConditionModel();
                    data.Code = Utility.GetStringValue(row, "ID");
                    data.Name = Utility.GetStringValue(row, "Combine");
                    data.ID = Utility.GetStringValue(row, "ID");
                    data.Title = Utility.GetStringValue(row, "Title");
                    data.Selected = false;
                    listOption.Add(data);
                }
                return listOption;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateRemarks(List<ServiceCostRemarks> listRemarks, string CurrentLoginName)
        {
            try
            {
                db.OpenConnection(ref conn, true);
                foreach (ServiceCostRemarks r in listRemarks)
                {
                    if (string.IsNullOrEmpty(r.Outcome) && string.IsNullOrEmpty(r.Reason_Rejection))
                    {
                        db.CloseConnection(ref conn);
                        throw new Exception("Please tick if OK for " + r.Remarks + "\n if not, then specify the reason of rejection");
                    }

                    db.cmd.CommandText = "dbo.usp_ServiceCostRemarks_Update";
                    db.cmd.CommandType = CommandType.StoredProcedure;
                    db.cmd.Parameters.Clear();
                    db.AddInParameter(db.cmd, "Outcome", r.Outcome);
                    db.AddInParameter(db.cmd, "Reason", r.Reason_Rejection);
                    db.AddInParameter(db.cmd, "ID", r.ID);
                    db.AddInParameter(db.cmd, "Modified_By", CurrentLoginName);

                    db.cmd.ExecuteNonQuery();
                }
                db.CloseConnection(ref conn, true);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public string KoreksiAttachment()
        {
            string query = "";
            string ListId = "193,194,195,196,197,198,199,200,201,202,203,206,207";
            foreach (string s in ListId.Split(','))
            {
                string AttachmentList = sp.GetAllAttachmentByListName("Commercials", Convert.ToInt32(s), "https://sp3.daikin.co.id:8443");
                int i = 1;
                foreach (string attach in AttachmentList.Split(';'))
                {
                    if (!string.IsNullOrEmpty(attach))
                    {
                        string fileName = System.IO.Path.GetFileName(attach);
                        db.OpenConnection(ref conn);
                        db.cmd.CommandText = "UPDATE ServiceCostDetail SET [File_Name] = '" + fileName + "'";
                        db.cmd.CommandText += ", Attachment_Url = '" + attach.Replace("https://sp.daikin.co.id:8443", "") + "'";
                        db.cmd.CommandText += " FROM ServiceCostHeader a inner join ServiceCostDetail b";
                        db.cmd.CommandText += " ON b.Header_ID = a.ID";
                        db.cmd.CommandText += " WHERE b.Item_ID = " + s + " AND b.[No] = " + i.ToString();
                        query += Environment.NewLine + db.cmd.CommandText;

                        Console.WriteLine(query);

                        db.CloseConnection(ref conn);
                        i++;
                    }
                }
            }
            return query;
        }

        //public void SaveDetail(List<ServiceCostDetail> listDetail, NintexApprovalModel ntx, string Modified_By)
        //{
        //    try
        //    {
        //        db.OpenConnection(ref conn, true);
        //        foreach (ServiceCostDetail d in listDetail)
        //        {
        //            #region SaveDetails
        //            if (string.IsNullOrEmpty(d.WHT_Type_Code))
        //            {
        //                db.CloseConnection(ref conn);
        //                throw new Exception("Please select the WHT Type for BL No. " + d.BL_No);
        //            }

        //            db.cmd.CommandText = "dbo.[usp_ServiceCostDetail_SaveUpdate]";
        //            db.cmd.CommandType = CommandType.StoredProcedure;
        //            db.cmd.Parameters.Clear();

        //            db.AddInParameter(db.cmd, "ID", d.ID);
        //            db.AddInParameter(db.cmd, "No", d.No);
        //            db.AddInParameter(db.cmd, "Header_ID", ntx.Transaction_ID);
        //            db.AddInParameter(db.cmd, "Form_No", ntx.FormNo);
        //            db.AddInParameter(db.cmd, "Document_Date", d.Document_Date);
        //            db.AddInParameter(db.cmd, "Ref_Type", d.Ref_Type);
        //            db.AddInParameter(db.cmd, "Ref_No", d.Ref_No);
        //            db.AddInParameter(db.cmd, "BL_No", d.BL_No);
        //            db.AddInParameter(db.cmd, "FOB_No", d.FOB_No);
        //            db.AddInParameter(db.cmd, "Vendor_No", d.Vendor_No);
        //            db.AddInParameter(db.cmd, "Vendor_Name", d.Vendor_Name);
        //            db.AddInParameter(db.cmd, "Vendor_Invoice_No", d.Vendor_Invoice_No);

        //            db.AddInParameter(db.cmd, "Condition_Code", d.Condition_Code);
        //            db.AddInParameter(db.cmd, "Condition_Name", d.Condition_Name);
        //            db.AddInParameter(db.cmd, "Text", d.Text);
        //            db.AddInParameter(db.cmd, "VAT_Type", d.VAT_Type);

        //            db.AddInParameter(db.cmd, "VAT_No", d.VAT_No);
        //            db.AddInParameter(db.cmd, "VAT_Percent", d.VAT_Percent);
        //            db.AddInParameter(db.cmd, "VAT_Amount", d.VAT_Amount);
        //            db.AddInParameter(db.cmd, "Freight_Cost", d.Freight_Cost);
        //            db.AddInParameter(db.cmd, "Tax_Base_Amount", d.Tax_Base_Amount);
        //            db.AddInParameter(db.cmd, "WHT_Type_Code", d.WHT_Type_Code);
        //            db.AddInParameter(db.cmd, "WHT_Type_Name", d.WHT_Type_Name);
        //            db.AddInParameter(db.cmd, "WHT_Amount", d.WHT_Amount);
        //            db.AddInParameter(db.cmd, "Total_Amount", d.Total_Amount);
        //            db.AddInParameter(db.cmd, "Modified_By", Modified_By);
        //            db.AddInParameter(db.cmd, "Assignment", d.Assignment);

        //            //db.AddInParameter(db.cmd, "File_Name", d.File_Name);
        //            //db.AddInParameter(db.cmd, "Attachment_Url", "/Lists/" + SPList + "/Attachments/" + h.Item_ID.ToString() + "/" + d.File_Name);
        //            db.cmd.ExecuteNonQuery();

        //            //string PathFile = ServerPath + d.File_Name;
        //            //sp.UploadFileInCustomList(SPList, h.Item_ID, PathFile, SiteUrl);
        //            #endregion  
        //        }
        //        db.CloseConnection(ref conn, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        db.CloseConnection(ref conn);
        //        throw ex;
        //    }
        //}
        public int Save(ServiceCostHeader h, List<ServiceCostDetail> listDetail, string SiteUrl, string ServerPath)
        {
            try
            {
                if (string.IsNullOrEmpty(h.Form_No))
                {
                    //SCyymm000x
                    db.OpenConnection(ref conn);
                    h.Form_No = db.Autocounter("Form_No", "ServiceCostHeader", "Form_No", "LC" + DateTime.Now.ToString("yyMM"), 4);
                    db.CloseConnection(ref conn);
                    h.Item_ID = 0;
                }
                h.Grand_Total = listDetail.Sum(s => s.Total_Amount);
                h.Item_ID = SaveSPList(SiteUrl, h, listDetail.Count, "-"); //1 Trigger WF

                #region Upload OA Summary Attachment
                //string PathFile = ServerPath + h.OA_Summary_FileName;
                //sp.UploadFileInCustomList(SPList, h.Item_ID, PathFile, SiteUrl);
                #endregion  

                db.OpenConnection(ref conn, true);
                #region Header
                db.cmd.CommandText = "dbo.usp_ServiceCostHeader_SaveUpdate";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Form_No", h.Form_No);
                db.AddInParameter(db.cmd, "Requester_Name", h.Requester_Name);
                db.AddInParameter(db.cmd, "Requester_Email", h.Requester_Email);
                db.AddInParameter(db.cmd, "Trading_Partner_Code", h.Trading_Partner_Code);
                db.AddInParameter(db.cmd, "Plant_Code", h.Plant_Code);
                db.AddInParameter(db.cmd, "PPJK_Code", h.PPJK_Code);
                db.AddInParameter(db.cmd, "Buss_Place_Code", h.Buss_Place_Code);
                db.AddInParameter(db.cmd, "Expense_Type_Code", h.Expense_Type_Code);
                db.AddInParameter(db.cmd, "Grand_Total", h.Grand_Total);
                db.AddInParameter(db.cmd, "Item_ID", h.Item_ID);
                db.AddInParameter(db.cmd, "Approval_Status", h.Approval_Status);
                db.AddInParameter(db.cmd, "Modified_By", h.Modified_By);
                db.AddInParameter(db.cmd, "Trading_Partner_Name", h.Trading_Partner_Name);
                db.AddInParameter(db.cmd, "Plant_Name", h.Plant_Name);
                db.AddInParameter(db.cmd, "PPJK_Name", h.PPJK_Name);
                db.AddInParameter(db.cmd, "Buss_Place_Name", h.Buss_Place_Name);
                db.AddInParameter(db.cmd, "Expense_Type_Name", h.Expense_Type_Name);
                db.AddInParameter(db.cmd, "PPJK_Curr", h.PPJK_Curr);
                db.AddInParameter(db.cmd, "PPJK_Category", h.PPJK_Category);
                db.AddInParameter(db.cmd, "Bank_Account_No", h.Bank_Account_No);
                db.AddInParameter(db.cmd, "Bank_Key_ID", h.Bank_Key_ID);
                //db.AddInParameter(db.cmd, "OA_Summary_Attachment", "/Lists/" + SPList + "/Attachments/" + h.Item_ID.ToString() + "/" + h.OA_Summary_FileName);
                //db.AddInParameter(db.cmd, "OA_Summary_FileName", h.OA_Summary_FileName);

                int Header_ID = Convert.ToInt32(db.cmd.ExecuteScalar());
                h.ID = Header_ID;

                #endregion

                #region Detail
                foreach (ServiceCostDetail d in listDetail)
                {
                    db.cmd.CommandText = "dbo.[usp_ServiceCostDetail_SaveUpdate]";
                    db.cmd.CommandType = CommandType.StoredProcedure;
                    db.cmd.Parameters.Clear();

                    db.AddInParameter(db.cmd, "ID", d.ID);
                    db.AddInParameter(db.cmd, "No", d.No);
                    db.AddInParameter(db.cmd, "Header_ID", h.ID);
                    db.AddInParameter(db.cmd, "Form_No", h.Form_No);
                    db.AddInParameter(db.cmd, "Document_Date", d.Document_Date);
                    db.AddInParameter(db.cmd, "Ref_Type", d.Ref_Type);
                    db.AddInParameter(db.cmd, "Ref_No", d.Ref_No);
                    db.AddInParameter(db.cmd, "BL_No", d.BL_No);
                    db.AddInParameter(db.cmd, "FOB_No", d.FOB_No);
                    db.AddInParameter(db.cmd, "Vendor_No", d.Vendor_No);
                    db.AddInParameter(db.cmd, "Vendor_Name", d.Vendor_Name);
                    db.AddInParameter(db.cmd, "Vendor_Invoice_No", d.Vendor_Invoice_No);

                    db.AddInParameter(db.cmd, "Condition_ID", d.Condition_ID);
                    db.AddInParameter(db.cmd, "Condition_Code", d.Condition_Code);
                    db.AddInParameter(db.cmd, "Condition_Name", d.Condition_Name);
                    db.AddInParameter(db.cmd, "Text", d.Text);
                    db.AddInParameter(db.cmd, "VAT_Type", d.VAT_Type);
                    db.AddInParameter(db.cmd, "VAT_No", d.VAT_No);
                    db.AddInParameter(db.cmd, "VAT_Percent", d.VAT_Percent);
                    db.AddInParameter(db.cmd, "VAT_Amount", d.VAT_Amount);
                    db.AddInParameter(db.cmd, "Freight_Cost", d.Freight_Cost);
                    db.AddInParameter(db.cmd, "Tax_Base_Amount", d.Tax_Base_Amount);
                    db.AddInParameter(db.cmd, "WHT_Type_Code", d.WHT_Type_Code);
                    db.AddInParameter(db.cmd, "WHT_Type_Name", d.WHT_Type_Name);
                    db.AddInParameter(db.cmd, "WHT_Amount", d.WHT_Amount);
                    db.AddInParameter(db.cmd, "Total_Amount", d.Total_Amount);
                    db.AddInParameter(db.cmd, "Modified_By", h.Modified_By);

                    db.AddInParameter(db.cmd, "File_Name", d.File_Name);
                    db.AddInParameter(db.cmd, "Attachment_Url", "/Lists/" + SPList + "/Attachments/" + h.Item_ID.ToString() + "/" + d.File_Name);

                    db.AddInParameter(db.cmd, "Trading_Partner_Code", h.Trading_Partner_Code);
                    db.AddInParameter(db.cmd, "Business_Place_Code", h.Buss_Place_Code);
                    db.AddInParameter(db.cmd, "PPJK_Code", h.PPJK_Code);
                    db.AddInParameter(db.cmd, "Partner_Bank_Type", h.PPJK_Code);
                    db.AddInParameter(db.cmd, "Currency", h.PPJK_Curr);
                    db.AddInParameter(db.cmd, "Assignment", d.FOB_No);

                    db.cmd.ExecuteNonQuery();

                    var dPathFile = ServerPath + d.File_Name;
                    sp.UploadFileInCustomList(SPList, h.Item_ID, dPathFile, SiteUrl);

                }
                #endregion  

                db.CloseConnection(ref conn, true);

                #region Trigger WF
                h.Item_ID = SaveSPList(SiteUrl, h, listDetail.Count, "1"); //1 Trigger WF
                #endregion  

                return h.ID;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public bool IsRecordExists(ServiceCostDetail sd)
        {
            try
            {
                DataTable dtRecords = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPInboundBL_Check";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Trading_Partner_Code", sd.Trading_Partner_Code);
                db.AddInParameter(db.cmd, "PPJK_Code", sd.PPJK_Code);
                db.AddInParameter(db.cmd, "BL_No", sd.BL_No);

                reader = db.cmd.ExecuteReader();
                dtRecords.Load(reader);

                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                if (dtRecords.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public SAPInboundModel GetDataByType(string ReferenceNo, string ReferenceType, string TradingPartnerCode, string PPJKCode)
        {
            try
            {

                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPInboundBL_GetDataByType";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "ReferenceNo", ReferenceNo);
                db.AddInParameter(db.cmd, "ReferenceType", ReferenceType);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                //foreach (DataRow row in dt.Rows)
                //{
                //    ServiceCostDetail sd = new ServiceCostDetail();
                //    sd.Trading_Partner_Code = TradingPartnerCode;
                //    sd.PPJK_Code = PPJKCode;
                //    sd.BL_No = Utility.GetStringValue(row, "BL_No");
                //    if (IsRecordExists(sd))
                //    {
                //        throw new Exception("BL No " + sd.BL_No + " is already being used by another Service Cost");
                //    }
                //}

                if (dt.Rows.Count > 0)
                {
                    return Utility.ConvertDataTableToList<SAPInboundModel>(dt)[0];
                }
                else
                {
                    throw new Exception(ReferenceType + " No. [" + ReferenceNo + "] not found");
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<PopReferenceModel> ListMasterReference(string Keywords, int PageIndex, string ReferenceType, out int RecordCount)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPInboundBL_ListDataByType";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "PageIndex", PageIndex);
                db.AddInParameter(db.cmd, "Keywords", Keywords);
                db.AddInParameter(db.cmd, "Reference_Type", ReferenceType);
                db.AddOutParameter(db.cmd, "@RecordCount", SqlDbType.Int);


                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                RecordCount = Convert.ToInt32(db.cmd.Parameters["@RecordCount"].Value);

                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<PopReferenceModel>(dt);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
    }
}
