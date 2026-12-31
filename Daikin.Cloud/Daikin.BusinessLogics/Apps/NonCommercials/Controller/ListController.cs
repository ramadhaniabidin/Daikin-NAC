using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Daikin.BusinessLogics.Apps.Master.Model;
using Microsoft.SharePoint;
using Daikin.BusinessLogics.Apps.NonCommercials.Repository;
using System.Web.Script.Serialization;

namespace Daikin.BusinessLogics.Apps.NonCommercials.Controller
{
    public class ListController
    {
        private readonly DatabaseManager db;
        
        SqlConnection conn = new SqlConnection();
        private readonly SharePointManager sp = new SharePointManager();
        private readonly NintexCloudManager ntx = new NintexCloudManager();
        private readonly ListRepository repo;
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private readonly string connString;
        private readonly string moduleName = "Non Commercials";

        public ListController()
        {
            db = new DatabaseManager();
            connString = db.GetSQLConnectionString();
            repo = new ListRepository(db);
        }

        public Model.DropDownModel GetDropDowns()
        {
            var dropDowns = repo.GetNonCommDropDowns(moduleName);
            var firstOptionBranch = dropDowns.Branches.FindIndex(b => b.Name == "Please Select");
            if(firstOptionBranch != -1)
            {
                dropDowns.Branches[firstOptionBranch].Name = "All";
                dropDowns.Branches[firstOptionBranch].Selected = true;
            }
            var firstOptionProcDepts = dropDowns.ProcDepts.FindIndex(p => p.Name == "Please Select");
            if (firstOptionProcDepts != -1)
            {
                dropDowns.ProcDepts[firstOptionProcDepts].Name = "All";
            }
            return dropDowns;
        }

        public List<Master.Model.OptionModel> GetBranchOptions()
        {
            var branches = repo.GetBranchOptions();
            var firstOptionIndex = branches.FindIndex(b => b.Name == "Please Select");
            if (firstOptionIndex != -1)
            {
                branches[firstOptionIndex].Name = "All";
                branches[firstOptionIndex].Selected = true;
            }
            return branches;
        }

        public List<Master.Model.OptionModel> GetProcDeptOptions()
        {
            var procDepts = repo.GetProcDeptOptions();
            var firstOptionIndex = procDepts.FindIndex(p => p.Name == "Please Select");
            if (firstOptionIndex != -1)
            {
                procDepts[firstOptionIndex].Name = "All";
            }
            return procDepts;
        }

        public List<MasterModuleOptionModel> GetModules(string List_Name)
        {
            return repo.GetModuleOptions(List_Name);
        }

        private void InsertLog(ClaimReimbursement.Model.InsertHistoryLogModel Log, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_InsertApprovalLog", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(db.AddInParameter("ListName", Log.List_Name));
                cmd.Parameters.Add(db.AddInParameter("ListItemID", Log.Item_ID));
                cmd.Parameters.Add(db.AddInParameter("Action", Log.Action_Id));
                cmd.Parameters.Add(db.AddInParameter("CurrentLogin", Log.Personal_Account));
                cmd.Parameters.Add(db.AddInParameter("CurrLoginName", Log.Personal_Name));
                cmd.Parameters.Add(db.AddInParameter("Comment", Log.Comments));
                cmd.ExecuteNonQuery();
            }
        }

        private async Task InsertLogAsync(ClaimReimbursement.Model.InsertHistoryLogModel Log, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_InsertApprovalLog", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(db.AddInParameter("ListName", Log.List_Name));
                cmd.Parameters.Add(db.AddInParameter("ListItemID", Log.Item_ID));
                cmd.Parameters.Add(db.AddInParameter("Action", Log.Action_Id));
                cmd.Parameters.Add(db.AddInParameter("CurrentLogin", Log.Personal_Account));
                cmd.Parameters.Add(db.AddInParameter("CurrLoginName", Log.Personal_Name));
                cmd.Parameters.Add(db.AddInParameter("Comment", Log.Comments));
                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public List<OptionModel> GetPendingApproverRoles(string Module_ID)
        {
            var list = repo.GetPendingApproverRoles(Module_ID);
            return list;
        }

        public List<OptionModel> GetMasterUserProcDept()
        {
            List<OptionModel> listOption = new List<OptionModel>();
            try
            {
                var dt = new DataTable();
                #region Validasi Contract No
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_MasterUserProcDept_GetList";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                var reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                foreach (DataRow row in dt.Rows)
                {
                    listOption.Add(new OptionModel
                    {
                        Code = row["Code"].ToString(),
                        Name = row["Name"].ToString()
                    });
                }

                #endregion
                return listOption;
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

        public string ListData(FilterHeaderSearchModel model)
        {
            decimal GrandTotal = 0;
            int RecordCount = 0;
            var items = repo.ListData(model);
            if (items.Any())
            {
                GrandTotal = items[0].All_Grand_Total;
                RecordCount = items[0].RecordCount;
            }
            return serializer.Serialize(new
            {
                ProcessSuccess = true,
                InfoMessage = "OK",
                Items = items,
                RecordCount = RecordCount,
                GrandTotal = GrandTotal,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize,
                CurrentLogin = model.CurrentLogin,
                UserLogin = model.CurrentLogin.Replace(@"\\", @"\"),
            });
        }

        public List<GeneralHeaderModel> ListData(FilterHeaderSearchModel model, out int RecordCount, out decimal GrandTotal)
        {
            var dt = new DataTable();
            RecordCount = 0;
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_Utility_ListDataNonCommercials";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "TableName", model.TableName);
                db.AddInParameter(db.cmd, "PageIndex", model.PageIndex);
                db.AddInParameter(db.cmd, "PageSize", model.PageSize);
                db.AddInParameter(db.cmd, "FilterBy", model.FilterBy);
                db.AddInParameter(db.cmd, "StartDate", model.StartDate);
                db.AddInParameter(db.cmd, "EndDate", model.EndDate);
                db.AddInParameter(db.cmd, "SearchBy", model.SearchBy);
                db.AddInParameter(db.cmd, "Keywords", model.Keywords);
                db.AddInParameter(db.cmd, "PaymentStatus", model.PaymentStatus);
                db.AddInParameter(db.cmd, "PostingStatus", model.PostingStatus);
                db.AddInParameter(db.cmd, "BranchName", model.BranchName);
                db.AddInParameter(db.cmd, "ModuleId", model.ModuleId);
                db.AddInParameter(db.cmd, "MIGO", model.MIGO);
                db.AddInParameter(db.cmd, "PendingApproverRoleName", model.PendingApproverRole);
                db.AddInParameter(db.cmd, "Procurement_Department", model.Procurement_Department);

                db.AddInParameter(db.cmd, "CurrentLogin", model.CurrentLogin);
                db.AddOutParameter(db.cmd, "@RecordCount", SqlDbType.Int);
                db.AddOutParameter(db.cmd, "@GrandTotal", SqlDbType.Decimal);

                var reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                RecordCount = Convert.ToInt32(db.cmd.Parameters["@RecordCount"].Value);
                GrandTotal = Convert.ToDecimal(db.cmd.Parameters["@GrandTotal"].Value);
                return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<GeneralHeaderModel>(dt) : new List<GeneralHeaderModel>();
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

        public async Task<List<GeneralHeaderModel>> ListDataPORelease(FilterHeaderSearchModel model)
        {
            using (var _conn = new SqlConnection(Utility.GetSqlConnection()))
            {
                await _conn.OpenAsync();
                using (var cmd = new SqlCommand("GetPOReleaseData_Filtered", _conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(db.AddInParameter("Branch", model.BranchName));
                    cmd.Parameters.Add(db.AddInParameter("SearchBy", model.SearchBy));
                    cmd.Parameters.Add(db.AddInParameter("Keywords", model.Keywords));
                    cmd.Parameters.Add(db.AddInParameter("FilterDate", model.FilterBy));
                    cmd.Parameters.Add(db.AddInParameter("StartDate", model.StartDate));
                    cmd.Parameters.Add(db.AddInParameter("EndDate", model.EndDate));
                    cmd.Parameters.Add(db.AddInParameter("MIGO", model.MIGO));
                    cmd.Parameters.Add(db.AddInParameter("ApprovalStatus", model.PostingStatus));
                    cmd.Parameters.Add(db.AddInParameter("PageIndex", model.PageIndex));
                    cmd.Parameters.Add(db.AddInParameter("PageSize", model.PageSize));
                    cmd.Parameters.Add(db.AddInParameter("ProcurementDepartment", model.Procurement_Department));
                    cmd.Parameters.Add(db.AddInParameter("PendingApproverRole", model.PendingApproverRole));
                    cmd.Parameters.Add(db.AddInParameter("CurrentUserAccount", model.CurrentLogin));
                    using (var _reader = await cmd.ExecuteReaderAsync())
                    {
                        var _dt = new DataTable();
                        _dt.Load(_reader);
                        return Utility.ConvertDataTableToList<GeneralHeaderModel>(_dt);
                    }
                }
            }
        }

        public string ListDataPurchaseRequest(FilterHeaderSearchModel model)
        {
            decimal GrandTotal = 0;
            int RecordCount = 0;
            var items = repo.ListDataPurchaseRequest(model);
            if (items.Any())
            {
                GrandTotal = items[0].All_Grand_Total;
                RecordCount = items[0].RecordCount;
            }
            return serializer.Serialize(new
            {
                ProcessSuccess = true,
                InfoMessage = "OK",
                Items = items,
                RecordCount = RecordCount,
                GrandTotal = GrandTotal,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize,
                CurrentLogin = model.CurrentLogin,
                UserLogin = model.CurrentLogin.Replace(@"\\", @"\"),
            });
        }

        public string ListDataQCF(FilterHeaderSearchModel model)
        {
            decimal GrandTotal = 0;
            int RecordCount = 0;
            var items = repo.ListDataQCF(model);
            if (items.Any())
            {
                GrandTotal = items[0].All_Grand_Total;
                RecordCount = items[0].RecordCount;
            }
            return serializer.Serialize(new
            {
                ProcessSuccess = true,
                InfoMessage = "OK",
                Items = items,
                RecordCount = RecordCount,
                GrandTotal = GrandTotal,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize,
                CurrentLogin = model.CurrentLogin,
                UserLogin = model.CurrentLogin.Replace(@"\\", @"\"),
            });
        }

        public List<MasterModuleOptionModel> CreateNewFormGetUrl(int Procurement_Department_ID, string Module_Code)
        {
            var dt = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_MasterModule_GetOptions";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Procurement_Department_ID", Procurement_Department_ID);
                db.AddInParameter(db.cmd, "SPList", "Non Commercials");


                var reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);

                return dt.Rows.Count > 0 ? Utility.ConvertDataTableToList<MasterModuleOptionModel>(dt) : new List<MasterModuleOptionModel>();
            }
            finally
            {
                db.CloseConnection(ref conn);
            }
        }

        public string GetNonCommVendorBankName(string Bank_Key)
        {
            string Bank_Name = "";
            using(var con = new SqlConnection(Utility.GetSqlConnection()))
            {
                con.Open();
                string query = $"SELECT TOP 1 [Description] FROM MasterBank WHERE Code = @bank_key";
                using(SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter { ParameterName = "bank_key", Value = Bank_Key, SqlDbType = SqlDbType.VarChar, Direction = ParameterDirection.Input });
                    Bank_Name = cmd.ExecuteScalar().ToString();
                }
                con.Close();
                return Bank_Name;
            }
        }

        public static void CustomFormUpdateApprover(int HeaderID, string ListName, string ApproverAccount, string ApproverName, string Comments)
        {
            using (SqlConnection conn = new SqlConnection(Utility.GetSqlConnection()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("usp_NonComm_CustomFormUpdateApprover", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@List_Name", ListName);
                    cmd.Parameters.AddWithValue("@Header_ID", HeaderID);
                    cmd.Parameters.AddWithValue("@Comments", Comments);
                    cmd.Parameters.AddWithValue("@Approver_Name", ApproverName);
                    cmd.Parameters.AddWithValue("@Approver_Account", ApproverAccount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void CustomFormUpdateApprover(int HeaderID, string ListName, string ApproverAccount, string ApproverName, string Comments, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_CustomFormUpdateApprover", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@List_Name", ListName);
                cmd.Parameters.AddWithValue("@Header_ID", HeaderID);
                cmd.Parameters.AddWithValue("@Comments", Comments);
                cmd.Parameters.AddWithValue("@Approver_Name", ApproverName);
                cmd.Parameters.AddWithValue("@Approver_Account", ApproverAccount);
                cmd.ExecuteNonQuery();
            }
        }

        public static async Task CustomFormUpdateApproverAsync(int HeaderID, string ListName, string ApproverAccount, string ApproverName, string Comments, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_CustomFormUpdateApprover", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@List_Name", ListName);
                cmd.Parameters.AddWithValue("@Header_ID", HeaderID);
                cmd.Parameters.AddWithValue("@Comments", Comments);
                cmd.Parameters.AddWithValue("@Approver_Name", ApproverName);
                cmd.Parameters.AddWithValue("@Approver_Account", ApproverAccount);
                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public static string GetApprovalComment(SPListItem item, string ListName)
        {
            if(item["Comments"] == null)
            {
                return "";
            }
            return item["Comments"] == null ? "" : item["Comments"].ToString();
        }
    }
}