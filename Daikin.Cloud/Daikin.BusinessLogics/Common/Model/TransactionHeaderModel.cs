using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class TransactionHeaderModel
    {
        public string Created_By { get; set; }
        public string Form_No { get; set; }
        public int Approval_Status { get; set; }
        public string Approval_Status_Name { get; set; }
        public int ID { get; set; }
        public int Item_ID { get; set; }
        public decimal Grand_Total { get; set; }
        public string Form_Status { get; set; }
        public int Index_Approver { get; set; }
    }
}
