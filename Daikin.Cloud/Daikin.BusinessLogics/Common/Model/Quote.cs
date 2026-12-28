using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class Quote
    {
        public string Contract_No { get; set; }
        public DateTime Contract_Period_Start { get; set; }
        public DateTime Contract_Period_End { get; set; }
        public string QCF_No { get; set; }
        public string Quotation_Purpose { get; set; }
        public string PO_No { get; set; }
        public string Vendor_Appointed { get; set; }
        public string Procurement_Department { get; set; }
        public int QCF_Item_ID { get; set; }
        public int CT_Item_ID { get; set; }
        public string Vendor_Code { get; set; }
        public string Vendor_Name { get; set; }
        public int PO_Item_ID { get; set; }
        public string Purchasing_Document { get; set; }
        public string Quote_Attachment { get; set; }
        public DateTime Created_Date { get; set; }
        public string Branch { get; set; }
        public string PO_Status { get; set; }
    }
}
