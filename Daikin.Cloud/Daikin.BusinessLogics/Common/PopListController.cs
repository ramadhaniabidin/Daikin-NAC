using Daikin.BusinessLogics.Apps.Master.Repository;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common
{
    public class PopListController
    {
        private readonly DatabaseManager db;
        private readonly PopListRepository repo;
        public PopListController()
        {
            db = new DatabaseManager();
            repo = new PopListRepository(db);
        }
        public List<dynamic> ListData(PopList_Input input, PopList_Output output)
        {
            var dt = repo.ListData(input, output);
            return dt.ToDynamic();

        }
    }

    public static class DataTableExtensions
    {
        public static List<dynamic> ToDynamic(this DataTable dt)
        {
            var dynamicDt = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                dynamic dyn = new ExpandoObject();
                dynamicDt.Add(dyn);
                foreach (DataColumn column in dt.Columns)
                {
                    var dic = (IDictionary<string, object>)dyn;
                    dic[column.ColumnName] = row[column];
                }
            }
            return dynamicDt;
        }
    }
}
