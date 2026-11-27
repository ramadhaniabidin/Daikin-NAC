<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Display.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.NonCommercials.Display" DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link rel="Stylesheet" type="text/css" href="../CSS/jquery-ui.css"/>
    <link rel="Stylesheet" type="text/css" href="../CSS/style.css"/>
    <link rel="Stylesheet" type="text/css" href="../CSS/daikin.css"/>
    <link rel="Stylesheet" type="text/css" href="../CSS/bootstrap.min.css"/>
    <link rel="Stylesheet" href="../CSS/font-awesome/css/font-awesome.min.css"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/NonCommercials/Display.js"></script>

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
      <div class="container mt-5" style="min-width: 100%" ng-app="app" ng-controller="ctrl">
        <div class="row mb-3">
            <div class="col text-center">
                <h3>Choose Display</h3>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col"></div>
            <div class="col-4">
                <select class="form-control form-select" ng-model="Display" ng-options="o as o.Name disable when o.Name == 'Please Select' for o in ddlDisplay"></select>
            </div>
            <div class="col"></div>

        </div>

        <div class="row mb-3">
            <div class="col text-center">
                <button type="button" class="btn btn-primary" ng-disabled="Display.Name == 'Please Select'" ng-click="NewItem()">Go</button>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Display Selection
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Display Selection
</asp:Content>
