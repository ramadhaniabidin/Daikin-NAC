<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register TagPrefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register TagPrefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register TagPrefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="POSubcon.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Reports.POSubcon" DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" href="../../CSS/jquery-ui.css" rel="stylesheet" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/CSS/style.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>" />
    <link type="text/css" rel="Stylesheet" href="/_layouts/15/CSS/fontawesome.min.css?id=<%= Guid.NewGuid().ToString() %>" />

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="form-style-2" style="float: left;">
        <label>
            <span>Period</span>
            <div class="inline-input" style="float: left;">

                <asp:DropDownList ID="ddl_Months" runat="server"
                    CssClass="select-field" AutoPostBack="true">
                </asp:DropDownList>
                <asp:DropDownList ID="ddl_Years" runat="server"
                    CssClass="select-field" AutoPostBack="true">
                </asp:DropDownList>

            </div>
        </label>
    </div>
    <div class="form-style-2" style="float: left">
        <label>
            <span>Branch</span>
            <div>
                <asp:DropDownList ID="ddl_Branchs" runat="server"
                    CssClass="select-field" AutoPostBack="true">
                </asp:DropDownList>
            </div>
        </label>
    </div>


    <div class="form-style-2" style="float: left;">
        <asp:Button Text="Export to Excel" ID="btnExport" runat="server" OnClick="btnExport_Click" />
    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
    PO Subcon Report
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server">
    PO Subcon Report
</asp:Content>
