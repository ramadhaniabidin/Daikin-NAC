using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Model
{
    public class OptionModel
    {
        public string Code
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }
        public string Short_x0020_Name
        {
            get;
            set;
        }

        public string Extra
        {
            get;
            set;
        }

        public string Active
        {
            get;
            set;
        }

        public bool Selected
        {
            get;
            set;
        } = false;
    }

    public class VendorAffiliateModel: OptionModel
    {
        public string Display_Name { get; set; }
        public string Recon_Account { get; set; }
    }

    public class VendorBankAffiliateModel
    {
        public int ID { get; set; }
        public string Vendor_Name { get; set; }
        public string Vendor_Number { get; set; }
        public string Bank_Name { get; set; }
        public string Bank_Account_No { get; set; }
        public string Bank_Account_Name { get; set; }
        public string Partner_Bank { get; set; }
    }

    public class BussPlaceModel: OptionModel
    {
        public int Business_Area_Item_ID { get; set; }
    }

    public class MasterModuleOptionModel
    {
        public string Code
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;

        }
        public string List_Name
        {
            get;
            set;
        }

        public string List_Approval
        {
            get; set;
        }

        public string Table_Name
        {
            get;
            set;
        }

        public string Module_Url { get; set; }

    }

    public class TaxTypeModel
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class TaxCodeModel: TaxTypeModel
    {
        public int TaxTypeId { get; set; }
        public string TaxTypeCode { get; set; }
        public string GL_Code { get; set; }
        public string GL_Description { get; set; }
    }

    public class AffiliateFullyClaimOptions
    {
        public List<BussPlaceModel> ListBussPlace { get; set; }
        public List<VendorAffiliateModel> ListVendor { get; set; }
        public List<VendorAffiliateModel> ListCustomer { get; set; }
        public List<VendorBankAffiliateModel> ListVendorBank { get; set; }
        public List<ClaimCategoryModel> ListClaimCategory { get; set; }
        public List<ClaimTypeModel> ListClaimType { get; set; }
        public List<VatModel> ListVAT { get; set; }
        public List<WhtModel> ListWHT { get; set; }
    }
}