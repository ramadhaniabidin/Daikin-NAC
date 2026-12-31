using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Repository
{
    class ClaimReimbursementRepository
    {
        private readonly DatabaseManager db;
        private readonly string conString;

        public ClaimReimbursementRepository(DatabaseManager db)
        {
            this.db = db;
            conString = db.GetSQLConnectionString();
        }

        private SqlCommand GenerateCommandListDataAffiliateClaim(FilterHeaderSearchModel model, SqlConnection Conn)
        {
            SqlCommand cmd = new SqlCommand("usp_AffiliateClaim_ListData_GetByGroup", Conn);
            cmd.CommandType = CommandType.StoredProcedure;
            db.AddInParameter(cmd, "TableName", model.TableName);
            db.AddInParameter(cmd, "PageIndex", model.PageIndex);
            db.AddInParameter(cmd, "PageSize", model.PageSize);
            db.AddInParameter(cmd, "FilterDate", model.FilterBy);
            db.AddInParameter(cmd, "SearchBy", model.SearchBy);
            db.AddInParameter(cmd, "Keywords", model.Keywords);
            db.AddInParameter(cmd, "StartDate", model.StartDate);
            db.AddInParameter(cmd, "EndDate", model.EndDate);
            db.AddInParameter(cmd, "CurrentLogin", model.CurrentLogin);
            db.AddInParameter(cmd, "PaymentStatus", model.PaymentStatus);
            db.AddInParameter(cmd, "ApprovalStatus", model.PostingStatus);
            db.AddInParameter(cmd, "PendingApproverRole", model.PendingApproverRole);
            db.AddInParameter(cmd, "BranchName", model.BranchName);
            return cmd;
        }

        public List<GeneralHeaderModel> ListDataAffiliateClaim(FilterHeaderSearchModel model)
        {
            using (var con = new SqlConnection(conString))
            using (var cmd = GenerateCommandListDataAffiliateClaim(model, con))
            {
                con.Open();
                using(SqlDataReader r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHeaderModel>(r);
                }
            }
        }
    }
}
