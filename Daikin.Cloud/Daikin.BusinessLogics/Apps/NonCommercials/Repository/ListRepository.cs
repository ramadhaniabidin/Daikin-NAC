using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.Repository
{
    public class ListRepository
    {
        private readonly DatabaseManager _db;
        private readonly string _connString;

        public ListRepository(DatabaseManager db)
        {
            _db = db;
            _connString = db.GetSQLConnectionString();
        }

        //public async Task<List<OptionModel>> GetPendingApproverRoles(string Module_ID)
        //{
        //    using (var conn = new SqlConnection(_connString))
        //    using (var cmd = new SqlCommand("usp_NonCommercials_ListPendingApproverRoles", conn))
        //    {
        //        await conn.OpenAsync().ConfigureAwait(false);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        _db.AddInParameter(cmd, "Module_ID", Module_ID);
        //        using(var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
        //        {
        //            return await Utility.MapReaderToListAsync<OptionModel>(reader).ConfigureAwait(false);
        //        }
        //    }
        //}


        private async Task UpdateApprovalAsync(Common.Model.ApprovalActionModel model, Common.Model.CurrentApproverModel Approver)
        {
            using (var _conn = new SqlConnection(_connString))
            {
                await _conn.OpenAsync().ConfigureAwait(false);
                using (var _trans = _conn.BeginTransaction())
                {
                    if (model.ListName.ToUpper().Contains("CONTRACT"))
                    {
                        await CustomFormUpdateApproverAsync(model.HeaderId, model.ListName, Approver.UserName, Approver.FullName, model.Comments, _conn, _trans).ConfigureAwait(false);
                    }
                    var log = GenerateInsertLogData(model.ListName, model.Comments, model.ApprovalValue, model.ItemId, Approver);
                    await InsertLogAsync(log, _conn, _trans).ConfigureAwait(false);
                    _trans.Commit();
                }
            }
        }

        public void UpdateApproval(Common.Model.ApprovalActionModel model, Common.Model.CurrentApproverModel Approver)
        {
            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    if (model.ListName.ToUpper().Contains("CONTRACT"))
                    {
                        CustomFormUpdateApprover(model.HeaderId, model.ListName, Approver.UserName, Approver.FullName, model.Comments, conn, trans);
                    }
                    var log = GenerateInsertLogData(model.ListName, model.Comments, model.ApprovalValue, model.ItemId, Approver);
                    InsertLog(log, conn, trans);
                    trans.Commit();
                }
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

        public void CustomFormUpdateApprover(int HeaderID, string ListName, string ApproverAccount, string ApproverName, string Comments, SqlConnection Conn, SqlTransaction Trans)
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

        private ClaimReimbursement.Model.InsertHistoryLogModel GenerateInsertLogData(string ListName, string Comments, string ApprovalValue, int ListItemId, Common.Model.CurrentApproverModel Approver)
        {
            return new ClaimReimbursement.Model.InsertHistoryLogModel
            {
                List_Name = ListName,
                Comments = Comments,
                Action_Id = ConvertApprovalValue(ApprovalValue),
                Item_ID = ListItemId,
                Personal_Account = Approver.UserName,
                Personal_Name = Approver.FullName
            };
        }

        private void InsertLog(ClaimReimbursement.Model.InsertHistoryLogModel Log, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_InsertApprovalLog", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(_db.AddInParameter("ListName", Log.List_Name));
                cmd.Parameters.Add(_db.AddInParameter("ListItemID", Log.Item_ID));
                cmd.Parameters.Add(_db.AddInParameter("Action", Log.Action_Id));
                cmd.Parameters.Add(_db.AddInParameter("CurrentLogin", Log.Personal_Account));
                cmd.Parameters.Add(_db.AddInParameter("CurrLoginName", Log.Personal_Name));
                cmd.Parameters.Add(_db.AddInParameter("Comment", Log.Comments));
                cmd.ExecuteNonQuery();
            }
        }

        private async Task InsertLogAsync(ClaimReimbursement.Model.InsertHistoryLogModel Log, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_NonComm_InsertApprovalLog", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(_db.AddInParameter("ListName", Log.List_Name));
                cmd.Parameters.Add(_db.AddInParameter("ListItemID", Log.Item_ID));
                cmd.Parameters.Add(_db.AddInParameter("Action", Log.Action_Id));
                cmd.Parameters.Add(_db.AddInParameter("CurrentLogin", Log.Personal_Account));
                cmd.Parameters.Add(_db.AddInParameter("CurrLoginName", Log.Personal_Name));
                cmd.Parameters.Add(_db.AddInParameter("Comment", Log.Comments));
                await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        private static int ConvertApprovalValue(string ApprovalValue)
        {
            if (ApprovalValue.ToUpper() == "APPROVE") return 7;
            if (ApprovalValue.ToUpper() == "REVISE") return 5;
            if (ApprovalValue.ToUpper() == "REJECT") return 6;
            return 0;
        }

        private void ListDataPurchaseRequest_MappSQLParams(SqlCommand command, FilterHeaderSearchModel model)
        {
            _db.AddInParameter(command, "@pageIndex", model.PageIndex);
            _db.AddInParameter(command, "@pageSize", model.PageSize);
            _db.AddInParameter(command, "@filterDate", model.FilterBy);
            _db.AddInParameter(command, "@searchBy", model.SearchBy);
            _db.AddInParameter(command, "@keyword", model.Keywords);
            _db.AddInParameter(command, "@startDate", model.StartDate);
            _db.AddInParameter(command, "@endDate", model.EndDate);
            _db.AddInParameter(command, "@currentLogin", model.CurrentLogin);
            _db.AddInParameter(command, "@status", model.PostingStatus);
            _db.AddInParameter(command, "@branchName", model.BranchName);
            _db.AddInParameter(command, "@procurementDepartment", model.Procurement_Department);
            _db.AddInParameter(command, "@pendingApproverRoleId", model.PendingApproverRoleID);
        }

        public List<GeneralHeaderModel> ListDataPurchaseRequest(FilterHeaderSearchModel model)
        {
            using (var connection = new SqlConnection(_connString))
            using (var command = new SqlCommand("usp_PurchaseRequest_ListData", connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                ListDataPurchaseRequest_MappSQLParams(command, model);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHeaderModel>(reader);
                }
            }
        }

        private void ListDataQCF_MapSqlParams(SqlCommand command, FilterHeaderSearchModel model)
        {
            ListDataPurchaseRequest_MappSQLParams(command, model);
        }

        public List<GeneralHeaderModel> ListDataQCF(FilterHeaderSearchModel model)
        {
            using (var connection = new SqlConnection(_connString))
            using (var command = new SqlCommand("usp_QCF_ListData", connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                ListDataQCF_MapSqlParams(command, model);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHeaderModel>(reader);
                }
            }
        }

        public List<GeneralHeaderModel> ListData(FilterHeaderSearchModel model)
        {
            using (var connection = new SqlConnection(_connString))
            using (var command = new SqlCommand("usp_Utility_ListDataNonCommercials", connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(command, "TableName", model.TableName);
                _db.AddInParameter(command, "PageIndex", model.PageIndex);
                _db.AddInParameter(command, "PageSize", model.PageSize);
                _db.AddInParameter(command, "FilterBy", model.FilterBy);
                _db.AddInParameter(command, "StartDate", model.StartDate);
                _db.AddInParameter(command, "EndDate", model.EndDate);
                _db.AddInParameter(command, "SearchBy", model.SearchBy);
                _db.AddInParameter(command, "Keywords", model.Keywords);
                _db.AddInParameter(command, "PaymentStatus", model.PaymentStatus);
                _db.AddInParameter(command, "PostingStatus", model.PostingStatus);
                _db.AddInParameter(command, "BranchName", model.BranchName);
                _db.AddInParameter(command, "ModuleId", model.ModuleId);
                _db.AddInParameter(command, "MIGO", model.MIGO);
                _db.AddInParameter(command, "PendingApproverRoleName", model.PendingApproverRole);
                _db.AddInParameter(command, "Procurement_Department", model.Procurement_Department);

                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHeaderModel>(reader);
                }
            }
        }

        public List<MasterModuleOptionModel> GetModuleOptions(string listName)
        {
            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_MasterModule_GetOptions", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "SPList", listName);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<MasterModuleOptionModel>(reader);
                }
            }
        }

        private List<MasterModuleOptionModel> GetModuleOptions(string listName, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_MasterModule_GetOptions", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "SPList", listName);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<MasterModuleOptionModel>(reader);
                }
            }
        }

        public List<Master.Model.OptionModel> GetBranchOptions()
        {
            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterBussPlace]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Master.Model.OptionModel>(reader);
                }
            }
        }
        private List<Master.Model.OptionModel> GetBranchOptions(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterBussPlace]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Master.Model.OptionModel>(reader);
                }
            }
        }


        public List<Master.Model.OptionModel> GetProcDeptOptions()
        {
            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterProcurementDepartment]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Master.Model.OptionModel>(reader);
                }
            }
        }

        private List<Master.Model.OptionModel> GetProcDeptOptions(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterProcurementDepartment]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Master.Model.OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetPendingApproverRoles(string moduleId)
        {
            using (var con = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("[usp_NonCommercials_ListPendingApproverRoles]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Module_ID", moduleId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Master.Model.OptionModel>(reader);
                }
            }
        }

        public NonCommercials.Model.DropDownModel GetNonCommDropDowns(string listName)
        {
            using (var con = new SqlConnection(_connString))
            {
                con.Open();
                return new Model.DropDownModel
                {
                    Modules = GetModuleOptions(listName, con),
                    Branches = GetBranchOptions(con),
                    ProcDepts = GetProcDeptOptions(con)
                };
            }
        }
    }
}
