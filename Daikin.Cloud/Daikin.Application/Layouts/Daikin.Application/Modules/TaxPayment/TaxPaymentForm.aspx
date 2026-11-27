<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TaxPaymentForm.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.TaxPayment.TaxPaymentForm" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="stylesheet" href="../../CSS/font-awesome/css/font-awesome.min.css"/>
    <link type="text/css" rel="stylesheet" href="../../CSS/style.css?id=<%= Guid.NewGuid().ToString() %>"/>
    <link type="text/css" rel="stylesheet" href="../../CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>"/>


    <script type="text/javascript" src="../../JS/jquery-3.3.1.min.js"></script>
    <link href="../../CSS/jquery-ui.css" rel="stylesheet" />
    <script type="text/javascript" src="../../JS/jquery-ui.min.js"></script>


    <script type="text/javascript" src="../../JS/angular.min.js"></script>
    <script type="text/javascript" src="../../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../../JS/Modules/TaxPayment/TaxTypeForm.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <uc1:Loading runat="server" id="Loading" />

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
        </div>

        <div class="form-style-2" style="float: left">
            <label style="display: flex;">
                <span>Tax Category</span>
                <select class="select-field" ng-model="TaxCategory" ng-disabled="!EnableField" ng-change="OnChangeTaxCategory()"
                    ng-options="t as t.display for t in taxCategories">
                </select>
                <span ng-show="invalidTaxCategory" style="color: red; padding-left: 2.5%">
                    Tax category is required.
                </span>
            </label>

            <label style="display: flex;">
                <span>Month</span>
                <select class="select-field" ng-model="Month" ng-disabled="!EnableField" ng-change="OnChangeMonthOptions()"
                    ng-options="m as m.name for m in months">
                </select>
                <span ng-show="invalidMonth" style="color: red; padding-left: 2.5%">
                    Month is required.
                </span>
            </label>

            <label style="display: flex;">
                <span>Year</span>
                <select class="select-field" ng-model="Year" ng-disabled="!EnableField" ng-change="OnChangeYearOptions()"
                    ng-options="y as y.display for y in years">
                </select>
                <span ng-show="invalidYear" style="color: red; padding-left: 2.5%">
                    Year is required.
                </span>
            </label>

            <label style="display: flex;">
                <span>Total Amount <span style="color:red">*</span></span>
                <input class="input-field" type="text" ng-model="Header.Total_Amount" 
                       onkeypress="OnlyNumberAlsoDecimals(event)" ng-blur="OnChangeAmount()" ng-disabled="!EnableField"/>
                <span ng-show="invalidAmount" style="color: red; padding-left: 2.5%">
                    Total Amount is required.
                </span>
            </label>
        </div>
        <%--End Header--%>

        <div style="clear: both;"></div>

        <%--Details--%>
        <div class="form-style-2" style="float: none; width: auto;">
            <div style="overflow-x:auto;">
                <table class="table2" ng-style="{'width':MaxContent}">
                    <thead class="table-primary">
                        <tr>
                            <th style="width:60px;">No</th>
                            <th>Billing Code</th>
                            <th>Tax Type</th>
                            <th>Tax Code</th>
                            <th>GL Description</th>
                            <th>Description</th>
                            <th>Amount</th>
                            <th ng-show="Header.Approval_Status === 0">Action</th>
                        </tr>   
                    </thead>
                    <tbody>
                        <tr ng-repeat="detail in Details track by $index">
                            <td style="text-align:center;">{{$index + 1}}</td>
                            <td style="text-align:center;">
                                <input type="text" ng-model="detail.Billing_Code" name="billing_code_{{$index + 1}}" ng-change="OnChangeBillingCode($index)" ng-disabled="!EnableField"/>
                            </td>
                            <td style="text-align:center">
                                <select 
                                    name="tax_type_{{$index + 1}}"
                                    ng-model="detail.Tax_Type" 
                                    ng-change="OnChangeTaxType(detail, $index)"
                                    ng-options="i as i.display for i in detail.Tax_Type_Options"
                                    ng-disabled="!EnableField">
                                </select>
                            </td>
                            <td style="text-align:center">
                                <select 
                                    name="tax_code_{{$index + 1}}"
                                    ng-model="detail.Tax_Code"
                                    ng-options="i as i.display for i in detail.Tax_Code_Options"
                                    ng-change="OnChangeTaxCode(detail, $index)"
                                    ng-disabled="!EnableField">
                                </select>
                            </td>
                            <td style="text-align:center;">
                                <span ng-show="detail.Tax_Code.id != 22 && detail.GL.code">{{detail.GL.display}}</span>
                                <select 
                                    name="gl_{{$index + 1}}"
                                    ng-show="detail.Tax_Code.id == 22" 
                                    ng-model="detail.GL"
                                    ng-options="i as i.display for i in detail.GL_Options"
                                    ng-change="OnChangeGLOptions(detail, $index)"
                                    ng-disabled="!EnableField">

                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.Description}}</td>
                            <td>
                                <input name="amount_{{$index + 1}}" type="text" 
                                    ng-model="detail.Amount" 
                                    onkeypress="OnlyNumberAlsoDecimals(event)" 
                                    ng-blur="OnChangeDetailAmount(detail, $index)"
                                    ng-disabled="!EnableField"/>
                            </td>
                            <td ng-show="Header.Approval_Status === 0">
                                <button type='button' ng-click='DeleteDetailRow($index);' ng-show="$index >= 1" ng-disabled="!EnableField"> 
                                    <i class="fa fa-trash"></i>
                                </button>
                            </td>
                        </tr>
                    </tbody>

                    <tfoot>
                        <tr ng-show="canInsert">
                            <td style="text-align:center;padding: 8px;">
                                <button type='button' title="Add New Row" ng-click="AddDetail()" ng-disabled="!EnableField">
                                     <i class="fa fa-plus"></i>
                                </button>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7" style="text-align:right;">Grand Total: {{ Header.Grand_Total | number }}</td>
                        </tr>
                    </tfoot>
                </table>
            </div>
        </div>
        <%--End Details--%>

        <%--Kode Biling Coretax Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <span ng-show="invalidAttachment['Kode Billing Coretax']" style="color: red;">Attachment "Kode Billing Coretax" is required</span>
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>Kode Billing Coretax</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="att in Attachments['Kode Billing Coretax'] track by $index">
                        <td>
                            <input type="file" ngf-select="SelectFile($files, att)" ng-disabled="!att.EnableInput" 
                                accept=".pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .txt, .csv"/>
                            <a ng-show="(att.File_Url)" target="_blank" ng-href="{{att.File_Url}}">{{att.FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachmentRow($index, "Kode Billing Coretax");' 
                                title="Delete Attachment" 
                                ng-disabled="!att.EnableDelete"><i class="fa fa-trash"></i>

                            </button>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td style="padding: 8px;">
                            <button type='button' title="Add New Row" ng-click="AddAttachment('Kode Billing Coretax')" ng-disabled="!EnableField">
                                <i class="fa fa-plus"></i>
                            </button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
        <%--End Kode Biling Coretax Attachment--%>

        <%--Detail Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <span ng-show="invalidAttachment['Detail']" style="color: red;"> Attachment "Detail" is required</span>
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>Detail</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="att in Attachments.Detail track by $index">
                        <td>
                            <input type="file" ngf-select="SelectFile($files, att)" ng-disabled="!att.EnableInput" 
                                accept=".pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .txt, .csv"/>
                            <a ng-show="(att.File_Url)" target="_blank" ng-href="{{att.File_Url}}">{{att.FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachmentRow($index, "Detail");' 
                                title="Delete Attachment" 
                                ng-disabled="!att.EnableDelete"><i class="fa fa-trash"></i>

                            </button>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td style="padding: 8px;">
                            <button type='button' title="Add New Row" ng-click="AddAttachment('Detail')" ng-disabled="!EnableField">
                                <i class="fa fa-plus"></i>
                            </button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
        <%--End Detail Attachment--%>

        <%--BPN Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <span ng-show="invalidAttachment['BPN']" style="color: red;"> Attachment "BPN" is required</span>
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>BPN</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="att in Attachments.BPN track by $index">
                        <td>
                            <input type="file" ngf-select="SelectFile($files, att)" ng-disabled="!att.EnableInput" 
                                accept=".pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .txt, .csv"/>
                            <a ng-show="(att.File_Url)" target="_blank" ng-href="{{att.File_Url}}">{{att.FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachmentRow($index, "BPN");' 
                                title="Delete Attachment" 
                                ng-disabled="!att.EnableDelete"><i class="fa fa-trash"></i>

                            </button>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td style="padding: 8px;">
                            <button type='button' title="Add New Row" ng-click="AddAttachment('BPN')" ng-disabled="!EnableField">
                                <i class="fa fa-plus"></i>
                            </button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
        <%--End BPN Attachment--%>

        <%--STP Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>STP</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="att in Attachments.STP track by $index">
                        <td>
                            <input type="file" ngf-select="SelectFile($files, att)" ng-disabled="!att.EnableInput" 
                                accept=".pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .txt, .csv"/>
                            <a ng-show="(att.File_Url)" target="_blank" ng-href="{{att.File_Url}}">{{att.FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachmentRow($index, "STP");' 
                                title="Delete Attachment" 
                                ng-disabled="!att.EnableDelete"><i class="fa fa-trash"></i>

                            </button>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td style="padding: 8px;">
                            <button type='button' title="Add New Row" ng-click="AddAttachment('STP')" ng-disabled="!EnableField">
                                <i class="fa fa-plus"></i>
                            </button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
        <%--End STP Attachment--%>

        <%--SKPKB Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>SKPKB</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="att in Attachments.SKPKB track by $index">
                        <td>
                            <input type="file" ngf-select="SelectFile($files, att)" ng-disabled="!att.EnableInput" 
                                accept=".pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .txt, .csv"/>
                            <a ng-show="(att.File_Url)" target="_blank" ng-href="{{att.File_Url}}">{{att.FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachmentRow($index, "SKPKB");' 
                                title="Delete Attachment" 
                                ng-disabled="!att.EnableDelete"><i class="fa fa-trash"></i>

                            </button>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td style="padding: 8px;">
                            <button type='button' title="Add New Row" ng-click="AddAttachment('SKPKB')" ng-disabled="!EnableField">
                                <i class="fa fa-plus"></i>
                            </button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
        <%--End SKPKB Attachment--%>

        <%--Receiver document checkbox--%>
        <div class="form-style-2" ng-show="IsDocumentReceiver || Header.Approval_Status === 7">
            <label>
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!(IsDocumentReceiver && IsCurrentApprover)" ng-model="IsDocumentReceived" />
            </label>
        </div>
        <%--End Receiver document checkbox--%>

        <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status === 4">
            <label>
                <span>Comments</span>
                <textarea ng-model="Comment" class="textarea-field" rows="5"></textarea>
            </label>
        </div>

        <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status === 4">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="Approve" /> Approve
                <input type="radio" name="SApproval"  ng-model="Outcome" value="Reject" /> Reject
                <input type="radio" name="SApproval"  ng-model="Outcome" value="Revise" /> Revise
            </label>
        </div>


        <div class="form-style-2" ng-show="Header.ID > 0 && Logs.length > 0">
            <uc1:ApprovalHistoryLog runat="server" id="ApprovalHistoryLog" />
        </div>

        <div class="form-style-2">
            <%--<input type="button" value="Submit" ng-click="Submit()" ng-show="IsRequestor && [0, 5].indexOf(Header.Approval_Status) >= 0"/>--%>
            <input type="button" value="Submit" ng-click="Submit()" ng-show="[0, 5].indexOf(Header.Approval_Status) >= 0"/>
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status === 4"/>
            <input type="button" value="Close" ng-click="Close()" ng-show="IsRequestor"/>
            <input type="button" value="Close" ng-click="CloseApproval()" ng-show="IsCurrentApprover"/>
        </div>

    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Tax Payment Form
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Tax Payment Form
</asp:Content>
