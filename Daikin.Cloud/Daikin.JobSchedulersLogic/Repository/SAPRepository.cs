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
    public class SAPRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        #region Index SAP Feedback Release
        private const int R_IDX_NintexNo = 0;
        private const int R_IDX_PONo = 1;
        private const int R_IDX_ReleaseCode = 2;
        private const int R_IDX_Status = 3;
        #endregion

        #region Index SAP PO GR
        private readonly int GR_IDX_PurchasingDoc = 0;
        private readonly int GR_IDX_NintexNo = 1;
        private readonly int GR_IDX_ItemCode = 2;
        private readonly int GR_IDX_MovementType = 3;
        private readonly int GR_IDX_PostingDate = 4;
        private readonly int GR_IDX_Qty = 5;
        private readonly int GR_IDX_Amount = 6;
        private readonly int GR_IDX_Currency = 7;
        private readonly int GR_IDX_AmountInLC = 8;
        private readonly int GR_IDX_LocalCurrency = 9;
        private readonly int GR_IDX_Reference = 10;
        private readonly int GR_IDX_EntryDate = 11;
        private readonly int GR_IDX_Material = 12;
        private readonly int GR_IDX_PlantCode = 13;
        #endregion

        #region Index SAP Feedback MIRO
        private readonly int M_IDX_NintexNo = 0;
        private readonly int M_IDX_Status = 1;
        private readonly int M_IDX_MIRONo = 2;
        private readonly int M_IDX_MIROYear = 3;
        private readonly int M_IDX_DocumentNo = 4;
        private readonly int M_IDX_DocumentYear = 5;
        private readonly int M_IDX_MIRODate = 6;
        private readonly int M_IDX_DueDate = 8;
        private readonly int M_IDX_DocumentSAPDate = 7;
        #endregion

        #region Index SAP Feedback PO Create
        public int POC_IDX_NintexNo = 0;
        public int POC_IDX_DocumentNo = 1;
        public int POC_IDX_DateProcess = 2;
        public int POC_IDX_Status = 3;
        #endregion

        #region Index SAP PO Vendor Data
        public int PVD_IDX_Vendor = 0;
        public int PVD_IDX_Title = 1;
        public int PVD_IDX_VendorName = 2;
        public int PVD_IDX_VendorPIC = 3;
        public int PVD_IDX_PaymentTerms = 4;
        #endregion

        #region Index SAP PO Vendor Bank Data
        public int PVB_IDX_Vendor = 0;
        public int PVB_IDX_BankKey = 1;
        public int PVB_IDX_BankAccount = 2;
        public int PVB_IDX_PartnerBankId = 3;
        public int PVB_IDX_AccountHolder = 4;
        #endregion

        #region Index SAP PO Data Header
        public int PH_IDX_PurchasingDoc = 0;
        public int PH_IDX_Nintex_No = 1;
        public int PH_IDX_CompanyCode = 2;
        public int PH_IDX_PurchasingDocType = 3;
        public int PH_IDX_CreatedDate = 4;
        public int PH_IDX_Vendor = 5;
        public int PH_IDX_DocumentDate = 6;
        public int PH_IDX_ReleaseGroup = 7;
        public int PH_IDX_ReleaseStrategy = 8;
        public int PH_IDX_TotalVal = 9;
        public int PH_IDX_Currency = 10;
        public int PH_IDX_ExchRate = 11;
        #endregion

        public SAPRepository(DatabaseManager _db)
        {
            db = _db;
            connString = db.GetSQLConnectionString();
        }

        public SaveFeedbackReleaseResult SaveFeedbackRelease(string[] data, SqlConnection Conn)
        {
            var result = new SaveFeedbackReleaseResult { ItemID = 0, Processed = 0 };
            using (var cmd = new SqlCommand("usp_SAPFeedbackPORelease_Save_New", Conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Nintex_No", data[R_IDX_NintexNo]);
                db.AddInParameter(cmd, "PO_No", data[R_IDX_PONo]);
                db.AddInParameter(cmd, "Release_Code", data[R_IDX_ReleaseCode]);
                db.AddInParameter(cmd, "Status", data[R_IDX_Status]);
                using (var _reader = cmd.ExecuteReader())
                {
                    while (_reader.Read())
                    {
                        result.ItemID = _reader.IsDBNull(_reader.GetOrdinal("Item_ID")) ? 0 : Convert.ToInt32(_reader["Item_ID"]);
                        result.Processed = _reader.IsDBNull(_reader.GetOrdinal("Processed")) ? 0 : Convert.ToInt32(_reader["Processed"]);
                    }
                }
            }
            return result;
        }

        public void SavePOGR(string[] data, SqlConnection _conn)
        {
            using (var cmd = new SqlCommand("usp_SAPNonCommercialPODataGR_Save", _conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Purchasing_Document", data[GR_IDX_PurchasingDoc]);
                db.AddInParameter(cmd, "Nintex_No", data[GR_IDX_NintexNo]);
                db.AddInParameter(cmd, "Item_Code", data[GR_IDX_ItemCode]);
                db.AddInParameter(cmd, "Movement_Type", data[GR_IDX_MovementType]);
                db.AddInParameter(cmd, "Posting_Date", data[GR_IDX_PostingDate]);
                db.AddInParameter(cmd, "Qty", data[GR_IDX_Qty]);
                db.AddInParameter(cmd, "Amount", data[GR_IDX_Amount].Replace(",", ""));
                db.AddInParameter(cmd, "Currency", data[GR_IDX_Currency]);
                db.AddInParameter(cmd, "Amount_In_LC", data[GR_IDX_AmountInLC].Replace(",", ""));
                db.AddInParameter(cmd, "Local_Currency", data[GR_IDX_LocalCurrency]);
                db.AddInParameter(cmd, "Reference", data[GR_IDX_Reference]);
                db.AddInParameter(cmd, "Entry_Date", data[GR_IDX_EntryDate]);
                db.AddInParameter(cmd, "Material", data[GR_IDX_Material]);
                db.AddInParameter(cmd, "Plant_Code", data[GR_IDX_PlantCode]);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveFeedbackMIRO(string[] data, SqlConnection _conn)
        {
            using (var cmd = new SqlCommand("usp_SAPFeedbackMIRONonCommercial_Save", _conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Nintex_No", data[M_IDX_NintexNo]);
                db.AddInParameter(cmd, "MIRO_No", data[M_IDX_MIRONo]);
                db.AddInParameter(cmd, "MIRO_Year", data[M_IDX_MIROYear]);
                db.AddInParameter(cmd, "Status", data[M_IDX_Status]);
                db.AddInParameter(cmd, "Document_No", data[M_IDX_DocumentNo]);
                db.AddInParameter(cmd, "Document_Year", data[M_IDX_DocumentYear]);
                db.AddInParameter(cmd, "MIRO_Date", data[M_IDX_MIRODate]);
                db.AddInParameter(cmd, "Due_Date", Utility.GetValueFromArray(data, M_IDX_DueDate));
                db.AddInParameter(cmd, "Document_SAP_Date", Utility.GetValueFromArray(data, M_IDX_DocumentSAPDate));
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveFeedbackPOCreate(string[] data)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SAPFeedbackPONOnCommercialCreate_Save", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Nintex_No", data[POC_IDX_NintexNo]);
                db.AddInParameter(cmd, "Document_No", data[POC_IDX_DocumentNo]);
                db.AddInParameter(cmd, "Date_Process", data[POC_IDX_DateProcess]);
                db.AddInParameter(cmd, "Status", data[POC_IDX_Status]);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveSAPVendorData(string[] data, int folderId)
        {
            string query = folderId == 5 ? "usp_SAPNonCommercialVendorData_Save" : "usp_SAPCommercialVendorData_Save";
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(query, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Vendor_Code", data[PVD_IDX_Vendor]);
                db.AddInParameter(cmd, "Title", data[PVD_IDX_Title]);
                db.AddInParameter(cmd, "Vendor_Name", data[PVD_IDX_VendorName]);
                db.AddInParameter(cmd, "Vendor_PIC", data[PVD_IDX_VendorPIC]);
                db.AddInParameter(cmd, "Vendor_PaymentTerms", data[PVD_IDX_PaymentTerms]);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveSAPVendorBankData(string[] data, int folderId)
        {
            string query = folderId == 5 ? "usp_SAPNonCommercialVendorBankData_Save" : "usp_SAPCommercialVendorBankData_Save";
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand(query, con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Vendor_Code", data[PVB_IDX_Vendor].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Bank_Key", data[PVB_IDX_BankKey].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Bank_Account", data[PVB_IDX_BankAccount].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Partner_Bank_ID", data[PVB_IDX_PartnerBankId].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Account_Holder", data[PVB_IDX_AccountHolder].TrimStart().TrimEnd());
                cmd.ExecuteNonQuery();
            }
        }

        public SaveSapHeaderModel SaveSAPPODataHeader(string[] data, string Purch_Docs)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_SAPNonCommercialPODataHeader_Save", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Purchasing_Document", data[PH_IDX_PurchasingDoc].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Nintex_No", data[PH_IDX_Nintex_No].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Company_Code", data[PH_IDX_CompanyCode].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Purchasing_Document_Type", data[PH_IDX_PurchasingDocType].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Created_Date", data[PH_IDX_CreatedDate].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Vendor", data[PH_IDX_Vendor].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Document_Date", data[PH_IDX_DocumentDate].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Release_Group", data[PH_IDX_ReleaseGroup].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Release_Strategy", data[PH_IDX_ReleaseStrategy].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Total_Val_Upon_Release", data[PH_IDX_TotalVal].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Currency", data[PH_IDX_Currency].TrimStart().TrimEnd());
                db.AddInParameter(cmd, "Exchange_Rate", data[PH_IDX_ExchRate].TrimStart().TrimEnd());
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<SaveSapHeaderModel>(reader);
                    return list.Count >= 1 ? list[0] : new SaveSapHeaderModel();
                }
            }
        }
    }
}
