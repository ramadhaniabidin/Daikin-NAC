using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Repository
{
    public class AffiliateClaimRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        public AffiliateClaimRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public AffiliateClaimTransaction GetTransactionData(string formNo)
        {
            var transaction = new AffiliateClaimTransaction();
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                var header = GetHeaderData(formNo, con);
                var details = GetDetailData(header.ID, con);
                var attachments = GetAttachmentsData(header.ID, con);
                return new AffiliateClaimTransaction
                {
                    Header = header,
                    Details = details,
                    Attachments = attachments
                };
            }
        }

        public AffiliateClaimHeaderModel GetHeaderData(string formNo)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_AffiliateClaimHeader_GetData", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", formNo);
                using (var r = cmd.ExecuteReader())
                {
                    var listHeader = Utility.MapReaderToList<AffiliateClaimHeaderModel>(r);
                    if (listHeader != null && listHeader.Count > 0)
                    {
                        return listHeader[0];
                    }
                    return new AffiliateClaimHeaderModel();
                }
            }
        }

        private AffiliateClaimHeaderModel GetHeaderData(string formNo, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_AffiliateClaimHeader_GetData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", formNo);
                using (var r = cmd.ExecuteReader())
                {
                    var listHeader = Utility.MapReaderToList<AffiliateClaimHeaderModel>(r);
                    if (listHeader != null && listHeader.Count > 0)
                    {
                        return listHeader[0];
                    }
                    return new AffiliateClaimHeaderModel();
                }
            }
        }

        public List<AffiliateClaimDetail> GetDetailData(int headerId)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_AffiliateClaimDetail_GetData", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<AffiliateClaimDetail>(reader);
                }
            }
        }

        private List<AffiliateClaimDetail> GetDetailData(int headerId, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_AffiliateClaimDetail_GetData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<AffiliateClaimDetail>(reader);
                }
            }
        }

        public List<AffiliateClaimAttachment> GetAttachmentsData(int headerId)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_AffiliateClaimAttachment_GetData", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<AffiliateClaimAttachment>(reader);
                }
            }
        }

        private List<AffiliateClaimAttachment> GetAttachmentsData(int headerId, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_AffiliateClaimAttachment_GetData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<AffiliateClaimAttachment>(reader);
                }
            }
        }

        public TaskModel GetActiveTask(string instanceId, string assignee)
        {
            using (var con = new SqlConnection(connString))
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

        public void SwitchApprovalAction(AffiliateClaimHeaderModel header, TaskActionModel action, VendorBankModel vendorBank, List<AffiliateClaimDetail> details)
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                if (header.Pending_Approver_Role_ID == 1) UpdateDocumentReceived(header, action.IsDocumentReceived, con);
                if (header.Pending_Approver_Role_ID == 48) UpdatePartnerBankID(header.ID, vendorBank, con);
                if (header.Pending_Approver_Role_ID == 15) UpdateWHT(header.ID, details, con);
            }
        }

        private void UpdateDocumentReceived(AffiliateClaimHeaderModel Header, bool IsDocumentReceived, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_AffiliateClaim_UpdateDocumentReceived", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "ID", Header.ID);
                db.AddInParameter(cmd, "IsReceived", IsDocumentReceived);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdatePartnerBankID(int Header_ID, VendorBankModel Vendor_Bank, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_AffiliateClaim_UpdateVendorBank", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Bank_Name", Vendor_Bank.Bank_Name);
                db.AddInParameter(cmd, "Partner_Bank", Vendor_Bank.Partner_Bank);
                db.AddInParameter(cmd, "Account_No", Vendor_Bank.Bank_Account_No);
                db.AddInParameter(cmd, "Account_Name", Vendor_Bank.Bank_Account_Name);
                db.AddInParameter(cmd, "ID", Header_ID);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateWHT(int headerId, List<AffiliateClaimDetail> details, SqlConnection conn)
        {
            DataTable dTable = new DataTable();
            dTable.Columns.Add("Header_ID", typeof(int));
            dTable.Columns.Add("Customer_Type", typeof(string));
            dTable.Columns.Add("Customer_No", typeof(string));
            dTable.Columns.Add("Tax_Base", typeof(decimal));
            dTable.Columns.Add("VAT", typeof(string));
            dTable.Columns.Add("GL", typeof(string));
            dTable.Columns.Add("VAT_Amount", typeof(decimal));
            dTable.Columns.Add("Tax_Invoice_No", typeof(string));
            dTable.Columns.Add("Description", typeof(string));
            dTable.Columns.Add("WHT_Description", typeof(string));
            dTable.Columns.Add("WHT_Amount", typeof(decimal));
            dTable.Columns.Add("Total_Amount", typeof(decimal));
            foreach (var d in details)
            {
                dTable.Rows.Add(headerId, d.Customer_Name, d.Customer_No,
                    d.Tax_Base, d.Tax_Code, "", d.VAT_Amount, d.Tax_Invoice_Number,
                    d.Texting, d.WHT_Type, d.WHT_Amount, d.Total_Amount);

            }
            using (SqlCommand cmd = new SqlCommand("[usp_AffiliateClaimDetailSaveWHT]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p = cmd.Parameters.AddWithValue("@Details", dTable);
                p.SqlDbType = SqlDbType.Structured;
                p.TypeName = "AffiliateClaimDetailType";
                db.AddInParameter(cmd, "Header_ID", headerId);
                cmd.ExecuteNonQuery();
            }
        }

        private int InsertHeader(SqlConnection conn, SqlTransaction trans, AffiliateClaimHeaderModel header)
        {
            string query = "usp_AffiliateClaimHeaderSaveUpdate";
            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", header.Form_No);
                db.AddInParameter(cmd, "Item_ID", header.Item_ID);
                db.AddInParameter(cmd, "Request_Date", header.Request_Date);
                db.AddInParameter(cmd, "Branch", header.Branch);
                db.AddInParameter(cmd, "Department", header.Department);
                db.AddInParameter(cmd, "Requester_Account", header.Requester_Account);
                db.AddInParameter(cmd, "Requester_Email", header.Requester_Email);
                db.AddInParameter(cmd, "Category", header.Category);
                db.AddInParameter(cmd, "Document_Date", Convert.ToDateTime(header.Document_Date));
                db.AddInParameter(cmd, "Vendor", header.Vendor);
                db.AddInParameter(cmd, "Vendor_Invoice_No", header.Vendor_Invoice_No);
                db.AddInParameter(cmd, "Assignment", header.Assignment);
                db.AddInParameter(cmd, "Claim_Type", header.Claim_Type);
                db.AddInParameter(cmd, "Total_Tax", header.Total_Tax);
                db.AddInParameter(cmd, "Total_VAT", header.Total_VAT);
                db.AddInParameter(cmd, "Total_WHT", header.Total_WHT);
                db.AddInParameter(cmd, "Grand_Total", header.Grand_Total);
                db.AddInParameter(cmd, "Requester_Name", header.Requester_Name);
                db.AddInParameter(cmd, "Business_Area", header.Business_Area);
                db.AddInParameter(cmd, "Cost_Center", header.Cost_Center);
                db.AddInParameter(cmd, "Requester_Business_Area", header.Requester_Business_Area);
                db.AddInParameter(cmd, "Vendor_Code", header.Vendor_Code);
                db.AddInParameter(cmd, "Vendor_Name", header.Vendor_Name);
                db.AddInParameter(cmd, "Recon_Account", header.Recon_Account);
                db.AddInParameter(cmd, "Currency", header.Currency);
                SqlParameter outId = new SqlParameter("@OutID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outId);
                cmd.ExecuteNonQuery();
                return (int)outId.Value;
            }
        }

        private static void InsertDetails(SqlConnection conn, SqlTransaction trans, List<AffiliateClaimDetail> details, int headerId)
        {
            using (SqlCommand cmd = new SqlCommand("[usp_AffiliateClaimDetailSave]", conn, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p = cmd.Parameters.AddWithValue("@Details", InsertDetailParameter(details, headerId));
                p.SqlDbType = SqlDbType.Structured;
                p.TypeName = "AffiliateClaimDetailType";
                cmd.ExecuteNonQuery();
            }
        }

        private static DataTable InsertDetailParameter(List<AffiliateClaimDetail> details, int headerId)
        {
            DataTable dTable = new DataTable();
            dTable.Columns.Add("Header_ID", typeof(int));
            dTable.Columns.Add("Customer_Type", typeof(string));
            dTable.Columns.Add("Customer_No", typeof(string));
            dTable.Columns.Add("Tax_Base", typeof(decimal));
            dTable.Columns.Add("VAT", typeof(string));
            dTable.Columns.Add("GL", typeof(string));
            dTable.Columns.Add("VAT_Amount", typeof(decimal));
            dTable.Columns.Add("Tax_Invoice_No", typeof(string));
            dTable.Columns.Add("Description", typeof(string));
            dTable.Columns.Add("WHT_Description", typeof(string));
            dTable.Columns.Add("WHT_Amount", typeof(decimal));
            dTable.Columns.Add("Total_Amount", typeof(decimal));
            foreach (var d in details)
            {
                dTable.Rows.Add(headerId, d.Customer_Name, d.Customer_No,
                    d.Tax_Base, d.Tax_Code, "", d.VAT_Amount, d.Tax_Invoice_Number,
                    d.Texting, d.WHT_Type, d.WHT_Amount, d.Total_Amount);

            }
            return dTable;
        }

        private void InsertAttachments(SqlConnection conn, SqlTransaction trans, List<AffiliateClaimAttachment> attachments, int headerId, int itemId)
        {
            DataTable dTable = new DataTable();
            dTable.Columns.Add("Header_ID", typeof(int));
            dTable.Columns.Add("Doc_Type", typeof(string));
            dTable.Columns.Add("Is_Mandatory", typeof(int));
            dTable.Columns.Add("Attachment_Url", typeof(string));
            dTable.Columns.Add("Attachment_Name", typeof(string));

            foreach (var att in attachments.Where(att => !string.IsNullOrEmpty(att.Attachment_Name)))
            {
                string attachment_url = $"/Lists/Affiliate Fully Claim/Attachments/{itemId}/{att.Attachment_Name}";
                dTable.Rows.Add(headerId, att.Doc_Type, att.Is_Mandatory, attachment_url, att.Attachment_Name);
            }

            using (SqlCommand cmd = new SqlCommand("usp_AffiliateClaimSaveAttachment", conn, trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p = cmd.Parameters.AddWithValue("@Attachments", dTable);
                p.SqlDbType = SqlDbType.Structured;
                p.TypeName = "AffiliateClaimAttachmentType";
                cmd.ExecuteNonQuery();
            }
        }

        public int Save(AffiliateClaimHeaderModel header, List<AffiliateClaimDetail> details, List<AffiliateClaimAttachment> attachments)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    int Header_ID = InsertHeader(conn, trans, header);
                    InsertDetails(conn, trans, details, Header_ID);
                    InsertAttachments(conn, trans, attachments, Header_ID, header.Item_ID);
                    trans.Commit();
                    return Header_ID;
                    //if (header.Approval_Status == 5)
                    //{
                    //    TriggerNAC(MODULE_CODE, header.Item_ID, header.ID, MODULE_NAME);
                    //}
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

    }
}
