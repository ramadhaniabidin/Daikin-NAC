using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Model
{
    public class DocumentInfoModel
    {
        public string Purchasing_Document { get; set; }
        public int Item_ID { get; set; }
        public string Category { get; set; }
        public string Branch_Code { get; set; }
        public bool Is_New { get; set; }
        public string Code { get; set; }
    }
    public class LogDigiSignModel
    {
        public DateTime Date_Process { get; set; } = new DateTime();
        public string Document_Id { get; set; }
        public string File_Path { get; set; }
        public string File_Name { get; set; }
        public int Status { get; set; }
        public string Sys_Message { get; set; }
    }
}