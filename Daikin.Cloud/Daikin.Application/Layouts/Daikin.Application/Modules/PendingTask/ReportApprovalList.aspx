<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportApprovalList.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.PendingTask.ReportApprovalList" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="~/_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
     <%--<script type="text/javascript" src="/_layouts/15/Daikin.Application/JS/jquery-3.3.1.min.js"></script>--%>
    <script type="text/javascript" src=""></script>

    <link href="/_layouts/15/Daikin.Application/CSS/jquery-ui.css" rel="stylesheet" />
    <script src="/_layouts/15/Daikin.Application/JS/jquery-ui.min.js"></script>

    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/style.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/font-awesome/css/font-awesome.min.css?id=<%= Guid.NewGuid().ToString() %>" />

    <script type="text/javascript" src="/_layouts/15/Daikin.Application/JS/angular.min.js"></script>
    <script src="/_layouts/15/Daikin.Application/JS/ng-file-upload.min.js"></script>
    <script src="/_layouts/15/Daikin.Application/JS/Pager.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script src="/_layouts/15/Daikin.Application/JS/BaseLogic.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script src="/_layouts/15/Daikin.Application/JS/Modules/ReportApprovalList.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/2.2.4/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdn.rawgit.com/rainabba/jquery-table2excel/1.1.0/dist/jquery.table2excel.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery-table2excel/1.1.1/jquery.table2excel.min.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/angularjs/1.6.9/angular.min.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
        <div ng-app="app" ng-controller="ctrl">
            <div  class="container">
             <%--<uc1:Loading runat="server" id="Loading" />--%>

            <button class="collapsible" style="margin-top: 5px; padding: 10px;">Filter Search</button>
            <div class="content">
                <div class="form-style-2" style="float: left;">
                    <label>
                        <span>Module Category</span>
                        <select class="select-field" ng-model="ModuleCategory" ng-options="o as o.Name for o in ddlModuleCategory" ng-change="onChangeModuleCategory();"></select>
                    </label>

                    <label>
                        <span>Module</span>
                        <select class="select-field" ng-model="Module" ng-options="o as o.Name for o in ddlModule" ng-change="OnChangeModule();"></select>
                    </label>

                    <label>
                        <span>Branch</span>
                        <select class="select-field" ng-model="Branch" ng-options="o as o.Name for o in ddlBranch"></select>
                    </label>
                    
                    <label ng-show="ModuleCategory.Name == 'Non Commercials'">
                        <span>Procurement Department</span>
                        <select class="select-field" ng-model="Department" ng-options="o as o.Name for o in ddlProcDepartments"></select>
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
                <button type="button" class="btn btn-primary" ng-click="Export()">Export</button>
            </div>

            <table class="table" id="tblReports" style="margin-bottom:10px;table-layout:fixed;">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr ng-show="i.Branch != 'Total'">
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td ng-show="i.ModuleCode != 'M020'">{{i.Col3}}</td>
                             <td ng-show="i.ModuleCode != 'M014' && i.ModuleCode != 'M020' && i.ModuleCode != 'M016'">{{i.Col4}}</td>
                             <td ng-show="i.ModuleCode == 'M017' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M018' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M017' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <%--<td ng-show="i.ModuleCode == 'M017' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>--%>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col8}}</td>
                             <td ng-show="i.ModuleCategory == 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M018' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col9}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col8}}</td>
                             <td >{{i.Revise}}</td>
                        </tr>
                        <tr  class="tbodyReportTotal"  ng-show="i.Branch == 'Total'" >
                             <td ></td>
                             <td >Total </td>
                             <td >{{i.Draft }}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2 }}</td>
                             <td ng-show="i.ModuleCode != 'M020'">{{i.Col3}}</td>
                             <td ng-show="i.ModuleCode != 'M014' && i.ModuleCode != 'M020' && i.ModuleCode != 'M016'">{{i.Col4}}</td>
                             <td ng-show="i.ModuleCode == 'M017' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M018' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M017' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col8}}</td>
                             <td ng-show="i.ModuleCategory === 'Claim Reimbursement'">{{i.Col5}}</td>
                             <td ng-show="i.ModuleCode == 'M018' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col6}}</td>
                             <td ng-show="i.ModuleCode == 'M019' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col9}}</td>
                             <td ng-show="i.ModuleCode == 'M011' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M010' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col7}}</td>
                             <td ng-show="i.ModuleCode == 'M025' && i.ModuleCategory != 'Claim Reimbursement'">{{i.Col8}}</td>
                             <td >{{i.Revise }}</td>
                        </tr>        
                </tbody>   

            </table>

<%--            TABLE FOR EXCEL--%>
            <table class="table" id="tblReportsClaimReimbursement" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Col4}}</td>
                             <td >{{i.Col5}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            <table class="table" id="tblReportsPROrContract" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            <table class="table" id="tblReportsQCForServistCostorFOB" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Col4}}</td>
                             <td >{{i.Col5}}</td>
                             <td >{{i.Col6}}</td>
                             <td >{{i.Col7}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            <table class="table" id="tblReportsPORelease" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Col4}}</td>
                             <td >{{i.Col5}}</td>
                             <td >{{i.Col6}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            <table class="table" id="tblReportsPOContract" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            <table class="table" id="tblReportsPOSubcon" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Col4}}</td>
                             <td >{{i.Col5}}</td>
                             <td >{{i.Col6}}</td>
                             <td >{{i.Col7}}</td>
                             <td >{{i.Col8}}</td>
                             <td >{{i.Col9}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
                <table class="table" id="tblReportsPIB" style="margin-bottom:10px;table-layout:fixed;" ng-show="false">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th style="width: 12%;">Module</th>
                        <th style="width: 16%;">Branch</th>
                        <th >Draft</th>
                        <th ng-repeat="i in tableHead">{{i.Name}}</th>
                        <th >Revise</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr>
                             <td style="text-align:center; font-weight: bold;">{{i.Branch == 'Total'? '' : i.FormatGenerateCode}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Draft}}</td>
                             <td >{{i.Col1}}</td>
                             <td >{{i.Col2}}</td>
                             <td >{{i.Col3}}</td>
                             <td >{{i.Col4}}</td>
                             <td >{{i.Col5}}</td>
                             <td >{{i.Col6}}</td>
                             <td >{{i.Col7}}</td>
                             <td >{{i.Col8}}</td>
                             <td >{{i.Revise}}</td>
                        </tr> 
                </tbody>   
            </table>
            </div>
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
                    //content.style.maxHeight = content.scrollHeight + "px";
                    content.style.maxHeight = "270px";

                }
            });
        }
    </script>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
    Report Approval List
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
    Report Approval List
</asp:Content>
