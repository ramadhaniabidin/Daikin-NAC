using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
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
    public class PIBController
    {
        DatabaseManager db = new DatabaseManager();
        private readonly NintexCloudManager nintexCloudManager = new NintexCloudManager();

        public List<PIBModel> ListData(FilterHeaderSearchModel model, out int RecordCount, out decimal GrandTotal)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(new Utility().GetSqlConnection()))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "dbo.usp_PIBHeader_ListData";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue( "PageIndex", model.PageIndex);
                        cmd.Parameters.AddWithValue( "PageSize", 10);
                        cmd.Parameters.AddWithValue( "FilterBy", model.FilterBy);
                        cmd.Parameters.AddWithValue( "StartDate", model.StartDate);
                        cmd.Parameters.AddWithValue( "EndDate", model.EndDate);
                        cmd.Parameters.AddWithValue( "SearchBy", model.SearchBy);
                        cmd.Parameters.AddWithValue( "Keywords", model.Keywords);
                        cmd.Parameters.AddWithValue( "PaymentStatus", model.PaymentStatus);
                        cmd.Parameters.AddWithValue( "PostingStatus", model.PostingStatus);
                        cmd.Parameters.AddWithValue( "BranchName", model.BranchName);
                        cmd.Parameters.AddWithValue( "PendingApproverRoleID", model.PendingApproverRoleID);

                        cmd.Parameters.AddWithValue( "CurrentLogin", model.CurrentLogin);

                        SqlParameter paramRC = new SqlParameter("@RecordCount", SqlDbType.Int);
                        paramRC.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramRC);

                        SqlParameter paramGT = new SqlParameter("@GrandTotal", SqlDbType.Decimal);
                        paramGT.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramGT);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                            RecordCount = Convert.ToInt32(cmd.Parameters["@RecordCount"].Value);
                            GrandTotal = Convert.ToDecimal(cmd.Parameters["@GrandTotal"].Value);
                            return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<PIBModel>(dt) : new List<PIBModel>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public CommonResponseModel ApprovalAction(string ApprovalOutcome, string ListName, string Module_Code, string Form_No, int ItemID, int HeaderID, string Comment)
        {
            try
            {
                CurrentApproverModel taskResponder = nintexCloudManager.PIB_GetTaskResponder(Module_Code, HeaderID, Form_No, ItemID, ListName);
                if (taskResponder == null)
                {
                    return new CommonResponseModel { Success = false, Message = "Error occurred when retrieving Task Responder on Commercial_GetTaskResponder method" };
                }
                var transactionData = Aprroval.GetListDataIDByHeaderID_New(ListName, HeaderID);
                var taskAssignmentResponse = nintexCloudManager.GetTaskAssignment(transactionData[0].NAC_Guid, Form_No);
                if (!taskAssignmentResponse.Success || taskAssignmentResponse.TaskAssignments == null)
                {
                    return new CommonResponseModel { Success = false, Message = taskAssignmentResponse.Message };
                }
                return nintexCloudManager.ProcessNACTask(taskAssignmentResponse.TaskAssignments, taskResponder.Email, ApprovalOutcome);
            }
            catch (Exception ex)
            {
                return new CommonResponseModel
                {
                    Success = false,
                    Message = $"{ex.Message}"
                };
            }
        }

        
        public CommonResponseModel SubmitReviseLog(int Header_ID, string CurrentLogin, string CurrentLoginName, string Comment)
        {
            SqlConnection conn = new SqlConnection();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "[usp_Commercial_InsertHistoryLog]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                db.AddInParameter(db.cmd, "Module_Code", "M025");
                db.AddInParameter(db.cmd, "Action", 19);
                db.AddInParameter(db.cmd, "CurrentLogin", CurrentLogin);
                db.AddInParameter(db.cmd, "CurrLoginName", CurrentLoginName);
                db.AddInParameter(db.cmd, "Comment", string.IsNullOrEmpty(Comment) ? "Submit Revise" : Comment);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
                return new CommonResponseModel { Success = true, Message = "OK" };
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                return new CommonResponseModel { Success = false, Message = ex.Message };
            }
        }
        public CommonResponseModel SaveUpdateHeader(int Item_ID, decimal Grand_Total, string Approval_Status)
        {
            try
            {
                SPSite spSite = new SPSite(Utility.SpSiteUrl);
                SPWeb spWeb = spSite.OpenWeb();
                SPList spList = spWeb.Lists.TryGetList("PIB");
                SPListItem spItem = spList.GetItemById(Item_ID);
                using (var _conn = new SqlConnection(new Utility().GetSqlConnection()))
                {
                    _conn.Open();
                    using (var cmd = new SqlCommand("[usp_PIBHeader_SaveData]", _conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@title", Value = spItem["Title"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@requester_name", Value = spItem["Requester_x0020_Name"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@plant", Value = spItem["DDL_x0020_Plant_x003a_Title"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@vendor", Value = spItem["DDL_x0020_Vendor_x003a_Name"] == null ? "" : spItem["DDL_x0020_Vendor_x003a_Name"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@billing_code", Value = spItem["Billing_x0020_Code"] == null ? "" : spItem["Billing_x0020_Code"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@pib_number", Value = spItem["PIB_x0020_Number"] == null ? "" : spItem["PIB_x0020_Number"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@pib_date", Value = spItem["PIB_x0020_Date"] == null ? "" : spItem["PIB_x0020_Date"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@remarks", Value = spItem["Remarks"] == null ? "" : spItem["Remarks"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@invoice_commercial_number", Value = spItem["Invoice_x0020_Commercial_x0020_N"] == null ? "" : spItem["Invoice_x0020_Commercial_x0020_N"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@nilai_pabean", Value = spItem["Nilai_x0020_Pabean"] == null ? "" : spItem["Nilai_x0020_Pabean"].ToString(), SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@bl_number", Value = spItem["BL_x0020_Number"] == null ? "" : spItem["BL_x0020_Number"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@bl_date", Value = spItem["BL_x0020_Date"] == null ? "" : spItem["BL_x0020_Date"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@modified_by", Value = spItem["Editor"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@factory", Value = spItem["Factory_x003a_Combine"] == null ? "" : spItem["Factory_x003a_Combine"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@branch", Value = spItem["Branch_x003a_Title"] == null ? "" : spItem["Branch_x003a_Title"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@ppn_import", Value = spItem["PPN_x0020_Import"] == null ? "" : spItem["PPN_x0020_Import"].ToString(), SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@pph", Value = spItem["PPH"] == null ? "0" : spItem["PPH"].ToString(), SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@ppnbm", Value = spItem["PPNBM"] == null ? "0" : spItem["PPNBM"].ToString(), SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@bea_masuk", Value = spItem["Bea_x0020_Masuk"] == null ? "0" : spItem["Bea_x0020_Masuk"].ToString(), SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@created_by", Value = spItem["Author"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@total", Value = Grand_Total, SqlDbType = SqlDbType.Decimal, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@Approval_Status", Value = Approval_Status, SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@Workflow_Status", Value = "In Progress", SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@Request_No", Value = spItem["Title"].ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.Add(new SqlParameter { ParameterName = "@Item_ID", Value = Item_ID, SqlDbType = SqlDbType.Int, Direction = ParameterDirection.Input });
                        //cmd.Parameters.Add(new SqlParameter { ParameterName = "@Vendor_Code", Value = spItem["BL_x0020_Number"] == null ? "" : .ToString(), SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                        cmd.Parameters.AddWithValue("@Bank_Key", spItem["Bank_x0020_Key"] == null ? "" : spItem["Bank_x0020_Key"].ToString());
                        cmd.Parameters.AddWithValue("@Bank_Name", spItem["Bank_x0020_Name"] == null ? "" : spItem["Bank_x0020_Name"].ToString());
                        cmd.Parameters.AddWithValue("@Partner_Bank_ID", spItem["DDL_x0020_Bank_x003a_Partner_x00"] == null ? "" : spItem["DDL_x0020_Bank_x003a_Partner_x00"].ToString());
                        cmd.Parameters.AddWithValue("@Account_Holder", spItem["Account_x0020_Holder"] == null ? "" : spItem["Account_x0020_Holder"].ToString());
                        cmd.Parameters.AddWithValue("@Department", spItem["Department"] == null ? "" : spItem["Department"].ToString());
                        cmd.Parameters.AddWithValue("@Bank_Account", spItem["Bank_x0020_Account"] == null ? "" : spItem["Bank_x0020_Account"].ToString());
                        cmd.Parameters.AddWithValue("@Requester_Email", spItem["Requester_x0020_Email"] == null ? "" : spItem["Requester_x0020_Email"].ToString());
                        cmd.Parameters.AddWithValue("@Requester_Account", spItem["Requester_x0020_Account"] == null ? "" : spItem["Requester_x0020_Account"].ToString());
                        cmd.Parameters.AddWithValue("@other_Invoice", spItem["Other_x0020_Invoice"] == null ? "" : spItem["Other_x0020_Invoice"].ToString());
                        cmd.Parameters.AddWithValue("@Is_New", 1);
                        cmd.Parameters.AddWithValue("@FOB_Amount", spItem["FOB_x0020_Amount"] == null ? "0" : spItem["FOB_x0020_Amount"].ToString());
                        cmd.Parameters.AddWithValue("@Freight_Cost", spItem["Freight_x0020_Cost"] == null ? "0" : spItem["Freight_x0020_Cost"].ToString());
                        cmd.Parameters.AddWithValue("@Insurance_Cost", spItem["Insurance_x0020_Cost"] == null ? "0" : spItem["Insurance_x0020_Cost"].ToString());
                        cmd.Parameters.AddWithValue("@Kurs_PIB", spItem["Kurs_x0020_PIB"] == null ? "0" : spItem["Kurs_x0020_PIB"].ToString());





                        cmd.ExecuteNonQuery();
                    }
                }
                return new CommonResponseModel { Success = true, Message = "OK" };
            }
            catch (Exception ex)
            {
                return new CommonResponseModel { Success = false, Message = ex.Message };
            }
        }
    }
}
