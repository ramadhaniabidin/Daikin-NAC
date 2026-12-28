using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Service
{
    public class AffiliateNotClaimSharepointService
    {
        private readonly SharePointManager _sp = new SharePointManager();
        private readonly string serverPath = HttpContext.Current.Server.MapPath("~/Commercials/");
        private readonly string MODULE_NAME = "Affiliate Not Claim";
        private readonly string urlSite = SPContext.Current.Web.Url;

        public void UploadAttachments(List<AffiliateNotClaimAttachment> attachments, int item_id)
        {
            foreach(var att in attachments.Where(a => !string.IsNullOrEmpty(a.Attachment_Name)))
            {
                string fullPath = Path.Combine(serverPath, att.Attachment_Name);
                _sp.UploadFileInCustomList(MODULE_NAME, item_id, fullPath, urlSite);
            }
        }

        public int InsertToSharePointList(AffiliateNotClaimHeader header)
        {
            using (SPSite site = new SPSite(urlSite))
            using (SPWeb web = site.OpenWeb())
            {
                try
                {
                    SPList list = web.Lists[MODULE_NAME];
                    web.AllowUnsafeUpdates = true;
                    SPListItem item = header.Item_ID == 0
                        ? list.AddItem()
                        : list.GetItemById(header.Item_ID);
                    item["Title"] = header.Form_No;
                    item["Request Date"] = header.Request_Date;
                    item["Requester Account"] = header.Requester_Account;
                    item["Requester Branch"] = header.Branch;
                    item["Requester Department"] = header.Requester_Department;
                    item["Requester Email"] = header.Requester_Email;
                    item["Requester Name"] = header.Requester_Name;
                    item["BPN Paid By"] = header.BPN_Paid_By;
                    item["Requester Business Area"] = header.Requester_Business_Area;
                    item["Cost Center"] = header.Cost_Center;
                    item["Document Date"] = header.PPJK_Invoice_Date;
                    item["Vendor Invoice No"] = header.PPJK_Invoice_No;
                    item["Business Area"] = header.Business_Area_Item_ID;
                    item["Texting"] = header.Texting;
                    item["Approval Status"] = header.Approval_Status_Name;
                    item["Approval Status ID"] = header.Approval_Status;
                    item["Vendor Name"] = header.Vendor_Name;
                    item["Vendor Number"] = header.Vendor_Number;
                    item["Bank Key"] = header.Bank_Key;
                    item["Bank Account No"] = header.Bank_Account_No;
                    item["Bank Account Name"] = header.Bank_Account_Name;
                    item["Bank Name"] = header.Bank_Name;
                    item["Partner bank"] = header.Partner_Bank;
                    item["Expense Type"] = header.Expense_Type_Item_ID;
                    item["Grand Total"] = header.Grand_Total;
                    item["PIB"] = header.PIB;
                    item["PIB Number"] = header.PIB_Number;
                    item["Total Tax Base"] = header.Total_Tax_Base;
                    item["Total VAT"] = header.Total_VAT_Amount;
                    item["Category"] = header.Category_Item_ID;
                    item["Transaction ID"] = header.ID;
                    item.Update();
                    return item.ID;
                }
                catch(Exception)
                {
                    throw;
                }
                finally
                {
                    web.AllowUnsafeUpdates = false;
                }
            }
        }
    }
}
