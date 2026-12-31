using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.SharePointService
{
    public class FinanceMenuSharePointService
    {
        private readonly string masterFinanceTeamListId = "A13BADDF-5212-49D1-9C67-0343749183DE";
        private readonly string financeStatusForApproval = "9";
        private readonly string dateFormat_yyyy_MM_dd = "yyyy-MM-dd";
        private readonly string scheduledPaymentListId = "FCA310DD-1146-482E-A1A3-33CB3F02B2D6";
        private readonly SharePointManager sp;

        public FinanceMenuSharePointService(SharePointManager _sp)
        {
            sp = _sp;
        }

        public List<OptionModel> GetMultipleValues(string siteUrl, int spUserId, string attributeName)
        {
            List<OptionModel> listValues = new List<OptionModel>();
            SPSecurity.RunWithElevatedPrivileges(delegate ()
            {
                using (SPSite site = new SPSite(siteUrl))
                using (SPWeb web = site.OpenWeb())
                {
                    SPList list = web.Lists[new Guid(masterFinanceTeamListId.ToLowerInvariant())];
                    var q = new SPQuery()
                    {
                        Query = @"<Where><Eq><FieldRef Name='PIC_x0020_Account' LookupId='TRUE'/><Value Type='User'>" + spUserId.ToString() + "</Value></Eq></Where>"
                    };
                    var results = list.GetItems(q);

                    foreach (SPListItem item in results)
                    {
                        SPFieldLookupValueCollection MultipleValues = item[attributeName] as SPFieldLookupValueCollection;
                        foreach (SPFieldLookupValue itemValue in MultipleValues)
                        {
                            listValues.Add(new OptionModel
                            {
                                Code = itemValue.LookupId.ToString(),
                                Name = itemValue.LookupValue.ToString()
                            });
                        }
                    }
                }
            });
            return listValues;
        }

        public List<OptionModel> BindingMasterSPList(string listName, string codeColumn, string displayColumn, string firstOptionText)
        {
            var listOption = new List<OptionModel>();
            SPSecurity.RunWithElevatedPrivileges(delegate ()
            {
                using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
                using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
                {
                    SPList list = web.Lists[listName];
                    SPListItemCollection items = list.Items;

                    foreach(SPListItem item in items)
                    {
                        listOption.Add(new OptionModel
                        {
                            Code = Convert.ToString(item[codeColumn]),
                            Name = Convert.ToString(item[displayColumn])
                        });
                    }
                }
            });

            listOption = listOption.OrderBy(o => o.Name).ToList();
            if (!string.IsNullOrEmpty(firstOptionText))
            {
                listOption.Insert(0, new OptionModel
                {
                    Code = "",
                    Name = firstOptionText,
                    Selected = true
                });
            }

            return listOption;
        }

        public List<string> GetBranchFinance(int SPUserId, string AttributeName)
        {
            var listBranch = new List<string>();
            string branch = "";
            using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
            using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
            {
                SPList list = web.Lists[new Guid(masterFinanceTeamListId)];
                var q = new SPQuery()
                {
                    Query = @"<Where><Eq><FieldRef Name='PIC_x0020_Account' LookupId='TRUE'/><Value Type='User'>" + SPUserId.ToString() + "</Value></Eq></Where>"
                };
                var result = list.GetItems(q);

                foreach(SPListItem item in result)
                {
                    string itemAttributeValue = item[AttributeName].ToString();
                    branch = itemAttributeValue.Contains("#") ? itemAttributeValue.Split('#')[1] : itemAttributeValue;
                    listBranch.Add(branch);
                }
            }

            return listBranch;
        }

        public SPListItemCollection GetExistingScheduledPaymentItem(string TransNo)
        {
            using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
            using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
            {
                SPList list = web.Lists[new Guid(scheduledPaymentListId)];
                var q = new SPQuery()
                {
                    Query = @"<Where><Eq><FieldRef Name='Title' /><Value Type='Text'>" + TransNo + "</Value></Eq></Where>"
                };
                return list.GetItems(q);
            }
        }

        public int SaveSPListScheduledPayment(int ListItemId, decimal GrandTotal, string TransNo, DateTime PaymentDate, string BankName, string Tipe, string Branch, string SiteUrl)
        {
            int itemId = 0;
            SPSecurity.RunWithElevatedPrivileges(delegate ()
            {
                using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
                using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
                {
                    try
                    {
                        SPList list = web.Lists[new Guid(scheduledPaymentListId)];
                        SPListItem item = ListItemId == 0 ? list.AddItem() : list.GetItemById(ListItemId);
                        if (item == null) throw new Exception("Item not found");

                        web.AllowUnsafeUpdates = true;

                        item["Grand Total"] = GrandTotal;
                        item["Status"] = financeStatusForApproval;

                        if(ListItemId == 0)
                        {
                            item["Title"] = TransNo;
                            item["Payment Date"] = PaymentDate;
                            item["Payment Date Text"] = PaymentDate.ToString(dateFormat_yyyy_MM_dd);
                            item["Url Trans List"] = SiteUrl + "/_layouts/15/Daikin.Application/FinanceMenu/List.aspx?m_id=9&bank=" + BankName + "&date=" + PaymentDate.ToString(dateFormat_yyyy_MM_dd);
                            item["Branch"] = Branch;
                            item["Bank"] = BankName;
                            item["Form Type"] = Tipe;
                            item["Current Layer"] = "";
                            //item["Requester Name"] = sp.GetCurrentLoginFullName(SiteUrl);
                            //item["Requester Email"] = sp.GetCurrentLoginEmail(SiteUrl);
                            item["Requester Name"] = web.CurrentUser.Name;
                            item["Requester Email"] = web.CurrentUser.Email;
                            item["Url Approval Log"] = SiteUrl + "/_layouts/15/Daikin.Application/ApprovalLog.aspx?Form_No=" +
                                                        TransNo + "&Module_Code=M008&Desc=Scheduled%20Payment%20" + PaymentDate.ToString("dd'%20'MMM'%20'yyyy");
                        }

                        item.Update();
                        itemId = item.ID;
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }
            });

            return itemId;
        }

        public int SaveSPListScheduledPayment(SaveSPListModel model, string siteUrl)
        {
            int item_id = 0;
            SPSecurity.RunWithElevatedPrivileges(delegate ()
            {
                using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
                using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
                {
                    try
                    {
                        SPList list = web.Lists[new Guid(scheduledPaymentListId)];
                        SPListItem item = model.Item_ID == 0 ? list.AddItem() : list.GetItemById(model.Item_ID);
                        if (item == null) throw new Exception("Item not found");

                        web.AllowUnsafeUpdates = true;

                        item["Grand Total"] = model.Grand_Total;
                        item["Status"] = financeStatusForApproval;
                        item["Requester Name"] = model.Requester_Name;
                        item["Requester Email"] = model.Requester_Email;

                        if (model.Item_ID == 0)
                        {
                            item["Title"] = model.Trans_No;
                            item["Payment Date"] = model.Payment_Date;
                            item["Payment Date Text"] = model.Payment_Date.ToString(dateFormat_yyyy_MM_dd);
                            item["Url Trans List"] = GenerateUrlTransList(siteUrl, model.Bank_Name, model.Payment_Date);
                            item["Branch"] = model.Branch;
                            item["Bank"] = model.Bank_Name;
                            item["Form Type"] = model.Tipe;
                            item["Current Layer"] = "";
                            item["Url Approval Log"] = GenerateUrlApprovalLog(siteUrl, model.Trans_No, model.Payment_Date);
                        }

                        item.Update();
                        item_id = item.ID;
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }
            });

            return item_id;
        }



        private string GenerateUrlTransList(string SiteUrl, string BankName, DateTime PaymentDate)
        {
            return (SiteUrl + "/_layouts/15/Daikin.Application/FinanceMenu/List.aspx?m_id=9&bank=" + BankName + "&date=" + PaymentDate.ToString(dateFormat_yyyy_MM_dd));
        }

        private string GenerateUrlApprovalLog(string SiteUrl, string TransNo, DateTime PaymentDate)
        {
            var url = SiteUrl +
                "/_layouts/15/Daikin.Application/ApprovalLog.aspx?Form_No=" + 
                TransNo + "&Module_Code=M008&Desc=Scheduled%20Payment%20" +
                PaymentDate.ToString("dd'%20'MMM'%20'yyyy");

            return url;
        }
    }
}
