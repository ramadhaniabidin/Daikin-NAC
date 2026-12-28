<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="POSubconReport.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.Report.POSubconReport" DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
     <script type="text/javascript" src="/_layouts/15/Daikin.Application/JS/jquery-3.3.1.min.js"></script>

    <link href="/_layouts/15/Daikin.Application/CSS/jquery-ui.css" rel="stylesheet" />
    <script src="/_layouts/15/Daikin.Application/JS/jquery-ui.min.js"></script>

    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/style.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/font-awesome/css/font-awesome.min.css?id=<%= Guid.NewGuid().ToString() %>" />

    <script type="text/javascript" src="/_layouts/15/Daikin.Application/JS/angular.min.js"></script>
    <script src="/_layouts/15/Daikin.Application/JS/ng-file-upload.min.js"></script>
    <script src="/_layouts/15/Daikin.Application/JS/Pager.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script src="/_layouts/15/Daikin.Application/JS/BaseLogic.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script src="/_layouts/15/Daikin.Application/JS/Report/POSUbconReport.js?id=<%= Guid.NewGuid().ToString() %>"></script>

    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/2.2.4/jquery.min.js"></script>
    <script type="text/javascript" src="//cdn.rawgit.com/rainabba/jquery-table2excel/1.1.0/dist/jquery.table2excel.min.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/angularjs/1.6.9/angular.min.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
            <div ng-app="app" ng-controller="ctrl">
            <div  class="container">
            <button class="collapsible" style="margin-top: 5px; padding: 10px;">Filter Search</button>
            <div class="content">
                <div class="form-style-2" style="float: left;">
                    <%--<label>
                        <span>Module Category</span>
                        <select class="select-field" ng-model="ModuleCategory" ng-options="o as o.Name for o in ddlModuleCategory" ng-change="onChangeModuleCategory();"></select>
                    </label>
                    <label>
                        <span>Module</span>
                        <select class="select-field" ng-model="Module" ng-options="o as o.Name for o in ddlModule" ng-change="OnChangeModule();"></select>
                    </label>--%>

                    <label>
                        <span>Branch</span>
                        <select class="select-field" ng-model="Branch" ng-options="o as o.Name for o in ddlBranch"></select>
                        <%--<select class="select-field"></select>--%>
                    </label>
                    <label>
                        <span>Status</span>
                        <select class="select-field" ng-model="Status" ng-options="o as o.Name for o in ddlStatus"></select>
                        <%--<select class="select-field"></select>--%>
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
                <button type="button" class="btn btn-primary" ng-click="Export()">Export</button>
            </div>

            <table class="table" id="tblReports" style="margin-bottom:10px;">
                <thead class="table-primary" style="font-size: 12px;">
                    <tr>
                        <th >No</th>
                        <th >Form No</th>
                        <th >Document Date</th>
                        <th >Requester Name</th>
                        <th >Branch</th>
                        <th >Vendor Number</th>
                        <th style="width: 200px">Vendor Name</th>
                        <th >Grand Total</th>
                        <th >Created Date</th>
                        <th >Received Date</th>
                        <th >Requester Date</th>
                        <th >Head of Service Date</th>
                        <th >Finance Verification 1 Date</th>
                        <th >Tax Verification Date</th>
                        <th >Finance Confirmation Date</th>
                        <th >Finance Verification 2 Date</th>
                    </tr>
                </thead>
                <tbody class="tbodyReportApproval" ng-repeat="i in Items">
                        <tr >
                             <td >{{i.No}}</td>
                             <td >{{i.Form_No}}</td>
                             <td >{{i.Document_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.Requester_Name}}</td>
                             <td >{{i.Branch}}</td>
                             <td >{{i.Vendor_Number}}</td>
                             <td >{{i.Vendor_Name}}</td>
                             <td >{{i.Grand_Total}}</td>
                             <td >{{i.Created_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.Received_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.Request_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.HOS_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.FV1_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.TV_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.FC_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                             <td >{{i.FV2_Date | date : 'dd-MMM-yyyy HH:mm'}}</td>
                        </tr>      
                </tbody>   

            </table>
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
    PO Subcon Report
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
    PO Subcon Report
</asp:Content>