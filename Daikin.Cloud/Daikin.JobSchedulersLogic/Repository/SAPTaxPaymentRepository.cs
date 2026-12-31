using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Daikin.JobSchedulersLogic.Repository
{
    public class SAPTaxPaymentRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        private readonly int TP_Document_No = 0;
        private readonly int TP_Document_Date = 1;
        private readonly int TP_Document_Time = 2;
        private readonly int TP_Nintex_No = 3;
        private readonly int TP_Ref_No = 4;

        public SAPTaxPaymentRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public TaxPaymentIDModel SaveFeedback(string[] data)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SAPFeedbackTaxPayment_SaveUpdate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                AddFeedbackParams(cmd, data);
                using (var reader = cmd.ExecuteReader())
                {
                    var responses = Utility.MapReaderToList<TaxPaymentIDModel>(reader);
                    return responses.Any() ? responses[0] : new TaxPaymentIDModel();
                }
            }
        }

        private void AddFeedbackParams(SqlCommand cmd, string[] data)
        {
            db.AddInParameter(cmd, "Nintex_No", data[TP_Nintex_No]);
            db.AddInParameter(cmd, "Document_No", data[TP_Document_No]);
            db.AddInParameter(cmd, "Document_Date", data[TP_Document_Date]);
            db.AddInParameter(cmd, "Document_Time", data[TP_Document_Time]);
            db.AddInParameter(cmd, "Ref_No", data[TP_Ref_No]);
        }

    }
}
