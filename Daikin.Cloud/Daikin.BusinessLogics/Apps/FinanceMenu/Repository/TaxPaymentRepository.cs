using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.Repository
{
    public class TaxPaymentRepository
    {
        private readonly string connectionString;
        private readonly DatabaseManager db;
        private readonly Type typeString = typeof(string);
        private readonly Type typeDecimal = typeof(decimal);
        private readonly Type typeInt = typeof(int);
        private readonly Type typeBool = typeof(bool);

        public TaxPaymentRepository(DatabaseManager db)
        {
            this.db = db;
            connectionString = db.GetSQLConnectionString();
        }

        public int Save(TaxPaymentHeaderModel header, List<TaxPaymentDetailModel> details, List<TaxPaymentAttachmentModel> attachments)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int headerId = SaveHeader(connection, transaction, header);
                        SaveDetails(connection, transaction, details, headerId);
                        SaveAttachments(connection, transaction, attachments, headerId);
                        transaction.Commit();
                        return headerId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private int SaveHeader(SqlConnection conn, SqlTransaction trans, TaxPaymentHeaderModel header)
        {
            using (var command = new SqlCommand("usp_TaxPaymentHeader_SaveUpdate", conn, trans))
            {
                command.CommandType = CommandType.StoredProcedure;
                AssignSaveHeaderParameters(command, header);
                var outId = new SqlParameter("@OutID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outId);
                command.ExecuteNonQuery();
                return (int)outId.Value;
            }
        }

        private void SaveDetails(SqlConnection conn, SqlTransaction trans, List<TaxPaymentDetailModel> details, int headerId)
        {
            var dt = SaveDetailGetType(details, headerId);
            using (var command = new SqlCommand("usp_TaxPaymentDetail_Save", conn, trans))
            {
                command.CommandType = CommandType.StoredProcedure;
                var parameters = command.Parameters.AddWithValue("@Details", dt);
                parameters.SqlDbType = SqlDbType.Structured;
                parameters.TypeName = "TaxPaymentDetailsType";
                command.ExecuteNonQuery();
            }
        }

        private void SaveAttachments(SqlConnection conn, SqlTransaction trans, List<TaxPaymentAttachmentModel> attachments, int headerId)
        {
            var dt = SaveAttachmentGetType(attachments, headerId);
            using (var command = new SqlCommand("usp_TaxPaymentAttachments_Save", conn, trans))
            {
                command.CommandType = CommandType.StoredProcedure;
                var parameters = command.Parameters.AddWithValue("@Attachments", dt);
                parameters.SqlDbType = SqlDbType.Structured;
                parameters.TypeName = "TaxPaymentAttachmentsType";
                command.ExecuteNonQuery();
            }
        }

        public void SaveAttachments(List<TaxPaymentAttachmentModel> attachments)
        {
            var dt = SaveAttachmentGetType(attachments);
            using (var con = new SqlConnection(connectionString))
            using (var command = new SqlCommand("usp_TaxPaymentAttachments_Save", con))
            {
                con.Open();
                command.CommandType = CommandType.StoredProcedure;
                var parameters = command.Parameters.AddWithValue("@Attachments", dt);
                parameters.SqlDbType = SqlDbType.Structured;
                parameters.TypeName = "TaxPaymentAttachmentsType";
                command.ExecuteNonQuery();
            }
        }

        private void AssignSaveHeaderParameters(SqlCommand command, TaxPaymentHeaderModel header)
        {
            db.AddInParameter(command, "@Form_No", header.Form_No);
            db.AddInParameter(command, "@Item_ID", header.Item_ID);
            db.AddInParameter(command, "@Requester_Name", header.Requester_Name);
            db.AddInParameter(command, "@Requester_Email", header.Requester_Email);
            db.AddInParameter(command, "@Requester_Account", header.Requester_Account);
            db.AddInParameter(command, "@Requester_Branch", header.Requester_Branch);
            db.AddInParameter(command, "@Requester_Department", header.Requester_Department);
            db.AddInParameter(command, "@Tax_Category", header.Tax_Category);
            db.AddInParameter(command, "@Request_Month", header.Request_Month);
            db.AddInParameter(command, "@Request_Year", header.Request_Year);
            db.AddInParameter(command, "@Amount", header.Amount);
            db.AddInParameter(command, "@Grand_Total", header.Grand_Total);
            db.AddInParameter(command, "@Created_By", header.Created_By);
        }

        private DataTable SaveDetailGetType(List<TaxPaymentDetailModel> details, int headerId)
        {
            var dt = new DataTable();
            dt.Columns.Add("Header_ID", typeInt);
            dt.Columns.Add("Form_No", typeString);
            dt.Columns.Add("Row_No", typeInt);
            dt.Columns.Add("Billing_Code", typeString);
            dt.Columns.Add("Tax_Type_Code", typeString);
            dt.Columns.Add("Tax_Type_Description", typeString);
            dt.Columns.Add("Tax_Code_Code", typeString);
            dt.Columns.Add("Tax_Code_Description", typeString);
            dt.Columns.Add("GL_Code", typeString);
            dt.Columns.Add("GL_Description", typeString);
            dt.Columns.Add("Texting", typeString);
            dt.Columns.Add("Amount", typeDecimal);

            foreach (var detail in details)
            {
                dt.Rows.Add(headerId, detail.Form_No, detail.Row_No,
                    detail.Billing_Code, detail.Tax_Type_Code,
                    detail.Tax_Type_Description, detail.Tax_Code_Code,
                    detail.Tax_Code_Description, detail.GL_Code,
                    detail.GL_Description, detail.Texting,
                    detail.Amount);
            }

            return dt;
        }

        private DataTable SaveAttachmentGetType(List<TaxPaymentAttachmentModel> attachments, int headerId)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("Header_ID", typeInt);
            dataTable.Columns.Add("Row_No", typeInt);
            dataTable.Columns.Add("Document_Type", typeString);
            dataTable.Columns.Add("File_Name", typeString);
            dataTable.Columns.Add("File_Url", typeString);
            dataTable.Columns.Add("File_Type", typeString);

            foreach (var att in attachments)
            {
                dataTable.Rows.Add(headerId, att.Row_No,
                    att.Document_Type, att.File_Name,
                    att.File_Url, att.File_Type);
            }
            return dataTable;
        }

        private DataTable SaveAttachmentGetType(List<TaxPaymentAttachmentModel> attachments)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("Header_ID", typeInt);
            dataTable.Columns.Add("Row_No", typeInt);
            dataTable.Columns.Add("Document_Type", typeString);
            dataTable.Columns.Add("File_Name", typeString);
            dataTable.Columns.Add("File_Url", typeString);
            dataTable.Columns.Add("File_Type", typeString);

            foreach (var att in attachments)
            {
                dataTable.Rows.Add(att.Header_ID, att.Row_No,
                    att.Document_Type, att.File_Name,
                    att.File_Url, att.File_Type);
            }
            return dataTable;
        }

        public List<TaxPaymentHeaderModel> ListData(FilterHeaderSearchModel param)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("usp_TaxPayment_ListData", connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(command, "@searchBy", param.SearchBy);
                db.AddInParameter(command, "@keyword", param.Keywords);
                db.AddInParameter(command, "@pageIndex", param.PageIndex);
                db.AddInParameter(command, "@pageSize", param.PageSize);
                db.AddInParameter(command, "@filterDate", param.FilterDate);
                db.AddInParameter(command, "@billingMonth", param.BillingMonth);
                db.AddInParameter(command, "@startDate", param.StartDate);
                db.AddInParameter(command, "@endDate", param.EndDate);
                db.AddInParameter(command, "@status", param.PostingStatus);
                db.AddInParameter(command, "@currentLogin", param.CurrentLogin);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxPaymentHeaderModel>(reader);
                }
            }
        }

        private TaxPaymentHeaderModel GetHeader(int id, SqlConnection conn)
        {
            using (var command = new SqlCommand("usp_GetTaxPaymentHeader", conn))
            {
                command.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(command, "@ID", id);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxPaymentHeaderModel>(reader)[0] ?? null;
                }
            }
        }

        private List<TaxPaymentDetailModel> GetDetails(int headerId, SqlConnection conn)
        {
            using (var command = new SqlCommand("usp_GetTaxPaymentDetails", conn))
            {
                command.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(command, "@Header_ID", headerId);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxPaymentDetailModel>(reader);
                }
            }
        }

        private List<TaxPaymentAttachmentModel> GetAttachments(int headerId, SqlConnection conn)
        {
            using (var command = new SqlCommand("usp_GetTaxPaymentAttachments", conn))
            {
                command.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(command, "@Header_ID", headerId);
                using (var reader = command.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxPaymentAttachmentModel>(reader);
                }
            }
        }

        public TaxPaymentTransactionModel GetTransactionData(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var header = GetHeader(id, connection);
                var details = GetDetails(id, connection);
                var attachments = GetAttachments(id, connection);
                return new TaxPaymentTransactionModel
                {
                    Header = header,
                    Details = details,
                    Attachments = attachments
                };
            }
        }

        public TaskModel GetActiveTask(string instanceId, string assignee)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("usp_GetActiveNintexTask", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "instanceId", instanceId);
                db.AddInParameter(cmd, "assignee", assignee);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<TaskModel>(reader);
                    return list.Count >= 1 ? list[0] : new TaskModel();
                }
            }
        }

        public UserModel GetTaxPaymentAccess(string email)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("usp_GetTaxPaymentAccess", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "email", email);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<UserModel>(reader);
                    return list.Count >= 1 ? list[0] : null;
                }
            }
        }
    }
}
