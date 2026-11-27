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
    public class GeneralRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;

        public GeneralRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public List<GeneralHistoryLogModel> GetHistoryLog(string formNo, string moduleCode, int transactionId)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_GetHistoryLogByTransId_New", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", formNo);
                db.AddInParameter(cmd, "Module_Code", moduleCode);
                db.AddInParameter(cmd, "Transaction_ID", transactionId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHistoryLogModel>(reader);
                }
            }
        }
    }
}
