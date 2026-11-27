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
    public class AutoCodeRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;
        private readonly List<string> excludeHistoryLog = new List<string> { "M001", "M016", "M002", "M003", "M004", "M012" };

        public AutoCodeRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public string ExecuteAutoCode(AutoCodeBatch item)
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        string code = GenerateAutoCode(item, con, trans);
                        UpdateFlagging(item.ID, 1, "Generated", con, trans);
                        UpdateTransaction(item, code, con, trans);
                        if (!excludeHistoryLog.Contains(item.ModuleCode))
                        {
                            InsertHistoryLog(item, con, trans);
                        }
                        trans.Commit();
                        return code;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<AutoCodeBatch> GetPendingTransaction()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_NWC_AutoCodeBatch_GetList", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<AutoCodeBatch>(reader);
                }
            }
        }

        public string GenerateAutoCode(AutoCodeBatch item, SqlConnection con, SqlTransaction trans)
        {
            using (var cmd = new SqlCommand("usp_Utility_AutoCounter", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "FieldName", item.ColumnName);
                db.AddInParameter(cmd, "TableName", item.TableName);
                db.AddInParameter(cmd, "FieldCriteria", item.ColumnName);
                db.AddInParameter(cmd, "ValueCriteria", item.Format);
                db.AddInParameter(cmd, "LengthOfString", item.LengthOfString);
                using(var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<GeneratedCode>(reader);
                    return list.Any() ? list[0].AutoCode : string.Empty;
                }
            }
        }

        public void UpdateFlagging(int transactionId, int status, string message, SqlConnection con, SqlTransaction trans)
        {
            using (var cmd = new SqlCommand("usp_AutoCodeBatch_UpdateFlag", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "ID", transactionId);
                db.AddInParameter(cmd, "Generated", status);
                db.AddInParameter(cmd, "SysMessage", message);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateFlagging(int transactionId, int status, string message)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_AutoCodeBatch_UpdateFlag", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "ID", transactionId);
                db.AddInParameter(cmd, "Generated", status);
                db.AddInParameter(cmd, "SysMessage", message);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTransaction(AutoCodeBatch item, string code, SqlConnection con, SqlTransaction trans)
        {
            using (var cmd = new SqlCommand("usp_NWC_AutoCodeBatch_UpdateItem", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "TransID", item.TransID);
                db.AddInParameter(cmd, "TableName", item.TableName);
                db.AddInParameter(cmd, "DetailName", item.DetailName);
                db.AddInParameter(cmd, "ColumnName", item.ColumnName);
                db.AddInParameter(cmd, "AutoCode", code);
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertHistoryLog(AutoCodeBatch item, SqlConnection con, SqlTransaction trans)
        {
            using (var cmd = new SqlCommand("usp_NWC_insertHistoryLog", con, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "listName", item.ListName);
                db.AddInParameter(cmd, "listItemID", item.ItemID.Value);
                db.AddInParameter(cmd, "action", 1);
                db.AddInParameter(cmd, "currentLogin", item.RequesterAccount);
                db.AddInParameter(cmd, "currentLoginName", item.RequesterName);
                db.AddInParameter(cmd, "currentLayer", "0");
                cmd.ExecuteNonQuery();
            }
        }
    }
}
