using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Master.Model
{
    public class CommercialOptionsModel
    {
        public List<MasterModuleOptionModel> Modules { get; set; }
        public List<BussPlaceModel> Branches { get; set; }
        public List<OptionModel> Plants { get; set; }
        public List<ApproverRoleModel> ApproverRoles { get; set; }
        public List<OptionModel> Statuses { get; set; }
        public List<OptionModel> Searchs { get; set; }
        public List<OptionModel> Filters { get; set; }
    }
}
