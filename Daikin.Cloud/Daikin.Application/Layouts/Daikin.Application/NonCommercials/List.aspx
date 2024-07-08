<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.NonCommercials.List" DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/angular.min.js"></script>

    <link type="text/css" rel="Stylesheet" href="../CSS/jquery-ui.css"/>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>
 
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <link type="text/css" rel="Stylesheet" href="../CSS/style.css"/>
    <link type="text/css" rel="Stylesheet" href="../CSS/daikin.css"/>
  

    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/NonCommercials/List.js?id=<%= Guid.NewGuid().ToString() %>"></script>

    <script type="text/javascript" src="../JS/BaseLogic.js"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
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
        <%--<uc1:Loading runat="server" ID="Loading1" />--%>

        <div class="form-style-2" style="float: left;">
            <label>
                <span>Module</span>
                <select class="select-field" ng-model="Param.Module" ng-options="o as o.Name for o in Modules" ng-change="onChangeDDLModule();"></select>
            </label>
            <label>
                <span>Branch</span>
                <select class="select-field" ng-model="Param.Branch" ng-options="o as o.Name for o in Branches"></select>
            </label>
            <label>
                <span>Procurement Department</span>
                <select class="select-field" ng-model="Param.Department" ng-options="o as o.Name for o in Departments"></select>
            </label>
            <label>
                <span>Status</span>
                <select class="select-field" ng-model="Param.Status" ng-options="o as o.Name for o in Statuses"></select>
            </label>
            <label ng-show="Param.Module.Code == 'M018'">
                <span>MIGO</span>
                <select class="select-field" ng-model="Param.MIGO" ng-options="o as o.Name for o in MIGOs"></select>
            </label>
        </div>
        <div class="form-style-2" style="float: left;">
            <label>
                <span>Pending Approver Role</span>
                <select class="select-field" ng-model="PendingApproverRole" ng-options="o as o.Name for o in ddlPendingApprover"></select>
            </label>
            <label>
                <span>Search by</span>
                <select class="select-field" ng-model="Param.SearchBy" ng-options="o as o.Name for o in SearchsBy"></select>
            </label>
            <label>
                <span>Keywords</span>
                <input type="text" class="input-field" ng-model="Param.Keywords"/>
            </label>
            <label>
                <span>Filter by</span>
                <select class="select-field" ng-model="Param.FilterBy" ng-options="o as o.Name for o in FiltersBy"></select>
            </label>
            <label>
                <span>Period</span>
                <input type="text" class="date-range-field" ng-model="Param.End" datepicker readonly="readonly"/>

                <div class="inline-input" style="float: left;">
                    <span style="float: right; padding: 10px">To</span>
                    <input type="text" class="date-range-field" ng-model="Param.Start" datepicker readonly="readonly"/>
                </div>
                <button type='button' ng-click='ListsGetLists(1);'><i class="fa fa-search"></i> Search</button>
            </label>
        </div>
        <div class="form-style-2">
            <button type='button' ng-show="IsCreatedNewForm" ng-click='listsGetListsCreateNewForm();'><i class="fa fa-plus"></i> Create New Form</button>
        </div>
        <div class="form-style-2" style="width: 95%;">
            <table class="table2">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th>No</th>
                        <th ng-show="Param.Module.Code != 'M018'">Nintex number</th>
                        <th ng-show="Param.Module.Code == 'M018'">Release number</th>

                        
                        <th ng-show="Param.Module.Code == 'M015'">PR Number</th>
                        <th ng-show="Param.Module.Code == 'M015'">QCF Number</th>
                        <th ng-show="['M015','M020','M018'].indexOf(Param.Module.Code)>=0">DigiSign</th>

                        <th ng-show="Param.Module.Code == 'M016'">QCF Number</th>
                        <th ng-show="Param.Module.Code == 'M016'">PO Number</th>

                        <th ng-show="Param.Module.Code == 'M017'">PR Number</th>
                        <th ng-show="Param.Module.Code == 'M017'">PO Number</th>

                        <th ng-show="Param.Module.Code == 'M018'">PR Number</th>
                        <th ng-show="Param.Module.Code == 'M018'">QCF Number</th>
                        <th ng-show="Param.Module.Code == 'M018'">Nintex Number</th>

                        <th ng-show="['M015','M017','M018'].indexOf(Param.Module.Code)>=0 && ['22', '23'].indexOf(Param.Department.Code)>=0">Material Anaplan</th>

                        <th>Requester</th>
                        <th>Branch</th>
                        <th>Procurement Department</th>
                        <th>Created Date</th>
                        <th>Amount</th>
                        <th>Approval Date</th>
                        <th ng-show="['M015','M018','M020'].indexOf(Param.Module.Code)>=0">MIGO Date</th>
                        <th>Posting Date</th>
                        <th>Approval Status</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="i in Items" ng-class="getSelectedClass(i)">
                        <td bgcolor="{{i.colorCode}}">{{i.No}}</td>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M014'"><a ng-href="/_Layouts/15/Daikin.Application/NonCommercials/Contract.aspx?ID={{i.Form_No}}" target="_blank">{{i.Form_No}}</a></td>
                        <td bgcolor="{{i.colorCode}}" ng-show="['M015','M016','M017','M018'].indexOf(Param.Module.Code)>=0">
                            <%--QCF Module--%>
                            <a ng-show="['1','2','6','7','4','10','19'].indexOf(i.Approval_Status) >= 0 && i.Procurement_Department.includes('General Affair') && Param.Module.Code == 'M017'" ng-href="/Lists/QCF GA IT/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <a ng-show="['1','2','6','7','4','10','19'].indexOf(i.Approval_Status) >= 0 && !(i.Procurement_Department.includes('General Affair')) && Param.Module.Code == 'M017'" ng-href="/Lists/QCF MKT/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <%--End region--%>

                            <%--Purchase Request--%>
                            <a ng-show="['1','2','6','7','4','10','19'].indexOf(i.Approval_Status) >= 0 && i.Procurement_Department.includes('General Affair') && Param.Module.Code == 'M016'" ng-href="/Lists/Purchase Request GA IT/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <a ng-show="['1','2','6','7','4','10','19'].indexOf(i.Approval_Status) >= 0 && !(i.Procurement_Department.includes('General Affair')) && Param.Module.Code == 'M016'" ng-href="/Lists/Purchase Request GA IT/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <%--End region--%>

                            <%--PO GA IT--%>
                            <a ng-show="['1','2','6','7','4','10','19'].indexOf(i.Approval_Status) >= 0 && Param.Module.Code == 'M015'" ng-href="/Lists/PO GA IT/DispForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <%--End region--%>

                            <a ng-show="['3','5'].indexOf(i.Approval_Status)>=0" ng-href="https://sp3.daikin.co.id:8443/Lists/Non%20Commercials/EditForm.aspx?ID={{i.Item_ID}}" target="_blank">{{i.Form_No}}</a>
                            <a ng-show="['8'].indexOf(i.Approval_Status)>=0 && ['M016'].indexOf(Param.Module.Code)>=0" ng-href="https://sp3.daikin.co.id:8443/Lists/Non%20Commercials/EditForm.aspx?ID={{i.Item_ID}}" target="_blank">DRAFT</a>
                        </td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M020'"><a ng-href="/_Layouts/15/Daikin.WebApps/NonCommercials/POContract.aspx?ID={{i.Form_No}}" target="_blank">{{i.Form_No}}</a></td>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M015'">
                            <a ng-show="i.Procurement_Department.includes('General Affair')" ng-href="/Lists/Purchase Request GA IT/DispForm.aspx?ID={{i.PR_Item_ID}}" target="_blank">{{i.PR_No}}</a>
                            <a ng-show="!(i.Procurement_Department.includes('General Affair'))" ng-href="/Lists/Purchase Request MKT/DispForm.aspx?ID={{i.PR_Item_ID}}" target="_blank">{{i.PR_No}}</a>
                        </td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M015'">
                            <a ng-show="i.Procurement_Department.includes('General Affair')" ng-href="/Lists/QCF GA IT/DispForm.aspx?ID={{i.QCF_Item_ID}}" target="_blank">{{i.QCF_No}}</a>
                            <a ng-show="!(i.Procurement_Department.includes('General Affair'))" ng-href="/Lists/QCF MKT/DispForm.aspx?ID={{i.QCF_Item_ID}}" target="_blank">{{i.QCF_No}}</a>
                        </td>
                        <td bgcolor="{{i.colorCode}}" ng-show="['M015','M020', 'M018'].indexOf(Param.Module.Code)>=0"><a ng-href="{{i.DigiSign}}" target="_blank">{{i.Purchasing_Document}}</a></td>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M016'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.QCF_Item_ID}}" target="_blank">{{i.QCF_No}}</a></td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M016'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.PO_Item_ID}}" target="_blank">{{i.PO_No}}</a></td>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M017'">
                            <a ng-show="i.Procurement_Department.includes('General Affair')" ng-href="/Lists/Purchase Request GA IT/DispForm.aspx?ID={{i.PR_Item_ID}}" target="_blank">{{i.PR_No}}</a>
                            <a ng-show="!(i.Procurement_Department.includes('General Affair'))" ng-href="/Lists/Purchase Request MKT/DispForm.aspx?ID={{i.PR_Item_ID}}" target="_blank">{{i.PR_No}}</a>
                        </td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M017'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.PO_Item_ID}}" target="_blank">{{i.PO_No}}</a></td>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M018'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.PR_Item_ID}}" target="_blank">{{i.PR_No}}</a></td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M018'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.QCF_Item_ID}}" target="_blank">{{i.QCF_No}}</a></td>
                        <%--<td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M018'"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.PO_Item_ID}}" target="_blank">{{i.PO_No}}</a></td>--%>

                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M018' && !i.check"><a ng-href="/Lists/Non Commercials/DispForm.aspx?ID={{i.PO_Item_ID}}" target="_blank">{{i.PO_No}}</a></td>
                        <td bgcolor="{{i.colorCode}}" ng-show="Param.Module.Code == 'M018' && i.check"><a ng-href="https://sp3.daikin.co.id:8443/_Layouts/15/Daikin.WebApps/NonCommercials/POContract.aspx?ID={{i.PO_No}}" target="_blank">{{i.PO_No}}</a></td>
                     
                        <td bgcolor="{{i.colorCode}}" ng-show="['M015','M017','M018'].indexOf(Param.Module.Code)>=0 && ['22', '23'].indexOf(Param.Department.Code)>=0">{{i.Material_Anaplan}}</td>

                        <td bgcolor="{{i.colorCode}}">{{i.Requester_Name}}</td>
                        <td bgcolor="{{i.colorCode}}">{{i.Branch}}</td>
                        <td bgcolor="{{i.colorCode}}">{{i.Procurement_Department}}</td>
                        <td bgcolor="{{i.colorCode}}">{{i.Created_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                        <td style="text-align: right" bgcolor="{{i.colorCode}}">{{i.Grand_Total | number}}</td>
                        <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date !== null" bgcolor="{{i.colorCode}}"><a>{{i.Approval_Date | date : 'dd-MMM-yyyy HH:mm'}}</a></td>
                        <td style="cursor: pointer" ng-click="ApproverLog(i)" ng-show="i.Approval_Date === null" bgcolor="{{i.colorCode}}"><a>{{ i.Approval_Status_Name }}</a></td>
                        <td ng-show="['M015','M018','M020'].indexOf(Param.Module.Code)>=0" bgcolor="{{i.colorCode}}">{{i.MIGO_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                        <td bgcolor="{{i.colorCode}}">{{i.Posting_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                        <td bgcolor="{{i.colorCode}}">{{i.Approval_Status_Name}}</td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <th colspan="{{colspan}}" style="text-align: right; padding: 10px">Total</th>
                        <th style="text-align: right;padding-top: 8px;padding-right: 8px;padding-bottom: 8px;padding-left: 8px;">{{Total | number}}</th>
                    </tr>
                    <tr>
                        <th colspan="{{colspan}}" style="text-align: right; padding: 10px">Grand Total</th>
                        <th style="text-align: right;padding-top: 8px;padding-right: 8px;padding-bottom: 8px;padding-left: 8px;">{{GrandTotal | number}}</th>
                    </tr>

                </tfoot>
            </table>
            <div class="Pager" ng-hide="Items.length <= 0" style="margin-top:50px;"></div>
        </div>

    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Non Commercials
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Non Commercials
</asp:Content>



