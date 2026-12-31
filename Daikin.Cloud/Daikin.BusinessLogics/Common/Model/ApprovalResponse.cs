using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class ApprovalResponse
    {
        public string Outcome { get; set; }
        public string Comment { get; set; }
        public string TaskId { get; set; }
        public string AssignmentId { get; set; }
        public string Assignee { get; set; }
    }
}
