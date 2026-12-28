using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class CustomTaskModel
    {
        public string Task_ID { get; set; }
        public string Module_Code { get; set; }
        public string Module_Name { get; set; }
        public int Transaction_ID { get; set; }
        public string Form_No { get; set; }
        public string Task_Description { get; set; }
        public string Assignee_Names { get; set; }
        public string Assignee_Emails { get; set; }
        public string Assignee_Role { get; set; }
        public int Assignee_Role_ID { get; set; }
        public int Order_ID { get; set; }
        public string Task_Url { get; set; }
        public string CreatedBy_Name { get; set; }
        public string CreatedBy_Email { get; set; }
        public int Task_Status { get; set; }
        public string Comment { get; set; }
    }
}
