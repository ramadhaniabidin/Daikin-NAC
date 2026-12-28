using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common.Model
{
    public class ListDataID
    {
        public int ID
        {
            get; set;
        }

        public string NAC_Guid
        {
            get; set;
        }
        public string Form_No { get; set; }
    }

    public class ApproverRoleModel
    {
        public int Position_ID { get; set; }
        public string Position_Name { get; set; }
        public int Order_ID { get; set; }
        public string Module_Code { get; set; }
        public string User_Email { get; set; }
        public string User_FullName { get; set; }
    }

    public class ApprovalListModel
    {
        public string Position { get; set; }
        public int Position_ID { get; set; } 
        public string Module_Code { get; set; }
        public int Order_ID { get; set; }
    }

    public class TaskActionModel
    {
        public int Action_ID { get; set; }
        public string Action_Name { get; set; }
        public string Approver_Name { get; set; }
        public string Approver_Role { get; set; }
        public string Approver_Account { get; set; }
        public string Approver_Email { get; set; }
        public string Comment { get; set; }
        public bool IsDocumentReceived { get; set; }
    }

    public class VendorBankModel
    {
        public string Bank_Account_Name { get; set; }
        public string Bank_Account_No { get; set; }
        public string Bank_Name { get; set; }
        public int ID { get; set; }
        public string Partner_Bank { get; set; }
        public string Vendor_Name { get; set; }
        public string Vendor_Number { get; set; }
    }

    public class ResponseWorkflow
    {
        public string id { get; set; }
    }
    public class NintexWorkflowCloud
    {
        public string url { get; set; }
        public string endpoint { get; set; }
        public NWCParamModel param { get; set; }
    }

    public class NWCParamModel
    {
        public StartData startData { get; set; }
        //public Options options { get; set; }
    }
    public class StartData
    {
        public int se_headerid { get; set; }
        public int se_itemid { get; set; }
        public string se_tablename { get; set; }
        public string se_modulecode { get; set; }
        public string se_listname { get; set; }
        public string se_ponumber { get; set; }
        public string se_listnintexno { get; set; }
        public string se_listmoduleid { get; set; }
        public string se_listfinancepaymentid { get; set; }
        public string se_financestatus { get; set; }
        public string se_identification { get; set; }
        public bool se_confirmall { get; set; }
        public string se_paymentdate { get; set; }
    }

    public class CurrentApproverModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string CurrentLayer { get; set; }
    }

    public class ApprovalActionModel
    {
        public string ApprovalValue { get; set; }
        public string ListName { get; set; }
        public string Comments { get; set; }
        public string InstanceId { get; set; }
        public int ItemId { get; set; }
        public int HeaderId { get; set; }
        public string ApproverUserName { get; set; }
        public string ApproverFullName { get; set; }
        public string ApproverEmail { get; set; }
    }
}