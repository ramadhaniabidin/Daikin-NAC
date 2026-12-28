using Daikin.BusinessLogics.Apps.Batch.Controller;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Daikin.BusinessLogics.Apps.BusinessPartner.Controller
{
    public class BPBatchController
    {
        private const string SEC_GENERAL = "BPGENERAL";
        private const string SEC_VF = "FLVN00_FINANCE";
        private const string SEC_VP = "FLVN00_PURCHASING";
        private const string SEC_CF = "FLCU00_FINANCE";
        private const string SEC_CS = "FLCU00_SALES";
        private const string SINGLE_ROW_KEY = "-";

        private readonly BatchController _batch = new BatchController();

        public void GenerateBPFiles(int itemId, string sapFolderID, string sentBy = null)
        {
            var data = LoadBPData(itemId);

            if (string.IsNullOrEmpty(data.FormNo))
                throw new Exception("FormNo not found for itemId: " + itemId);

            var sentRows = LoadHistory(data.HeaderID);

            var generalContent = BuildBPGeneral(data, sentRows);
            WriteFile(sapFolderID, data.FormNo, SEC_GENERAL, generalContent);

            var banks = (data.Banks != null && data.Banks.Count > 0)
                ? data.Banks
                : new List<BPBankRow> { new BPBankRow() };

            foreach (var bank in banks)
            {
                string seqKey = bank.SequenceNo > 0 ? bank.SequenceNo.ToString() : "1";
                SaveHistory(data.HeaderID, SEC_GENERAL, "BANK_" + seqKey, sentBy);
            }
            SaveHistory(data.HeaderID, SEC_GENERAL, "INFO", sentBy);
            SaveHistory(data.HeaderID, SEC_GENERAL, "ADDRESS", sentBy);
            SaveHistory(data.HeaderID, SEC_GENERAL, "TAX", sentBy);

            if (data.VendorFinance != null)
            {
                var vfContent = BuildVendorFinance(data, sentRows);
                WriteFile(sapFolderID, data.FormNo, SEC_VF, vfContent);
                SaveHistory(data.HeaderID, SEC_VF, SINGLE_ROW_KEY, sentBy);
            }

            if (data.VendorPurchasing != null)
            {
                var vpContent = BuildVendorPurchasing(data, sentRows);
                WriteFile(sapFolderID, data.FormNo, SEC_VP, vpContent);
                SaveHistory(data.HeaderID, SEC_VP, SINGLE_ROW_KEY, sentBy);
            }

            if (data.CustomerFinance != null)
            {
                var cfContent = BuildCustomerFinance(data, sentRows);
                WriteFile(sapFolderID, data.FormNo, SEC_CF, cfContent);
                SaveHistory(data.HeaderID, SEC_CF, SINGLE_ROW_KEY, sentBy);
            }

            if (data.CustomerSales != null && data.CustomerSales.Count > 0)
            {
                var csContent = BuildCustomerSales(data, sentRows, sentBy);
                WriteFile(sapFolderID, data.FormNo, SEC_CS, csContent);
            }
        }

        private void WriteFile(string sapFolderID, string formNo, string section, string content)
        {
            string dateSuffix = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = SafeFormNo(formNo) + "_" + section + "_" + dateSuffix;
            _batch.GenerateTxtFile(content, sapFolderID, fileName);
        }

        private string BuildBPGeneral(BPDataModel data, HashSet<string> sentRows)
        {
            var sb = new StringBuilder();

            string infoInd = GetChangeInd(sentRows, SEC_GENERAL, "INFO");
            string addressInd = GetChangeInd(sentRows, SEC_GENERAL, "ADDRESS");
            string taxInd = GetChangeInd(sentRows, SEC_GENERAL, "TAX");

            var banks = (data.Banks != null && data.Banks.Count > 0)
                ? data.Banks
                : new List<BPBankRow> { new BPBankRow() };

            foreach (var bank in banks)
            {
                string seqKey = bank.SequenceNo > 0 ? bank.SequenceNo.ToString() : "1";
                string bankInd = GetChangeInd(sentRows, SEC_GENERAL, "BANK_" + seqKey);

                sb.AppendLine(Row(
                    data.FormNo, data.BPCode, data.BPGrouping, data.BPType, data.Title,
                    data.FirstName, data.LastName, data.Name1, data.Name2,
                    data.Name3, data.Name4, data.SearchTerm1, data.SearchTerm2,
                    infoInd,
                    data.Street1, data.Street4, data.Street5, data.City,
                    data.PostalCode, data.Country, data.Region,
                    data.Telephone, data.MobilePhone, data.Email,
                    addressInd,
                    data.TransportZone,
                    bank.BankCountry, bank.BankKey, bank.BankAccountNo,
                    bank.AccountHolder, bank.PartnerBankType,
                    bankInd,
                    data.TaxCategory, data.TaxNumber,
                    taxInd
                ));
            }

            return sb.ToString();
        }

        private string BuildVendorFinance(BPDataModel data, HashSet<string> sentRows)
        {
            var vf = data.VendorFinance;
            string changeInd = GetChangeInd(sentRows, SEC_VF, SINGLE_ROW_KEY);

            var sb = new StringBuilder();
            sb.AppendLine(Row(
                vf.CompanyCode, vf.ReconAccount, vf.TermOfPayment,
                vf.PaymentMethod, vf.CorporateGroup, changeInd));

            return sb.ToString();
        }

        private string BuildVendorPurchasing(BPDataModel data, HashSet<string> sentRows)
        {
            var vp = data.VendorPurchasing;
            string changeInd = GetChangeInd(sentRows, SEC_VP, SINGLE_ROW_KEY);

            var sb = new StringBuilder();
            sb.AppendLine(Row(
                vp.PurchasingOrg, vp.TermOfPayment, vp.Currency,
                vp.CorporateGroup, changeInd));

            return sb.ToString();
        }

        private string BuildCustomerFinance(BPDataModel data, HashSet<string> sentRows)
        {
            var cf = data.CustomerFinance;
            string changeInd = GetChangeInd(sentRows, SEC_CF, SINGLE_ROW_KEY);

            var sb = new StringBuilder();
            sb.AppendLine(Row(
                cf.CompanyCode, cf.ReconAccount, cf.TermOfPayment,
                cf.PaymentMethod, cf.BankStatement, cf.CustomerClassification,
                changeInd));

            return sb.ToString();
        }

        private string BuildCustomerSales(BPDataModel data, HashSet<string> sentRows, string sentBy)
        {
            var sb = new StringBuilder();

            foreach (var s in data.CustomerSales)
            {
                string rowKey = s.DistributionChannel + "_" + s.Division;
                string changeInd = GetChangeInd(sentRows, SEC_CS, rowKey);

                sb.AppendLine(Row(
                    s.SalesOrg, s.DistributionChannel, s.Division,
                    s.SalesDistrict, s.SalesOffice, s.PriceGroup,
                    s.CustPricProcedure ?? "01",
                    s.CustomerGroup, s.ShippingCondition, s.Incoterms,
                    s.IncotermsLocation, s.TermOfPayment,
                    s.AccountAssignmentGroup, s.TaxClassification,
                    s.Currency, changeInd));

                SaveHistory(data.HeaderID, SEC_CS, rowKey, sentBy);
            }

            return sb.ToString();
        }

        private BPDataModel LoadBPData(int itemId)
        {
            var model = new BPDataModel();

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_BP_GetByItemId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Item_ID", itemId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.HeaderID = ToInt(reader, "ID");
                        model.FormNo = S(reader, "Form_No");
                        model.BPCode = S(reader, "BP_Number");
                        model.BPGrouping = S(reader, "BP_Grouping");
                        model.BPType = S(reader, "BP_Type");
                        model.Title = S(reader, "Honorific");
                        model.FirstName = S(reader, "First_Name");
                        model.LastName = S(reader, "Last_Name");
                        model.Name1 = S(reader, "BP_Name1");
                        model.Name2 = S(reader, "BP_Name2");
                        model.Name3 = S(reader, "BP_Name3");
                        model.Name4 = S(reader, "BP_Name4");
                        model.SearchTerm1 = S(reader, "Search_Term");
                        model.SearchTerm2 = S(reader, "Search_Term2");
                        model.Street1 = S(reader, "Address");
                        model.Street4 = S(reader, "Street4");
                        model.Street5 = S(reader, "Street5");
                        model.City = S(reader, "City");
                        model.PostalCode = S(reader, "Postal_Code");
                        model.Country = S(reader, "Country");
                        model.Region = S(reader, "Region");
                        model.Telephone = S(reader, "Telephone");
                        model.MobilePhone = S(reader, "Mobile_Phone");
                        model.TransportZone = S(reader, "Transportation_Zone");
                        model.Email = S(reader, "Email");
                        model.TaxCategory = S(reader, "Tax_Number_Category");
                        model.TaxNumber = S(reader, "Tax_Number");
                    }

                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            model.Banks.Add(new BPBankRow
                            {
                                BankCountry = S(reader, "Bank_Country"),
                                BankKey = S(reader, "Bank_Key"),
                                BankAccountNo = S(reader, "Bank_Account_No"),
                                AccountHolder = S(reader, "Bank_Account_Name"),
                                PartnerBankType = S(reader, "Partner_Bank"),
                                SequenceNo = ToInt(reader, "Sequence_No")
                            });
                        }
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        model.VendorFinance = new BPVendorFinanceRow
                        {
                            CompanyCode = S(reader, "Company_Code"),
                            ReconAccount = S(reader, "Recon_Account"),
                            TermOfPayment = S(reader, "Term_Of_Payment"),
                            PaymentMethod = S(reader, "Payment_Method"),
                            CorporateGroup = S(reader, "Vendor_Corp_Group")
                        };
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        model.VendorPurchasing = new BPVendorPurchasingRow
                        {
                            PurchasingOrg = S(reader, "Purchasing_Org"),
                            TermOfPayment = S(reader, "Term_Of_Payment"),
                            Currency = S(reader, "Currency"),
                            CorporateGroup = S(reader, "Vendor_Corp_Group")
                        };
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        model.CustomerFinance = new BPCustomerFinanceRow
                        {
                            CompanyCode = S(reader, "Company_Code"),
                            ReconAccount = S(reader, "Recon_Account"),
                            TermOfPayment = S(reader, "Term_Of_Payment"),
                            PaymentMethod = S(reader, "Payment_Method"),
                            BankStatement = S(reader, "Bank_Statement"),
                            CustomerClassification = S(reader, "Customer_Classification")
                        };
                    }

                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            model.CustomerSales.Add(new BPCustomerSalesRow
                            {
                                SalesOrg = S(reader, "Sales_Org"),
                                DistributionChannel = S(reader, "Dist_Channel"),
                                Division = S(reader, "Division"),
                                SalesDistrict = S(reader, "Sales_District"),
                                SalesOffice = S(reader, "Sales_Office"),
                                PriceGroup = S(reader, "Price_Group"),
                                CustPricProcedure = S(reader, "Pricing_Procedure"),
                                CustomerGroup = S(reader, "Customer_Group"),
                                ShippingCondition = S(reader, "Shipping_Condition"),
                                Incoterms = S(reader, "Incoterms"),
                                IncotermsLocation = S(reader, "Incoterms_Location"),
                                TermOfPayment = S(reader, "Term_Of_Payment"),
                                AccountAssignmentGroup = S(reader, "Account_Assignment_Group"),
                                TaxClassification = S(reader, "Tax_Classification"),
                                Currency = S(reader, "Currency")
                            });
                        }
                    }
                }
            }

            return model;
        }

        private HashSet<string> LoadHistory(int headerId)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_BPBatchHistory_GetByHeaderID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Header_ID", headerId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string section = S(reader, "Section");
                        string rowKey = S(reader, "Row_Key");
                        set.Add(section + "|" + rowKey);
                    }
                }
            }

            return set;
        }

        private void SaveHistory(int headerId, string section, string rowKey, string sentBy)
        {
            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_BPBatchHistory_Save", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Header_ID", headerId);
                cmd.Parameters.AddWithValue("@Section", section);
                cmd.Parameters.AddWithValue("@Row_Key", rowKey ?? SINGLE_ROW_KEY);
                cmd.Parameters.AddWithValue("@Sent_By", (object)sentBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private string GetChangeInd(HashSet<string> sentRows, string section, string rowKey)
        {
            string key = section + "|" + (rowKey ?? SINGLE_ROW_KEY);
            return sentRows.Contains(key) ? "U" : "I";
        }

        private string Row(params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == null) values[i] = string.Empty;
                values[i] = values[i]
                    .Replace(";", "")
                    .Replace("\r", "")
                    .Replace("\n", "");
            }
            return string.Join(";", values);
        }

        private string S(IDataRecord r, string col)
        {
            try
            {
                int idx = r.GetOrdinal(col);
                return r.IsDBNull(idx) ? string.Empty : r.GetValue(idx).ToString().Trim();
            }
            catch { return string.Empty; }
        }

        private int ToInt(IDataRecord r, string col)
        {
            try
            {
                int idx = r.GetOrdinal(col);
                return r.IsDBNull(idx) ? 0 : Convert.ToInt32(r.GetValue(idx));
            }
            catch { return 0; }
        }

        private string SafeFormNo(string formNo)
        {
            return (formNo ?? "UNKNOWN")
                .Replace("/", "-").Replace("\\", "-")
                .Replace(":", "-").Replace("*", "")
                .Replace("?", "").Replace("\"", "")
                .Replace("<", "").Replace(">", "")
                .Replace("|", "").Trim();
        }
    }

    internal class BPDataModel
    {
        public int HeaderID { get; set; }
        public string FormNo { get; set; }
        public string BPCode { get; set; }
        public string BPGrouping { get; set; }
        public string BPType { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public string Name3 { get; set; }
        public string Name4 { get; set; }
        public string SearchTerm1 { get; set; }
        public string SearchTerm2 { get; set; }
        public string Street1 { get; set; }
        public string Street4 { get; set; }
        public string Street5 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }
        public string Telephone { get; set; }
        public string MobilePhone { get; set; }
        public string TransportZone { get; set; }
        public string Email { get; set; }
        public string TaxCategory { get; set; }
        public string TaxNumber { get; set; }

        public List<BPBankRow> Banks { get; set; } = new List<BPBankRow>();
        public BPVendorFinanceRow VendorFinance { get; set; }
        public BPVendorPurchasingRow VendorPurchasing { get; set; }
        public BPCustomerFinanceRow CustomerFinance { get; set; }
        public List<BPCustomerSalesRow> CustomerSales { get; set; } = new List<BPCustomerSalesRow>();
    }

    internal class BPBankRow
    {
        public string BankCountry { get; set; }
        public string BankKey { get; set; }
        public string BankAccountNo { get; set; }
        public string AccountHolder { get; set; }
        public string PartnerBankType { get; set; }
        public int SequenceNo { get; set; }
    }

    internal class BPVendorFinanceRow
    {
        public string CompanyCode { get; set; }
        public string ReconAccount { get; set; }
        public string TermOfPayment { get; set; }
        public string PaymentMethod { get; set; }
        public string CorporateGroup { get; set; }
    }

    internal class BPVendorPurchasingRow
    {
        public string PurchasingOrg { get; set; }
        public string TermOfPayment { get; set; }
        public string Currency { get; set; }
        public string CorporateGroup { get; set; }
    }

    internal class BPCustomerFinanceRow
    {
        public string CompanyCode { get; set; }
        public string ReconAccount { get; set; }
        public string TermOfPayment { get; set; }
        public string PaymentMethod { get; set; }
        public string BankStatement { get; set; }
        public string CustomerClassification { get; set; }
    }

    internal class BPCustomerSalesRow
    {
        public string SalesOrg { get; set; }
        public string DistributionChannel { get; set; }
        public string Division { get; set; }
        public string SalesDistrict { get; set; }
        public string SalesOffice { get; set; }
        public string PriceGroup { get; set; }
        public string CustPricProcedure { get; set; }
        public string CustomerGroup { get; set; }
        public string ShippingCondition { get; set; }
        public string Incoterms { get; set; }
        public string IncotermsLocation { get; set; }
        public string TermOfPayment { get; set; }
        public string AccountAssignmentGroup { get; set; }
        public string TaxClassification { get; set; }
        public string Currency { get; set; }
    }
}
