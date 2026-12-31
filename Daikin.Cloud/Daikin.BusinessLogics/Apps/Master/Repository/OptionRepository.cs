using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
﻿using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Repository
{
    public class OptionRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;

        public OptionRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public List<MasterModuleOptionModel> ModuleTransactionList()
        {
            var options = new List<MasterModuleOptionModel>();
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_MasterModule_GetOptionsByTransaction", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<MasterModuleOptionModel>(reader);
                }
            }

        }

        public List<MasterModuleOptionModel> ModuleOptions(string SPList)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_MasterModule_GetOptions", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "SPList", SPList);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<MasterModuleOptionModel>(r);
                }
            }
        }

        public List<MasterModuleOptionModel> ModuleOptions(string spList, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_MasterModule_GetOptions", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "SPList", spList);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<MasterModuleOptionModel>(r);
                }
            }
        }

        public List<BussPlaceModel> GetMasterBussPlace()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_GetMasterBussPlace", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<BussPlaceModel>(r);
                }
            }
        }

        private List<BussPlaceModel> GetMasterBussPlace(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_Utility_GetMasterBussPlace", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<BussPlaceModel>(r);
                }
            }
        }

        private List<BussPlaceModel> GetMasterBussPlace(SqlConnection con, string code)
        {
            using (var cmd = new SqlCommand("usp_Utility_GetMasterBussPlace", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "code", code);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<BussPlaceModel>(r);
                }
            }
        }

        public List<OptionModel> GetMasterClaimCategory()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_GetMasterClaimCategory", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(r);
                }
            }
        }

        public List<VendorAffiliateModel> GetMasterVendorAffiliate()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_GetMasterVendorAffiliate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorAffiliateModel>(r);
                }
            }
        }
        private List<VendorAffiliateModel> GetMasterVendorAffiliate(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_Utility_GetMasterVendorAffiliate", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorAffiliateModel>(r);
                }
            }
        }

        private List<VendorAffiliateModel> GetMasterVendorAffiliate(SqlConnection con, string vendorCode)
        {
            using (var cmd = new SqlCommand("usp_Utility_GetMasterVendorAffiliate", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "vendorCode", vendorCode);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorAffiliateModel>(r);
                }
            }
        }


        public List<VendorBankAffiliateModel> GetMasterVendorBankAffiliate()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_GetVendorBankAffiliate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorBankAffiliateModel>(r);
                }
            }
        }

        private List<VendorBankAffiliateModel> GetMasterVendorBankAffiliate(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_GetVendorBankAffiliate", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorBankAffiliateModel>(r);
                }
            }
        }

        private List<VendorBankAffiliateModel> GetMasterVendorBankAffiliate(SqlConnection con, string vendorCode, string partnerBank)
        {
            using (var cmd = new SqlCommand("usp_GetVendorBankAffiliate", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "vendorCode", vendorCode);
                db.AddInParameter(cmd, "partnerBank", partnerBank);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorBankAffiliateModel>(r);
                }
            }
        }

        public List<VendorAffiliateModel> GetMasterCustomerAffiliate()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_GetMasterCustomerAffiliate", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorAffiliateModel>(r);
                }
            }
        }

        private List<VendorAffiliateModel> GetMasterCustomerAffiliate(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_Utility_GetMasterCustomerAffiliate", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VendorAffiliateModel>(r);
                }
            }
        }

        public List<TaxTypeModel> GetTaxTypeOptions(string category)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_FilterTaxTypeOptions", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "category", category);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxTypeModel>(r);
                }
            }
        }

        public List<TaxCodeModel> GetTaxCodeOptions(int taxTypeId)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_FilterTaxCodeOptions", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "taxTypeId", taxTypeId);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxCodeModel>(r);
                }
            }
        }

        public List<TaxCodeModel> GetTaxCodeOptions()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_TaxCodeOptions]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxCodeModel>(r);
                }
            }
        }

        public List<ClaimCategoryModel> GetClaimCategories()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimCategory]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimCategoryModel>(r);
                }
            }
        }

        private List<ClaimCategoryModel> GetClaimCategories(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimCategory]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimCategoryModel>(r);
                }
            }
        }

        private List<ClaimCategoryModel> GetClaimCategories(SqlConnection con, string category)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimCategory]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "category", category);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimCategoryModel>(r);
                }
            }
        }

        public List<ClaimTypeModel> GetClaimTypes()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimTypes]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimTypeModel>(r);
                }
            }
        }

        private List<ClaimTypeModel> GetClaimTypes(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimTypes]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimTypeModel>(r);
                }
            }
        }

        private List<ClaimTypeModel> GetClaimTypes(SqlConnection con, string claimType)
        {
            using (var cmd = new SqlCommand("[usp_Utility_GetMasterClaimTypes]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "claimType", claimType);
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<ClaimTypeModel>(r);
                }
            }
        }

        private List<VatModel> GetAffiliateVat(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_AffiliateVatOptions]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<VatModel>(r);
                }
            }
        }

        private List<WhtModel> GetAffiliateWHT(SqlConnection con)
        {
            using (var cmd = new SqlCommand("[usp_AffiliateWhtOptions]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<WhtModel>(r);
                }
            }
        }

        public List<TaxPaymentGL> GetGLTaxPayment()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_TaxPayment_GetGLOptions]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<TaxPaymentGL>(r);
                }
            }
        }

        public AffiliateFullyClaimOptions GetAffiliateDropDowns()
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                var listBussPlace = GetMasterBussPlace(con);
                var listVendor = GetMasterVendorAffiliate(con);
                var listCustomer = GetMasterCustomerAffiliate(con);
                var listVendorBank = GetMasterVendorBankAffiliate(con);
                var listClaimCategory = GetClaimCategories(con);
                var listClaimType = GetClaimTypes(con);
                var listVat = GetAffiliateVat(con);

                return new AffiliateFullyClaimOptions
                {
                    ListBussPlace = listBussPlace,
                    ListVendor = listVendor,
                    ListCustomer = listCustomer,
                    ListVendorBank = listVendorBank,
                    ListClaimCategory = listClaimCategory,
                    ListClaimType = listClaimType,
                    ListVAT = listVat,
                    ListWHT = GetAffiliateWHT(con)
                };
            };
        }

        public AffiliateFullyClaimOptions GetAffiliateDropDowns(AffiliateClaimHeaderModel header)
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                return new AffiliateFullyClaimOptions
                {
                    ListBussPlace = GetMasterBussPlace(con, header.Requester_Business_Area),
                    ListVendor = GetMasterVendorAffiliate(con, header.Vendor_Code),
                    ListCustomer = GetMasterCustomerAffiliate(con),
                    ListVendorBank = GetMasterVendorBankAffiliate(con, header.Vendor_Code, header.Partner_Bank),
                    ListClaimCategory = GetClaimCategories(con, header.Category),
                    ListClaimType = GetClaimTypes(con, header.Claim_Type),
                    ListVAT = GetAffiliateVat(con),
                    ListWHT = GetAffiliateWHT(con)
                };
            };
        }

        public List<Common.Model.ApproverRoleModel> GetPendingApproverRoleCommercial()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Commercials_PendingApproverRoles", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Common.Model.ApproverRoleModel>(reader);
                }
            }
        }

        public List<Common.Model.ApproverRoleModel> GetPendingApproverRoleCommercial(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_Commercials_PendingApproverRoles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Common.Model.ApproverRoleModel>(reader);
                }
            }
        }

        public List<OptionModel> GetMasterPlant()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_GetMasterPlant", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetMasterPlant(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_GetMasterPlant", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListApprovalStatus()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_MasterApprovalStatus", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListApprovalStatus(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_MasterApprovalStatus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListSearchBy()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_ListSearchBy", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListSearchBy(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_ListSearchBy", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListFilterBy()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_ListFilterBy", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public List<OptionModel> GetListFilterBy(SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_ListFilterBy", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<OptionModel>(reader);
                }
            }
        }

        public CommercialOptionsModel CommercialOptions(string listName)
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                return new CommercialOptionsModel
                {
                    Filters = GetListFilterBy(con),
                    Searchs = GetListSearchBy(con),
                    Statuses = GetListApprovalStatus(con),
                    Plants = GetMasterPlant(con),
                    ApproverRoles = GetPendingApproverRoleCommercial(con),
                    Branches = GetMasterBussPlace(con),
                    Modules = ModuleOptions(listName, con)
                };
            }
        }


    }
}
