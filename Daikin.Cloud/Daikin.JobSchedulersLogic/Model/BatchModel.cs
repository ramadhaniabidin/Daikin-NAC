using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class BatchModel
    {
        public string BatchFile
        {
            get; set;
        }
    }

    public class FolderModel
    {
        public string Module_Code { get; set; }
        public string Path_Location { get; set; }
    }
}
