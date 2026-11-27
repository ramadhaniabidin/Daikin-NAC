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

        public List<GeneralLedgerModel> GetGLTaxPayment()
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("[usp_TaxPayment_GetGLOptions]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var r = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<GeneralLedgerModel>(r);
                }
            }
        }
    }
}
