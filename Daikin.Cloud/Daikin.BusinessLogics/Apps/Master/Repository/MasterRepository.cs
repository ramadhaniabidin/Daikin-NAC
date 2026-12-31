using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Repository
{
    public class MasterRepository
    {
        private readonly DatabaseManager _db;
        private readonly string connString;

        public MasterRepository(DatabaseManager db)
        {
            _db = db;
            connString = _db.GetSQLConnectionString();
        }

        public List<GeneralHistoryLogModel> GetHistoryLog(string Form_No, string Module_Code, int Transaction_ID)
        {
            string query = Module_Code == "M011" ? "dbo.usp_Utility_GetHistoryLogByTransId" : "dbo.usp_Utility_GetHistoryLogByTransId_New";
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Form_No", Form_No);
                _db.AddInParameter(cmd, "Module_Code", Module_Code);
                _db.AddInParameter(cmd, "Transaction_ID", Transaction_ID);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHistoryLogModel>(r);
                }
            }
        }

        public List<GeneralHistoryLogModel> GetHistoryLog(string formNo, string moduleCode)
        {
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_Utility_GetHistoryLog]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Form_No", formNo);
                _db.AddInParameter(cmd, "Module_Code", moduleCode);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHistoryLogModel>(r);
                }
            }
        }

        private void SetupListDataParameters(SqlCommand cmd, FilterHeaderSearchModel model)
        {
            _db.AddInParameter(cmd, "TableName", model.TableName);
            _db.AddInParameter(cmd, "PageIndex", model.PageIndex);
            _db.AddInParameter(cmd, "PageSize", 10);
            _db.AddInParameter(cmd, "FilterBy", model.FilterBy);
            _db.AddInParameter(cmd, "StartDate", model.StartDate);
            _db.AddInParameter(cmd, "EndDate", model.EndDate);
            _db.AddInParameter(cmd, "SearchBy", model.SearchBy);
            _db.AddInParameter(cmd, "Keywords", model.Keywords);
            _db.AddInParameter(cmd, "PaymentStatus", model.PaymentStatus);
            _db.AddInParameter(cmd, "PostingStatus", model.PostingStatus);
            _db.AddInParameter(cmd, "BranchName", model.BranchName);
            _db.AddInParameter(cmd, "ModuleId", model.ModuleId);
            _db.AddInParameter(cmd, "Plant_Code", model.Plant_Code);
            _db.AddInParameter(cmd, "PendingApproverRoleID", model.PendingApproverRoleID);
            _db.AddInParameter(cmd, "PendingApproverRole", model.PendingApproverRole);
            _db.AddInParameter(cmd, "CurrentLogin", model.CurrentLogin);

            _db.AddOutParameter(cmd, "@RecordCount", SqlDbType.Int);
            _db.AddOutParameter(cmd, "@GrandTotal", SqlDbType.Decimal);
        }
        public List<GeneralHeaderModel> ListData(FilterHeaderSearchModel model, out int recordCount, out decimal grandTotal)
        {
            var list = new List<GeneralHeaderModel>();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_ListData", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                SetupListDataParameters(cmd, model);
                using (var reader = cmd.ExecuteReader())
                {
                    list = Utility.MapReaderToList<GeneralHeaderModel>(reader);
                }
                recordCount = Convert.ToInt32(cmd.Parameters["@RecordCount"].Value);
                grandTotal = Convert.ToDecimal(cmd.Parameters["@GrandTotal"].Value);
            }
            return list;
        }
    }
}
