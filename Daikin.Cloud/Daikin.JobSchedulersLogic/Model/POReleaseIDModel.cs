using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class POReleaseIDModel
    {
        public int Header_ID { get; set; }
        public int Item_ID { get; set; }
    }

    public class TaxPaymentIDModel: POReleaseIDModel
    {

    }
}
