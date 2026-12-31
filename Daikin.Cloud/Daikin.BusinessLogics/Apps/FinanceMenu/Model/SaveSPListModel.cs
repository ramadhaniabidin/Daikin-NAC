using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.Model
{
    public class SaveSPListModel
    {
        public int Item_ID { get; set; }
        public decimal Grand_Total { get; set; }
        public string Trans_No { get; set; }
        public DateTime Payment_Date { get; set; }
        public string Bank_Name { get; set; }
        public string Tipe { get; set; }
        public string Branch { get; set; }
        public string Requester_Name { get; set; }
        public string Requester_Email { get; set; }
    }
}
