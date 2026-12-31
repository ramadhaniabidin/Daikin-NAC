using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
﻿using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Apps.Master.Repository;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Controller
{
    public class OptionController
    {
        private readonly DatabaseManager db;
        private readonly string connString = Utility.GetSqlConnection();
        private readonly OptionRepository repo;

        public OptionController()
        {
            db = new DatabaseManager();
            repo = new OptionRepository(db);
        }

        public List<MasterModuleOptionModel> ModuleTransactionList()
        {
            return repo.ModuleTransactionList();
        }

        public List<MasterModuleOptionModel> ModuleOptions(string SPList)
        {
            return repo.ModuleOptions(SPList);
        }

        public List<BussPlaceModel> GetMasterBussPlace()
        {
            return repo.GetMasterBussPlace();
        }

        public List<BussPlaceModel> GetMasterBussPlace(bool isListPage)
        {
            var list = repo.GetMasterBussPlace();
            if (isListPage)
            {
                list[0].Name = "All";
            }
            return list;
        }

        public List<ClaimCategoryModel> GetMasterClaimCategory()
        {
            return repo.GetClaimCategories();
        }

        public List<ClaimTypeModel> GetMasterClaimType()
        {
            return repo.GetClaimTypes();
        }

        public List<VendorAffiliateModel> GetMasterVendorAffiliate()
        {
            return repo.GetMasterVendorAffiliate();
        }

        public List<VendorBankAffiliateModel> GetMasterVendorBankAffiliate()
        {
            return repo.GetMasterVendorBankAffiliate();
        }

        public List<VendorAffiliateModel> GetMasterCustomerAffiliate()
        {
            return repo.GetMasterCustomerAffiliate();
        }

        public List<TaxTypeModel> GetTaxTypeOptions(string category)
        {
            return repo.GetTaxTypeOptions(category);
        }

        public List<TaxCodeModel> GetTaxCodeOptions(int taxTypeId)
        {
            return repo.GetTaxCodeOptions(taxTypeId);
        }

        public AffiliateFullyClaimOptions AffiliateClaimOptions()
        {
            return repo.GetAffiliateDropDowns();
        }

        public AffiliateFullyClaimOptions AffiliateClaimOptions(AffiliateClaimHeaderModel header)
        {
            return repo.GetAffiliateDropDowns(header);
        }
        public List<TaxCodeModel> GetTaxCodeOptions()
        {
            return repo.GetTaxCodeOptions();
        }

        public List<TaxPaymentGL> GetGLTaxPaymentOptions()
        {
            return repo.GetGLTaxPayment();
        }

        public List<Common.Model.ApproverRoleModel> GetPendingApproverRoleCommercial()
        {
            return repo.GetPendingApproverRoleCommercial();
        }

        public List<OptionModel> GetMasterPlant()
        {
            return repo.GetMasterPlant();
        }

        public List<OptionModel> GetListApprovalStatus()
        {
            return repo.GetListApprovalStatus();
        }

        public List<OptionModel> GetListSearchBy()
        {
            return repo.GetListSearchBy();
        }

        public List<OptionModel> GetListFilterBy()
        {
            return repo.GetListFilterBy();
        }

        public CommercialOptionsModel CommercialOptions(string listName)
        {
            var options = repo.CommercialOptions(listName);
            options.Branches[0].Name = "All";
            return options;
        }
    }
}