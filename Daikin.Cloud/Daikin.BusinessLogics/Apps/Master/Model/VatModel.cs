using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Model
{
    public class VatModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public decimal Percentage { get; set; }
        public string GL { get; set; }
    }
}
