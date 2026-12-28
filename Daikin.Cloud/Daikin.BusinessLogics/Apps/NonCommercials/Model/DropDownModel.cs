using Daikin.BusinessLogics.Apps.Master.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.Model
{
    public class DropDownModel
    {
        public List<MasterModuleOptionModel> Modules { get; set; }
        public List<OptionModel> Branches { get; set; }
        public List<OptionModel> ProcDepts { get; set; }
    }
}
