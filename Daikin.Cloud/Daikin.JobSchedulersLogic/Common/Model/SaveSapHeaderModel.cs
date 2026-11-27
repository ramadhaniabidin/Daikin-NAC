using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Common.Model
{
    public class SaveSapHeaderModel
    {
        public string Vendor_Name { get; set; }
        public int Item_ID { get; set; }
        public string Form_No { get; set; }
        public int Is_New { get; set; }
        public string Purchasing_Document { get; set; }
        public string Company_Code { get; set; }
        public string Purchasing_Document_Type { get; set; }
        public string Release_Group { get; set; }
        public string Release_Strategy { get; set; }
    }
}
