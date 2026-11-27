using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class Reprocess_DigiSign_Model
    {
        public string DigiSign_Attachment_Url { get; set; }
        public string Purchasing_Document { get; set; }
        public int Item_ID { get; set; }
        public int Header_ID { get; set; }
    }
}
