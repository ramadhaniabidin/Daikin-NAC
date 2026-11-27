using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.Repository
{
    public class ListRepository
    {
        private readonly DatabaseManager _db;
        private readonly string _connString;

        public ListRepository(DatabaseManager db)
        {
            _db = db;
            _connString = db.GetSQLConnectionString();
        }

        private void ListDataPurchaseRequest_MappSQLParams(SqlCommand command, FilterHeaderSearchModel model)
        {
            _db.AddInParameter(command, "@pageIndex", model.PageIndex);
            _db.AddInParameter(command, "@pageSize", model.PageSize);
            _db.AddInParameter(command, "@filterDate", model.FilterBy);
            _db.AddInParameter(command, "@searchBy", model.SearchBy);
            _db.AddInParameter(command, "@keyword", model.Keywords);
            _db.AddInParameter(command, "@startDate", model.StartDate);
            _db.AddInParameter(command, "@endDate", model.EndDate);
            _db.AddInParameter(command, "@currentLogin", model.CurrentLogin);
            _db.AddInParameter(command, "@status", model.PostingStatus);
            _db.AddInParameter(command, "@branchName", model.BranchName);
            _db.AddInParameter(command, "@procurementDepartment", model.Procurement_Department);
            _db.AddInParameter(command, "@pendingApproverRoleId", model.PendingApproverRoleID);
        }

        private void ListDataQCF_MapSqlParams(SqlCommand command, FilterHeaderSearchModel model)
        {
            ListDataPurchaseRequest_MappSQLParams(command, model);
        }

        public List<GeneralHeaderModel> ListData(FilterHeaderSearchModel model)
        {
            using (var connection = new SqlConnection(_connString))
            using (var command = new SqlCommand("usp_Utility_ListDataNonCommercials", connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(command, "TableName", model.TableName);
                _db.AddInParameter(command, "PageIndex", model.PageIndex);
                _db.AddInParameter(command, "PageSize", model.PageSize);
                _db.AddInParameter(command, "FilterBy", model.FilterBy);
                _db.AddInParameter(command, "StartDate", model.StartDate);
                _db.AddInParameter(command, "EndDate", model.EndDate);
                _db.AddInParameter(command, "SearchBy", model.SearchBy);
                _db.AddInParameter(command, "Keywords", model.Keywords);
                _db.AddInParameter(command, "PaymentStatus", model.PaymentStatus);
                _db.AddInParameter(command, "PostingStatus", model.PostingStatus);
                _db.AddInParameter(command, "BranchName", model.BranchName);
                _db.AddInParameter(command, "ModuleId", model.ModuleId);
                _db.AddInParameter(command, "MIGO", model.MIGO);
                _db.AddInParameter(command, "PendingApproverRoleName", model.PendingApproverRole);
                _db.AddInParameter(command, "Procurement_Department", model.Procurement_Department);

                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralHeaderModel>(reader);
                }
            }
        }
    }
}
