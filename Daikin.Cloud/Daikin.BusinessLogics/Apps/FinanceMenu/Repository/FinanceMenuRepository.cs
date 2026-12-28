using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using System.Configuration;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.Repository
{
    public class FinanceMenuRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;
        private readonly string FINANCE_PAYMENT_LIST_SP_NAME = "usp_FinancePayment_ListData";
        private readonly string FINANCE_CONFIRMATION_STORED_PROCEDURE = "usp_FinancePayment_GetFinanceConfirmationList";
        private readonly string SCHEDULED_PAYMENT_LIST_STORED_PROCEDURE = "usp_ScheduledPayment_ListData";
        private readonly string FINANCE_PAYMENT_CHECK_IF_PROCESS_STORED_PROCEDURE = "usp_FinancePayment_CheckIfProcessed";

        public FinanceMenuRepository(DatabaseManager _db)
        {
            db = _db;
            connString = _db.GetSQLConnectionString();
        }

        public List<OptionModel> GetMappingBranchByUser(string CurrentLogin)
        {
            List<OptionModel> listOption = new List<OptionModel>();
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_MasterFinanceTeam_GetListBranchByCurrentLogin", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "PIC_Account", CurrentLogin);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listOption.Add(new OptionModel
                        {
                            Code = reader.GetString(reader.GetOrdinal("Branch")),
                            Name = reader.GetString(reader.GetOrdinal("Branch"))
                        });
                    }
                }
            }
            return listOption;
        }

        public List<string> GetMappingBranchByCurrentLogin(string CurrentLogin)
        {
            var listBranch = new List<string>();
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_FinancePayment_GetMappingBranchByCurrentLogin", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "PIC_Account", CurrentLogin);
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                    {
                        listBranch.Add(reader.GetString(reader.GetOrdinal("Branch")));
                    }
            }
            return listBranch;
        }

        public async Task<List<FinanceMenuModel>> FinancePaymentListData(string SearchBy, string Keywords, string BranchName, int pageIndex, int pageSize,
                                       int DocNoFrom, int DocNoTo, string StartDate, string EndDate, string Status, string ModuleId, string DueDate, string ProcurementDepartment)
        {
            using (var con = new SqlConnection(connString))
            {
                await con.OpenAsync();
                using (var cmd = new SqlCommand(FINANCE_PAYMENT_LIST_SP_NAME, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    db.AddInParameter(cmd, "pKeywords", Keywords);
                    db.AddInParameter(cmd, "pSearchBy", SearchBy);
                    db.AddInParameter(cmd, "pBranchName", BranchName);
                    db.AddInParameter(cmd, "pPageIndex", pageIndex);
                    db.AddInParameter(cmd, "pPageSize", pageSize);
                    db.AddInParameter(cmd, "pStatus", Status);
                    db.AddInParameter(cmd, "pDocNoFrom", DocNoFrom);
                    db.AddInParameter(cmd, "pDocNoTo", DocNoTo);
                    db.AddInParameter(cmd, "pStartDate", StartDate);
                    db.AddInParameter(cmd, "pEndDate", EndDate);
                    db.AddInParameter(cmd, "pDueDate", DueDate);
                    db.AddInParameter(cmd, "pModuleId", ModuleId);
                    db.AddInParameter(cmd, "pProcurementDepartment", ProcurementDepartment);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        return await Utility.MapReaderToListAsync<FinanceMenuModel>(reader);
                    }
                }
            }
        }


        public List<FinanceMenuModel> FinancePaymentListData(FinanceMenuSearchModel model)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(FINANCE_PAYMENT_LIST_SP_NAME, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "pKeywords", model.Keywords);
                db.AddInParameter(cmd, "pSearchBy", model.SearchBy);
                db.AddInParameter(cmd, "pBranchName", model.BranchName);
                db.AddInParameter(cmd, "pPageIndex", model.PageIndex);
                db.AddInParameter(cmd, "pPageSize", model.PageSize);
                db.AddInParameter(cmd, "pStatus", model.Status);
                db.AddInParameter(cmd, "pDocNoFrom", model.DocNoFrom);
                db.AddInParameter(cmd, "pDocNoTo", model.DocNoTo);
                db.AddInParameter(cmd, "pStartDate", model.StartDate);
                db.AddInParameter(cmd, "pEndDate", model.EndDate);
                db.AddInParameter(cmd, "pDueDate", model.DueDate);
                db.AddInParameter(cmd, "pModuleId", model.ModuleId);
                db.AddInParameter(cmd, "pProcurementDepartment", model.ProcurementDepartment);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<FinanceMenuModel>(reader);
                }
            }
        }

        public List<FinanceMenuModel> GetFinanceConfirmation(
            int pageIndex,
            string identification,
            string bankName,
            DateTime? paymentDateFrom,
            DateTime? paymentDateTo,
            string branchName,
            int pExcel,
            out int recordCount,
            out decimal grandTotal)
        {
            List<FinanceMenuModel> result;

            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(FINANCE_CONFIRMATION_STORED_PROCEDURE, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "@pBranch", branchName);
                db.AddInParameter(cmd, "@pPaymentDateFrom", paymentDateFrom?.Date);
                db.AddInParameter(cmd, "@pPaymentDateTo", paymentDateTo?.Date);
                db.AddInParameter(cmd, "@pIdentification", identification);
                db.AddInParameter(cmd, "@pBankName", bankName);
                db.AddInParameter(cmd, "@pPageIndex", pageIndex);
                db.AddInParameter(cmd, "@pPageSize", 10);
                db.AddInParameter(cmd, "@pExcel", pExcel);

                db.AddOutParameter(cmd, "@outRecordCount", SqlDbType.Int);
                db.AddOutParameter(cmd, "@outGrandTotal", SqlDbType.Decimal);

                using (var reader = cmd.ExecuteReader())
                {
                    result = Utility.MapReaderToList<FinanceMenuModel>(reader);
                }

                var recordCountVal = cmd.Parameters["@outRecordCount"].Value;
                var grandTotalVal = cmd.Parameters["@outGrandTotal"].Value;

                recordCount = (recordCountVal != null && recordCountVal != DBNull.Value)
                    ? Convert.ToInt32(recordCountVal)
                    : 0;

                grandTotal = (grandTotalVal != null && grandTotalVal != DBNull.Value)
                    ? Convert.ToDecimal(grandTotalVal)
                    : 0m;
            }

            return result;
        }

        public List<FinanceMenuModel> ScheduledPaymentList(int pageIndex, int pageSize, string transNo, string nintexNo)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(SCHEDULED_PAYMENT_LIST_STORED_PROCEDURE, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_No", transNo);
                db.AddInParameter(cmd, "PageIndex", pageIndex);
                db.AddInParameter(cmd, "PageSize", pageSize);
                db.AddInParameter(cmd, "Nintex_No", nintexNo);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<FinanceMenuModel>(reader);
                }
            }
        }

        public List<FinanceProcessedModel> GetProcessedFinancePayment(string concatNintexNo)
        {
            using(var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(FINANCE_PAYMENT_CHECK_IF_PROCESS_STORED_PROCEDURE, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Nintex_No", concatNintexNo);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<FinanceProcessedModel>(reader);
                }
            }
        }

        public List<FinanceProcessedModel> GetRunningScheduledPayment(string bankName, DateTime paymentDate)
        {
            using(var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SchedulePaymentHeader_GetItemId", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "bank", bankName);
                db.AddInParameter(cmd, "payment_date", paymentDate);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<FinanceProcessedModel>(reader);
                }
            }
        }

        public FinanceProcessedModel SaveScheduledPaymentHeader(SqlConnection con, SqlTransaction trans, string bankName, string branch, DateTime paymentDate, string identification, string currentLogin)
        {
            int Header_ID = 0;
            string TransNo = bankName + paymentDate.ToString("ddMMyyyy");
            using (var cmd = new SqlCommand("usp_SchedulePaymentHeader_SaveUpdate", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Bank_Name", bankName);
                db.AddInParameter(cmd, "Branch", branch);
                db.AddInParameter(cmd, "Payment_Date", paymentDate);
                db.AddInParameter(cmd, "Identification", identification);
                db.AddInParameter(cmd, "Status", "4");
                db.AddInParameter(cmd, "Item_ID", 0);
                db.AddInParameter(cmd, "Created_By", currentLogin);
                using (var reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        Header_ID = Convert.ToInt32(reader.GetDecimal(0));
                        if (bankName.ToUpper().Contains("MUFG")) TransNo = reader.GetString(1);
                    }
                }
            }

            return new FinanceProcessedModel
            {
                Header_ID = Header_ID,
                Transaction_No = TransNo
            };
        }

        public void SaveScheduledPaymentDetail(SqlConnection con, SqlTransaction trans, FinanceMenuModel data, int headerId, string identification, string currentLogin, string transNo, DateTime paymentDate)
        {
            using (var cmd = new SqlCommand("usp_SchedulePaymentDetail_SaveUpdate", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_No", transNo);
                db.AddInParameter(cmd, "Nintex_No", data.Nintex_No);
                db.AddInParameter(cmd, "Identification", identification);
                db.AddInParameter(cmd, "Red_Receipt", data.Red_Receipt);
                db.AddInParameter(cmd, "Header_ID", headerId);
                db.AddInParameter(cmd, "Payment_Date", paymentDate);
                db.AddInParameter(cmd, "Created_By", currentLogin);
                db.AddInParameter(cmd, "Status", "4");
                cmd.ExecuteNonQuery();
            }
        }

        public void ScheduledPaymentUpdateItemId(string BankName, string Branch, DateTime PaymentDate, int ItemId, string Tipe, string CurrentLogin, string HeaderNo)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SchedulePaymentHeader_SaveUpdate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Bank_Name", BankName);
                db.AddInParameter(cmd, "Branch", Branch);
                db.AddInParameter(cmd, "Payment_Date", PaymentDate);
                db.AddInParameter(cmd, "Status", "9");
                db.AddInParameter(cmd, "Item_ID", ItemId);
                db.AddInParameter(cmd, "Is_AutoDebet", Tipe.ToUpper() == "REGULAR" ? 0 : 1);
                db.AddInParameter(cmd, "Created_By", CurrentLogin);
                db.AddInParameter(cmd, "Header_No", HeaderNo);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetReportData(string StoredProcedure, string HeaderNo)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(StoredProcedure, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_No", HeaderNo);
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        public void RescheduleApproval(List<FinanceMenuModel> Details)
        {
            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                using(var trans = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("usp_SchedulePaymentDetail_Reschedule", conn, trans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            foreach (var item in Details)
                            {
                                cmd.Parameters.Clear();
                                db.AddInParameter(cmd, "ID", item.ID);
                                db.AddInParameter(cmd, "Nintex_No", item.Nintex_No);
                                db.AddInParameter(cmd, "Module_ID", item.Module_ID);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                    }
                }
            }
        }
    }
}
