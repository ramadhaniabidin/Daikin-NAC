using Daikin.JobSchedulersLogic.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Repository
{
    public class AffiliateClaimRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;

        private readonly int IDX_NintexNo = 0;
        private readonly int IDX_DocumentNumber = 2;
        private readonly int IDX_DocumentDate = 3;
        private readonly int IDX_Status = 4;

        private readonly int POST_IDX_DocumentNumber = 0;
        private readonly int POST_IDX_PostingDate = 1;
        private readonly int POST_IDX_DocumentDate = 2;
        private readonly int POST_IDX_NintexNo = 5;
        private readonly int POST_IDX_Amount = 6;

        //2200000004;13.10.2026;13.10.2026;12.11.2026;16:31:07;AN2610001002;32700

        public AffiliateClaimRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public void SaveFeedbackPark(string[] data, string feedbackFile, string moduleCode)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SaveFeedbackParkAffiliate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "nintexNo", data[IDX_NintexNo]);
                db.AddInParameter(cmd, "documentNumber", data[IDX_DocumentNumber]);
                db.AddInParameter(cmd, "feedbackPath", feedbackFile);
                db.AddInParameter(cmd, "docDate", data[IDX_DocumentDate]);
                db.AddInParameter(cmd, "moduleCode", moduleCode);
                db.AddInParameter(cmd, "status", data[IDX_Status]);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveFeedbackPost(string[] data)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_SaveFeedbackPostAffiliate]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "documentNumber", data[POST_IDX_DocumentNumber]);
                db.AddInParameter(cmd, "postingDate", data[POST_IDX_PostingDate]);
                db.AddInParameter(cmd, "docDate", data[POST_IDX_DocumentDate]);
                db.AddInParameter(cmd, "nintexNo", data[POST_IDX_NintexNo]);
                db.AddInParameter(cmd, "amount", data[POST_IDX_Amount]);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
