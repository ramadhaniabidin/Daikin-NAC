using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class AutoCodeBatch
    {
        public int ID
        {
            get; set;
        }

        public string TableName
        {
            get; set;
        }

        public string DetailName
        {
            get; set;
        }
        public string ModuleCode
        {
            get; set;
        }

        public int? TransID
        {
            get; set;
        }

        public string ListName
        {
            get; set;
        }

        public int? ItemID
        {
            get; set;
        }

        public string ColumnName
        {
            get; set;
        }

        public string Format
        {
            get; set;
        }

        public int? LengthOfString
        {
            get; set;
        }

        public int? Generated
        {
            get; set;
        }

        public string SysMessage
        {
            get; set;
        }

        public string WorkflowName { get; set; }
        public string NAC_Workflow_ID { get; set; }
        public string RequesterName { get; set; }
        public string RequesterAccount { get; set; }
    }


    public class GeneratedCode
    {
        public string AutoCode
        {
            get; set;
        }
    }
}
