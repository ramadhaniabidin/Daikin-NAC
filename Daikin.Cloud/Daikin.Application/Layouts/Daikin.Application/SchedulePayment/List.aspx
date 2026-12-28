<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.SchedulePayment.List" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc" TagName="Loading" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="Stylesheet" href="../CSS/fontawesome.min.css" />
    <link type="text/css" rel="Stylesheet" href="../CSS/style.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/daikin.css"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <link type="text/css" rel="Stylesheet" href="../CSS/jquery-ui.css"/>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/SchedulePayment/SchedulePaymentList.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div ng-app="app" ng-controller="ctrl">
        <div id="appModal" class="modal" ng-style="{display: showModal}">
            <div class="modal-content">
                <div class="modal-header">
                    <span class="close" ng-click="closeModal()">&times;</span>
                    <h2 style="color: white;">Approval History Log - {{ Module_Name }} - {{ Nintex_No }}</h2>
                </div>
                <div class="modal-body">
                    <table class="table">
                        <thead class="table-primary" style="font-size: 12px;">
                            <tr>
                                <th>Person</th>
                                <th>Role</th>
                                <th>Comments</th>
                                <th>Action</th>
                                <th>Date</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr ng-repeat="i in Logs">
                                <td bgcolor="{{i.colorCode}}">{{i.Personal_Name}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Position}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Comments}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Action_Name}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Action_Date}}</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="modal-footer">
                    <label>Next Approver: {{ Pending_Approver_Name }} - {{Pending_Approver_Role}}</label>
                </div>
            </div>
        </div>

        <uc:Loading runat="server" id="Loading" />

        <div class="container">
            <div class="form-style-2" style="float: left;">
                <label for="bankName">
                    <span>Bank</span>
                    <select name="bankName" class="select-field" ng-model="bankName" ng-options="o as o.Name for o in ddlBankName"></select>
                </label>
                <label>
                    <span>Search By</span>
                    <select name="SearchBy" class="select-field" ng-model="SearchBy" ng-options="o as o.Name for o in ddlSearchBy"></select>
                </label>
                <label>
                    <span>Keywords</span>
                    <input type="text" class="input-field" ng-model="Keywords" ng-keypress="SearchHelper($event)" />
                    <input type="button" value="Search" ng-click="List_Data(1)" />
                </label>
                <label>
                    <span>Payment Date</span>
                    <input type="text" class="date-range-field" ng-model="paymentDateEnd" datepicker readonly="readonly"/>

                    <div class="inline-input" style="float: left;">
                        <span style="float: right; padding: 10px">To</span>
                        <input type="text" class="date-range-field" ng-model="paymentDateFrom" datepicker readonly="readonly"/>
                    </div>

                    <%--<input type="date" class="date-range-field" ng-model="paymentDateFrom" ng-blur="CapturePaymentDate()" />--%>
                    <%--<input type="text" class="date-range-field" ng-model="paymentDt" ng-show="m_id.length > 0" disabled="disabled" datepicker />--%>
                </label>
            </div>

            <%--<div class="form-style-2" style="float: left;">
                <fieldset>
                    <legend>Filter Search</legend>
                    <label>
                        <span>Search By</span>
                        <select name="SearchBy" class="select-field" ng-model="SearchBy" ng-options="o as o.Name for o in ddlSearchBy"></select>
                    </label>
                    <label>
                        <span>Keywords</span>
                        <input type="text" class="input-field" ng-model="Keywords" ng-keypress="SearchHelper($event)" />
                        <input type="button" value="Search" ng-click="GetList(1)" />
                    </label>
                </fieldset>
            </div>--%>

            <div class="form-style-2" style="width: 100%;">
                <table class="table" style="margin-top: 10px; position: relative !important">
                    <thead class="table-primary">
                        <tr>
                            <th>Title</th>
                            <th>Payment Date</th>
                            <th>Currency</th>
                            <th>Amount</th>
                            <th>Bank</th>
                            <th>Approval Date</th>
                            <th>Approval Status</th>
                        </tr>
                    </thead>

                    <tbody>
                        <tr ng-repeat="i in Items" ng-class="getSelectedClass(i)">
                            <td><a ng-href="https://sp3.daikin.co.id:8443/Lists/Scheduled%20Payment/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a></td>
                            <td>{{i.Payment_Date}}</td>
                            <td>{{i.Currency}}</td>
                            <td>{{i.Amount | number}}</td>
                            <td>{{i.Bank_Name}}</td>
                            <td>{{i.Approval_Date}}</td>
                            <td style="cursor: pointer;" ng-click="ApprovalLog(i.Form_No)">{{i.Approval_Status}}</td>
                        </tr>
                    </tbody>

                    <tfoot>
                        <tr>
                            <th colspan="3" style="text-align: left; padding: 10px;">Total</th>
                            <th style="text-align: left">{{Total | number}}</th>
                        </tr>
                        <tr>
                            <th colspan="3" style="text-align: left; padding: 10px;">Grand Total</th>
                            <th style="text-align: left">{{GrandTotal | number}}</th>
                        </tr>

                    </tfoot>
                </table>

                <div class="Pager" style="margin-top: 5px !important; margin-bottom: 10px;">
                </div>
<%--                <div ng-show="isFinancePayment">
                    <input type="button" ng-click="onClickExportToExcel()" class="excel" value="Export to Excel" />
                    <input type="button" ng-click="GeneratePaymentVoucher()" class="excel" value="Generate Payment Voucher ({{ ItemSelected.length }})" />
                    <input type="button" ng-click="GeneratePaymentVoucherAll()" class="excel" value="Generate Payment Voucher All" />
                    <button type="button" ng-click="onClickProcessPayment()" ng-disabled="status.Code !== '8'">Process</button>
                </div>
                <div ng-show="isFinanceConfirmation">
                    <button type="button" ng-click="onClickConfirmPayment('7')">Paid</button>
                    <button type="button" ng-click="PaidAllOnce()">Paid All</button>
                    <button type="button" ng-click="onClickConfirmPayment('5')" class="cancel">Reject(Open for payment)</button>
                    <input type="button" ng-click="onClickExportToExcel()" class="excel" value="Export to Excel" />
                </div>
                <div ng-show="isScheduledPayment">
                    <input type="button" ng-click="onClickExportToExcel()" class="excel" value="Export to Excel" />
                    <input type="button" ng-click="WorkflowHistoryLog()" value="Approval Log" />

                    <input type="button" value="Reschedule ({{ ItemSelected.length }})" class="cancel" ng-click="ReschedulePayment()" />
                    <input type="button" value="Submit to Approval" ng-click="ProceedToApproval('Regular')" />
                    <input type="button" value="Submit AutoDebet" ng-click="ProceedToApproval('Auto Debet')" />
                </div>--%>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Schedule Payment
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Schedule Payment
</asp:Content>
