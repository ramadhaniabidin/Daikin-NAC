using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Daikin.BusinessLogics.Apps.BusinessPartner.Controller;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class BusinessPartners : WebService
    {
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private readonly SharePointManager sp = new SharePointManager();
        private readonly CommonLogic func = new CommonLogic();

        private const string AD_DEPT_KEY = "department";
        private const string AD_BRANCH_KEY = "physicaldeliveryofficename";

        // =========================
        // GET LOOKUP
        // =========================
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetLookup(string type)
        {
            try
            {
                if (string.IsNullOrEmpty(type))
                    return new { error = "type is required" };

                string tableName = GetTableName(type);
                if (string.IsNullOrEmpty(tableName))
                    return new { error = "invalid type" };

                LookupMeta meta = GetLookupMeta(type);

                if (type == "RecontAccount" || type == "BPGrouping" || type == "Region" || type == "VendorReconAccount")
                {
                    return BindingMasterDatabaseConcat(
                        tableName,
                        meta.CodeColumn,
                        meta.DisplayColumn,
                        meta.DisplayColumn2
                    );
                }

                if (type == "Bank")
                {
                    return BindingBankDatabase(tableName);
                }

                if (type == "BankCountry")
                {
                    return BindingMasterDatabaseConcat(
                        tableName,
                        "Country_Code",
                        "Country_Code",
                        "Country_Name"
                    );
                }

                // Types that display as Code - Description
                if (type == "TermOfPayments" || type == "VendorTermOfPayments" ||
                    type == "ShippingCondition" || type == "SalesDistrict" || type == "SalesGroup" ||
                    type == "PaymentMethod" || type == "BankStatement" ||
                    type == "CustomerClassification" || type == "CustomerGroup" ||
                    type == "TaxClassification" || type == "AccountAssignment" || type == "SalesOffice")
                {
                    return BindingMasterDatabaseConcat(
                        tableName,
                        meta.CodeColumn,
                        meta.DisplayColumn,
                        meta.DisplayColumn2
                    );
                }

                var data = BindingMasterDatabase(
                    tableName,
                    meta.CodeColumn,
                    meta.DisplayColumn,
                    ""
                );

                var result = new List<object>();
                foreach (var x in data)
                {
                    result.Add(new { value = x.Code, display = x.Name });
                }

                return result;
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        // =========================
        // =========================
        // GET PARTNER BANKS BY COUNTRY
        // =========================
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetPartnerBanks(string countryCode)
        {
            try
            {
                if (string.IsNullOrEmpty(countryCode))
                    return new List<object>();

                var list = new List<object>();

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "SELECT Code, Description FROM dbo.BPMasterPartnerBank " +
                    "WHERE Country_Code = @CountryCode ORDER BY Code", conn))
                {
                    cmd.Parameters.AddWithValue("@CountryCode", countryCode.Trim());
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string code = reader["Code"].ToString();
                            string desc = reader["Description"].ToString();
                            list.Add(new
                            {
                                value = code,
                                display = code + " - " + desc
                            });
                        }
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        // =========================
        // SAVE BP
        // =========================
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object SaveBP(object model)
        {
            try
            {
                if (model == null)
                    return new { error = "Invalid payload" };

                var json = serializer.Serialize(model);
                var obj = serializer.Deserialize<Dictionary<string, object>>(json)
                        ?? new Dictionary<string, object>();

                if (obj.ContainsKey("model") && obj["model"] is Dictionary<string, object>)
                    obj = (Dictionary<string, object>)obj["model"];

                Func<Dictionary<string, object>, string, object> get = (d, k) =>
                    (d != null && d.ContainsKey(k) && d[k] != null) ? d[k] : (object)DBNull.Value;

                Func<Dictionary<string, object>, string[], object> getAny = (d, keys) =>
                {
                    if (d == null) return DBNull.Value;
                    foreach (var k in keys)
                        if (d.ContainsKey(k) && d[k] != null) return d[k];
                    return DBNull.Value;
                };

                Func<object, Dictionary<string, object>> asDict = o => o as Dictionary<string, object>;

                Func<Dictionary<string, object>, string, bool> getBool = (d, k) =>
                {
                    if (d == null || !d.ContainsKey(k) || d[k] == null) return false;
                    try { return Convert.ToBoolean(d[k]); } catch { return false; }
                };

                var header = obj.ContainsKey("Header") ? asDict(obj["Header"]) : new Dictionary<string, object>();
                var role = obj.ContainsKey("Role") ? asDict(obj["Role"]) : new Dictionary<string, object>();
                var banks = obj.ContainsKey("Banks") ? obj["Banks"] : null;

                var vendorFinance = obj.ContainsKey("VendorFinance") ? obj["VendorFinance"] : null;
                var vendorPurchasing = obj.ContainsKey("VendorPurchasing") ? obj["VendorPurchasing"] : null;
                var customerFinance = obj.ContainsKey("CustomerFinance") ? obj["CustomerFinance"] : null;
                var salesObj = obj.ContainsKey("Sales") ? obj["Sales"] : null;

                string siteUrl = SPContext.Current.Web.Url;
                string requesterName = sp.GetCurrentLoginFullName(siteUrl);
                string requesterEmail = sp.GetCurrentLoginEmail(siteUrl);
                string requesterLogin = sp.GetCurrentUserLogin(siteUrl, true);

                string department = null;
                string branch = null;

                if (!string.IsNullOrEmpty(requesterEmail))
                {
                    var adAttr = func.GetAllAdAttributesByEmail(requesterEmail);
                    if (adAttr != null)
                    {
                        if (adAttr.ContainsKey(AD_DEPT_KEY))
                            department = adAttr[AD_DEPT_KEY]?.ToString();
                        if (adAttr.ContainsKey(AD_BRANCH_KEY))
                            branch = adAttr[AD_BRANCH_KEY]?.ToString();
                    }
                }

                string extendRole = "";
                if (getBool(role, "Finance")) extendRole += "Finance;";
                if (getBool(role, "Purchasing")) extendRole += "Purchasing;";

                string bankJson = (banks != null) ? serializer.Serialize(banks) : null;
                string vendorFinanceJson = (vendorFinance != null) ? serializer.Serialize(vendorFinance) : null;
                string vendorPurchasingJson = (vendorPurchasing != null) ? serializer.Serialize(vendorPurchasing) : null;
                string customerFinanceJson = (customerFinance != null) ? serializer.Serialize(customerFinance) : null;
                string customerSalesJson = (salesObj != null) ? serializer.Serialize(salesObj) : null;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_Save", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BP_Number", getAny(header, new[] { "BPNumber", "BPCode", "BP_Number" }));
                    cmd.Parameters.AddWithValue("@Company_Code", getAny(header, new[] { "CompanyCode", "Company_Code" }));
                    cmd.Parameters.AddWithValue("@BP_Grouping", getAny(header, new[] { "Grouping", "BP_Grouping" }));
                    cmd.Parameters.AddWithValue("@BP_Type", getAny(header, new[] { "Type", "BPType", "BP_Type" }));
                    cmd.Parameters.AddWithValue("@Honorific", getAny(header, new[] { "Title", "Honorific" }));

                    cmd.Parameters.AddWithValue("@First_Name", getAny(header, new[] { "FirstName", "First_Name" }));
                    cmd.Parameters.AddWithValue("@Last_Name", getAny(header, new[] { "LastName", "Last_Name" }));

                    cmd.Parameters.AddWithValue("@BP_Name1", getAny(header, new[] { "Name1", "BP_Name1" }));
                    cmd.Parameters.AddWithValue("@BP_Name2", getAny(header, new[] { "Name2", "BP_Name2" }));
                    cmd.Parameters.AddWithValue("@BP_Name3", getAny(header, new[] { "Name3", "BP_Name3" }));
                    cmd.Parameters.AddWithValue("@BP_Name4", getAny(header, new[] { "Name4", "BP_Name4" }));

                    cmd.Parameters.AddWithValue("@Search_Term", getAny(header, new[] { "SearchTerm", "SearchTerm1", "Search_Term" }));
                    cmd.Parameters.AddWithValue("@Search_Term2", getAny(header, new[] { "SearchTerm2", "Search_Term2" }));

                    cmd.Parameters.AddWithValue("@Country", getAny(header, new[] { "Country" }));
                    cmd.Parameters.AddWithValue("@Region", getAny(header, new[] { "Region" }));
                    cmd.Parameters.AddWithValue("@City", getAny(header, new[] { "City" }));

                    cmd.Parameters.AddWithValue("@Address", getAny(header, new[] { "Street1", "Address" }));
                    cmd.Parameters.AddWithValue("@Street4", getAny(header, new[] { "Street4" }));
                    cmd.Parameters.AddWithValue("@Street5", getAny(header, new[] { "Street5" }));

                    cmd.Parameters.AddWithValue("@Postal_Code", getAny(header, new[] { "PostalCode", "Postal", "Postal_Code" }));

                    cmd.Parameters.AddWithValue("@Telephone", getAny(header, new[] { "Telephone" }));
                    cmd.Parameters.AddWithValue("@Mobile_Phone", getAny(header, new[] { "MobilePhone", "Mobile_Phone" }));

                    cmd.Parameters.AddWithValue("@Transportation_Zone", getAny(header, new[] { "TransportZone", "Transportation_Zone" }));
                    cmd.Parameters.AddWithValue("@Language", getAny(header, new[] { "Language" }));

                    cmd.Parameters.AddWithValue("@Tax_Number_Category", getAny(header, new[] { "TaxCategory", "Tax_Number_Category" }));
                    cmd.Parameters.AddWithValue("@Tax_Number", getAny(header, new[] { "TaxNumber", "Tax_Number" }));

                    cmd.Parameters.AddWithValue("@Email", getAny(header, new[] { "Email" }));
                    cmd.Parameters.AddWithValue("@LastComments", getAny(header, new[] { "LastComments", "Last_Comments" }));

                    cmd.Parameters.AddWithValue("@Is_NonCommercial", getBool(header, "IsNonCommercial"));
                    cmd.Parameters.AddWithValue("@Is_Apps", getBool(header, "IsApps"));
                    cmd.Parameters.AddWithValue("@Is_PPJK", getBool(header, "IsPPJK"));
                    cmd.Parameters.AddWithValue("@Is_UnloadingFee", getBool(header, "IsUnloadingFee"));

                    cmd.Parameters.AddWithValue("@Extend_Role",
                        string.IsNullOrEmpty(extendRole) ? (object)DBNull.Value : extendRole);

                    cmd.Parameters.AddWithValue("@Recon_Account", getAny(role, new[] { "Recon", "Recon_Account" }));
                    cmd.Parameters.AddWithValue("@Payment_Terms", getAny(role, new[] { "PaymentTerms", "Payment_Terms" }));
                    cmd.Parameters.AddWithValue("@Order_Currency", getAny(role, new[] { "Currency", "Order_Currency" }));
                    cmd.Parameters.AddWithValue("@Purchasing_Payment_Terms", getAny(role, new[] { "PaymentTerms", "Purchasing_Payment_Terms" }));

                    cmd.Parameters.AddWithValue("@Requester_Name", (object)requesterName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Requester_Email", (object)requesterEmail ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Full_Name", (object)requesterName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Branch", (object)branch ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Department", (object)department ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Employee_Group", (object)department ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Employee_Subgroup", (object)department ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@BankJson", (object)bankJson ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@VendorFinanceJson", (object)vendorFinanceJson ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@VendorPurchasingJson", (object)vendorPurchasingJson ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CustomerFinanceJson", (object)customerFinanceJson ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CustomerSalesJson", (object)customerSalesJson ?? DBNull.Value);

                    // Tax check applies only when a BP_Number is present (extend of a
                    // partner already in SAP). Brand-new create (no BP_Number) skips it.
                    string bpNumForCheck = System.Convert.ToString(getAny(header, new[] { "BPNumber", "BPCode", "BP_Number" }));
                    bool hasBPNumber = !string.IsNullOrEmpty(bpNumForCheck) && bpNumForCheck.Trim() != "-";
                    cmd.Parameters.AddWithValue("@Action_Type", hasBPNumber ? "extend" : "create");

                    cmd.Parameters.AddWithValue("@Created_By", (object)requesterLogin ?? DBNull.Value);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new
                            {
                                success = true,
                                Header_ID = reader["Header_ID"],
                                Form_No = reader["Form_No"]
                            };
                        }
                    }
                }

                return new { error = "Save failed" };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message, detail = ex.StackTrace };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object UpdateBP(object model)
        {
            try
            {
                if (model == null)
                    return new { error = "Invalid payload" };

                var json = serializer.Serialize(model);
                var obj = serializer.Deserialize<Dictionary<string, object>>(json)
                        ?? new Dictionary<string, object>();

                if (obj.ContainsKey("model") && obj["model"] is Dictionary<string, object>)
                    obj = (Dictionary<string, object>)obj["model"];

                Func<object, Dictionary<string, object>> asDict = o => o as Dictionary<string, object>;
                Func<Dictionary<string, object>, string, bool> getBool = (d, k) =>
                {
                    if (d == null || !d.ContainsKey(k) || d[k] == null) return false;
                    try { return Convert.ToBoolean(d[k]); } catch { return false; }
                };
                Func<object, int> toInt = o =>
                {
                    if (o == null) return 0;
                    try { return Convert.ToInt32(o); } catch { return 0; }
                };
                Action<SqlCommand, string, object> addParam = (cmd, name, value) =>
                {
                    cmd.Parameters.AddWithValue(name, value ?? (object)DBNull.Value);
                };
                Func<Dictionary<string, object>, string, object> getVal = (d, k) =>
                {
                    if (d != null && d.ContainsKey(k) && d[k] != null) return d[k];
                    return DBNull.Value;
                };

                var header = obj.ContainsKey("Header") ? asDict(obj["Header"]) : new Dictionary<string, object>();
                var role = obj.ContainsKey("Role") ? asDict(obj["Role"]) : new Dictionary<string, object>();

                int itemId = obj.ContainsKey("ItemId") ? toInt(obj["ItemId"]) : 0;
                if (itemId <= 0)
                    return new { error = "ItemId is required for update" };

                string extendRole = "";
                if (getBool(role, "Finance")) extendRole += "Finance;";
                if (getBool(role, "Purchasing")) extendRole += "Purchasing;";

                if (string.IsNullOrEmpty(extendRole) && role != null && role.ContainsKey("ExtendRole") && role["ExtendRole"] != null)
                    extendRole = role["ExtendRole"].ToString();

                string bankJson = obj.ContainsKey("Banks") && obj["Banks"] != null ? serializer.Serialize(obj["Banks"]) : null;
                string customerSalesJson = obj.ContainsKey("Sales") && obj["Sales"] != null ? serializer.Serialize(obj["Sales"]) : null;
                string vendorFinanceJson = obj.ContainsKey("VendorFinance") && obj["VendorFinance"] != null ? serializer.Serialize(obj["VendorFinance"]) : null;
                string vendorPurchasingJson = obj.ContainsKey("VendorPurchasing") && obj["VendorPurchasing"] != null ? serializer.Serialize(obj["VendorPurchasing"]) : null;
                string customerFinanceJson = obj.ContainsKey("CustomerFinance") && obj["CustomerFinance"] != null ? serializer.Serialize(obj["CustomerFinance"]) : null;

                string siteUrl = SPContext.Current.Web.Url;
                string modifiedBy = sp.GetCurrentUserLogin(siteUrl, true);

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    addParam(cmd, "@Item_ID", itemId);
                    addParam(cmd, "@Is_Extend", obj.ContainsKey("IsExtend") && Convert.ToBoolean(obj["IsExtend"]) ? 1 : 0);
                    addParam(cmd, "@Company_Code", getVal(header, "CompanyCode"));
                    addParam(cmd, "@BP_Grouping", getVal(header, "Grouping"));
                    addParam(cmd, "@BP_Type", getVal(header, "BPType"));
                    addParam(cmd, "@Honorific", getVal(header, "Title"));

                    addParam(cmd, "@First_Name", getVal(header, "FirstName"));
                    addParam(cmd, "@Last_Name", getVal(header, "LastName"));

                    addParam(cmd, "@BP_Name1", getVal(header, "Name1"));
                    addParam(cmd, "@BP_Name2", getVal(header, "Name2"));
                    addParam(cmd, "@BP_Name3", getVal(header, "Name3"));
                    addParam(cmd, "@BP_Name4", getVal(header, "Name4"));

                    addParam(cmd, "@Search_Term", getVal(header, "SearchTerm1"));
                    addParam(cmd, "@Search_Term2", getVal(header, "SearchTerm2"));

                    addParam(cmd, "@Address", getVal(header, "Street1"));
                    addParam(cmd, "@Street4", getVal(header, "Street4"));
                    addParam(cmd, "@Street5", getVal(header, "Street5"));

                    addParam(cmd, "@City", getVal(header, "City"));
                    addParam(cmd, "@Postal_Code", getVal(header, "PostalCode"));
                    addParam(cmd, "@Country", getVal(header, "Country"));
                    addParam(cmd, "@Region", getVal(header, "Region"));

                    addParam(cmd, "@Telephone", getVal(header, "Telephone"));
                    addParam(cmd, "@Mobile_Phone", getVal(header, "MobilePhone"));

                    addParam(cmd, "@Transportation_Zone", getVal(header, "TransportZone"));
                    addParam(cmd, "@Language", getVal(header, "Language"));

                    addParam(cmd, "@Tax_Number_Category", getVal(header, "TaxCategory"));
                    addParam(cmd, "@Tax_Number", getVal(header, "TaxNumber"));

                    addParam(cmd, "@Email", getVal(header, "Email"));
                    addParam(cmd, "@LastComments", getVal(header, "LastComments"));

                    addParam(cmd, "@Is_NonCommercial", getBool(header, "IsNonCommercial"));
                    addParam(cmd, "@Is_Apps", getBool(header, "IsApps"));
                    addParam(cmd, "@Is_PPJK", getBool(header, "IsPPJK"));
                    addParam(cmd, "@Is_UnloadingFee", getBool(header, "IsUnloadingFee"));

                    addParam(cmd, "@Extend_Role", string.IsNullOrEmpty(extendRole) ? (object)DBNull.Value : extendRole);

                    addParam(cmd, "@BankJson", (object)bankJson ?? DBNull.Value);
                    addParam(cmd, "@CustomerSalesJson", (object)customerSalesJson ?? DBNull.Value);
                    addParam(cmd, "@VendorFinanceJson", (object)vendorFinanceJson ?? DBNull.Value);
                    addParam(cmd, "@VendorPurchasingJson", (object)vendorPurchasingJson ?? DBNull.Value);
                    addParam(cmd, "@CustomerFinanceJson", (object)customerFinanceJson ?? DBNull.Value);

                    addParam(cmd, "@Modified_By", (object)modifiedBy ?? DBNull.Value);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new
                            {
                                success = true,
                                Header_ID = reader["Header_ID"],
                                Form_No = reader["Form_No"]
                            };
                        }
                    }
                }

                return new { error = "Update failed" };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message, detail = ex.StackTrace };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object BP_ApprovalAction(string outcome, int itemId, string comment)
        {
            try
            {
                int headerId = 0;
                string formNo = null;
                string nacGuid = null;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_GetByItemId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Item_ID", itemId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return new CommonResponseModel { Success = false, Message = "BPHeader not found" };
                        }

                        headerId = Convert.ToInt32(reader["ID"]);
                        formNo = reader["Form_No"].ToString();
                        nacGuid = reader["NAC_Guid"]?.ToString();
                    }
                }

                var result = new BPFormController()
                .ApprovalAction("M030", headerId, itemId, formNo, nacGuid, outcome, comment);

                return result ?? new CommonResponseModel { Success = false, Message = "Approval failed (empty result)" };
            }
            catch (Exception ex)
            {
                return new CommonResponseModel { Success = false, Message = ex.Message };
            }
        }

        // =========================
        // GET BP LIST (PAGING)
        // =========================
        private object GetBPListPagingFromDB(int pageNumber, int pageSize, object filtersObj)
        {
            var list = new List<object>();
            int totalCount = 0;
            var js = new JavaScriptSerializer();
            var ds = new DataSet();

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_GetBPList_Paging", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);
                cmd.Parameters.AddWithValue("@FiltersJson",
                    filtersObj != null ? (object)js.Serialize(filtersObj) : DBNull.Value);

                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(ds);
            }

            var dt = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();

            Func<string, bool> hasCol = col => dt.Columns.Contains(col);
            Func<DataRow, string, string> getStr = (r, col) =>
            {
                if (!hasCol(col)) return null;
                var v = r[col];
                return v == DBNull.Value ? null : Convert.ToString(v);
            };
            Func<DataRow, string, object> getObj = (r, col) =>
            {
                if (!hasCol(col)) return null;
                var v = r[col];
                return v == DBNull.Value ? null : v;
            };
            Func<DataRow, string, DateTime?> getDate = (r, col) =>
            {
                if (!hasCol(col)) return null;
                var v = r[col];
                if (v == DBNull.Value) return null;
                return Convert.ToDateTime(v);
            };

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    ID = getObj(row, "ID"),
                    Item_ID = getObj(row, "Item_ID"),
                    Form_No = getStr(row, "Form_No"),
                    BP_Number = getStr(row, "BP_Number"),
                    Company_Code = getStr(row, "Company_Code"),
                    BP_Grouping = getStr(row, "BP_Grouping"),
                    BP_Type = getStr(row, "BP_Type"),
                    First_Name = getStr(row, "First_Name"),
                    Last_Name = getStr(row, "Last_Name"),
                    BP_Name1 = getStr(row, "BP_Name1"),
                    BP_Name2 = getStr(row, "BP_Name2"),
                    Country = getStr(row, "Country"),
                    City = getStr(row, "City"),
                    Email = getStr(row, "Email"),
                    Requester_Name = getStr(row, "Requester_Name"),
                    Requester_Email = getStr(row, "Requester_Email"),
                    DisplayName = getStr(row, "DisplayName"),
                    SubmittedBy = getStr(row, "SubmittedBy"),
                    StatusName = getStr(row, "StatusName"),
                    Approval_Status = getObj(row, "Approval_Status"),
                    Pending_Approver_Name = getStr(row, "Pending_Approver_Name"),
                    Pending_Approver_Role = getStr(row, "Pending_Approver_Role"),
                    Pending_Approver_Email = getStr(row, "Pending_Approver_Email"),
                    Created_Date = getDate(row, "Created_Date"),
                    Created_By = getStr(row, "Created_By")
                });
            }

            if (ds.Tables.Count > 1 &&
                ds.Tables[1].Rows.Count > 0 &&
                ds.Tables[1].Columns.Contains("TotalCount"))
            {
                totalCount = Convert.ToInt32(ds.Tables[1].Rows[0]["TotalCount"]);
            }

            return new { Data = list, Total = totalCount };
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetCurrentUser()
        {
            try
            {
                string siteUrl = SPContext.Current.Web.Url;
                string name = sp.GetCurrentLoginFullName(siteUrl);
                string email = sp.GetCurrentLoginEmail(siteUrl);
                string login = sp.GetCurrentUserLogin(siteUrl, true);

                return new { Success = true, Name = name ?? "", Email = email ?? "", Login = login ?? "" };
            }
            catch (Exception ex)
            {
                return new { Success = false, error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetBPListPaging(object model)
        {
            try
            {
                var js = new JavaScriptSerializer();
                var json = js.Serialize(model);
                var obj = js.Deserialize<Dictionary<string, object>>(json) ?? new Dictionary<string, object>();

                if (obj.ContainsKey("model") && obj["model"] is Dictionary<string, object>)
                    obj = (Dictionary<string, object>)obj["model"];

                int pageNumber = obj.ContainsKey("pageNumber") ? Convert.ToInt32(obj["pageNumber"]) : 1;
                int pageSize = obj.ContainsKey("pageSize") ? Convert.ToInt32(obj["pageSize"]) : 50;
                object filters = obj.ContainsKey("filters") ? obj["filters"] : null;

                return GetBPListPagingFromDB(pageNumber, pageSize, filters);
            }
            catch (Exception ex) { return new { error = ex.Message }; }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetBPByItemId(int itemId)
        {
            try
            {
                var result = new
                {
                    Header = new Dictionary<string, object>(),
                    Role = new Dictionary<string, object>(),
                    Banks = new List<object>(),
                    VendorFinance = new Dictionary<string, object>(),
                    VendorPurchasing = new Dictionary<string, object>(),
                    CustomerFinance = new Dictionary<string, object>(),
                    CustomerSales = new List<object>(),
                    Approval = new Dictionary<string, object>()
                };

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_GetByItemId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Item_ID", itemId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Resultset 1: HEADER
                        if (reader.Read())
                        {
                            result.Header["HeaderID"] = reader["ID"];
                            result.Header["ItemId"] = reader["Item_ID"];
                            result.Header["FormNo"] = reader["Form_No"];

                            result.Header["BPCode"] = reader["BP_Number"];
                            result.Header["CompanyCode"] = reader["Company_Code"];
                            result.Header["Grouping"] = reader["BP_Grouping"];
                            result.Header["BPType"] = reader["BP_Type"];
                            result.Header["Title"] = reader["Honorific"];

                            result.Header["FirstName"] = reader["First_Name"];
                            result.Header["LastName"] = reader["Last_Name"];
                            result.Header["Name1"] = reader["BP_Name1"];
                            result.Header["Name2"] = reader["BP_Name2"];
                            result.Header["Name3"] = reader["BP_Name3"];
                            result.Header["Name4"] = reader["BP_Name4"];

                            result.Header["SearchTerm1"] = reader["Search_Term"];
                            result.Header["SearchTerm2"] = reader["Search_Term2"];

                            result.Header["Street1"] = reader["Address"];
                            result.Header["Street4"] = reader["Street4"];
                            result.Header["Street5"] = reader["Street5"];
                            result.Header["City"] = reader["City"];
                            result.Header["PostalCode"] = reader["Postal_Code"];
                            result.Header["Country"] = reader["Country"];
                            result.Header["Region"] = HasColumn(reader, "Region") ? reader["Region"] : null;
                            result.Header["Telephone"] = reader["Telephone"];
                            result.Header["MobilePhone"] = reader["Mobile_Phone"];
                            result.Header["TransportZone"] = reader["Transportation_Zone"];
                            result.Header["Email"] = reader["Email"];

                            result.Header["TaxCategory"] = reader["Tax_Number_Category"];
                            result.Header["TaxNumber"] = reader["Tax_Number"];
                            result.Header["LastComments"] = reader["LastComments"];

                            result.Header["IsNonCommercial"] = HasColumn(reader, "Is_NonCommercial") && reader["Is_NonCommercial"] != DBNull.Value
                                ? Convert.ToBoolean(reader["Is_NonCommercial"]) : false;
                            result.Header["IsApps"] = HasColumn(reader, "Is_Apps") && reader["Is_Apps"] != DBNull.Value
                                ? Convert.ToBoolean(reader["Is_Apps"]) : false;
                            result.Header["IsPPJK"] = HasColumn(reader, "Is_PPJK") && reader["Is_PPJK"] != DBNull.Value
                                ? Convert.ToBoolean(reader["Is_PPJK"]) : false;
                            result.Header["IsUnloadingFee"] = HasColumn(reader, "Is_UnloadingFee") && reader["Is_UnloadingFee"] != DBNull.Value
                                ? Convert.ToBoolean(reader["Is_UnloadingFee"]) : false;

                            result.Role["ExtendRole"] = reader["Extend_Role"];
                            result.Role["Recon"] = reader["Recon_Account"];
                            result.Role["PaymentTerms"] = reader["Payment_Terms"];
                            result.Role["Currency"] = reader["Order_Currency"];
                            result.Role["PurchasingPaymentTerms"] = reader["Purchasing_Payment_Terms"];

                            if (HasColumn(reader, "Role_Finance"))
                                result.Role["Finance"] = reader["Role_Finance"];
                            if (HasColumn(reader, "Role_Purchasing"))
                                result.Role["Purchasing"] = reader["Role_Purchasing"];

                            result.Approval["Status"] = reader["Approval_Status"];
                            result.Approval["CurrentIndex"] = reader["Current_Index_Approval"];
                            result.Approval["NAC_Guid"] = reader["NAC_Guid"];
                            result.Approval["Approver"] = reader["Pending_Approver_Name"];
                            result.Approval["PendingRole"] = reader["Pending_Approver_Role"];
                            result.Approval["PendingEmail"] = reader["Pending_Approver_Email"];
                            result.Approval["ApprovalDate"] = reader["Approval_Date"];
                            result.Approval["TaskCreated"] = reader["Task_Created"];
                        }

                        // Resultset 2: BANKS
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                result.Banks.Add(new
                                {
                                    Key = reader["Bank_Key"],
                                    Country = reader["Bank_Country"],
                                    Partner = reader["Partner_Bank"],
                                    AccountNo = reader["Bank_Account_No"],
                                    AccountName = reader["Bank_Account_Name"],
                                    Sequence_No = HasColumn(reader, "Sequence_No") ? reader["Sequence_No"] : null
                                });
                            }
                        }

                        // Resultset 3: VendorFinance
                        if (reader.NextResult())
                        {
                            if (reader.Read())
                            {
                                result.VendorFinance["CompanyCode"] = reader["Company_Code"];
                                result.VendorFinance["ReconAccount"] = reader["Recon_Account"];
                                result.VendorFinance["TermOfPayment"] = reader["Term_Of_Payment"];
                                result.VendorFinance["PaymentMethod"] = reader["Payment_Method"];
                                result.VendorFinance["CorporateGroup"] = reader["Vendor_Corp_Group"];
                            }
                        }

                        // Resultset 4: VendorPurchasing
                        if (reader.NextResult())
                        {
                            if (reader.Read())
                            {
                                result.VendorPurchasing["PurchasingOrg"] = reader["Purchasing_Org"];
                                result.VendorPurchasing["TermOfPayment"] = reader["Term_Of_Payment"];
                                result.VendorPurchasing["Currency"] = reader["Currency"];
                                result.VendorPurchasing["CorporateGroup"] = reader["Vendor_Corp_Group"];
                            }
                        }

                        // Resultset 5: CustomerFinance
                        if (reader.NextResult())
                        {
                            if (reader.Read())
                            {
                                result.CustomerFinance["CompanyCode"] = reader["Company_Code"];
                                result.CustomerFinance["ReconAccount"] = reader["Recon_Account"];
                                result.CustomerFinance["TermOfPayment"] = reader["Term_Of_Payment"];
                                result.CustomerFinance["PaymentMethod"] = reader["Payment_Method"];
                                result.CustomerFinance["BankStatement"] = reader["Bank_Statement"];
                                result.CustomerFinance["CustomerClassification"] = reader["Customer_Classification"];
                            }
                        }

                        // Resultset 6: CustomerSales
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                result.CustomerSales.Add(new
                                {
                                    SalesOrg = reader["Sales_Org"],
                                    DistributionChannel = reader["Dist_Channel"],
                                    Division = reader["Division"],
                                    SalesDistrict = reader["Sales_District"],
                                    SalesOffice = reader["Sales_Office"],
                                    SalesGroup = HasColumn(reader, "Sales_Group") ? reader["Sales_Group"] : null,
                                    PriceGroup = reader["Price_Group"],
                                    PricingProcedure = reader["Pricing_Procedure"],
                                    CustomerGroup = reader["Customer_Group"],
                                    ShippingCondition = reader["Shipping_Condition"],
                                    Incoterms = reader["Incoterms"],
                                    IncotermsLocation = reader["Incoterms_Location"],
                                    TermOfPayment = reader["Term_Of_Payment"],
                                    AccountAssignmentGroup = reader["Account_Assignment_Group"],
                                    TaxClassification = reader["Tax_Classification"],
                                    Currency = HasColumn(reader, "Currency") ? reader["Currency"] : null,
                                    CustomerClassification = HasColumn(reader, "Customer_Classification") ? reader["Customer_Classification"] : null
                                });
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return new { error = ex.Message, detail = ex.StackTrace };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetBPByBPNumber(string bpNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(bpNumber))
                    return new { error = "BP Number is required" };

                int itemId = 0;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Item_ID FROM dbo.BPHeader " +
                    "WHERE BP_Number = @BPNumber AND ISNULL(Is_Deleted, 0) = 0 " +
                    "ORDER BY ID DESC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@BPNumber", bpNumber.Trim());
                    conn.Open();
                    var val = cmd.ExecuteScalar();

                    if (val == null || val == DBNull.Value)
                        return new { error = "BP Number not found" };

                    itemId = Convert.ToInt32(val);

                    if (itemId <= 0)
                        return new { error = "BP found but not yet synced to SharePoint (still in queue)" };
                }

                return GetBPByItemId(itemId);
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        // =========================
        // ATTACHMENT METHODS
        // =========================
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object UploadAttachment(int headerId, string formNo, string fileName, string fileBase64)
        {
            try
            {
                if (headerId <= 0)
                    return new { error = "headerId is required" };

                if (string.IsNullOrEmpty(formNo))
                    return new { error = "formNo is required" };

                if (string.IsNullOrEmpty(fileName))
                    return new { error = "fileName is required" };

                if (string.IsNullOrEmpty(fileBase64))
                    return new { error = "fileBase64 is required" };

                // Sanitize fileName and formNo
                fileName = System.IO.Path.GetFileName(fileName);
                foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                    formNo = formNo.Replace(c.ToString(), "_");

                byte[] fileBytes = Convert.FromBase64String(fileBase64);

                // Upload to SharePoint Document Library
                string spSiteUrl = "https://spdev.daikin.co.id:3473";
                string libraryName = "BP Attachment";
                string fileUrl = string.Empty;

                using (SPSite site = new SPSite(spSiteUrl))
                using (SPWeb web = site.OpenWeb())
                {
                    web.AllowUnsafeUpdates = true;

                    try
                    {
                        SPDocumentLibrary library = (SPDocumentLibrary)web.Lists[libraryName];

                        // Ensure formNo subfolder exists
                        SPFolder targetFolder = library.RootFolder;
                        SPFolder subFolder = null;

                        try
                        {
                            subFolder = web.GetFolder(library.RootFolder.Url + "/" + formNo);
                        }
                        catch { }

                        if (subFolder == null || !subFolder.Exists)
                        {
                            SPListItem folderItem = library.Items.Add(
                                library.RootFolder.ServerRelativeUrl,
                                SPFileSystemObjectType.Folder,
                                formNo);
                            folderItem.Update();
                            subFolder = web.GetFolder(library.RootFolder.Url + "/" + formNo);
                        }

                        targetFolder = subFolder;

                        // Upload file (overwrite if exists)
                        SPFile uploadedFile = targetFolder.Files.Add(fileName, fileBytes, true);
                        uploadedFile.Update();

                        fileUrl = web.Url + "/" + uploadedFile.Url;
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }

                string uploadedBy = sp.GetCurrentLoginFullName(spSiteUrl);

                int newId = 0;
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BPAttachment_Save", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Header_ID", headerId);
                    cmd.Parameters.AddWithValue("@Form_No", formNo ?? "");
                    cmd.Parameters.AddWithValue("@File_Name", fileName ?? "");
                    cmd.Parameters.AddWithValue("@File_URL", fileUrl ?? "");
                    cmd.Parameters.AddWithValue("@Uploaded_By", uploadedBy ?? "");

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            newId = Convert.ToInt32(reader["ID"]);
                    }
                }

                return new
                {
                    ID = newId,
                    File_URL = fileUrl,
                    Uploaded_By = uploadedBy,
                    Uploaded_Date = DateTime.Now.ToString("dd-MMM-yyyy HH:mm")
                };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object SaveAttachment(int headerId, string formNo, string fileName, string fileUrl)
        {
            try
            {
                if (headerId <= 0)
                    return new { error = "headerId is required" };

                string siteUrl = SPContext.Current.Web.Url;
                string uploadedBy = sp.GetCurrentLoginFullName(siteUrl);

                int newId = 0;
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BPAttachment_Save", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Header_ID", headerId);
                    cmd.Parameters.AddWithValue("@Form_No", formNo ?? "");
                    cmd.Parameters.AddWithValue("@File_Name", fileName ?? "");
                    cmd.Parameters.AddWithValue("@File_URL", fileUrl ?? "");
                    cmd.Parameters.AddWithValue("@Uploaded_By", uploadedBy ?? "");

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            newId = Convert.ToInt32(reader["ID"]);
                    }
                }

                return new
                {
                    ID = newId,
                    Uploaded_By = uploadedBy,
                    Uploaded_Date = DateTime.Now.ToString("dd-MMM-yyyy HH:mm")
                };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetAttachments(int headerId)
        {
            try
            {
                if (headerId <= 0)
                    return new List<object>();

                var list = new List<object>();
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BPAttachment_GetByHeaderId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Header_ID", headerId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                ID = reader["ID"],
                                File_Name = reader["File_Name"].ToString(),
                                File_URL = reader["File_URL"].ToString(),
                                Uploaded_By = reader["Uploaded_By"].ToString(),
                                Uploaded_Date = reader["Uploaded_Date"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["Uploaded_Date"]).ToString("dd-MMM-yyyy HH:mm")
                                    : ""
                            });
                        }
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object DeleteAttachment(int attachmentId)
        {
            try
            {
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.BPAttachment SET Is_Deleted = 1 WHERE ID = @ID", conn))
                {
                    cmd.Parameters.AddWithValue("@ID", attachmentId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return new { success = true };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetBPFilterOptions()
        {
            try
            {
                var roles = new List<string>();
                var branches = new List<string>();
                var statuses = new List<object>();

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BPList_GetFilterOptions", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            roles.Add(reader["Position_Name"].ToString());

                        if (reader.NextResult())
                            while (reader.Read())
                                branches.Add(reader["Branch"].ToString());
                    }
                }

                // Status list straight from the master table (small, static)
                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "SELECT ID, Name FROM dbo.MasterApprovalStatus WHERE ISNULL(Name,'') <> '' ORDER BY ID", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            statuses.Add(new
                            {
                                Code = reader["ID"].ToString(),
                                Name = reader["Name"].ToString()
                            });
                        }
                    }
                }

                return new { Roles = roles, Branches = branches, Statuses = statuses };
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object CheckTaxNumberDuplicate(string taxCategory, string taxNumber, int itemId, string bpNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(taxCategory) || string.IsNullOrEmpty(taxNumber))
                    return new { isDuplicate = false };

                bool isDuplicate = false;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "SELECT CASE WHEN EXISTS (" +
                    "  SELECT 1 FROM dbo.BPHeader " +
                    "  WHERE Is_Deleted = 0 " +
                    "    AND Tax_Number_Category = @TaxCategory " +
                    "    AND Tax_Number = @TaxNumber " +
                    "    AND (@ItemId = 0 OR Item_ID <> @ItemId)" +
                    "    AND (@BPNumber = '' OR ISNULL(BP_Number,'') <> @BPNumber)" +
                    ") THEN 1 ELSE 0 END", conn))
                {
                    cmd.Parameters.AddWithValue("@TaxCategory", taxCategory);
                    cmd.Parameters.AddWithValue("@TaxNumber", taxNumber);
                    cmd.Parameters.AddWithValue("@ItemId", itemId);
                    cmd.Parameters.AddWithValue("@BPNumber", string.IsNullOrEmpty(bpNumber) ? "" : bpNumber.Trim());

                    conn.Open();
                    isDuplicate = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                }

                return new { isDuplicate = isDuplicate };
            }
            catch (Exception ex)
            {
                return new { isDuplicate = false, error = ex.Message };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object CreateBPBatchFiles(int itemId, string sapFolderID)
        {
            try
            {
                if (itemId <= 0)
                    return new { success = false, message = "itemId is required" };

                if (string.IsNullOrEmpty(sapFolderID))
                    return new { success = false, message = "sapFolderID is required" };

                string sentBy = null;
                try
                {
                    string siteUrl = SPContext.Current.Web.Url;
                    sentBy = sp.GetCurrentUserLogin(siteUrl, true);
                }
                catch { }

                var ctrl = new BPBatchController();
                ctrl.GenerateBPFiles(itemId, sapFolderID, sentBy);

                return new { success = true, message = "OK", itemId = itemId };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message, detail = ex.StackTrace };
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string SAPBPCallback(string requestBody)
        {
            try
            {
                if (string.IsNullOrEmpty(requestBody))
                    return serializer.Serialize(new { success = false, error = "Empty request body" });

                var body = requestBody?.Trim();

                if (string.IsNullOrEmpty(body))
                    return serializer.Serialize(new { success = false, error = "Empty request body" });

                if (body.StartsWith("\"") && body.EndsWith("\""))
                {
                    body = body.Substring(1, body.Length - 2).Replace("\"\"", "\"");
                }
                else
                {
                    if (body.Contains("\"\""))
                        body = body.Replace("\"\"", "\"");
                }

                Dictionary<string, object> payload = null;

                try
                {
                    payload = serializer.Deserialize<Dictionary<string, object>>(body);
                }
                catch
                {
                    return serializer.Serialize(new { success = false, error = "Invalid JSON format after normalization" });
                }

                var info = GetDict(payload, "t_general_info");
                var address = GetDict(payload, "t_general_address");
                var tax = GetDict(payload, "t_general_tax");

                string changeInd = GetStr(info, "change_ind");
                string bpNumber = GetStr(info, "bp_number") ?? GetStr(payload, "bp_number");

                if (!string.IsNullOrEmpty(changeInd) &&
                    changeInd.Equals("U", StringComparison.OrdinalIgnoreCase))
                {
                    return UpdateBP_FromSAP(bpNumber, info, address, tax);
                }
                else
                {
                    return SaveBP_FromSAP(info, address, tax);
                }
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new { success = false, error = ex.Message });
            }
        }

        // =========================
        // HELPERS
        // =========================
        private string SaveBP_FromSAP(
            Dictionary<string, object> info,
            Dictionary<string, object> address,
            Dictionary<string, object> tax)
        {
            try
            {
                string formNo;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_Save", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BP_Number", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Company_Code", "1400");

                    cmd.Parameters.AddWithValue("@BP_Grouping", GetStr(info, "bp_grouping") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@BP_Type", MapBPType(GetStr(info, "bp_type")));
                    cmd.Parameters.AddWithValue("@Honorific", GetStr(info, "title") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@First_Name", GetStr(info, "first_name") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Last_Name", GetStr(info, "last_name") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Search_Term", GetStr(info, "search_term1") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Search_Term2", GetStr(info, "search_term2") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Country", GetStr(address, "country_key") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Region", GetStr(address, "region") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", GetStr(address, "city") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", GetStr(address, "street1") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Street4", GetStr(address, "street4") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Street5", GetStr(address, "street5") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Postal_Code", GetStr(address, "postal_code") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Telephone", GetStr(address, "telephone") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mobile_Phone", GetStr(address, "mobile_phone") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Transportation_Zone", GetStr(address, "transportation_zone") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Tax_Number_Category", GetStr(tax, "tax_number_category") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tax_Number", GetStr(tax, "tax_number") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Email", GetStr(address, "email") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Is_Apps", ParseBool(GetStr(info, "Apps")) ? 1 : 0);

                    cmd.Parameters.AddWithValue("@Created_By", "SAP");

                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return serializer.Serialize(new { success = false, error = "Save failed" });

                        formNo = reader["Form_No"].ToString();
                    }
                }

                return serializer.Serialize(new { success = true, form_no = formNo });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new { success = false, error = ex.Message });
            }
        }

        private string UpdateBP_FromSAP(
            string bpNumber,
            Dictionary<string, object> info,
            Dictionary<string, object> address,
            Dictionary<string, object> tax)
        {
            try
            {
                if (string.IsNullOrEmpty(bpNumber))
                    return serializer.Serialize(new { success = false, error = "bp_number required" });

                int headerID = 0;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 ID FROM dbo.BPHeader WHERE BP_Number = @BPNumber AND ISNULL(Is_Deleted,0)=0 ORDER BY ID DESC",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@BPNumber", bpNumber);
                    conn.Open();
                    var val = cmd.ExecuteScalar();

                    if (val != null && val != DBNull.Value)
                        headerID = Convert.ToInt32(val);
                }

                if (headerID <= 0)
                    return serializer.Serialize(new { success = false, error = "BP Number not found" });

                string formNo;

                using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                using (var cmd = new SqlCommand("dbo.usp_BP_UpdateByHeaderId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Header_ID", headerID);

                    cmd.Parameters.AddWithValue("@BP_Grouping", GetStr(info, "bp_grouping") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@BP_Type", MapBPType(GetStr(info, "bp_type")));
                    cmd.Parameters.AddWithValue("@Honorific", GetStr(info, "title") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@First_Name", GetStr(info, "first_name") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Last_Name", GetStr(info, "last_name") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Country", GetStr(address, "country_key") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", GetStr(address, "city") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", GetStr(address, "street1") ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Transportation_Zone", GetStr(address, "transportation_zone") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Tax_Number", GetStr(tax, "tax_number") ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Modified_By", "SAP");

                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return serializer.Serialize(new { success = false, error = "Update failed" });

                        formNo = reader["Form_No"].ToString();
                    }
                }

                return serializer.Serialize(new { success = true, form_no = formNo });
            }
            catch (Exception ex)
            {
                return serializer.Serialize(new { success = false, error = ex.Message });
            }
        }

        private string MapBPType(string sapType)
        {
            if (string.IsNullOrEmpty(sapType)) return "PERSON";

            switch (sapType.Trim())
            {
                case "1": return "PERSON";
                case "2": return "ORG";
                default: return "PERSON";
            }
        }

        private bool ParseBool(string val)
        {
            if (string.IsNullOrEmpty(val)) return false;

            return val.Trim().Equals("True", StringComparison.OrdinalIgnoreCase)
                || val.Trim() == "1";
        }

        private Dictionary<string, object> GetDict(Dictionary<string, object> parent, string key)
        {
            if (parent == null || !parent.ContainsKey(key))
                return new Dictionary<string, object>();

            return parent[key] as Dictionary<string, object>
                   ?? new Dictionary<string, object>();
        }

        private string GetStr(Dictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null)
                return null;

            var val = dict[key].ToString().Trim();
            return string.IsNullOrEmpty(val) ? null : val;
        }

        private bool HasColumn(IDataRecord reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private object GetVal(Dictionary<string, object> dict, string key)
        {
            return dict.ContainsKey(key) && dict[key] != null ? dict[key] : (object)DBNull.Value;
        }

        private string GetTableName(string type)
        {
            switch (type)
            {
                case "Region": return "BPMasterRegion";
                case "Zone": return "BPMasterTransportationZone";
                case "SalesDistrict": return "BPMasterSalesDistrict";
                case "SalesOffice": return "BPMasterSalesOffice";
                case "SalesGroup": return "BPMasterSalesGroup";
                case "PriceGroup": return "BPMasterPriceGroup";
                case "TermOfPayments": return "BPMasterTermOfPayments";
                case "VendorTermOfPayments": return "BPMasterVendorTermOfPayments";
                case "ShippingCondition": return "BPMasterShippingCondition";
                case "Incoterms": return "BPMasterIncoterms";
                case "CustomerGroup": return "BPMasterCustomerClassification";
                case "Currency": return "BPMasterCurrency";
                case "Country": return "BPMasterCountry";
                case "RecontAccount": return "BPMasterRecontAccount";
                case "VendorReconAccount": return "BPMasterVendorReconAccount";
                case "TaxCategory": return "BPMasterTaxNumberCategory";
                case "PaymentMethod": return "BPMasterPaymentMethod";
                case "BankStatement": return "BPMasterBankStatement";
                case "CustomerClassification": return "BPMasterCustomerClassification";
                case "TaxClassification": return "BPMasterTaxClassification";
                case "AccountAssignment": return "BPMasterAccountAssignment";
                case "Bank": return "MasterBank";
                case "BankCountry": return "BPMasterBankCountry";
                case "BPGrouping": return "BPMasterBPGrouping";
                default: return null;
            }
        }

        private LookupMeta GetLookupMeta(string type)
        {
            switch (type)
            {
                case "Country":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Country" };

                case "BankCountry":
                    return new LookupMeta { CodeColumn = "Country_Code", DisplayColumn = "Country_Code", DisplayColumn2 = "Country_Name" };

                case "RecontAccount":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Code", DisplayColumn2 = "Description" };

                case "VendorReconAccount":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Code", DisplayColumn2 = "Description" };

                case "Region":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title", DisplayColumn2 = "Name" };

                case "Zone":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Description" };

                case "TaxCategory":
                    return new LookupMeta { CodeColumn = "Category", DisplayColumn = "Name" };

                case "PaymentMethod":
                    return new LookupMeta { CodeColumn = "PaymentMethod", DisplayColumn = "PaymentMethod", DisplayColumn2 = "Name" };

                case "TermOfPayments":
                case "VendorTermOfPayments":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Code", DisplayColumn2 = "Title" };

                case "BankStatement":
                    return new LookupMeta { CodeColumn = "AccountAssignment", DisplayColumn = "AccountAssignment", DisplayColumn2 = "Text" };

                case "CustomerClassification":
                case "CustomerGroup":
                    return new LookupMeta { CodeColumn = "Classification", DisplayColumn = "Classification", DisplayColumn2 = "Description" };

                case "ShippingCondition":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title", DisplayColumn2 = "Description" };

                case "SalesDistrict":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title", DisplayColumn2 = "Description" };

                case "SalesGroup":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title", DisplayColumn2 = "Description" };

                case "PriceGroup":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Title" };

                case "SalesOffice":
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title", DisplayColumn2 = "Description" };

                case "TaxClassification":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Code", DisplayColumn2 = "Description" };

                case "AccountAssignment":
                    return new LookupMeta { CodeColumn = "Code", DisplayColumn = "Code", DisplayColumn2 = "Description" };

                case "BPGrouping":
                    return new LookupMeta { CodeColumn = "BP_Group", DisplayColumn = "BP_Group", DisplayColumn2 = "Description" };

                default:
                    return new LookupMeta { CodeColumn = "Title", DisplayColumn = "Title" };
            }
        }

        private List<MasterModel> BindingMasterDatabase(
            string tableName,
            string codeColumn,
            string displayColumn,
            string firstOptionText)
        {
            var list = new List<MasterModel>();

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_GetMasterData", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("TableName", tableName);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MasterModel
                        {
                            Code = reader[codeColumn]?.ToString(),
                            Name = reader[displayColumn]?.ToString()
                        });
                    }
                }
            }

            return list;
        }

        private List<object> BindingMasterDatabaseConcat(
            string tableName,
            string codeColumn,
            string displayCol1,
            string displayCol2)
        {
            var list = new List<object>();

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_GetMasterData", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("TableName", tableName);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string code = reader[codeColumn]?.ToString() ?? "";
                        string desc = (!string.IsNullOrEmpty(displayCol2) && HasColumn(reader, displayCol2))
                            ? reader[displayCol2]?.ToString() ?? ""
                            : "";

                        string display = string.IsNullOrEmpty(desc) ? code : code + " - " + desc;

                        list.Add(new { value = code, display = display });
                    }
                }
            }

            return list;
        }

        private List<object> BindingBankDatabase(string tableName)
        {
            var list = new List<object>();

            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("dbo.usp_GetMasterData", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("TableName", tableName);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string code = reader["Code"]?.ToString() ?? "";
                        string desc = reader["Description"]?.ToString() ?? "";
                        list.Add(new
                        {
                            value = code,
                            display = code + " " + desc,
                            description = desc
                        });
                    }
                }
            }

            return list;
        }
    }

    public class MasterModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Selected { get; set; }
    }

    public class LookupMeta
    {
        public string CodeColumn { get; set; }
        public string DisplayColumn { get; set; }
        public string DisplayColumn2 { get; set; }
    }

    public class SAPResponse
    {
        public bool success { get; set; }
        public string form_no { get; set; }
        public string error { get; set; }
    }
}
