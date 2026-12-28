using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common
{
    public class DataTableHelper
    {
        public DataTable AffiliateNotClaimAttachmentTable(List<AffiliateNotClaimAttachment> attachments, int header_id, int item_id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Header_ID", typeof(int));
            dt.Columns.Add("Doc_Type", typeof(string));
            dt.Columns.Add("Is_Mandatory", typeof(int));
            dt.Columns.Add("Attachment_Url", typeof(string));
            dt.Columns.Add("Attachment_Name", typeof(string));
            foreach (var att in attachments.Where(a => !string.IsNullOrEmpty(a.Attachment_Name)))
            {
                string attachment_url = $"/Lists/Affiliate Not Claim/Attachments/{item_id}/{att.Attachment_Name}";
                dt.Rows.Add(header_id, att.Doc_Type, att.Is_Mandatory, attachment_url, att.Attachment_Name);
            }
            return dt;
        }
    }
}
