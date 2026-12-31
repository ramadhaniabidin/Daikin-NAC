using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Commercials.Repository
{
    public class POSubconRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;
        private readonly int pageSize = 10;

        public POSubconRepository(DatabaseManager db_)
        {
            db = db_;
            connString = db.GetSQLConnectionString();
        }

        private void InsertSQLParamForListData(FilterHeaderSearchModel model, SqlCommand cmd)
        {
            db.AddInParameter(cmd, "PageIndex", model.PageIndex);
            db.AddInParameter(cmd, "PageSize", pageSize);
            db.AddInParameter(cmd, "FilterBy", model.FilterBy);
            db.AddInParameter(cmd, "StartDate", model.StartDate);
            db.AddInParameter(cmd, "EndDate", model.EndDate);
            db.AddInParameter(cmd, "SearchBy", model.SearchBy);
            db.AddInParameter(cmd, "Keywords", model.Keywords);
            db.AddInParameter(cmd, "PaymentStatus", model.PaymentStatus);
            db.AddInParameter(cmd, "PostingStatus", model.PostingStatus);
            db.AddInParameter(cmd, "BranchName", model.BranchName);
            db.AddInParameter(cmd, "PendingApproverRoleID", model.PendingApproverRoleID);

            db.AddInParameter(cmd, "CurrentLogin", model.CurrentLogin);
            db.AddOutParameter(cmd, "@RecordCount", SqlDbType.Int);
            db.AddOutParameter(cmd, "@GrandTotal", SqlDbType.Decimal);
        }

        public List<POSubconModel> ListData(FilterHeaderSearchModel model, out int recordCount, out decimal grandTotal)
        {
            var listData = new List<POSubconModel>();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_POSubconHeader_ListData", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                InsertSQLParamForListData(model, cmd);
                using (var reader = cmd.ExecuteReader())
                {
                    listData = Utility.MapReaderToList<POSubconModel>(reader);
                }
                recordCount = Convert.ToInt32(cmd.Parameters["@RecordCount"].Value);
                grandTotal = Convert.ToDecimal(cmd.Parameters["@GrandTotal"].Value);
            }
            return listData;
        }

        public List<string> GetBranchCurrentLogin(string currentLogin)
        {
            var branches = new List<string>();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_MasterPOSubconCreator_GetBranchByCurrentLogin", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "CurrentLogin", currentLogin);
                using (var reader = cmd.ExecuteReader())
                while (reader.Read())
                {
                    branches.Add(reader.GetString(reader.GetOrdinal("Branch_Name")));
                }
            }
            return branches;
        }
    }
}
