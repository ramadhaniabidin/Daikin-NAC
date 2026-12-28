<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ServiceCost.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Commercials.ServiceCost" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register TagPrefix="uc1" TagName="Loading" Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" %>
<%@ Register TagPrefix="uc1" TagName="ApprovalHistoryLog" Src="../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" %>



<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="Stylesheet" href="../CSS/font-awesome/css/font-awesome.min.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/style.css?id=<%= Guid.NewGuid().ToString() %>"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <link href="../CSS/jquery-ui.css" rel="stylesheet" />
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script type="text/javascript" src="../JS/Commercials/ServiceCost.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
   <div class="container" ng-app="app" ng-controller="ctrl">
       <uc1:Loading runat="server" id="Loading" />
       <div id="appModal" class="modal" ng-style="{display: showModal}" style="display: block;">
           <div class="modal-content">
               <div class="modal-header" style="display:block !important; padding:10px">
                   <span class="close" ng-click="closeModal()">×</span>
                   <h2 style="color: white;" class="ng-binding">Search FOB No.</h2>
               </div>
               <div class="modal-body">
                   <div class="form-style-2">
                       <label>
                           <span>Keywords</span>
                           <input type="text" ng-model="Keywords" class="text-field ng-valid ng-dirty ng-valid-parse ng-empty ng-touched">
                           <button ng-click="PopListReference(1)">Search</button>
                       </label>
                   </div>
                   <table class="table">
                       <thead class="table-primary" style="font-size: 12px;">
                           <tr>
                               <th>FOB No.</th>
                               <th>Action</th>
                           </tr>
                       </thead>
                       <tbody>
                           <tr ng-repeat="i in PopItems" class="ng-scope">
                               <td>{{i.Reference_No}}</td>
                               <td>
                                   <button ng-click="SelectReference(i)">Select</button>
                               </td>
                           </tr>
                       </tbody>
                   </table>
               </div>
               <div class="modal-footer" style="display:block !important">
                   <div class="Pager" id="pagerPop" style="margin-top: 5px !important; margin-bottom: 10px;"></div>
               </div>
           </div>
       </div>
       <div ng-show="Val_Message.length > 0">
           <label>
               <span style="color:red;font-size:20px;">{{ Val_Message }}</span>
           </label>
       </div>
       <div class="form-style-2" style="float: left">
           <label>
               <span>Form No</span>
               <input type="text" class="input-field" disabled="disabled" ng-model="Header.Form_No" />
           </label>
           <label>
               <span>Requester Name</span>
               <input type="text" class="input-field" disabled="disabled" ng-model="Header.Requester_Name" />
           </label>
           <label>
               <span>Trading Partner</span>
               <select class="select-field" ng-model="tradingPartner" ng-disabled="Items.length > 0" ng-options="o as o.Name for o in ddlTradingPartner"></select>
           </label>
           <label>
               <span>Plant</span>
               <select class="select-field" ng-model="plant" ng-disabled="Items.length > 0" ng-options="o as o.Name for o in ddlPlant"></select>
           </label>
           <label>
               <span>Approval Status</span>
               <input type="text" class="input-field" disabled="disabled" ng-model="Header.Approval_Status_Name" />
           </label>
       </div>
       <div class="form-style-2" style="float: left">
           <label>
               <span>PPJK</span>
               <select class="select-field" ng-model="ppjk" ng-disabled="Items.length > 0" ng-change="OnChangeDDLPPJK()" ng-options="o as o.Name for o in ddlPPJK"></select>
           </label>
           <label>
               <span>Bank Account No.</span>
               <input type="text" class="input-field" disabled="disabled" ng-model="Header.Bank_Account_No" />
           </label>
           <label>
               <span>Currency</span>
               <input type="text" class="input-field" disabled="disabled" ng-model="Header.PPJK_Curr" />
           </label>
           <label>
               <span>Buss Place</span>
               <select class="select-field" ng-model="bussPlace" ng-disabled="Items.length > 0" ng-options="o as o.Name for o in ddlBussPlace"></select>
           </label>
           <label>
               <span>Expense Type</span>
               <select class="select-field" ng-model="expenseType" ng-disabled="Items.length > 0" ng-change="OnChangeDDLExpenseType()" ng-options="o as o.Name for o in ddlExpenseType"></select>
           </label>
           <label ng-show="Header.ID <= 0">
               <span>{{Reference_Type}}</span>
               <input type="text" ng-model="txt_ReffNo" class="input-field" ng-keypress="AddEnter($event)" />
               <button ng-click="PopListReference(1)">...</button>
               <button ng-click="AddReference()">{{ BtnAdd }}</button>
           </label>
       </div>
        <div class="form-style-2" style="float:left">
            <label ng-show="false">
                <span>DIID Invoice</span>
                <input type="checkbox" ng-model="Header.DIID_Invoice" ng-disabled="Items.length > 0" />
            </label>
        </div>

       <div style="clear: both;"></div>
       <div>
           <div class="form-style-2" style="float: none; width: auto;">
               <div style="overflow-x:auto;">
                   <table class="table2" style="margin-top: 10px;">
                       <thead class="table-primary">
                           <tr>
                               <th ng-show="CanEdit"></th>
                               <th>No.</th>
                               <th>Document Date</th>
                               <th>BL No.</th>
                               <th>FOB No.</th>
                               <th>Vendor</th>
                               <th>Vendor Invoice No.</th>
                               <th>Type Of Cost</th>
                               <th>Text</th>
                               <th>Freight Cost ($)</th>
                               <th>Tax Base Amount</th>
                               <th>VAT Type</th>
                               <th>VAT No.</th>
                               <th>VAT Amount</th>
                               <th ng-show="showWHT">WHT Type</th>
                               <th ng-show="showWHT">WHT Amount</th>
                               <th>Total Amount</th>
                               <th ng-show="Header.ID == 0">Attachment</th>
                               <th ng-show="Header.ID > 0">File</th>
                               <th ng-show="Header.ID > 0"></th>
                           </tr>
                       </thead>
                       <tbody>
                           <tr ng-repeat="i in Items">
                               <td ng-show="CanEdit">
                                   <img style="height: 20px; cursor: pointer;" src="../Assets/delete.png" ng-click="RemoveItems(i)" />
                               </td>
                               <td>{{i.No}}</td>
                               <td>
                                   <input type="text" class="date-range-field" ng-model="i.Document_Date" readonly="readonly" ng-blur="OnBlurDateChange(i)" ng-disabled="DisableActivate" datepicker />
                               </td>
                               <td>{{i.BL_No}}</td>
                               <td>{{i.FOB_No}}</td>
                               <td>
                                   <select ng-model="i.Vendor_No" ng-change="OnChangeDDLVendor(i)" ng-show="!DisableActivate">
                                       <option ng-repeat="o in i.ddlVendor" value="{{o.Code}}" ng-selected="{{ o.Selected == true }}">{{o.Name}}
                                       </option>
                                   </select>
                                   <input type="text" ng-model="i.Vendor_Name" style="width:300px" disabled="disabled" ng-show="DisableActivate" />
                               </td>
                               <td>
                                   <input type="text" class="date-range-field" ng-model="i.Vendor_Invoice_No" ng-blur="OnBlurDateChange(i)" ng-disabled="DisableActivate" />
                               </td>
                               <td ng-show="Header.ID <= 0 && (Header.Approval_Status == 5 || Header.Approval_Status == '')">
                                   <select ng-model="i.Condition_Code" ng-change="OnChangeDDLCondition(i)" ng-disabled="DisableActivate">
                                       <option ng-repeat="o in i.ddlCondition" value="{{o.Code}}" ng-selected="{{ o.Selected == true }}">{{o.Name}}
                                       </option>
                                   </select>
                               </td>
                               <td ng-show="Header.ID > 0">{{i.Condition_Name}}</td>
                               <td>{{i.Text}}</td>
                               <td>
                                   <input type="text" ng-model="i.Freight_Cost" ng-disabled="!i.Condition_Name.includes('ZF')" onkeypress="OnlyNumberAlsoDecimals(event)" ng-blur="OnChangeDDLVAT(i, true)" />
                               </td>
                               <td>
                                   <input type="text" ng-model="i.Tax_Base_Amount" onkeypress="OnlyNumberAlsoDecimals(event)" ng-blur="OnChangeDDLVAT(i, true)" ng-disabled="DisableActivate" />
                               </td>
                               <td>
                                   <select ng-model="i.VAT_Type" ng-change="OnChangeDDLVAT(i, true)" ng-disabled="DisableActivate">
                                       <option ng-repeat="o in i.ddlVAT" value="{{o.Code}}" ng-selected="{{ o.Selected == true }}">{{o.Name}}
                                       </option>
                                   </select>
                               </td>
                               <td>
                                   <input type="text" ng-model="i.VAT_No" ng-disabled="i.VAT_Type == 'I0' || Header.ID > 0" />
                               </td>
                               <td>
                                   <input type="text" ng-model="i.VAT_Amount" ng-disabled="i.VAT_Type == 'I0' || Header.ID > 0 || Header.Approval_Status == '7'" ng-blur="OnChangeDDLVAT(i, false)" />
                               </td>
                               <td ng-show="showWHT">
                                   <select ng-model="i.WHT_Type_Code" ng-disabled="!IsTaxVerifier" ng-change="OnChangeDDLVAT(i, true)">
                                       <option ng-repeat="o in i.ddlWHT" value="{{o.Code}}" ng-selected="{{ o.Selected == true }}">{{o.Name}}
                                       </option>
                                   </select>
                               </td>
                               <td ng-show="showWHT">
                                   <input type="text" ng-model="i.WHT_Amount" ng-disabled="!IsTaxVerifier || Header.Approval_Status == '7'" ng-blur="OnChangeDDLVAT(i, false)" />
                               </td>
                               <td>{{i.Total_Amount | number}}</td>
                               <td ng-show="i.File_Name.length <= 0">
                                   <input type="file" ng-model="i.File_Name" ngf-select="SelectFile($files, i)" />
                               </td>
                               <td ng-click="RemoveAttachment(i)" ng-show="(Header.ID == 0 && i.File_Name.length > 0)">{{i.File_Name}}</td>
                               <td ng-show="Header.ID > 0 && i.File_Name.length > 0">
                                   <a target="_blank" href="{{i.Attachment_URL}}">{{i.File_Name}}</a>
                               </td>
                               <td ng-show="Header.ID > 0" style="cursor:pointer;" ng-click="RemoveAttachment(i)">Remove Attachment</td>
                           </tr>
                       </tbody>
                       <tfoot>
                           <tr>
                               <td colspan="14" style="text-align:right;">Grand Total {{ Header.PPJK_Curr }}</td>
                               <td style="text-align:right;" ng-show="Header.ID == 0">{{ Header.Grand_Total | number}}</td>
                               <td style="text-align:right;" ng-show="Header.ID > 0">{{ Header.Grand_Total | number}}</td>
                           </tr>
                       </tfoot>
                   </table>
               </div>
           </div>
           <table class="table2" style="margin-top: 20px;" ng-show="Header.Approval_Status == '7' || Header.Pending_Approver_Role_ID == '16'">
               <thead>
                   <tr>
                       <th>Remark</th>
                       <th>OK</th>
                       <th>Reason OFF Rejection</th>
                   </tr>
               </thead>
               <tbody>
                   <tr ng-repeat="i in Remarks">
                       <td>{{i.Remarks}}</td>
                       <td>
                           <input type="checkbox" ng-model="i.Outcome" ng-click="UpdateLogRemarks(i)" />
                       </td>
                       <td>
                           <input type="text" ng-model="i.Reason_Rejection" ng-disabled="i.Outcome" style="min-width: 95%" ng-blur="UpdateLogRemarks(i)" />
                       </td>
                   </tr>
               </tbody>
           </table>
       </div>
       <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status == '4'">
           <label>
               <span>Comments</span>
               <textarea ng-model="ntx.Comment" class="textarea-field" rows="5"></textarea>
           </label>
           <label ng-show="Header.Approval_Status == '7' || IsReceiverDocs">
               <span>Physical Document Received</span>
               <input type="checkbox" ng-disabled="!IsReceiverDocs" ng-model="IsDocumentReceived" />
           </label>
       </div>
        <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status == '4'">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="1" /> Approve
                <input type="radio" name="SApproval"  ng-model="Outcome" value="2" /> Reject
                <input ng-show="Header.Pending_Approver_Role_ID !== '5'" type="radio" name="SApproval"  ng-model="Outcome" value="3" /> 
                {{Header.Pending_Approver_Role_ID !== '5' ? 'Revise': ''}}
            </label>
        </div>

       <div class="form-style-2" ng-show="Header.ID > 0">
           <uc1:ApprovalHistoryLog runat="server" id="ApprovalHistoryLog" />
       </div>
       <div class="form-style-2">
<%--           <input type="button" value="Submit" ng-click="Submit(4)" ng-show="(IsRequestor|| Header.Approval_Status == '5') && Val_Message.length <= 0" ng-disabled="DisableActivate" />
           <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status == '4'" />--%>

            <input type="button" value="Submit" ng-click="Submit(4)" 
                ng-show="(IsRequestor) && Val_Message.length <= 0" 
                ng-disabled="DisableActivate" />
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status == '4'" />

           <input type="button" value="Close" ng-click="Close()" />
       </div>
   </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Landed Cost
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Landed Cost
</asp:Content>
