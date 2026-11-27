using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class Invoice
    {
        public int Item_ID { get; set; }
        public string File_Name { get; set; }
        public string Invoice_No { get; set; }
        public DateTime Submitted_Date { get; set; }
    }
}
