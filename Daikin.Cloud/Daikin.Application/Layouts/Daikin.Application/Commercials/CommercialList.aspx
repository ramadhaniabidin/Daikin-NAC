<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CommercialList.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Commercials.CommercialList" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <link type="text/css" rel="Stylesheet" href="../CSS/jquery-ui.css"/>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>
    <link type="text/css" rel="Stylesheet" href="../CSS/style.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/daikin.css"/>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/Commercials/List.js?id=<%= Guid.NewGuid().ToString() %>"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <%--The Modal--%>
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
                  <%--<label ng-show="Approval_Status != '4'">Next Approver: {{ Approval_Status_Name }}</label>--%>
                </div>
            </div>
        </div>
        <uc1:Loading runat="server" id="Loading" />
        <button class="collapsible" style="margin-top: 5px; padding: 10px;">Filter Search</button>

        <div class="content">
            <div class="form-style-2" style="float: left;">
                <label>
                  <span>Module</span>
                  <select class="select-field" ng-model="Module" ng-change="onChangeDDLModule()" ng-options="o as o.Name for o in ddlModule"></select>
                </label>
                <label ng-show="['M010','M011'].indexOf(Module.Code) >= 0">
                  <span>Plant</span>
                  <select class="select-field" ng-model="plant" ng-options="o as o.Name for o in dllPlants"></select>
                </label>
                <label>
                  <span>Pending Approver Role</span>
                  <select class="select-field" ng-model="PendingApproverRole" ng-options="o as o.Position_Name for o in ddlPendingApprover"></select>
                </label>
                <label>
                  <span>Branch</span>
                  <select class="select-field" ng-model="Branch" ng-options="o as o.Name for o in ddlBranch"></select>
                </label>
                <label ng-show="Module.Code !== 'M025'">
                  <span>Payment Status</span>
                  <select class="select-field" ng-model="PaymentStatus" ng-options="o as o.Name for o in ddlPaymentStatus"></select>
                </label>
            </div>

            <div class="form-style-2" style="float: left;">
                <label>
                  <span>Status</span>
                  <select class="select-field" ng-model="PostingStatus" ng-options="o as o.Name for o in ddlPostingStatus"></select>
                </label>
                <label>
                  <span>Filter By</span>
                  <select class="select-field" ng-model="FilterBy" ng-options="o as o.Name for o in ddlFilterBy"></select>
                </label>
                <label>
                  <span>Search By</span>
                  <select class="select-field" ng-model="SearchBy" ng-options="o as o.Name for o in ddlSearchBy"></select>
                </label>
                <label>
                  <span>Keywords</span>
                  <input type="text" ng-model="Keywords" class="input-field" ng-keypress="SearchHelper($event)" />
                </label>
                <label>
                  <span>Period</span>
                  <input type="text" class="date-range-field" ng-model="Date.End" datepicker />
                  <div class="inline-input" style="float: left;">
                    <span style="float: right; padding: 10px">To</span>
                    <input type="text" class="date-range-field" ng-model="Date.Start" datepicker />
                  </div>
                  <button type="button" class="btn btn-primary" ng-click="Search()">Search</button>
                </label>
            </div>
        </div>

        <div class="form-style-2">
          <button type="button" class="btn btn-primary" ng-click="Received()" ng-disabled="selected.length <= 0">Document Received </button>
          <button type="button" class="btn btn-primary" ng-disabled="Module.Code=='M019'" ng-click="CreateNewForm()">(+) Create New Form</button>
        </div>

        <table class="table" ng-show="['M010','M011'].indexOf(Module.Code) >= 0">
            <thead class="table-primary" style="font-size: 12px;">
                <tr>
                  <th>
                    <input type="checkbox" ng-click="selectAll($event)" ng-checked="isSelectedAll()" />
                  </th>
                  <th>No</th>
                  <th>Nintex number</th>
                  <th>Requester</th>
                  <th ng-show="Module.Code == 'M010'">Factory</th>
                  <th>Created Date</th>
                  <th ng-show="Module.Code == 'M010'">Curr</th>
                  <th>Amount</th>
                  <th>Approval Date</th>
                  <th>Posting Date</th>
                  <th>Scheduled Payment Date</th>
                  <th>Actual Payment Date</th>
                  <th>Approval Status</th>
                </tr>
            </thead>
            <tbody>
                <tr ng-repeat="i in Items" ng-class="getSelectedClass(i)">
                    <td>
                        <input type="checkbox" name="selected" ng-checked="isSelected(i.Item_ID)" ng-disabled="i.Current_Index_Approver != 2" ng-click="updateSelection($event, i.Item_ID)" />
                    </td>
                    <td bgcolor="{{i.colorCode}}">{{i.No}}</td>
                    <td bgcolor="{{i.colorCode}}" ng-show="Module.Code == 'M011'">
                        <a target="_blank" ng-if="!i.Is_New" ng-href="https://sp3.daikin.co.id:8443/_layouts/15/Daikin.WebApps/Commercials/ServiceCost.aspx?ID={{i.Form_No}}">{{i.Form_No}}</a>
                        <a target="_blank" ng-if="i.Is_New" ng-href="/_layouts/15/Daikin.Application/Commercials/ServiceCost.aspx?ID={{i.Form_No}}">{{i.Form_No}}</a>
                    </td>
                    <td bgcolor="{{i.colorCode}}" ng-show="Module.Code == 'M010'">
                        <a target="_blank" ng-if="!i.Is_New" ng-href="https://sp3.daikin.co.id:8443/_layouts/15/Daikin.WebApps/Commercials/OutstandingAP.aspx?ID={{i.Form_No}}">{{i.Form_No}}</a>
                        <a target="_blank" ng-if="i.Is_New" ng-href="/_layouts/15/Daikin.Application/Commercials/OutstandingAP.aspx?ID={{i.Form_No}}">{{i.Form_No}}</a>
                    </td>
                    <td bgcolor="{{i.colorCode}}">{{i.Requester_Name}}</td>
                    <td ng-show="Module.Code == 'M010'">{{i.Factory}}</td>
                    <td bgcolor="{{i.colorCode}}">{{i.Created_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                    <td ng-show="Module.Code == 'M010'" bgcolor="{{i.colorCode}}">{{i.Currency}}</td>
                    <td style="text-align: right" ng-show="Module.Code == 'M011'" bgcolor="{{i.colorCode}}">{{i.Grand_Total | number}}</td>
                    <td style="text-align: right" ng-show="Module.Code == 'M010'" bgcolor="{{i.colorCode}}">{{i.Grand_Total_Curr | number}}</td>
                    <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date !== null" bgcolor="{{i.colorCode}}">
                        <a>{{i.Approval_Date | date : 'dd-MMM-yyyy HH:mm'}}</a>
                    </td>
                    <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date === null" bgcolor="{{i.colorCode}}">
                        <a>{{ i.Approval_Status_Name }}</a>
                    </td>
                    <td bgcolor="{{i.colorCode}}">{{i.Posting_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                    <td bgcolor="{{i.colorCode}}">{{i.Scheduled_Payment_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                    <td bgcolor="{{i.colorCode}}">{{i.Actual_Payment_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                    <td bgcolor="{{i.colorCode}}">{{i.Approval_Status_Name}}</td>
                </tr>
            </tbody>
            <tfoot>
                <tr>
                    <th colspan="{{colspan}}" style="text-align: right; padding: 10px">Total</th>
                    <th style="text-align: right">{{Total | number}}</th>
                </tr>
                <tr>
                    <th colspan="{{colspan}}" style="text-align: right; padding: 10px">Grand Total</th>
                    <th style="text-align: right">{{GrandTotal | number}}</th>
                </tr>
            </tfoot>
        </table>

        <table class="table" ng-show="Module.Code=='M025'">
            <thead class="table-primary" style="font-size: 12px;">
                <tr>
                    <th>No.</th>
                    <th>Form No</th>
                    <th>Requester</th>
                    <th>PIB Number</th>
                    <th>PEN Number</th>
                    <th>Branch</th>
                    <th>Total</th>
                    <th>Approval Status</th>
                    <th>Created Date</th>
                </tr>
            </thead>
            <tbody>
                <tr ng-repeat="i in ItemsPIB">
                    <td>{{ i.No }}</td>
                    <td ng-if="i.ID <= 1721 && i.Can_Edit == 0">
                        <a target="_blank" ng-href="https://sp3.daikin.co.id:8443/Lists/PIB/DispForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>
                    <td ng-if="i.ID <= 1721 && i.Can_Edit == 1">
                        <a target="_blank" ng-href="https://sp3.daikin.co.id:8443/Lists/PIB/EditForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>
                    <td ng-if="i.ID > 1721 && i.Can_Edit == 0">
                        <a target="_blank" ng-href="/Lists/PIB/DispForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>
                    <td ng-if="i.ID > 1721 && i.Can_Edit == 1">
                        <a target="_blank" ng-href="/Lists/PIB/EditForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>

                    <td>{{i.Requester_Name}}</td>
                    <td>{{i.PIB_Number}}</td>
                    <td>{{i.PEN_Number}}</td>
                    <td>{{i.Branch}}</td>
                    <td>{{i.Total | number}}</td>
                    <td style="cursor: pointer" ng-click="ApproverLog(i)">
                        <a>{{ i.Approval_Status }}</a>
                    </td>
                    <td>{{i.Created_Time}}</td>
                </tr>
      </tbody>
    </table>

        <table class="table" ng-show="Module.Code=='M019' || Module.Code=='M026'">
            <thead class="table-primary" style="font-size: 12px;">
                <tr>
                    <th>No</th>
                    <th>SAP PO number</th>
                    <th>Sales Force PO Number</th>
                    <th>Doc. Date PO</th>
                    <th>Requester</th>
                    <th>Branch</th>
                    <th>Vendor</th>
                    <th>Created Date</th>
                    <th>Amount</th>
                    <th>Attachment</th>
                    <th>Approval Date</th>
                    <th>MIGO Date</th>
                    <th>Posting Date</th>
                    <th>MIRO Date</th>
                    <th>Approval Status</th>
                </tr>
            </thead>
            <tbody>
                <tr ng-repeat="i in ItemsSubcon">
                    <td>{{ i.No }}</td>
                    <td ng-show="i.Can_Edit == 1">
                        <a ng-show="i.Is_New == 'Yes'" target="_blank" href="/Lists/PO Subcon/EditForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                        <a ng-show="i.Is_New == 'No'" target="_blank" href="https://sp3.daikin.co.id:8443/Lists/Commercials/EditForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>
                    <td ng-show="i.Can_Edit == 0">
                        <a ng-show="i.Is_New == 'Yes'" target="_blank" href="/Lists/PO Subcon/DispForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                        <a ng-show="i.Is_New == 'No'" target="_blank" href="https://sp3.daikin.co.id:8443/Lists/Commercials/DispForm.aspx?ID={{i.Item_ID}}">{{i.Form_No}}</a>
                    </td>
                    <td>{{i.PO_Number_Sales_Force}}</td>
                    <td>{{ i.Document_Date }}</td>
                    <td>{{ i.Requester_Name }}</td>
                    <td>{{ i.Requester_Branch }}</td>
                    <td>{{ i.Vendor_Name }}</td>
                    <td>{{ i.Created_Date}}</td>
                    <td>{{ i.Grand_Total | number}}</td>
                    <td align="center">
                        <a ng-show="i.Attachment_Url !== ''" target="_blank" style="cursor: pointer" href="{{ i.Attachment_Url }}">Link</a>
                    </td>
                    <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date !== ''" bgcolor="{{i.colorCode}}">
                        <a>{{i.Approval_Date | date : 'dd-MMM-yyyy HH:mm'}}</a>
                    </td>
                    <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date === ''" bgcolor="{{i.colorCode}}">
                        <a>{{ i.Approval_Status_Name }}</a>
                    </td>
                    <td>{{i.MIGO_Date}}</td>
                    <td>{{i.Posting_Date}}</td>
                    <td>{{i.MIRO_Date}}</td>
                    <td>{{ i.Approval_Status_Name }}</td>
                </tr>
            </tbody>
        </table>

        <div class="Pager"></div>
    </div>
    <script type="text/javascript">
        var coll = document.getElementsByClassName("collapsible");
        var i;
        for (i = 0; i < coll.length; i++) {
            coll[i].addEventListener("click", function (e) {
                e.preventDefault();
                this.classList.toggle("active");
                var content = this.nextElementSibling;
                if (content.style.maxHeight) {
                    content.style.maxHeight = null;
                } else {
                    content.style.maxHeight = content.scrollHeight + "px";
                }
            });
        }
  </script>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Commercials
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Commercials
</asp:Content>
