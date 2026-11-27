using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Apps.Master.Repository;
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
        private readonly DatabaseManager db;
        SqlConnection conn = new SqlConnection();
        DataTable dt = new DataTable();
        private readonly GeneralRepository repo;

        public GeneralController()
        {
            db = new DatabaseManager();
            repo = new GeneralRepository(db);
        }


        public void ExecuteNonQuery(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(db.GetSQLConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = query;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<GeneralHistoryLogModel> GetHistoryLog(string Form_No, string ModuleCode, int Transaction_ID)
        {
            return repo.GetHistoryLog(Form_No, ModuleCode, Transaction_ID);
            //try
            //{
            //    string query = ModuleCode == "M011" ? "dbo.usp_Utility_GetHistoryLogByTransId" : "dbo.usp_Utility_GetHistoryLogByTransId_New";
            //    db.OpenConnection(ref conn);
            //    db.cmd.CommandText = query;
            //    db.cmd.CommandType = CommandType.StoredProcedure;
            //    db.cmd.Parameters.Clear();
            //    db.AddInParameter(db.cmd, "Form_No", Form_No);
            //    db.AddInParameter(db.cmd, "Module_Code", ModuleCode);
            //    db.AddInParameter(db.cmd, "Transaction_ID", Transaction_ID);
            //    SqlDataReader reader = db.cmd.ExecuteReader();
            //    dt = new DataTable();
            //    dt.Load(reader);
            //    db.CloseDataReader(reader);
            //    db.CloseConnection(ref conn);
            //    return Utility.ConvertDataTableToList<GeneralHistoryLogModel>(dt);
            //}
            //catch (Exception ex)
            //{
            //    db.CloseConnection(ref conn);
            //    throw ex;
            //}
        }

        public int GetTransactionIDByFormNo(string Form_No, string Module_Code)
        {
            try
            {
                int Transaction_ID = 0;
                db.OpenConnection(ref conn);
                string tableName = "";
                if (Module_Code == "M014")
                {
                    tableName = "ContractHeader";
                }
                else if (Module_Code == "M020")
                {
                    tableName = "POContractHeader";
                }

                db.cmd.CommandText = $"SELECT TOP 1 ID FROM {tableName} WHERE Form_No = '{Form_No}'";
                db.cmd.CommandType = CommandType.Text;
                SqlDataReader reader = db.cmd.ExecuteReader();
                while (reader.Read())
                {
                    Transaction_ID = reader.GetInt32(0);
                }

                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return Transaction_ID;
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

                SqlDataReader reader = db.cmd.ExecuteReader();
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
                using (SqlConnection conn = new SqlConnection(db.GetSQLConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "usp_Utility_ListData";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue( "TableName", model.TableName);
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
                        cmd.Parameters.AddWithValue( "ModuleId", model.ModuleId);
                        cmd.Parameters.AddWithValue( "Plant_Code", model.Plant_Code);
                        cmd.Parameters.AddWithValue( "PendingApproverRoleID", model.PendingApproverRoleID);
                        cmd.Parameters.AddWithValue( "PendingApproverRole", model.PendingApproverRole);

                        cmd.Parameters.AddWithValue( "CurrentLogin", model.CurrentLogin);

                        SqlParameter paramRC = new SqlParameter("@RecordCount", SqlDbType.Int);
                        paramRC.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramRC);

                        SqlParameter paramGT = new SqlParameter("@GrandTotal", SqlDbType.Decimal);
                        paramGT.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(paramGT);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                            RecordCount = Convert.ToInt32(cmd.Parameters["@RecordCount"].Value);
                            GrandTotal = Convert.ToDecimal(cmd.Parameters["@GrandTotal"].Value);
                            return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<GeneralHeaderModel>(dt) : new List<GeneralHeaderModel>();
                        }
                    }
                }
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