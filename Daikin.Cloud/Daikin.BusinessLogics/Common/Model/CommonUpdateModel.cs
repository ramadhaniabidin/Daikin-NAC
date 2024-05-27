using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class CommonUpdateModel
    {
        public string ListName { get; set; }
        public int ListItemId { get; set; }
        public string ApprovalStatus { get; set; }
        public string WorkflowStatus { get; set; }
        public string FormStatus { get; set; }
    }
}
