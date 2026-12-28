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
    public class ServiceCostRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        public ServiceCostRepository(DatabaseManager _db)
        {
            db = _db;
            connString = db.GetSQLConnectionString();
        }

        public ServiceCostHeader GetDataHeader(string formNo)
        {
            var header = new ServiceCostHeader();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_ServiceCostHeader_GetData", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", formNo);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<ServiceCostHeader>(reader);
                    if(list.Count > 0 && list.Any())
                    {
                        header = list[0];
                    }                    
                }
            }
            return header;
        }

        public List<ServiceCostDetail> GetDetail(int headerId)
        {
            var list = new List<ServiceCostDetail>();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_ServiceCostDetail_ListByID", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    list = Utility.MapReaderToList<ServiceCostDetail>(reader);
                }
            }
            return list;
        }

        public List<ServiceCostRemarks> GetRemarks(int headerId)
        {
            var list = new List<ServiceCostRemarks>();
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_ServiceCostRemarks_ListByID", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    list = Utility.MapReaderToList<ServiceCostRemarks>(reader);
                }
            }
            return list;
        }
    }
}
