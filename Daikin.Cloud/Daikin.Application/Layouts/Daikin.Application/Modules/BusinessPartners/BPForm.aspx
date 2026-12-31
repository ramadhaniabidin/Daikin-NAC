<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls"
    Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities"
    Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI"
    Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BPForm.aspx.cs"
    Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.BusinessPartners.BPForm"
    DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">

    <link type="text/css" rel="Stylesheet" href="../../CSS/style.css" />
    <link type="text/css" rel="Stylesheet" href="../../CSS/daikin.css" />
    <link type="text/css" rel="Stylesheet" href="../../CSS/select2.min.css" />

    <script type="text/javascript" src="../../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../../JS/select2.min.js"></script>
    <script type="text/javascript" src="../../JS/angular.min.js"></script>
    <script type="text/javascript" src="../../JS/BaseLogic.js"></script>
    <%-- ng-file-upload removed; file input now uses plain onchange --%>
    <script type="text/javascript" src="../../JS/Modules/SAPBusinessPartners/BPForm.js?id=<%= Guid.NewGuid().ToString() %>"></script>

    <style>
        [ng-cloak] { display: none !important; }
        #DeltaTopNavigation, #DeltaPlaceHolderSearchArea { display: none; }
        .row-flex { display: flex; flex-wrap: wrap; gap: 10px; margin-bottom: 8px; }
        .row-flex .col { flex: 1 1 0; min-width: 0; }
        .row-flex .col-full { flex: 1 1 100%; }
        .row-flex label { display: flex; flex-direction: column; margin: 0; }
        .row-flex label > span { width: auto; float: none; padding-top: 0; margin-bottom: 4px; }
        .input-field, .select-field { width: 100%; box-sizing: border-box; }
        .row-flex .input-field,
        .row-flex .select-field { width: 100%; }
        .select2-container .select2-selection--single {
            border: 1px solid #C2C2C2 !important;
        }
        .section-heading {
            font-weight: bold;
            border-bottom: 2px solid #ddd;
            margin-bottom: 12px;
            margin-top: 4px;
            padding-bottom: 4px;
            font-size: 13px;
        }
        .toggle-section-heading {
            font-weight: bold;
            border-bottom: 2px solid #ddd;
            margin-bottom: 12px;
            padding-bottom: 4px;
            font-size: 13px;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .readonly-notice {
            background: #fef3cd;
            border: 1px solid #f0d08a;
            color: #b45309;
            padding: 5px 12px;
            font-size: 12px;
            margin-bottom: 10px;
            display: inline-block;
        }
        .field-error { font-size: 12px; color: red; margin-top: 2px; }
        .sales-checks { margin-bottom: 12px; display: flex; gap: 12px; }
        .sales-checks label {
            display: inline-flex; align-items: center; gap: 8px;
            padding: 6px 14px;
            border: 1px solid #ccc;
            border-radius: 4px;
            background: #f9f9f9;
            font-weight: bold;
            cursor: pointer;
            user-select: none;
        }
        .sales-checks label:has(input:checked) {
            background: #e6f0fb;
            border-color: #4a90d9;
            color: #1a5fa8;
        }
        .sales-checks input[type="checkbox"] { width: 15px; height: 15px; cursor: pointer; }

        input[readonly], input:disabled, select:disabled,
        .select2-container--disabled .select2-selection { background-color: #f0f0f0 !important; color: #888 !important; cursor: not-allowed !important; }

        .form-style-2 { padding: 10px 8px !important; }
        .table2 { width: 100% !important; }

        .table-scroll {
            overflow-x: auto;
            overflow-y: visible;
            max-width: 100%;
            padding-bottom: 6px;
        }
        .table-scroll .table2 {
            table-layout: auto;
            width: max-content !important;
            min-width: 100% !important;
        }

        .container { overflow-x: hidden; }

        .attachment-list { margin-top: 8px; }
        .attachment-item {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 6px 8px;
            border: 1px solid #ddd;
            border-radius: 3px;
            margin-bottom: 4px;
            background: #fafafa;
            font-size: 13px;
        }
        .attachment-item a { flex: 1; color: #1a5fa8; text-decoration: none; }
        .attachment-item a:hover { text-decoration: underline; }
        .attachment-item .remove-btn {
            color: red; cursor: pointer; font-size: 12px;
            border: none; background: none; padding: 0;
        }
        .attachment-error { color: red; font-size: 12px; margin-top: 4px; }

        input[type="text"].input-field,
        textarea.input-field {
            box-sizing: border-box !important;
            width: 100% !important;
        }

        .select2-container .select2-selection--single {
            height: 28px !important;
        }
        .select2-container .select2-selection--single .select2-selection__rendered {
            line-height: 24px !important;
            padding-left: 6px !important;
        }
        .select2-container .select2-selection--single .select2-selection__arrow {
            height: 24px !important;
        }

        /* BP Loaded Badge */
        .bp-loaded-badge {
            background-color: #28a745;
            color: #fff;
            padding: 3px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
            box-shadow: 0 1px 4px rgba(0,0,0,0.15);
        }

        /* Section pencil edit button */
        .collapsible { position: relative; }
        .section-edit-btn {
            display: inline-block;
            position: absolute;
            right: 35px;
            top: 50%;
            transform: translateY(-50%);
            background: none;
            border: 1px solid #fff;
            color: #fff;
            border-radius: 3px;
            padding: 1px 8px;
            cursor: pointer;
            font-size: 12px;
        }
        .section-edit-btn:hover { background: rgba(255,255,255,0.2); }
        .collapsible-checkbox {
            position: absolute;
            right: 100px;
            top: 50%;
            transform: translateY(-50%);
            width: 16px;
            height: 16px;
            cursor: pointer;
            margin: 0;
        }
    </style>

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">

<div class="container" ng-app="app" ng-controller="ctrl" ng-cloak>

    <!-- BP Loaded Badge -->
    <div class="readonly-notice" ng-show="isReadOnly && mode === 'view'">
        View Only &mdash; cannot be edited
    </div>

    <!-- ========================= CATEGORY CHECKBOXES ========================= -->
    <div class="form-style-2" style="width:100%; margin-bottom:8px;" ng-hide="isReadOnly">
        <div style="font-weight:bold; margin-bottom:8px; font-size:13px; border-bottom:2px solid #ddd; padding-bottom:4px;">
            Category
            <span ng-show="bpLoaded" class="bp-loaded-badge" style="float:right;">&#10003; BP Already Created</span>
        </div>
        <div style="display:flex; gap:20px; flex-wrap:wrap;">
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-model="Header.IsNonCommercial"
                       ng-disabled="isReadOnly || isInitiallyChecked('IsNonCommercial')"
                       style="width:15px;height:15px;" />
                Non Commercial
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-model="Header.IsApps"
                       ng-disabled="isReadOnly || isInitiallyChecked('IsApps')"
                       style="width:15px;height:15px;" />
                Apps
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-model="Header.IsPPJK"
                       ng-disabled="isReadOnly || isInitiallyChecked('IsPPJK')"
                       style="width:15px;height:15px;" />
                PPJK
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-model="Header.IsUnloadingFee"
                       ng-disabled="isReadOnly || isInitiallyChecked('IsUnloadingFee')"
                       style="width:15px;height:15px;" />
                Unloading Fee
            </label>
            <span style="font-size:12px; color:#888; align-self:center;">(Optional)</span>
        </div>
    </div>
    <!-- readonly view of category -->
    <div class="form-style-2" style="width:100%; margin-bottom:8px;" ng-show="isReadOnly">
        <div style="font-weight:bold; margin-bottom:8px; font-size:13px; border-bottom:2px solid #ddd; padding-bottom:4px;">Category</div>
        <div style="display:flex; gap:20px; flex-wrap:wrap; color:#555;">
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-checked="Header.IsNonCommercial" disabled style="width:15px;height:15px;" />
                Non Commercial
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-checked="Header.IsApps" disabled style="width:15px;height:15px;" />
                Apps
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-checked="Header.IsPPJK" disabled style="width:15px;height:15px;" />
                PPJK
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="checkbox" ng-checked="Header.IsUnloadingFee" disabled style="width:15px;height:15px;" />
                Unloading Fee
            </label>
        </div>
    </div>

    <!-- ========================= REQUEST MODE (create only) ========================= -->
    <div class="form-style-2" style="width:100%; margin-bottom:10px;" ng-show="mode === 'create'">
        <div style="font-weight:bold; margin-bottom:8px; font-size:13px; border-bottom:2px solid #ddd; padding-bottom:4px;">Request Mode</div>
        <div style="display:flex; align-items:center; gap:24px; flex-wrap:wrap;">
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="radio" ng-model="requestMode" value="create" ng-change="onRequestModeChange()" />
                Create
            </label>
            <label style="display:inline-flex; align-items:center; gap:6px; font-weight:normal; margin:0;">
                <input type="radio" ng-model="requestMode" value="update" ng-change="onRequestModeChange()" />
                Update
            </label>
            <div ng-show="requestMode === 'update'" style="display:flex; align-items:center; gap:8px;">
                <input type="text" class="input-field" style="width:200px;"
                       ng-model="updateBPNumber"
                       placeholder="Enter BP Number..."
                       ng-keypress="onBPNumberKeypress($event)" />
                <input type="button" value="Load" ng-click="loadByBPNumber()" ng-disabled="!updateBPNumber" />
                <span style="color:red; font-size:12px;" ng-show="bpNumberError">{{bpNumberError}}</span>
            </div>
        </div>
    </div>

    <!-- ========================= FORM NO ========================= -->
    <div class="form-style-2" style="width:100%; margin-bottom:8px;">
        <div style="font-weight:bold; margin-bottom:8px; font-size:13px; border-bottom:2px solid #ddd; padding-bottom:4px;">Form No</div>
        <div class="row-flex">
            <div class="col" style="max-width:260px;">
                <input type="text" class="input-field"
                       ng-model="Header.FormNo"
                       ng-attr-placeholder="{{mode === 'create' ? 'Will be generated on submit' : ''}}"
                       readonly />
            </div>
            <div class="col"></div>
            <div class="col"></div>
        </div>
    </div>

    <!-- ========================= GENERAL INFO ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        General Information
        <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('general')" class="section-edit-btn">
            <span ng-bind="sectionUnlocked['general'] ? '🔒 Lock' : '✏️ Edit'"></span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <div class="row-flex">
                <div class="col" ng-show="mode !== 'create'">
                    <label>
                        <span>BP Code</span>
                        <input type="text" class="input-field" ng-model="Header.BPCode" readonly />
                    </label>
                </div>
                <div class="col" ng-show="mode === 'create'"></div>
                <div class="col"></div>
                <div class="col"></div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>BP Grouping <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('general', 'Grouping')" class="select-field" id="sel-grouping" ng-model="Header.Grouping">
                            <option value="">-- Select --</option>
                            <option ng-repeat="x in ddlGrouping" value="{{x.value}}">{{x.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('general', 'Grouping')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlGrouping, Header.Grouping)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>BP Type <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('general', 'BPType')" class="select-field" id="sel-bptype" ng-model="Header.BPType" ng-change="onBPTypeChange()">
                            <option value="">-- Select --</option>
                            <option value="PERSON">Person</option>
                            <option value="ORG">Organization</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('general', 'BPType')" type="text" class="input-field" ng-value="displayBPType(Header.BPType)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Title <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('general', 'Title')" class="select-field" id="sel-title" ng-model="Header.Title">
                            <option value="">-- Select --</option>
                            <option ng-repeat="t in getFilteredTitles()" value="{{t.value}}">{{t.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('general', 'Title')" type="text" class="input-field" ng-value="displayTitle(Header.Title)" readonly />
                    </label>
                </div>
            </div>

            <div ng-show="Header.BPType === 'PERSON'">
                <div class="row-flex">
                    <div class="col">
                        <label>
                            <span>First Name <span class="required">*</span></span>
                            <input type="text" class="input-field" ng-model="Header.FirstName" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'FirstName')" />
                        </label>
                    </div>
                    <div class="col">
                        <label>
                            <span>Last Name <span class="required">*</span></span>
                            <input type="text" class="input-field" ng-model="Header.LastName" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'LastName')" />
                        </label>
                    </div>
                    <div class="col"></div>
                </div>
            </div>

            <div ng-show="Header.BPType === 'ORG'">
                <div class="row-flex">
                    <div class="col">
                        <label>
                            <span>Name 1 <span class="required">*</span></span>
                            <input type="text" class="input-field" ng-model="Header.Name1" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'Name1')" />
                        </label>
                    </div>
                    <div class="col">
                        <label>
                            <span>Name 2</span>
                            <input type="text" class="input-field" ng-model="Header.Name2" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'Name2')" />
                        </label>
                    </div>
                    <div class="col">
                        <label>
                            <span>Name 3</span>
                            <input type="text" class="input-field" ng-model="Header.Name3" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'Name3')" />
                        </label>
                    </div>
                </div>
                <div class="row-flex">
                    <div class="col">
                        <label>
                            <span>Name 4</span>
                            <input type="text" class="input-field" ng-model="Header.Name4" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('general', 'Name4')" />
                        </label>
                    </div>
                    <div class="col"></div>
                    <div class="col"></div>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Search Term 1</span>
                        <input type="text" class="input-field" ng-model="Header.SearchTerm1" maxlength="20" ng-disabled="isReadOnly || !isFieldEditable('general', 'SearchTerm1')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Search Term 2</span>
                        <input type="text" class="input-field" ng-model="Header.SearchTerm2" maxlength="20" ng-disabled="isReadOnly || !isFieldEditable('general', 'SearchTerm2')" />
                    </label>
                </div>
                <div class="col"></div>
            </div>

        </div>
    </div>

    <!-- ========================= ADDRESS ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        Address
        <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('address')" class="section-edit-btn">
            <span ng-bind="sectionUnlocked['address'] ? '🔒 Lock' : '✏️ Edit'"></span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Street 1 <span class="required">*</span></span>
                        <input type="text" class="input-field" ng-model="Header.Street1" maxlength="60" ng-disabled="isReadOnly || !isFieldEditable('address', 'Street1')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Street 4</span>
                        <input type="text" class="input-field" ng-model="Header.Street4" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('address', 'Street4')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Street 5</span>
                        <input type="text" class="input-field" ng-model="Header.Street5" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('address', 'Street5')" />
                    </label>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>City <span class="required">*</span></span>
                        <input type="text" class="input-field" ng-model="Header.City" maxlength="40" ng-disabled="isReadOnly || !isFieldEditable('address', 'City')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Postal Code <span class="required">*</span></span>
                        <input type="text" class="input-field" ng-model="Header.PostalCode" ng-disabled="isReadOnly || !isFieldEditable('address', 'PostalCode')"
                               inputmode="numeric" maxlength="5"
                               oninput="if(!this.disabled)this.value=this.value.replace(/[^0-9]/g,'')"
                               ng-blur="validatePostalCode()" />
                        <span class="field-error" ng-show="postalCodeError">{{postalCodeError}}</span>
                    </label>
                </div>
                <div class="col"></div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Country <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('address', 'Country')" class="select-field" id="sel-country" ng-model="Header.Country">
                            <option value="">-- Select --</option>
                            <option ng-repeat="c in ddlCountry" value="{{c.value}}">{{c.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('address', 'Country')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCountry, Header.Country)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Region <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('address', 'Region')" class="select-field" id="sel-region" ng-model="Header.Region">
                            <option value="">-- Select --</option>
                            <option ng-repeat="r in ddlRegion" value="{{r.value}}">{{r.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('address', 'Region')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlRegion, Header.Region)" readonly />
                    </label>
                </div>
                <div class="col"></div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Telephone</span>
                        <input type="text" class="input-field" ng-model="Header.Telephone" ng-disabled="isReadOnly || !isFieldEditable('address', 'Telephone')"
                               inputmode="numeric" maxlength="20"
                               oninput="if(!this.disabled)this.value=this.value.replace(/[^0-9]/g,'')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Mobile Phone</span>
                        <input type="text" class="input-field" ng-model="Header.MobilePhone" ng-disabled="isReadOnly || !isFieldEditable('address', 'MobilePhone')"
                               inputmode="numeric" maxlength="20"
                               oninput="if(!this.disabled)this.value=this.value.replace(/[^0-9]/g,'')" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Email</span>
                        <input type="text" class="input-field" ng-model="Header.Email" maxlength="241" ng-disabled="isReadOnly || !isFieldEditable('address', 'Email')"
                               ng-blur="validateEmail()" />
                        <span class="field-error" ng-show="emailError">{{emailError}}</span>
                    </label>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Transportation Zone <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('address', 'TransportZone')" class="select-field" id="sel-zone" ng-model="Header.TransportZone">
                            <option value="">-- Select --</option>
                            <option ng-repeat="z in ddlZone" value="{{z.value}}">{{z.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('address', 'TransportZone')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlZone, Header.TransportZone)" readonly />
                    </label>
                </div>
                <div class="col"></div>
                <div class="col"></div>
            </div>

        </div>
    </div>

    <!-- ========================= TAX ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        Tax Information
        <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('tax')" class="section-edit-btn">
            <span ng-bind="sectionUnlocked['tax'] ? '🔒 Lock' : '✏️ Edit'"></span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Tax Number Category <span class="required">*</span></span>
                        <select ng-if="!isReadOnly && isFieldEditable('tax', 'TaxCategory')" class="select-field" id="sel-taxcat" ng-model="Header.TaxCategory"
                                ng-change="checkTaxNumberDuplicate()">
                            <option value="">-- Select --</option>
                            <option ng-repeat="t in ddlTaxCategory" value="{{t.value}}">{{t.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('tax', 'TaxCategory')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlTaxCategory, Header.TaxCategory)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Tax Number <span class="required">*</span></span>
                        <input type="text" class="input-field" ng-model="Header.TaxNumber" ng-disabled="isReadOnly || !isFieldEditable('tax', 'TaxNumber')"
                               ng-attr-maxlength="taxNumberMaxLength"
                               ng-blur="!isReadOnly && checkTaxNumberDuplicate(); !isReadOnly && validateTaxNumber()" />
                    </label>
                    <span class="field-error" ng-show="taxDuplicateError">Tax number already exists</span>
                    <span class="field-error" ng-show="taxNumberError">{{taxNumberError}}</span>
                </div>
                <div class="col"></div>
            </div>

        </div>
    </div>

    <!-- ========================= BANK ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px; max-height: none;">
        Bank Information
        <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('bank')" class="section-edit-btn">
            <span ng-bind="sectionUnlocked['bank'] ? '🔒 Lock' : '✏️ Edit'"></span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <input type="button" value="+ Add Bank" ng-click="AddBank()" ng-disabled="isReadOnly || !sectionUnlocked['bank']" style="margin-bottom: 10px;" />

            <div class="table-scroll">
                <table class="table2" style="table-layout: auto;">
                    <thead>
                        <tr>
                            <th style="min-width:160px;">Bank Country</th>
                            <th style="min-width:200px;">Bank Key</th>
                            <th style="min-width:200px;">Bank Name</th>
                            <th style="min-width:150px;">Account No</th>
                            <th style="min-width:160px;">Account Holder</th>
                            <th style="min-width:140px;">Partner Bank</th>
                            <th ng-hide="isReadOnly || !sectionUnlocked['bank'] || BankList.length <= 1" style="min-width:40px;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr ng-repeat="b in BankList track by $index">
                            <td style="min-width:160px;">
                                <select ng-if="!isReadOnly && isFieldEditable('bank', 'BankCountry')" class="select-field bank-country-sel" ng-model="b.BankCountry"
                                        ng-change="onBankCountryChange(b)" style="width:100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="c in ddlBankCountry" value="{{c.value}}">{{c.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('bank', 'BankCountry')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlBankCountry, b.BankCountry)" readonly style="width:100%;" />
                            </td>
                            <td style="min-width:200px;">
                                <select ng-if="!isReadOnly && isFieldEditable('bank', 'BankKey')" class="select-field bank-key-sel" ng-model="b.BankKey"
                                        ng-change="onBankKeyChange(b)" style="width:100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="bk in ddlBank" value="{{bk.value}}">{{bk.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('bank', 'BankKey')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlBank, b.BankKey)" readonly style="width:100%;" />
                            </td>
                            <td style="min-width:200px;">
                                <input type="text" class="input-field" ng-model="b.BankName" readonly style="width:100%;" />
                            </td>
                            <td style="min-width:150px;"><input type="text" class="input-field" ng-model="b.BankAccountNo" maxlength="18" ng-disabled="isReadOnly || !isFieldEditable('bank', 'BankAccountNo')" style="width:100%;" /></td>
                            <td style="min-width:160px;"><input type="text" class="input-field" ng-model="b.AccountHolder" maxlength="60" ng-disabled="isReadOnly || !isFieldEditable('bank', 'AccountHolder')" style="width:100%;" /></td>
                            <td style="min-width:140px;">
                                <select ng-if="!isReadOnly && isFieldEditable('bank', 'PartnerBankType')" class="select-field bank-partner-sel" ng-model="b.PartnerBankType" style="width:100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="p in b.ddlPartnerBank" value="{{p.value}}">{{p.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('bank', 'PartnerBankType')" type="text" class="input-field" ng-value="getDisplayFromDdl(b.ddlPartnerBank, b.PartnerBankType)" readonly style="width:100%;" />
                            </td>
                            <td ng-hide="isReadOnly || !sectionUnlocked['bank'] || BankList.length <= 1" style="min-width:40px; text-align:center;">
                                <input type="button" value="X" class="cancel"
                                       ng-click="BankList.splice($index, 1)" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

        </div>
    </div>

    <!-- ========================= VENDOR FINANCE ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        <span style="flex: 1;">
            Vendor &ndash; Finance Data
            <input type="checkbox" ng-model="EnableVendorFinance"
                   ng-change="onVendorFinanceToggle()"
                   ng-disabled="isReadOnly || isInitiallyChecked('EnableVendorFinance')"
                   class="collapsible-checkbox"
                   onclick="event.stopPropagation()" />
            <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('vendorfinance')" class="section-edit-btn">
                <span ng-bind="sectionUnlocked['vendorfinance'] ? '🔒 Lock' : '✏️ Edit'"></span>
            </span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;" ng-show="EnableVendorFinance">

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Company Code</span>
                        <input type="text" class="input-field" ng-value="displayCompanyCode(VendorFinance.CompanyCode)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Reconciliation Account</span>
                        <select ng-if="!isReadOnly && isFieldEditable('vendorfinance', 'ReconAccount')" class="select-field" id="sel-vf-recon" ng-model="VendorFinance.ReconAccount">
                            <option value="">-- Select --</option>
                            <option ng-repeat="r in ddlVendorRecon" value="{{r.value}}">{{r.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('vendorfinance', 'ReconAccount')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlVendorRecon, VendorFinance.ReconAccount)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Term of Payment</span>
                        <select ng-if="!isReadOnly && isFieldEditable('vendorfinance', 'TermOfPayment')" class="select-field" id="sel-vf-payterm" ng-model="VendorFinance.TermOfPayment">
                            <option value="">-- Select --</option>
                            <option ng-repeat="p in ddlVendorPaymentTerms" value="{{p.value}}">{{p.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('vendorfinance', 'TermOfPayment')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlVendorPaymentTerms, VendorFinance.TermOfPayment)" readonly />
                    </label>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Payment Method</span>
                        <select multiple ng-if="!isReadOnly && isFieldEditable('vendorfinance', 'PaymentMethod')" class="select-field paymethod-multi" id="sel-vf-paymethod" ng-model="VendorFinancePayArr" ng-change="onVendorFinancePayChange()">
                            <option ng-repeat="m in ddlPaymentMethod" value="{{m.value}}">{{m.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('vendorfinance', 'PaymentMethod')" type="text" class="input-field" ng-value="paymentMethodDisplay(VendorFinance.PaymentMethod)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Vendor Corporate Group</span>
                        <input type="text" class="input-field" ng-model="VendorFinance.CorporateGroup" maxlength="30" ng-disabled="isReadOnly || !isFieldEditable('vendorfinance', 'CorporateGroup')" />
                    </label>
                </div>
                <div class="col"></div>
            </div>

        </div>
    </div>

    <!-- ========================= VENDOR PURCHASING ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        <span style="flex: 1;">
            Vendor &ndash; Purchasing Data
            <input type="checkbox" ng-model="EnableVendorPurchasing"
                   ng-change="onVendorPurchasingToggle()"
                   ng-disabled="isReadOnly || isInitiallyChecked('EnableVendorPurchasing')"
                   class="collapsible-checkbox"
                   onclick="event.stopPropagation()" />
            <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('vendorpurchasing')" class="section-edit-btn">
                <span ng-bind="sectionUnlocked['vendorpurchasing'] ? '🔒 Lock' : '✏️ Edit'"></span>
            </span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;" ng-show="EnableVendorPurchasing">

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Purchasing Org</span>
                        <input type="text" class="input-field" ng-value="displayCompanyCode(VendorPurchasing.PurchasingOrg)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Term of Payment</span>
                        <input type="text" class="input-field" ng-value="getDisplayFromDdl(ddlVendorPaymentTerms, VendorFinance.TermOfPayment)" readonly title="Follows Vendor Finance" />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Currency</span>
                        <select ng-if="!isReadOnly && isFieldEditable('vendorpurchasing', 'Currency')" class="select-field" id="sel-vp-currency" ng-model="VendorPurchasing.Currency">
                            <option value="">-- Select --</option>
                            <option ng-repeat="c in ddlCurrency" value="{{c.value}}">{{c.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('vendorpurchasing', 'Currency')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCurrency, VendorPurchasing.Currency)" readonly />
                    </label>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Vendor Corporate Group</span>
                        <input type="text" class="input-field" ng-value="VendorFinance.CorporateGroup" readonly title="Follows Vendor Finance" />
                    </label>
                </div>
                <div class="col"></div>
                <div class="col"></div>
            </div>

        </div>
    </div>

    <!-- ========================= CUSTOMER FINANCE ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        <span style="flex: 1;">
            Customer &ndash; Finance Data
            <input type="checkbox" ng-model="EnableCustomerFinance"
                   ng-disabled="isReadOnly || isInitiallyChecked('EnableCustomerFinance')"
                   class="collapsible-checkbox"
                   onclick="event.stopPropagation()" />
            <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('customerfinance')" class="section-edit-btn">
                <span ng-bind="sectionUnlocked['customerfinance'] ? '🔒 Lock' : '✏️ Edit'"></span>
            </span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;" ng-show="EnableCustomerFinance">

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Company Code</span>
                        <input type="text" class="input-field" ng-value="displayCompanyCode(CustomerFinance.CompanyCode)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Reconciliation Account</span>
                        <select ng-if="!isReadOnly && isFieldEditable('customerfinance', 'ReconAccount')" class="select-field" id="sel-cf-recon" ng-model="CustomerFinance.ReconAccount">
                            <option value="">-- Select --</option>
                            <option ng-repeat="r in ddlRecon" value="{{r.value}}">{{r.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('customerfinance', 'ReconAccount')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlRecon, CustomerFinance.ReconAccount)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Term of Payment</span>
                        <select ng-if="!isReadOnly && isFieldEditable('customerfinance', 'TermOfPayment')" class="select-field" id="sel-cf-payterm" ng-model="CustomerFinance.TermOfPayment">
                            <option value="">-- Select --</option>
                            <option ng-repeat="p in ddlPaymentTerms" value="{{p.value}}">{{p.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('customerfinance', 'TermOfPayment')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlPaymentTerms, CustomerFinance.TermOfPayment)" readonly />
                    </label>
                </div>
            </div>

            <div class="row-flex">
                <div class="col">
                    <label>
                        <span>Payment Method</span>
                        <select multiple ng-if="!isReadOnly && isFieldEditable('customerfinance', 'PaymentMethod')" class="select-field paymethod-multi" id="sel-cf-paymethod" ng-model="CustomerFinancePayArr" ng-change="onCustomerFinancePayChange()">
                            <option ng-repeat="m in ddlPaymentMethod" value="{{m.value}}">{{m.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('customerfinance', 'PaymentMethod')" type="text" class="input-field" ng-value="paymentMethodDisplay(CustomerFinance.PaymentMethod)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Bank Statement</span>
                        <select ng-if="!isReadOnly && isFieldEditable('customerfinance', 'BankStatement')" class="select-field" id="sel-cf-bankstmt" ng-model="CustomerFinance.BankStatement">
                            <option value="">-- Select --</option>
                            <option ng-repeat="b in ddlBankStatement" value="{{b.value}}">{{b.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('customerfinance', 'BankStatement')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlBankStatement, CustomerFinance.BankStatement)" readonly />
                    </label>
                </div>
                <div class="col">
                    <label>
                        <span>Customer Classification</span>
                        <select ng-if="!isReadOnly && isFieldEditable('customerfinance', 'CustomerClassification')" class="select-field" id="sel-cf-custclass" ng-model="CustomerFinance.CustomerClassification">
                            <option value="">-- Select --</option>
                            <option ng-repeat="c in ddlCustomerClassification" value="{{c.value}}">{{c.display}}</option>
                        </select>
                        <input ng-if="isReadOnly || !isFieldEditable('customerfinance', 'CustomerClassification')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCustomerClassification, CustomerFinance.CustomerClassification)" readonly />
                    </label>
                </div>
            </div>

        </div>
    </div>

    <!-- ========================= CUSTOMER SALES ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
        Customer &ndash; Sales Data
        <span role="button" ng-show="mode === 'update'" ng-click="$event.stopPropagation(); toggleSectionLock('customersales')" class="section-edit-btn">
            <span ng-bind="sectionUnlocked['customersales'] ? '🔒 Lock' : '✏️ Edit'"></span>
        </span>
    </button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <div class="sales-checks">
                <label>
                    <input type="checkbox" ng-model="EnableSalesCommon"
                           ng-change="syncCustomerSales()"
                           ng-disabled="DisableSalesChecklist || isReadOnly || isInitiallyChecked('EnableSalesCommon')" />
                    Sales
                </label>
                <label>
                    <input type="checkbox" ng-model="EnableSalesService"
                           ng-change="syncCustomerSales()"
                           ng-disabled="DisableSalesChecklist || isReadOnly || isInitiallyChecked('EnableSalesService')" />
                    Service
                </label>
            </div>

            <div ng-show="(EnableSalesCommon || EnableSalesService) && CustomerSales.length" class="table-scroll">
                <table class="table2" style="table-layout: auto;">
                    <thead>
                        <tr>
                            <th style="min-width:80px; white-space:nowrap;">Sales Org</th>
                            <th style="min-width:90px; white-space:nowrap;">Dist. Channel</th>
                            <th style="min-width:80px; white-space:nowrap;">Division</th>
                            <th style="min-width:160px;">Sales District</th>
                            <th style="min-width:160px;">Sales Office</th>
                            <th style="min-width:150px;">Sales Group</th>
                            <th style="min-width:150px;">Price Group</th>
                            <th style="min-width:160px;">Customer Group</th>
                            <th style="min-width:150px;">Shipping Cond.</th>
                            <th style="min-width:150px;">Incoterms</th>
                            <th style="min-width:140px;">Incoterms Loc.</th>
                            <th style="min-width:160px;">Term of Payment</th>
                            <th style="min-width:150px;">Acc. Assign.</th>
                            <th style="min-width:140px;">Tax Class.</th>
                            <th style="min-width:130px;">Currency</th>
                            <th style="min-width:160px;">Customer Class.</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr ng-repeat="s in CustomerSales track by (s.DistributionChannel + '_' + s.Division)">
                            <td style="min-width:80px;"><input type="text" class="input-field" ng-value="displaySalesOrg(s.SalesOrg)" readonly style="width:100%;" /></td>
                            <td style="min-width:90px;"><input type="text" class="input-field" ng-value="displayDistChannel(s.DistributionChannel)" readonly style="width:100%;" /></td>
                            <td style="min-width:80px;"><input type="text" class="input-field" ng-value="displayDivision(s.Division)" readonly style="width:100%;" /></td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'SalesDistrict')" class="select-field sales-sel-district-{{$index}}" ng-model="s.SalesDistrict" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="d in ddlDistrict" value="{{d.value}}">{{d.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'SalesDistrict')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlDistrict, s.SalesDistrict)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'SalesOffice')" class="select-field sales-sel-office-{{$index}}" ng-model="s.SalesOffice" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="o in ddlOffice" value="{{o.value}}">{{o.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'SalesOffice')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlOffice, s.SalesOffice)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'SalesGroup')" class="select-field sales-sel-salesgroup-{{$index}}" ng-model="s.SalesGroup" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="g in ddlSalesGroup" value="{{g.value}}">{{g.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'SalesGroup')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlSalesGroup, s.SalesGroup)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'PriceGroup')" class="select-field sales-sel-pricegroup-{{$index}}" ng-model="s.PriceGroup" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="p in ddlPriceGroup" value="{{p.value}}">{{p.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'PriceGroup')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlPriceGroup, s.PriceGroup)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'CustomerGroup')" class="select-field sales-sel-custgroup-{{$index}}" ng-model="s.CustomerGroup" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="c in ddlCustomerGroup" value="{{c.value}}">{{c.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'CustomerGroup')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCustomerGroup, s.CustomerGroup)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'ShippingCondition')" class="select-field sales-sel-shipcond-{{$index}}" ng-model="s.ShippingCondition" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="v in ddlShippingConditions" value="{{v.value}}">{{v.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'ShippingCondition')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlShippingConditions, s.ShippingCondition)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'Incoterms')" class="select-field sales-sel-inco-{{$index}}" ng-model="s.Incoterms" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="i in ddlIncoterms" value="{{i.value}}">{{i.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'Incoterms')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlIncoterms, s.Incoterms)" readonly style="width:100%;" />
                            </td>
                            <td><input type="text" class="input-field" ng-model="s.IncotermsLocation" maxlength="70" ng-disabled="isReadOnly || !isFieldEditable('customersales', 'IncotermsLocation')" style="width: 100%;" /></td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'TermOfPayment')" class="select-field sales-sel-payterm-{{$index}}" ng-model="s.TermOfPayment" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="p in ddlPaymentTerms" value="{{p.value}}">{{p.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'TermOfPayment')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlPaymentTerms, s.TermOfPayment)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'AccountAssignment')" class="select-field sales-sel-accassign-{{$index}}" ng-model="s.AccountAssignmentGroup" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="a in ddlAccountAssignment" value="{{a.value}}">{{a.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'AccountAssignment')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlAccountAssignment, s.AccountAssignmentGroup)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'TaxClassification')" class="select-field sales-sel-taxclass-{{$index}}" ng-model="s.TaxClassification" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="t in ddlTaxClassification" value="{{t.value}}">{{t.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'TaxClassification')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlTaxClassification, s.TaxClassification)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'Currency')" class="select-field sales-sel-currency-{{$index}}" ng-model="s.Currency" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="c in ddlCurrency" value="{{c.value}}">{{c.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'Currency')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCurrency, s.Currency)" readonly style="width:100%;" />
                            </td>
                            <td>
                                <select ng-if="!isReadOnly && isFieldEditable('customersales', 'CustomerClassification')" class="select-field sales-sel-custclass-{{$index}}" ng-model="s.CustomerClassification" style="width: 100%;">
                                    <option value="">-- Select --</option>
                                    <option ng-repeat="c in ddlCustomerClassification" value="{{c.value}}">{{c.display}}</option>
                                </select>
                                <input ng-if="isReadOnly || !isFieldEditable('customersales', 'CustomerClassification')" type="text" class="input-field" ng-value="getDisplayFromDdl(ddlCustomerClassification, s.CustomerClassification)" readonly style="width:100%;" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

        </div>
    </div>

    <!-- ========================= COMMENTS ========================= -->
    <div ng-if="mode === 'approval'">
        <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">
            Comments
        </button>
        <div class="content" style="max-height: none;">
            <div class="form-style-2" style="width: 100%;">
                <label>
                    <span>Comments</span>
                    <input type="text" class="input-field" ng-model="Header.LastComments" />
                </label>
            </div>
        </div>
    </div>

    <!-- ========================= ATTACHMENTS ========================= -->
    <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">Attachments</button>
    <div class="content" style="max-height: none;">
        <div class="form-style-2" style="width: 100%;">

            <!-- File picker — plain onchange, no ng-file-upload -->
            <div ng-hide="isReadOnly" style="margin-bottom: 10px;">
                <input type="file" id="bp-file-input" multiple
                       onchange="angular.element(this).scope().SelectAttachment(this.files)"
                       accept="*/*"
                       style="display:none;" />
                <input type="button" value="+ Add Attachment"
                       ng-click="triggerFileInput()"
                       ng-disabled="isSaving" />
                <span style="font-size:12px; color:#888; margin-left:8px;">Max 4MB per file. Files will be uploaded when you click Submit / Update.</span>
                <div class="attachment-error" ng-show="attachmentError">{{attachmentError}}</div>
                <div ng-show="isUploading" style="font-size:12px; color:#1a5fa8; margin-top:4px;">&#8987; Uploading files...</div>
            </div>

            <!-- Pending files -->
            <div ng-show="PendingFiles.length > 0" style="margin-bottom:10px;">
                <div style="font-weight:bold; font-size:12px; color:#b45309; margin-bottom:4px;">
                    Pending upload ({{PendingFiles.length}} file{{PendingFiles.length > 1 ? 's' : ''}}):
                </div>
                <div class="attachment-item" ng-repeat="f in PendingFiles"
                     style="background:#fffbeb; border-color:#f0d08a;">
                    <span style="flex:1;">&#128206; {{f.name}}</span>
                    <span style="font-size:11px; color:#999;">{{(f.size / 1024 / 1024).toFixed(2)}} MB</span>
                    <button class="remove-btn" ng-click="RemovePending(f)">&#x2715;</button>
                </div>
            </div>

            <!-- Saved attachments -->
            <div ng-show="Attachments.length > 0">
                <div style="font-weight:bold; font-size:12px; margin-bottom:4px;">Uploaded:</div>
                <div class="attachment-list">
                    <div class="attachment-item" ng-repeat="a in Attachments">
                        <a href="{{a.File_URL}}" target="_blank">&#128206; {{a.File_Name}}</a>
                        <span style="font-size:11px; color:#999;">{{a.Uploaded_By}} &mdash; {{a.Uploaded_Date}}</span>
                        <button class="remove-btn"
                                ng-hide="isReadOnly"
                                ng-click="RemoveAttachment(a)">&#x2715; Remove</button>
                    </div>
                </div>
            </div>

            <div ng-show="Attachments.length === 0 && PendingFiles.length === 0"
                 style="font-size:13px; color:#999; padding: 8px 0;">
                No attachments yet.
            </div>

        </div>
    </div>

    <!-- ========================= ACTION BUTTONS ========================= -->
    <div class="form-style-2" style="width: 100%; margin-top: 10px;">
        <input type="button" value="Submit" ng-click="Save()" ng-if="mode === 'create'" ng-disabled="isSaving" />
        <input type="button" value="Update" ng-click="Save()" ng-if="mode === 'update'" ng-disabled="isSaving" />
        <span ng-if="mode === 'approval'">
            <input type="button" value="Approve" class="approval" ng-click="Approve()" />
            <input type="button" value="Reject" class="cancel" ng-click="Reject()" />
            <input type="button" value="Revise" ng-click="Revise()" />
        </span>
        <input type="button" value="Close" ng-click="Close()" />
    </div>

    <!-- ========================= APPROVAL HISTORY ========================= -->
    <div ng-if="mode !== 'create' && HistoryLogs.length > 0">
        <button type="button" class="collapsible active" style="margin-top: 5px; padding: 10px;">Approval History Log</button>
        <div class="content" style="max-height: none;">
            <div class="form-style-2" style="width: 100%;">
                <table class="table2" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Person</th>
                            <th>Role</th>
                            <th>Comments</th>
                            <th>Action</th>
                            <th>Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr ng-repeat="i in HistoryLogs">
                            <td bgcolor="{{i.colorCode}}">{{i.Personal_Name}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Position}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Comments}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Action_Name}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Action_Date}}</td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

</div>

<script>
var coll = document.getElementsByClassName("collapsible");
for (var i = 0; i < coll.length; i++) {
    coll[i].addEventListener("click", function (e) {
        if (e.target.tagName === 'INPUT' || e.target.tagName === 'LABEL') return;
        e.preventDefault();
        this.classList.toggle("active");
        var content = this.nextElementSibling;
        if (content.style.maxHeight && content.style.maxHeight !== 'none') {
            content.style.maxHeight = null;
        } else {
            content.style.maxHeight = content.scrollHeight + "px";
        }
    });
}

angular.element(document).ready(function () {

    function getCtrlScope() {
        var el = document.querySelector('[ng-controller="ctrl"]');
        return el ? angular.element(el).scope() : null;
    }

    var STATIC_SEL = [
        '#sel-grouping', '#sel-bptype', '#sel-title',
        '#sel-country', '#sel-region', '#sel-zone', '#sel-taxcat',
        '#sel-vf-recon', '#sel-vf-payterm',
        '#sel-vp-currency',
        '#sel-cf-recon', '#sel-cf-payterm',
        '#sel-cf-bankstmt', '#sel-cf-custclass'
    ];

    var S2_OPTS = { width: '100%', allowClear: true, placeholder: '-- Select --', dropdownAutoWidth: false };

    function initSel(selector) {
        var $el = $(selector);
        if (!$el.length) return;
        if ($el.data('select2')) $el.select2('destroy');
        $el.select2(S2_OPTS);
        $el.on('change.s2', function () {
            var scope = getCtrlScope();
            if (scope) scope.$apply();
        });
        var ngDisabled = $el.attr('ng-disabled');
        if (ngDisabled) {
            var scope = getCtrlScope();
            if (scope) {
                scope.$watch(ngDisabled, function (val) {
                    $el.prop('disabled', !!val);
                    if ($el.data('select2')) $el.select2($.extend({}, S2_OPTS, { disabled: !!val }));
                });
            }
        }
    }

    function initBankSelects() {
        $('.bank-country-sel, .bank-key-sel, .bank-partner-sel').each(function () {
            var $el = $(this);
            if (!$el.data('select2')) {
                $el.select2(S2_OPTS);
                $el.on('change.s2', function () {
                    var scope = getCtrlScope();
                    if (scope) scope.$apply();
                });
            }
        });
    }

    function initSalesSelects() {
        var prefixes = [
            'sales-sel-district', 'sales-sel-office', 'sales-sel-salesgroup',
            'sales-sel-pricegroup', 'sales-sel-custgroup', 'sales-sel-shipcond',
            'sales-sel-inco', 'sales-sel-payterm', 'sales-sel-accassign',
            'sales-sel-taxclass', 'sales-sel-currency', 'sales-sel-custclass'
        ];
        prefixes.forEach(function (p) {
            $('[class*="' + p + '"]').each(function () {
                var $el = $(this);
                if (!$el.data('select2')) {
                    $el.select2(S2_OPTS);
                    $el.on('change.s2', function () {
                        var scope = getCtrlScope();
                        if (scope) scope.$apply();
                    });
                }
            });
        });
    }

    var observer = new MutationObserver(function (mutations) {
        var needsBank = false, needsSales = false, needsPaymethod = false;
        mutations.forEach(function (m) {
            m.addedNodes && m.addedNodes.forEach(function (n) {
                if (n.nodeType !== 1) return;
                if ($(n).find('.bank-country-sel, .bank-key-sel, .bank-partner-sel').length ||
                    $(n).hasClass('bank-country-sel') || $(n).hasClass('bank-key-sel') || $(n).hasClass('bank-partner-sel')) needsBank = true;
                if ($(n).find('[class*="sales-sel-"]').length) needsSales = true;
                if ($(n).find('.paymethod-multi').length || $(n).hasClass('paymethod-multi')) needsPaymethod = true;
            });
        });
        if (needsBank) setTimeout(initBankSelects, 50);
        if (needsSales) setTimeout(initSalesSelects, 50);
        if (needsPaymethod) setTimeout(reinitPaymethodSelects, 50);
    });

    var _suppressPayChange = false;

    // scopeArrProp: name of the $scope array to populate (e.g. 'VendorFinancePayArr')
    // onChangeFn: name of the $scope change handler to run after (e.g. 'onVendorFinancePayChange')
    function initMultiSel(selector, scopeArrProp, onChangeFn) {
        var $el = $(selector);
        if (!$el.length) return;
        if ($el.data('select2')) $el.select2('destroy');
        $el.off('change.s2');
        $el.select2({ width: '100%', placeholder: '-- Select --', dropdownAutoWidth: false, closeOnSelect: false });
        $el.on('change.s2', function () {
            if (_suppressPayChange) return;
            var scope = getCtrlScope();
            if (!scope) return;
            var vals = $el.val() || [];   // array of selected codes from select2
            scope.$apply(function () {
                scope[scopeArrProp] = vals;
                if (typeof scope[onChangeFn] === 'function') scope[onChangeFn]();
            });
        });
        var ngDisabled = $el.attr('ng-disabled');
        if (ngDisabled) {
            var scope = getCtrlScope();
            if (scope) {
                scope.$watch(ngDisabled, function (val) {
                    $el.prop('disabled', !!val);
                    if ($el.data('select2')) $el.select2($.extend({}, { width: '100%', placeholder: '-- Select --', closeOnSelect: false }, { disabled: !!val }));
                });
            }
        }
    }

    function pushToSelect2(selector, vals) {
        _suppressPayChange = true;
        $(selector).val(vals || []).trigger('change.select2');
        _suppressPayChange = false;
    }

    // Re-initialize the payment-method multi-selects when they re-enter the DOM
    // (e.g. a section is unlocked in update mode). Rebuilds select2 and restores values.
    function reinitPaymethodSelects() {
        var scope = getCtrlScope();
        if ($('#sel-vf-paymethod').length) {
            initMultiSel('#sel-vf-paymethod', 'VendorFinancePayArr', 'onVendorFinancePayChange');
            if (scope) pushToSelect2('#sel-vf-paymethod', scope.VendorFinancePayArr);
        }
        if ($('#sel-cf-paymethod').length) {
            initMultiSel('#sel-cf-paymethod', 'CustomerFinancePayArr', 'onCustomerFinancePayChange');
            if (scope) pushToSelect2('#sel-cf-paymethod', scope.CustomerFinancePayArr);
        }
    }

    observer.observe(document.body, { childList: true, subtree: true });

    setTimeout(function () {
        STATIC_SEL.forEach(function (id) { initSel(id); });
        initMultiSel('#sel-vf-paymethod', 'VendorFinancePayArr', 'onVendorFinancePayChange');
        initMultiSel('#sel-cf-paymethod', 'CustomerFinancePayArr', 'onCustomerFinancePayChange');
        initBankSelects();
        initSalesSelects();

        // Push stored values INTO the select2 widget when the model arrays change on load
        var scope = getCtrlScope();
        if (scope) {
            scope.$watch('VendorFinancePayArr', function (v) {
                setTimeout(function () { pushToSelect2('#sel-vf-paymethod', v); }, 0);
            }, true);
            scope.$watch('CustomerFinancePayArr', function (v) {
                setTimeout(function () { pushToSelect2('#sel-cf-paymethod', v); }, 0);
            }, true);
        }
    }, 300);
});
</script>

</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Business Partner Form
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server">
Business Partner Form
</asp:Content>
