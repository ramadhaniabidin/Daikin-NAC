<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AffiliateClaim.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.ClaimReimbursement.AffiliateClaim" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="Stylesheet" href="../../CSS/font-awesome/css/font-awesome.min.css"/>
    <link type="text/css" rel="Stylesheet" href="../../CSS/style.css?id=<%= Guid.NewGuid().ToString() %>"/>
    <link type="text/css" rel="Stylesheet" href="../../CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>"/>

    <script type="text/javascript" src="../../JS/jquery-3.3.1.min.js"></script>
    <link href="../../CSS/jquery-ui.css" rel="stylesheet" />
    <script type="text/javascript" src="../../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../../JS/angular.min.js"></script>
    <script type="text/javascript" src="../../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../../JS/Modules/ClaimReimbursement/AffiliateClaim.js"></script>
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
                                <td><button ng-click="SelectReference(i)">Select</button></td>
                            </tr>                 
                        </tbody>
                    </table>
                </div>
                <div class="modal-footer" style="display:block !important">
                    <div class="Pager" id="pagerPop" style="margin-top: 5px !important; margin-bottom: 10px;">
                    </div>
                </div>
            </div>
        </div>

        <%--Header--%>
        <div class="form-style-2" style="float: left">
            <label>
                <span>Form Number</span>
                <input type="text" class="input-field" disabled="disabled" ng-model="Header.Form_No" />
            </label>
            <label>
                <span>Request Date</span>
                <input type="text" class="date-range-field" ng-model="Header.Request_Date" datepicker disabled/>
            </label>
            <label>
                <span>Requester Name</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Name" readonly disabled/>
            </label>
            <label>
                <span>Department</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Department" readonly disabled/>
            </label>
            <label ng-hide="true">
                <span>Requester Business Place</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Branch" readonly disabled/>
            </label>
            <label>
                <span>Business Place</span>
                <select class="select-field" ng-model="BussPlace" ng-disabled="!EnableField"
                    ng-options="o as o.Name for o in ListBussPlace">
                </select>
            </label>
            <label>
                <span>Currency</span>
                <select class="select-field" ng-model="Currency" ng-disabled="!EnableField"
                    ng-options="i as i.Name for i in ListCurrency">
                </select>
            </label>
            <label ng-show="IsFinanceVerifier || Header.Index_Approver >= 4">
                <span>Account Holder</span>
                <input type="text" class="input-field" disabled="disabled" 
                    ng-model="VendorBankAffiliate.Bank_Account_Name" />
            </label>
            <label ng-show="IsFinanceVerifier || Header.Index_Approver >= 4">
                <span>Account Number</span>
                <input type="text" class="input-field" disabled="disabled" 
                    ng-model="VendorBankAffiliate.Bank_Account_No" />
            </label>
        </div>

        <div class="form-style-2" style="float: left">
            <label>
                <span>Claim Type</span>
                <select class="select-field" ng-model="ClaimType" ng-disabled="!EnableField" ng-change="onChangeClaimType()"
                    ng-options="i as i.Name for i in ListClaimType">
                </select>
            </label>
            <label>
                <span>Claim Category</span>
                <select class="select-field" ng-model="ClaimCategory" ng-disabled="!EnableField"
                    ng-options="i as i.Name for i in ListClaimCategory">
                </select>
            </label>
            <label>
                <span>Document Date</span>
                <input type="text" class="date-range-field" ng-model="Header.Document_Date" datepicker ng-disabled="!EnableField" ng-change="OnChangeDDLCustomer(Details[0])"/>
            </label>
            <label>
                <span>Supplier</span>
                <select class="select-field" ng-model="VendorAffiliate" ng-disabled="!EnableField"
                    ng-options="i as i.Display_Name for i in ListVendorAffiliate">
                </select>
            </label>
            <label>
                <span>Supplier Invoice No.</span>
                <input type="text" class="input-field" ng-model="Header.Invoice_No" ng-disabled="!EnableField" ng-blur="onChangeInvoiceNo()"/>
            </label>
            <label>
                <span>Assignment</span>
                <input type="text" class="input-field" ng-model="Header.Assignment" readonly disabled/>
            </label>
            <label ng-show="IsFinanceVerifier || Header.Index_Approver >= 4">
                <span>Partner Bank</span>
                <select ng-disabled="!(IsFinanceVerifier && IsCurrentApprover)" class="select-field" ng-model="VendorBankAffiliate" 
                    ng-options="i as i.Partner_Bank for i in ListVendorBankAffiliate">
                </select>
            </label>
            <label ng-show="IsFinanceVerifier || Header.Index_Approver >= 4">
                <span>Bank Name</span>
                <input type="text" class="input-field" disabled="disabled" ng-model="VendorBankAffiliate.Bank_Name" />
            </label>
        </div>
        <%--End Header--%>

        <div style="clear: both;"></div>

        <%--Details--%>
        <div class="form-style-2" style="float: none; width: auto;">
            <div style="overflow-x:auto;">
                <table class="table2" style="margin-top: 10px;">
                    <thead class="table-primary">
                        <tr>
                            <th style="width:60px;">No</th>
                            <th>Customer</th>
                            <th>Customer No.</th>
                            <th>GL Account</th>
                            <th>Material Anaplan</th>
                            <th>Base Amount</th>
                            <th>VAT Code</th>
                            <th>VAT Amount</th>
                            <th>Tax Invoice Number</th>
                            <th>Text</th>
                            <th>WHT Type</th>
                            <th>WHT Amount</th>
                            <th>Total Amount</th>
                            <th ng-show="Header.Approval_Status === 0">Action</th>
                        </tr>                    
                    </thead>
                    <tbody>
                        <tr ng-repeat="detail in Details">
                            <td style="text-align:center;">{{detail.No}}</td>
                            <td style="text-align:center;">
                                <select ng-model="detail.Customer_Name" ng-change="OnChangeDDLCustomer(detail)" ng-disabled="!EnableField">
                                    <option ng-repeat="i in detail.ddlCustomer" value="{{i.Name}}" ng-selected="{{i.Selected == true}}">
                                        {{i.Display_Name}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.Customer_No}}</td>
                            <td style="text-align:center;">{{detail.GL}}</td>
                            <td style="text-align:center;">{{detail.Material}}</td>
                            <td>
                                <input type="text" ng-model="detail.Tax_Base" onkeypress="OnlyNumberAlsoDecimals(event)" ng-blur="OnChangeDDLVAT(detail, true)" ng-disabled="!EnableField"/>
                            </td>
                            <td style="text-align:center">
                                <select ng-model="detail.Tax_Code" ng-change="OnChangeDDLVAT(detail, true)" ng-disabled="!EnableField">
                                    <option ng-repeat="i in detail.ddlVAT" value="{{i.Title}}">
                                        {{i.Title}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.VAT_Amount}}</td>
                            <td style="text-align:center;" ng-show="detail.Tax_Code !== 'I0'">
                                <input type="text" ng-model="detail.Tax_Invoice_Number" ng-disabled="!EnableField"/>
                            </td>
                            <td style="text-align:center;white-space: nowrap" ng-show="detail.Tax_Code === 'I0'">
                                {{detail.Tax_Invoice_Number}}
                            </td>
                            <td style="text-align:center; white-space: nowrap">{{detail.Texting}}</td>
                            <td style="text-align:center;">
                                <select ng-model="detail.WHT_Type" ng-change="OnChangeDDLVAT(detail, true)" ng-disabled="!(IsCurrentApprover && IsTaxVerifier)">
                                    <option ng-repeat="i in detail.ddlWHT" value="{{i.Title}}">
                                        {{i.Type}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.WHT_Amount}}</td>
                            <td style="text-align:center;">{{detail.Total_Amount}}</td>
                            <td ng-show="Header.Approval_Status === 0">
                                <button type='button' 
                                    ng-show="$index > 0" 
                                    ng-click='deleteRow($index);'> 
                                    <i class="fa fa-trash"></i>
                                </button>
                            </td>
                        </tr>
                    </tbody>
                    <tfoot>
                        <tr>
                            <td style="text-align:center;padding: 8px;">
                                <button type='button' title="Add New Row" ng-click="addDetail()" ng-disabled="!EnableField">
                                     <i class="fa fa-plus"></i>
                                </button>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="13" style="text-align:right;">Total Tax Base Amount: {{ Header.Total_Tax_Base | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="13" style="text-align:right;">Total WHT Amount: {{ Header.Total_WHT_Amount | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="13" style="text-align:right;">Total VAT Amount: {{ Header.Total_VAT_Amount | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="13" style="text-align:right;">Grand Total: {{ Header.Grand_Total | number }}</td>
                        </tr>
                    </tfoot>
                </table>
            </div>

        </div>
        <%--End Details--%>

        <%--Mandatory Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" ng-show="true" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th colspan="2" width="80%">Mandatory Attachments</th>  
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody> 
                    <tr ng-repeat="mattc in MandatoryAttachments">
                        <td>{{mattc.Document_Title}}</td>
                        <td>
                            <input ng-show="!(mattc.Attachment_FileName)" type="file" ngf-select="SelectFile($files, mattc)" ng-disabled="!Enabled"/>
                            <a ng-show="(mattc.File_Url)" target="_blank" ng-href="{{mattc.File_Url}}">{{mattc.Attachment_FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center">
                            <button type='button' ng-click='DeleteAttachment($index, mattc);' title="Delete Attachment" ng-disabled="!Enabled"><i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End Mandatory Attachment--%>

        <%--Optional Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th colspan="2" width="80%">Optional Attachments</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="mattc in OptionalAttachments">
                        <td>{{mattc.Document_Title}}</td>
                        <td>
                            <input ng-show="!(mattc.Attachment_FileName)" type="file" ngf-select="SelectFile($files, mattc)" ng-disabled="!Enabled"/>
                            <a ng-show="(mattc.File_Url)" target="_blank" ng-href="{{mattc.File_Url}}">{{mattc.Attachment_FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachment($index, mattc);' title="Delete Attachment" ng-disabled="!Enabled"><i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End Optional Attachment--%>

        <div class="form-style-2" ng-show="IsDocumentReceiver || Header.Index_Approver >= 3">
            <label>
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!(IsDocumentReceiver && IsCurrentApprover)" ng-model="IsDocumentReceived" />
            </label>
        </div>

        <div class="form-style-2" ng-show="Header.Approval_Status === 4 && IsCurrentApprover">
            <label>
                <span>Comments</span>
                <textarea ng-model="ntx.Comment" class="textarea-field" rows="5"></textarea>
            </label>
        </div>
        <div class="form-style-2" ng-show="Header.Approval_Status === 4 && IsCurrentApprover">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="1" /> Approve
                <input type="radio" name="SApproval"  ng-model="Outcome" value="2" /> Reject
                <input type="radio" name="SApproval"  ng-model="Outcome" value="3" /> Revise
            </label>
        </div>
        <div class="form-style-2">
            <input type="button" value="Submit" ng-click="Submit()" ng-show="IsRequestor && [0, 5].indexOf(Header.Approval_Status) >= 0"/>
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status === 4"/>
            <input type="button" value="Close" ng-click="Close()" ng-show="IsRequestor"/>
            <input type="button" value="Close" ng-click="CloseApproval()" ng-show="IsCurrentApprover"/>
        </div>


        <%--History log--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" ng-show="HistoryLog.length" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Role</th>
                        <th>Action</th>
                        <th>Comment</th>
                        <th>Action Date</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="log in HistoryLog">
                        <td>{{log.Personal_Name}}</td>
                        <td>{{log.Position}}</td>
                        <td>{{log.Action_Name}}</td>
                        <td>{{log.Comments}}</td>
                        <td>{{log.Action_Date}}</td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End history log--%>
    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Affiliate Fully Claim
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Affiliate Fully Claim
</asp:Content>
