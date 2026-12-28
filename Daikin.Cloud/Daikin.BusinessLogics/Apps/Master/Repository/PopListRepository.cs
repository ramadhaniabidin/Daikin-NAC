using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Repository
{
    public class PopListRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;

        public PopListRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public DataTable ListData(PopList_Input input, PopList_Output output)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_NWC_PopUpListData", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "searchTabl", input.searchTabl);
                db.AddInParameter(cmd, "searchCol", input.searchCol);
                db.AddInParameter(cmd, "searchVal", input.searchVal);
                db.AddInParameter(cmd, "searchLike", input.searchLike);
                db.AddInParameter(cmd, "pageIndx", input.pageIndx);
                db.AddInParameter(cmd, "pageSize", input.pageSize);
                db.AddOutParameter(cmd, "@out_resultCount", SqlDbType.Int);

                var dt = new DataTable();

                using (var reader = cmd.ExecuteReader())
                {                    
                    dt.Load(reader);
                }

                if (cmd.Parameters["@out_resultCount"].Value != DBNull.Value)
                {
                    output.RecordCount = Convert.ToInt32(cmd.Parameters["@out_resultCount"].Value);
                }

                return dt;
            }
        }
    }
}
