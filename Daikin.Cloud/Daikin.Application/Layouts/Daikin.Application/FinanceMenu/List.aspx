<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.FinanceMenu.List" DynamicMasterPageFile="~masterurl/default.master" %>

<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc" TagName="Loading"%>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="Stylesheet" href="../CSS/font-awesome/css/font-awesome.min.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/style.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/daikin.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/jquery-ui.css"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>
    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/FinanceMenu/List_FinanceMenu.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div ng-app="app" ng-controller="ctrl">
        <div id="appModal" class="modal" ng-style="{display: showModal}">
            <div class="modal-content">
                <div class="modal-header" style="display: flow-root !important">
                    <span class="close" ng-click="closeModal()">&times;</span>
                    <h2 style="color: white;">Approval History Log</h2>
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
                <div class="modal-footer" style="display: flow-root !important">
                    <label>Next Approver: {{ Pending_Approver_Name }} - {{Pending_Approver_Role}}</label>
                </div>
            </div>
        </div>
        
        <uc:Loading runat="server" id="Loading" />

        <div class="container">
            <div class="form-style-2">
                <label for="formCategory">
                    <span>Form Category</span>
                    <select class="select-field" ng-change="onChangeFormCategory()" ng-disabled="m_id.length > 0" ng-model="formCategory" ng-options="o as o.Name disable when o.Code=='' for o in ddlFormCategory"></select>
                </label>
            </div>

            <div class="form-style-2" style="float: left;">
                <fieldset>
                    <legend>Entry</legend>
                    <label for="identification" ng-show="isFinancePayment || isFinanceConfirmation">
                        <span>Identification</span>
                        <select name="identification" class="select-field" ng-model="identification" ng-options="o as o.Name for o in ddlIdentification"></select>
                    </label>

                    <label for="bankName">
                        <span>Bank</span>
                        <select name="bankName" class="select-field" ng-model="bankName" ng-options="o as o.Name for o in ddlBankName"></select>
                    </label>

                    <label for="branch" ng-show="isFinancePayment">
                        <span>Branch</span>
                        <select name="branchName" class="select-field" ng-model="branchName" ng-options="o as o.Name for o in ddlBranch"></select>
                    </label>

                    <label>
                        <span>Payment Date</span>
                        <input type="date" class="date-range-field" ng-model="paymentDateFrom" ng-show="m_id.length <= 0" ng-blur="CapturePaymentDate()" />
                        <input type="text" class="date-range-field" ng-model="paymentDt" ng-show="m_id.length > 0" disabled="disabled" datepicker />


                        <div ng-show="isFinanceConfirmation" class="inline-input" style="float: left;">
                            <span style="float: right; padding: 10px">To</span>
                            <input type="text" class="date-range-field" ng-model="paymentDateTo" datepicker />
                        </div>
                    </label>
                </fieldset>
            </div>

            <label ng-show="false">
                <span>Doc No</span>
                <input type="number" class="date-range-field" ng-model="docNoFrom" min="0" />
                <div class="inline-input">
                    &nbsp To &nbsp 
                <input type="number" class="date-range-field" ng-model="docNoTo" />
                </div>
            </label>

            <div class="form-style-2" style="float: left" ng-show="isFinancePayment || isScheduledPayment">
                <fieldset>
                    <legend>Filter Search</legend>
                    <label ng-show="isFinancePayment">
                        <span>Module</span>
                        <select class="select-field" ng-model="module" ng-options="o as o.Name for o in ddlModule"></select>
                    </label>
                    <label ng-show="isFinancePayment">
                        <span>Procurement Department</span>
                        <select class="select-field" ng-model="procdept" ng-options="o as o.Name for o in ddlProcDept"></select>                        
                    </label>
                    <label ng-show="isFinancePayment">
                        <span>Status</span>
                        <select name="statusName" class="select-field" ng-model="status" ng-options="o as o.Name for o in ddlStatus"></select>
                    </label>

                    <label ng-show="isFinancePayment">
                        <span>Due Date</span>
                        <input type="date" class="date-range-field" ng-model="dueDate" />
                    </label>
                    <label ng-show="isFinancePayment">
                        <span>Payment Date</span>
                        <input type="date" class="date-range-field" ng-model="EndDate" value="" />

                        <div class="inline-input" style="float: left;">
                            <span style="float: right; padding: 10px;">To</span>
                            <input type="date" class="date-range-field" ng-model="StartDate" />
                        </div>
                    </label>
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
            </div>

            <div class="form-style-2">
                <table class="table" style="margin-top: 10px; position: relative !important">
                    <thead class="table-primary">
                        <tr>
                            <th ng-show="status.Code == '8' || status.Code =='7'">
                                <input type="checkbox" ng-click="selectAll()" ng-checked="isSelectedAll()" /></th>
                            <th>Nintex No</th>
                            <th>Red Receipt</th>
                            <th width="300">Sequence No</th>
                            <th width="500px">Finance Status</th>
                            <th ng-show="isFinanceConfirmation" style="width: 200px">Payment Date</th>
                            <th ng-show="isFinanceConfirmation || isScheduledPayment">Identification</th>
                            <th>Doc. No</th>
                            <th>Fiscal Year</th>
                            <th>Procurement Department</th>
                            <th>Currency</th>
                            <th>Amount</th>
                            <th>Vendor No.</th>
                            <th>Vendor Name</th>
                            <th>Account Number</th>
                            <th>Account Name</th>
                            <th style="width: 5000px">Run Date</th>
                            <th style="width: 5000px">Posting Date</th>
                            <th ng-show="isFinancePayment">Payment Date</th>
                            <th ng-show="isFinancePayment">Document Received Date</th>
                            <th>Due Date</th>
                            <th>Item Text</th>
                            <th>Branch</th>
                            <th>Bank Name</th>
                            <th>Bene ID</th>
                            <th>PO No.</th>
                            <th>Invoice No</th>
                            <th ng-show="isFinancePayment">SAP Payment No.</th>
                        </tr>
                    </thead>
                    <tbody ng-show="showTable">
                        <tr ng-repeat="i in Items" ng-class="getSelectedClass(i)">
                            <td ng-show="status.Code == '8' || status.Code =='7'">
                                <input type="checkbox" name="selected" ng-checked="i.check" ng-click="updateSelection(i)" />
                            </td>
                            <td>
                                <a target="_blank" ng-show="i.Module_ID == 'M001' || i.Module_ID == 'M002' || i.Module_ID == 'M003' || i.Module_ID == 'M004' || i.Module_ID == 'M012'" href="https://sp3.daikin.co.id:3473/Lists/{{i.List_Name}}/DispForm.aspx?ID={{i.Transaction_List_Item_ID}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.Module_ID == 'M011' && i.List_Name == 'Commercials'" ng-href="/_layouts/15/Daikin.WebApps/Commercials/ServiceCost.aspx?ID={{i.Nintex_No}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.Module_ID == 'M010' && i.List_Name == 'Commercials'" ng-href="/_layouts/15/Daikin.WebApps/Commercials/OutstandingAP.aspx?ID={{i.Nintex_No}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.List_Name == 'Non Commercials'" ng-href="/Lists/Non%20Commercials/DispForm.aspx?ID={{i.Transaction_List_Item_ID}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.Module_ID == 'M019'" ng-href="/Lists/Commercials/DispForm.aspx?ID={{i.Transaction_List_Item_ID}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.Module_ID == 'M020' && isFinanceConfirmation" ng-href="/_Layouts/15/Daikin.WebApps/NonCommercials/POContract.aspx?ID={{i.Nintex_No}}">{{i.Nintex_No}}</a>
                                <a target="_blank" ng-show="i.Module_ID == 'M018' || i.Module_ID == 'M015' && isFinanceConfirmation" ng-href="/Lists/Non%20Commercials/DispForm.aspx?ID={{i.Transaction_List_Item_ID}}">{{i.Nintex_No}}</a>
                            </td>


                            <td ng-show="isFinancePayment">
                                <input type="text" ng-disabled="!i.check" ng-model="i.Red_Receipt" style="width: 100px;" ng-blur="CaptureRedReceipt(i)" />
                            </td>
                            <td ng-show="!isFinancePayment">{{i.Red_Receipt}}</td>
                            <td>{{i.Sequence_Number}}</td>
                            <td>{{i.Finance_Status}}</td>
                            <td ng-show="isFinanceConfirmation">{{ConvertJSONDate(i.Payment_Date) | date : 'dd-MMM-yyyy'}}</td>
                            <td ng-show="isFinanceConfirmation || isScheduledPayment">{{i.Identification}}</td>
                            <td>{{i.Document_Number}}</td>
                            <td>{{i.Fiscal_Year}}</td>
                            <td>{{i.Procurement_Department_Name}}</td>
                            <td>{{i.Currency}}</td>
                            <td>{{i.Amount | number}}</td>
                            <td>{{i.Vendor_Number}}</td>
                            <td>{{i.Vendor_Name}}</td>
                            <td>{{i.Account_Number}}</td>
                            <td>{{i.Account_Name}}</td>
                            <td>{{ConvertJSONDate(i.Run_Date) | date : 'dd-MMM-yyyy'}}</td>
                            <td>{{ConvertJSONDate(i.Posting_Date) | date : 'dd-MMM-yyyy'}}</td>
                            <td ng-show="isFinancePayment">{{ ConvertJSONDate(i.Actual_Payment_Date) | date: 'dd-MMM-yyyy' }}</td>
                            <td ng-show="isFinancePayment">{{ ConvertJSONDate(i.Document_Received_Date) | date: 'dd-MMM-yyyy' }}</td>
                            <td>{{ i.Due_Date.toString().includes('1900') ? '' : i.Due_Date }}</td>
                            <td>{{i.Item_Text}}</td>
                            <td>{{i.Branch}}</td>
                            <td>{{i.Bank_Name}}</td>
                            <td>{{i.Bene_ID}}</td>
                            <td>{{i.PO_No}}</td>
                            <td>{{i.Invoice_No}}</td>
                            <td ng-show="isFinancePayment">{{i.SAP_Payment_No}}</td>
                        </tr>
                    </tbody>
                    <tfoot>
                        <tr>
                            <th colspan="9" style="text-align: left; padding: 10px;">Total</th>
                            <th style="text-align: left">{{Total | number}}</th>
                        </tr>
                        <tr>
                            <th colspan="9" style="text-align: left; padding: 10px;">Grand Total</th>
                            <th style="text-align: left">{{GrandTotal | number}}</th>
                        </tr>
                    </tfoot>
                </table>


                <div class="Pager" style="margin-top: 5px !important; margin-bottom: 10px;">
                </div>

                <div ng-show="isFinancePayment">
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
                </div>

            </div>

        </div>

    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Finance Menu
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Finance Menu
</asp:Content>
