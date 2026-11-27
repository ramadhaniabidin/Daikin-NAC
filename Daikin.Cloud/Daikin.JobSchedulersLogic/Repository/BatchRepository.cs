using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Repository
{
    public class BatchRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        public BatchRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public FolderModel GetFolderLocation(int folderId)
        {
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_mastersapfolderlocation_getbyid", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "id", folderId);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<FolderModel>(reader);
                    return list.Any() ? list[0] : new FolderModel();
                }
            }

        }

        public FolderModel GetFolderLocation(int folderId, SqlConnection conn)
        {
            using (var cmd = new SqlCommand("usp_mastersapfolderlocation_getbyid", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "id", folderId);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<FolderModel>(reader);
                    return list.Any() ? list[0] : new FolderModel();
                }
            }
            
        }
    }
}
