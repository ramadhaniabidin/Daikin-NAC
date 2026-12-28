<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register TagPrefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register TagPrefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register TagPrefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PendingTasks.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Reports.PendingTasks" DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/style.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/Daikin.Application/CSS/font-awesome/css/font-awesome.min.css?id=<%= Guid.NewGuid().ToString() %>" />

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">

    <div class="form-style-2" style="float: left;">
        <label>
            <span>Filter By</span>
            <asp:DropDownList ID="ddlFilter" runat="server" CssClass="select-field"
                AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
            </asp:DropDownList>
        </label>
    </div>

    <div class="form-style-2" style="float: left;">
        <label>
            <div class="inline-input" style="float: left;">
                <asp:TextBox ID="txtCurrentUser" runat="server" CssClass="input-field"></asp:TextBox>
                <asp:Label ID="lblDomainEmail" runat="server" ForeColor="DarkBlue" Text="@daikin.co.id"></asp:Label>
            </div>
        </label>
    </div>
    <div class="form-style-2">
        <asp:Button ID="btnxport" runat="server" Text="Export to Excel" OnClick="btnxport_Click" />
    </div>

    <asp:Label ID="lblInfo" runat="server" ForeColor="Red"></asp:Label>

</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
    Pending Task List Report
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server">
    Pending Task List Report
</asp:Content>
