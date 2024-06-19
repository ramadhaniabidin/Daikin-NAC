using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
//using Nintex.Workflow.HumanApproval;
//using Nintex.Workflow.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Controller
{
    public class GeneralController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();

        //public DataTable GetPendingTask(string SiteUrl)
        //{
        //    SPSite spSite = new SPSite(SiteUrl);
        //    SPWeb web = spSite.OpenWeb();
        //    string CurrentUser = web.CurrentUser.LoginName;

        //    SqlDataReader dr = null;
        //    DataTable dt = new DataTable();
        //    DataTable dtCER = new DataTable();
        //    dt.Columns.Add("ApprovalUrl", typeof(Uri));
        //    dt.Columns.Add("ItemId", typeof(string));
        //    PendingMyApprovalInfoCollection col = new PendingMyApprovalInfoCollection(CurrentUser);
        //    foreach (PendingMyApprovalInfo data in col)
        //    {
        //        DataRow row = dt.NewRow();
        //        row[0] = data.ApprovalUrl;
        //        row[1] = data.ItemId;
        //        dt.Rows.Add(row);
        //    }
        //    db.OpenConnection(ref conn);
        //    db.cmd.CommandText = "CER_GetPendingTask";
        //    db.cmd.CommandType = CommandType.StoredProcedure;
        //    dr = db.cmd.ExecuteReader();
        //    dtCER.Load(dr);
        //    db.CloseDataReader(dr);
        //    db.CloseConnection(ref conn);

        //    var results = from table1 in dt.AsEnumerable()
        //                  join table2 in dtCER.AsEnumerable()
        //                  on (int)table1["ItemId"] equals (int)table2["Item_ID"]
        //                  select new
        //                  {
        //                      Subject = (string)table2["subject"],
        //                      ItemID = (int)table2["sharepoint_itemid"],
        //                      ApprovalUrl = (Uri)table1["ApprovalUrl"],
        //                      ItemTitle = (string)table1["ItemTitle"]
        //                  };

        //    DataTable dtResult = new DataTable();
        //    dtResult.Columns.Add("Subject", typeof(string));
        //    dtResult.Columns.Add("ItemID", typeof(int));
        //    dtResult.Columns.Add("ApprovalUrl", typeof(Uri));
        //    dtResult.Columns.Add("ItemTitle", typeof(string));

        //    foreach (var item in results)
        //    {
        //        DataRow rowResult = dtResult.NewRow();
        //        rowResult[0] = item.Subject;
        //        rowResult[1] = item.ItemID;
        //        rowResult[2] = item.ApprovalUrl;
        //        rowResult[3] = item.ItemTitle;
        //        dtResult.Rows.Add(rowResult);
        //    }
        //    return dtResult;

        //}

        public List<GeneralHistoryLogModel> GetHistoryLog(string Form_No, string ModuleCode)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_Utility_GetHistoryLogByTransId";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Form_No", Form_No);
                db.AddInParameter(db.cmd, "Module_Code", ModuleCode);

                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);

                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<GeneralHistoryLogModel>(dt);


            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<GeneralHistoryLogModel> GetHistoryLogByTransaction_ID(int Transaction_ID, string Module_Code)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_Utility_GetHistoryLogByTransaction_Id";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Transaction_ID", Transaction_ID);
                db.AddInParameter(db.cmd, "Module_Code", Module_Code);

                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);

                db.CloseConnection(ref conn);
                return Utility.ConvertDataTableToList<GeneralHistoryLogModel>(dt);


            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        //public void Approval(SPWeb web, int spTaskItemID, int outcome)
        //{
        //    SPListCollection lists = web.Lists;
        //    lists.ListsForCurrentUser = true;

        //    SPList taskList = lists.TryGetList("Workflow Tasks");
        //    SPListItem spTask = taskList.GetItemById(spTaskItemID);

        //    SPSecurity.RunWithElevatedPrivileges(delegate ()
        //    {

        //        int decision = outcome;
        //        /*
        //            1	Approve
        //            2	Reject
        //            3	Revision
        //            4	Revise                  
        //         */

        //        NintexTask task = NintexTask.RetrieveTask(spTaskItemID, SPContext.Current.Web, taskList);

        //        Approver approver = task.Approvers.GetBySPId(spTaskItemID);
        //        ConfiguredOutcomeCollection outcomes = approver.AvailableOutcomeInfo.AvailableOutcomes;


        //        Guid commentsFieldId = Nintex.Workflow.Common.NWSharePointObjects.FieldComments;
        //        Guid decisionFieldId = Nintex.Workflow.Common.NWSharePointObjects.FieldDecision;
        //        spTask[decisionFieldId] = decision;
        //        spTask[commentsFieldId] = "";
        //        spTask.Update();
        //    });
        //}

        //public void UpdateDocumentReceived(string SiteUrl, string List_Name, string CurrentLogin, List<int> ItemIDs)
        //{
        //    try
        //    {
        //        int counter = 0;
        //        SPSite site = new SPSite(SiteUrl);
        //        SPWeb web = site.OpenWeb();
        //        SPList list = web.Lists.TryGetList(List_Name);
        //        web.AllowUnsafeUpdates = true;
        //        foreach (int id in ItemIDs)
        //        {
        //            int TaskItemId = 0;
        //            SPSecurity.RunWithElevatedPrivileges(delegate ()
        //            {

        //                SPListItem item = list.GetItemById(id);
        //                item["Document Received"] = true;
        //                item.Update();
        //                string TaskName = item["Title"].ToString();


        //                TaskItemId = new Utility().GetTaskItemId(CurrentLogin, TaskName);
        //            });

        //            Approval(web, TaskItemId, 1);

        //            counter++;
        //        }
        //        web.AllowUnsafeUpdates = false;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
        public List<GeneralHeaderModel> ListData(FilterHeaderSearchModel model, out int RecordCount, out decimal GrandTotal)
        {
            dt = new DataTable();
            RecordCount = 0;
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_Utility_ListData";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "TableName", model.TableName);
                db.AddInParameter(db.cmd, "PageIndex", model.PageIndex);
                db.AddInParameter(db.cmd, "PageSize", 10);
                db.AddInParameter(db.cmd, "FilterBy", model.FilterBy);
                db.AddInParameter(db.cmd, "StartDate", model.StartDate);
                db.AddInParameter(db.cmd, "EndDate", model.EndDate);
                db.AddInParameter(db.cmd, "SearchBy", model.SearchBy);
                db.AddInParameter(db.cmd, "Keywords", model.Keywords);
                db.AddInParameter(db.cmd, "PaymentStatus", model.PaymentStatus);
                db.AddInParameter(db.cmd, "PostingStatus", model.PostingStatus);
                db.AddInParameter(db.cmd, "BranchName", model.BranchName);
                db.AddInParameter(db.cmd, "ModuleId", model.ModuleId);
                db.AddInParameter(db.cmd, "Plant_Code", model.Plant_Code);
                db.AddInParameter(db.cmd, "PendingApproverRoleID", model.PendingApproverRoleID);
                db.AddInParameter(db.cmd, "PendingApproverRole", model.PendingApproverRole);

                db.AddInParameter(db.cmd, "CurrentLogin", model.CurrentLogin);
                db.AddOutParameter(db.cmd, "@RecordCount", SqlDbType.Int);
                db.AddOutParameter(db.cmd, "@GrandTotal", SqlDbType.Decimal);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                RecordCount = Convert.ToInt32(db.cmd.Parameters["@RecordCount"].Value);
                GrandTotal = Convert.ToDecimal(db.cmd.Parameters["@GrandTotal"].Value);
                return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<GeneralHeaderModel>(dt) : new List<GeneralHeaderModel>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

    }
}
