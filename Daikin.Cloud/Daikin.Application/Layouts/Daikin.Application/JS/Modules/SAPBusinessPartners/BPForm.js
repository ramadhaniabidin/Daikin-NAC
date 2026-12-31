var app = angular.module("app", []);

app.controller("ctrl", function ($scope, $http) {

    $scope.isSaving = false;
    $scope.isReadOnly = false;
    $scope.mode = "create";
    $scope.itemId = null;
    $scope.bpLoaded = false;
    $scope.initialCheckboxState = {};

    // Section unlock state — keyed by section name, true = unlocked for editing
    $scope.sectionUnlocked = {};

    $scope.toggleSectionLock = function (section) {
        $scope.sectionUnlocked[section] = !$scope.sectionUnlocked[section];
    };

    $scope.isSectionEditable = function (section) {
        if ($scope.mode !== "update") return true;
        return !!$scope.sectionUnlocked[section];
    };

    // Whitelist of editable fields per section in update mode
    // To lock a field: remove it from the array. To unlock: add it back.
    $scope.sectionEditableFields = {
        //general: ["FirstName", "LastName", "Name1", "Name2", "Name3", "Name4", "SearchTerm1", "SearchTerm2", "Grouping", "Title"],
        address: ["Street1", "Street4", "Street5", "City", "PostalCode", "Country", "Region", "Telephone", "MobilePhone", "Email", "TransportZone"],
        //tax: ["TaxCategory", "TaxNumber"],
        bank: ["BankCountry", "BankKey", "BankAccountNo", "AccountHolder", "PartnerBankType"],
        vendorfinance: ["ReconAccount", "TermOfPayment", "PaymentMethod", "CorporateGroup"],
        vendorpurchasing: ["TermOfPayment", "Currency", "CorporateGroup"],
        customerfinance: ["ReconAccount", "TermOfPayment", "PaymentMethod", "BankStatement", "CustomerClassification"],
        customersales: ["SalesDistrict", "SalesOffice", "SalesGroup", "PriceGroup", "CustomerGroup", "ShippingCondition", "Incoterms", "IncotermsLocation", "TermOfPayment", "AccountAssignment", "TaxClassification", "Currency", "CustomerClassification"]
    };

    $scope.isFieldEditable = function (section, field) {
        if ($scope.mode !== "update") return true;
        if (!$scope.sectionUnlocked[section]) return false;
        var allowed = $scope.sectionEditableFields[section];
        return allowed ? allowed.indexOf(field) !== -1 : false;
    };

    $scope.isInitiallyChecked = function (field) {
        return !!($scope.initialCheckboxState && $scope.initialCheckboxState[field]);
    };

    // Generic ddl display resolver
    $scope.getDisplayFromDdl = function (ddlArray, value) {
        if (!value && value !== 0) return "";
        var found = (ddlArray || []).find(function (x) { return x.value == value; });
        return found ? found.display : value;
    };

    // Hardcoded display maps
    var BP_TYPE_MAP = { "PERSON": "Person", "ORG": "Organization" };
    $scope.displayBPType = function (val) { return BP_TYPE_MAP[val] || val; };
    $scope.displayTitle = function (val) {
        var found = $scope.ddlTitle.find(function (t) { return t.value === val; });
        return found ? found.display : val;
    };
    $scope.taxDuplicateError = false;
    $scope.taxNumberError = "";
    $scope.taxNumberMaxLength = 20;

    $scope.updateTaxNumberMaxLength = function () {
        $scope.taxNumberMaxLength = $scope.Header.TaxCategory === "ID1" ? 16 : 20;
    };

    $scope.Header = {
        CompanyCode: "1400",
        IsNonCommercial: false,
        IsApps: false,
        IsPPJK: false,
        IsUnloadingFee: false
    };
    $scope.Role = {};
    $scope.BankList = [];
    $scope.CustomerSales = [];
    $scope.VendorFinance = { CompanyCode: "1400" };
    $scope.VendorPurchasing = { PurchasingOrg: "1400" };
    $scope.CustomerFinance = { CompanyCode: "1400" };

    $scope.EnableVendorFinance = false;
    $scope.EnableVendorPurchasing = false;
    $scope.EnableCustomerFinance = false;

    $scope.EnableSalesCommon = false;
    $scope.EnableSalesService = false;
    $scope.DisableSalesChecklist = false;

    $scope.Attachments = [];
    $scope.PendingFiles = [];
    $scope.isUploading = false;
    $scope.attachmentError = "";

    $scope.requestMode = "create";
    $scope.updateBPNumber = "";
    $scope.bpNumberError = "";

    $scope.onRequestModeChange = function () {
        $scope.bpNumberError = "";
        $scope.updateBPNumber = "";
    };

    $scope.onBPNumberKeypress = function (e) {
        if (e.which === 13) $scope.loadByBPNumber();
    };

    $scope.loadByBPNumber = function () {
        if (!$scope.updateBPNumber) return;
        $scope.bpNumberError = "";

        $http.post(
            serviceBase + "GetBPByBPNumber",
            JSON.stringify({ bpNumber: $scope.updateBPNumber }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            if (!data || data.error) {
                $scope.bpNumberError = (data && data.error) ? data.error : "BP Number not found";
                return;
            }
            $scope.mode = "update";
            $scope.bpLoaded = true;
            $scope.sectionUnlocked = {};

            $scope.Header = data.Header || {};
            $scope.Header.CompanyCode = "1400";
            $scope.Header.IsNonCommercial = !!$scope.Header.IsNonCommercial;
            $scope.Header.IsApps = !!$scope.Header.IsApps;
            $scope.Header.IsPPJK = !!$scope.Header.IsPPJK;
            $scope.Header.IsUnloadingFee = !!$scope.Header.IsUnloadingFee;
            $scope.itemId = $scope.Header.ItemId ? String($scope.Header.ItemId) : null;
            $scope.updateTaxNumberMaxLength();

            $scope.Role = data.Role || {};
            $scope.VendorFinance = data.VendorFinance || {};
            $scope.VendorFinance.CompanyCode = "1400";
            $scope.VendorPurchasing = data.VendorPurchasing || {};
            $scope.VendorPurchasing.PurchasingOrg = "1400";
            $scope.CustomerFinance = data.CustomerFinance || {};
            $scope.CustomerFinance.CompanyCode = "1400";

            $scope.EnableVendorFinance = hasRealData($scope.VendorFinance);
            $scope.EnableVendorPurchasing = hasRealData($scope.VendorPurchasing);
            $scope.EnableCustomerFinance = hasRealData($scope.CustomerFinance);
            syncPaymentMethodArrays();

            $scope.BankList = mapBanksFromServer(data.Banks || []);
            if ($scope.BankList.length === 0) addDefaultBank();

            $scope.CustomerSales = data.CustomerSales || [];
            setSalesChecklistFromRows($scope.CustomerSales);
            $scope.DisableSalesChecklist = false;

            $scope.initialCheckboxState = {
                IsNonCommercial: $scope.Header.IsNonCommercial,
                IsApps: $scope.Header.IsApps,
                IsPPJK: $scope.Header.IsPPJK,
                IsUnloadingFee: $scope.Header.IsUnloadingFee,
                EnableVendorFinance: $scope.EnableVendorFinance,
                EnableVendorPurchasing: $scope.EnableVendorPurchasing,
                EnableCustomerFinance: $scope.EnableCustomerFinance,
                EnableSalesCommon: $scope.EnableSalesCommon,
                EnableSalesService: $scope.EnableSalesService
            };
            if ($scope.Header.HeaderID) {
                loadAttachments($scope.Header.HeaderID);
            }
            if ($scope.Header.FormNo && $scope.Header.ItemId) {
                loadHistoryLog($scope.Header.FormNo, $scope.Header.ItemId);
            }
        }, function () {
            $scope.bpNumberError = "Error loading BP data";
        });
    };

    $scope.searchCountry = "";
    $scope.searchZone = "";
    $scope.searchPriceGroup = "";
    $scope.searchBankCountry = [];
    $scope.searchPriceGroupRow = [];

    [
        "ddlRegion", "ddlZone", "ddlDistrict", "ddlOffice", "ddlPriceGroup",
        "ddlSalesGroup", "ddlCustomerGroup", "ddlPaymentTerms", "ddlVendorPaymentTerms",
        "ddlShippingConditions", "ddlIncoterms", "ddlCurrency", "ddlCountry",
        "ddlBankCountry",
        "ddlRecon", "ddlVendorRecon", "ddlPaymentMethod", "ddlBankStatement",
        "ddlCustomerClassification", "ddlAccountAssignment", "ddlTaxClassification",
        "ddlBank"
    ].forEach(function (k) { $scope[k] = []; });

    var bankNameMap = {};

    var COMPANY_CODE_MAP = {
        "1400": "1400 - PT Daikin Indonesia"
    };

    var SALES_ORG_MAP = {
        "1400": "1400 - PT Daikin Indonesia"
    };

    var DIST_CHANNEL_MAP = {
        "00": "00 - Common",
        "S0": "S0 - Service"
    };

    var DIVISION_MAP = {
        "10": "10 - Equipment",
        "00": "00 - Common",
        "20": "20 - Spare Parts",
        "30": "30 - Service"
    };

    $scope.displayCompanyCode = function (code) {
        return COMPANY_CODE_MAP[code] || code;
    };

    $scope.displaySalesOrg = function (code) {
        return SALES_ORG_MAP[code] || code;
    };

    $scope.displayDistChannel = function (code) {
        return DIST_CHANNEL_MAP[code] || code;
    };

    $scope.displayDivision = function (code) {
        return DIVISION_MAP[code] || code;
    };

    $scope.ddlTitle = [
        { value: "Mr.", display: "Mr" },
        { value: "Ms.", display: "Ms" },
        { value: "Company", display: "Company" }
    ];

    $scope.ddlGrouping = [];

    $scope.getFilteredTitles = function () {
        if ($scope.Header.BPType === "PERSON") {
            return $scope.ddlTitle.filter(function (t) { return t.value !== "Company"; });
        }
        if ($scope.Header.BPType === "ORG") {
            return $scope.ddlTitle.filter(function (t) { return t.value === "Company"; });
        }
        return [];
    };

    // Vendor Finance and Vendor Purchasing are linked: toggling one toggles the other.
    $scope.onVendorFinanceToggle = function () {
        $scope.EnableVendorPurchasing = $scope.EnableVendorFinance;
    };
    $scope.onVendorPurchasingToggle = function () {
        $scope.EnableVendorFinance = $scope.EnableVendorPurchasing;
    };

    $scope.onBPTypeChange = function () {
        $scope.Header.Title = "";
        if ($scope.Header.BPType === "PERSON") {
            $scope.Header.Name1 = "";
            $scope.Header.Name2 = "";
            $scope.Header.Name3 = "";
            $scope.Header.Name4 = "";
        } else if ($scope.Header.BPType === "ORG") {
            $scope.Header.FirstName = "";
            $scope.Header.LastName = "";
        }
    };

    $scope.onBankKeyChange = function (bank) {
        bank.BankName = bankNameMap[bank.BankKey] || "";
    };

    $scope.onBankCountryChange = function (bank) {
        bank.PartnerBankType = "";
        bank.ddlPartnerBank = [];
        if (!bank.BankCountry) return;

        $http.post(
            serviceBase + "GetPartnerBanks",
            JSON.stringify({ countryCode: bank.BankCountry }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            bank.ddlPartnerBank = (data && !data.error) ? data : [];
        }, function () {
            bank.ddlPartnerBank = [];
        });
    };

    $scope.checkTaxNumberDuplicate = function () {
        $scope.taxDuplicateError = false;
        $scope.taxNumberError = "";
        $scope.updateTaxNumberMaxLength();
        if (!$scope.Header.TaxCategory || !$scope.Header.TaxNumber) return;

        $http.post(
            serviceBase + "CheckTaxNumberDuplicate",
            JSON.stringify({
                taxCategory: $scope.Header.TaxCategory,
                taxNumber: $scope.Header.TaxNumber,
                itemId: $scope.itemId ? parseInt($scope.itemId, 10) : 0,
                bpNumber: $scope.Header.BPCode || ""
            }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            $scope.taxDuplicateError = !!(data && data.isDuplicate);
        });
    };

    $scope.validateTaxNumber = function () {
        $scope.taxNumberError = "";
        if ($scope.Header.TaxCategory !== "ID1") return;
        var val = $scope.Header.TaxNumber || "";
        if (!/^\d+$/.test(val)) {
            $scope.taxNumberError = "NPWP/KTP must contain numbers only.";
        } else if (val.length !== 16) {
            $scope.taxNumberError = "NPWP/KTP must be exactly 16 digits.";
        }
    };

    var baseUrl = _spPageContextInfo.webAbsoluteUrl;
    var serviceBase = baseUrl + "/_layouts/15/Daikin.Application/WebServices/BusinessPartners.asmx/";
    var masterBase = baseUrl + "/_layouts/15/Daikin.Application/WebServices/Master.asmx/";

    $scope.HistoryLogs = [];
    $scope.emailError = "";
    $scope.postalCodeError = "";

    $scope.validateEmail = function () {
        $scope.emailError = "";
        var val = $scope.Header.Email || "";
        if (!val) return;
        var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!re.test(val)) {
            $scope.emailError = "Invalid email format.";
        }
    };

    // ---- Payment Method multi-select (stored as concatenated string e.g. "CT") ----
    // UI binds to an array; we join in master (ddlPaymentMethod) order into the
    // string that the SP/payload expect. Split back to array on load.
    $scope.VendorFinancePayArr = [];
    $scope.CustomerFinancePayArr = [];

    function joinPaymentMethods(arr) {
        if (!arr || !arr.length) return "";
        var order = ($scope.ddlPaymentMethod || []).map(function (m) { return m.value; });
        // keep only known codes, ordered by master data
        return order.filter(function (code) { return arr.indexOf(code) !== -1; }).join("");
    }

    function splitPaymentMethods(str) {
        if (!str) return [];
        return String(str).split(""); // single-char codes
    }

    $scope.onVendorFinancePayChange = function () {
        $scope.VendorFinance.PaymentMethod = joinPaymentMethods($scope.VendorFinancePayArr);
    };
    $scope.onCustomerFinancePayChange = function () {
        $scope.CustomerFinance.PaymentMethod = joinPaymentMethods($scope.CustomerFinancePayArr);
    };

    // Friendly names for readonly display, e.g. "Check, Bank Transfer"
    $scope.paymentMethodDisplay = function (str) {
        var codes = splitPaymentMethods(str);
        if (!codes.length) return "";
        var map = {};
        ($scope.ddlPaymentMethod || []).forEach(function (m) { map[m.value] = m.display; });
        return codes.map(function (c) { return map[c] || c; }).join(", ");
    };

    // Rebuild the arrays from the stored strings (call after VF/CF load)
    function syncPaymentMethodArrays() {
        $scope.VendorFinancePayArr = splitPaymentMethods(
            $scope.VendorFinance ? $scope.VendorFinance.PaymentMethod : "");
        $scope.CustomerFinancePayArr = splitPaymentMethods(
            $scope.CustomerFinance ? $scope.CustomerFinance.PaymentMethod : "");
    }

    $scope.validatePostalCode = function () {
        $scope.postalCodeError = "";
        var val = $scope.Header.PostalCode || "";
        if (!val) return;
        if (!/^\d{5}$/.test(val)) {
            $scope.postalCodeError = "Postal code must be exactly 5 digits.";
        }
    };

    // Returns an error string if any required field in an enabled customer
    // section is blank; otherwise returns "". Applies only to enabled sections.
    // Mandatory fields (the ones marked * on the form). Applies on create and update.
    // Returns an error string, or "" when all required fields are filled.
    function validateMandatoryFields() {
        function blank(v) {
            return v === null || v === undefined || String(v).trim() === "";
        }

        var h = $scope.Header || {};

        // --- General Information ---
        if (blank(h.Grouping)) return "General Information: BP Grouping is required.";
        if (blank(h.BPType)) return "General Information: BP Type is required.";
        if (blank(h.Title)) return "General Information: Title is required.";

        if (h.BPType === "PERSON") {
            if (blank(h.FirstName)) return "General Information: First Name is required.";
            if (blank(h.LastName)) return "General Information: Last Name is required.";
        } else if (h.BPType === "ORG") {
            if (blank(h.Name1)) return "General Information: Name 1 is required.";
        }

        // --- Address ---
        if (blank(h.Street1)) return "Address: Street 1 is required.";
        if (blank(h.City)) return "Address: City is required.";
        if (blank(h.PostalCode)) return "Address: Postal Code is required.";
        if (blank(h.Country)) return "Address: Country is required.";
        if (blank(h.Region)) return "Address: Region is required.";
        if (blank(h.TransportZone)) return "Address: Transportation Zone is required.";

        // --- Tax ---
        if (blank(h.TaxCategory)) return "Tax Information: Tax Number Category is required.";
        if (blank(h.TaxNumber)) return "Tax Information: Tax Number is required.";

        // --- At least one extend role must be selected (create only) ---
        if ($scope.mode === "create") {
            var anyRole = $scope.EnableVendorFinance
                || $scope.EnableVendorPurchasing
                || $scope.EnableCustomerFinance
                || $scope.EnableSalesCommon
                || $scope.EnableSalesService;
            if (!anyRole) {
                return "Please select at least one role (Vendor Finance, Vendor Purchasing, Customer Finance, or Sales).";
            }
        }

        return "";
    }

    function validateEnabledSections() {
        function blank(v) {
            return v === null || v === undefined || String(v).trim() === "";
        }

        if ($scope.EnableVendorFinance) {
            var vf = $scope.VendorFinance || {};
            var vfFields = [
                ["ReconAccount", "Reconciliation Account"],
                ["TermOfPayment", "Term of Payment"],
                ["PaymentMethod", "Payment Method"],
                ["CorporateGroup", "Vendor Corporate Group"]
            ];
            for (var vi = 0; vi < vfFields.length; vi++) {
                if (blank(vf[vfFields[vi][0]])) {
                    return "Vendor Finance: " + vfFields[vi][1] + " is required.";
                }
            }
        }

        if ($scope.EnableVendorPurchasing) {
            var vp = $scope.VendorPurchasing || {};
            // Term of Payment + Corporate Group mirror Finance (auto-filled); validate the rest + those two
            var vpFields = [
                ["PurchasingOrg", "Purchasing Org"],
                ["TermOfPayment", "Term of Payment"],
                ["Currency", "Currency"],
                ["CorporateGroup", "Vendor Corporate Group"]
            ];
            for (var pi = 0; pi < vpFields.length; pi++) {
                if (blank(vp[vpFields[pi][0]])) {
                    return "Vendor Purchasing: " + vpFields[pi][1] + " is required.";
                }
            }
        }

        if ($scope.EnableCustomerFinance) {
            var cf = $scope.CustomerFinance || {};
            var cfFields = [
                ["ReconAccount", "Reconciliation Account"],
                ["TermOfPayment", "Term of Payment"],
                ["PaymentMethod", "Payment Method"],
                ["BankStatement", "Bank Statement"],
                ["CustomerClassification", "Customer Classification"]
            ];
            for (var i = 0; i < cfFields.length; i++) {
                if (blank(cf[cfFields[i][0]])) {
                    return "Customer Finance: " + cfFields[i][1] + " is required.";
                }
            }
        }

        var salesEnabled = $scope.EnableSalesCommon || $scope.EnableSalesService;
        if (salesEnabled) {
            var rows = $scope.CustomerSales || [];
            var salesFields = [
                ["SalesDistrict", "Sales District"],
                ["SalesOffice", "Sales Office"],
                ["SalesGroup", "Sales Group"],
                ["PriceGroup", "Price Group"],
                ["CustomerGroup", "Customer Group"],
                ["ShippingCondition", "Shipping Condition"],
                ["Incoterms", "Incoterms"],
                ["IncotermsLocation", "Incoterms Location"],
                ["TermOfPayment", "Term of Payment"],
                ["AccountAssignmentGroup", "Account Assignment"],
                ["TaxClassification", "Tax Classification"],
                ["Currency", "Currency"],
                ["CustomerClassification", "Customer Classification"]
            ];
            for (var r = 0; r < rows.length; r++) {
                for (var f = 0; f < salesFields.length; f++) {
                    if (blank(rows[r][salesFields[f][0]])) {
                        var label = $scope.displayDistChannel(rows[r].DistributionChannel) + "/" + $scope.displayDivision(rows[r].Division);
                        return "Customer Sales (" + label + "): " + salesFields[f][1] + " is required.";
                    }
                }
            }
        }

        return "";
    }

    function loadHistoryLog(formNo, itemId) {
        if (!formNo || !itemId) return;
        $scope.HistoryLogs = [];
        $http.post(
            masterBase + "GetHistoryLog",
            JSON.stringify({
                Form_No: formNo,
                Module_Code: "M030",
                Transaction_ID: parseInt(itemId, 10)
            }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var raw = (res && res.data) ? (res.data.d || res.data) : null;
            var data = typeof raw === "string" ? JSON.parse(raw) : raw;
            if (data && data.ProcessSuccess) {
                $scope.HistoryLogs = data.Logs || [];
            }
        });
    }

    function asmxData(res) {
        return (res && res.data) ? (res.data.d || res.data) : null;
    }

    function getQueryStringValue(key) {
        return new URLSearchParams(window.location.search).get(key);
    }

    function loadLookup(type) {
        return $http.post(
            serviceBase + "GetLookup",
            JSON.stringify({ type: type }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        );
    }

    function assignLookup(type, target, filterFn) {
        loadLookup(type).then(function (r) {
            var data = asmxData(r);
            var items = data || [];
            if (typeof filterFn === "function") items = items.filter(filterFn);
            $scope[target] = items;
        }, function () {
            $scope[target] = [];
        });
    }

    function initLookups() {
        loadLookup("BPGrouping").then(function (r) {
            var data = asmxData(r);
            $scope.ddlGrouping = (data || []).map(function (x) {
                return { value: x.value, display: x.display };
            });
        }, function () { $scope.ddlGrouping = []; });

        assignLookup("Region", "ddlRegion");
        assignLookup("Zone", "ddlZone");
        assignLookup("SalesDistrict", "ddlDistrict");
        assignLookup("SalesOffice", "ddlOffice");
        assignLookup("SalesGroup", "ddlSalesGroup");
        assignLookup("PriceGroup", "ddlPriceGroup");
        assignLookup("TermOfPayments", "ddlPaymentTerms");
        assignLookup("VendorTermOfPayments", "ddlVendorPaymentTerms");
        assignLookup("ShippingCondition", "ddlShippingConditions");
        assignLookup("Incoterms", "ddlIncoterms");
        assignLookup("Currency", "ddlCurrency");
        assignLookup("Country", "ddlCountry");
        assignLookup("BankCountry", "ddlBankCountry");
        assignLookup("VendorReconAccount", "ddlVendorRecon");
        assignLookup("RecontAccount", "ddlRecon");
        assignLookup("PaymentMethod", "ddlPaymentMethod");
        assignLookup("BankStatement", "ddlBankStatement");
        assignLookup("CustomerClassification", "ddlCustomerClassification", function (x) {
            return x.value !== "21";
        });
        assignLookup("TaxClassification", "ddlTaxClassification");
        assignLookup("AccountAssignment", "ddlAccountAssignment");
        assignLookup("TaxCategory", "ddlTaxCategory");
        assignLookup("CustomerGroup", "ddlCustomerGroup");
        loadLookup("Bank").then(function (r) {
            var data = asmxData(r);
            $scope.ddlBank = data || [];
            bankNameMap = {};
            ($scope.ddlBank).forEach(function (b) {
                bankNameMap[b.value] = b.description || b.display || "";
            });
        }, function () { $scope.ddlBank = []; });
    }

    function salesKey(dc, div) { return dc + "|" + div; }

    $scope.syncCustomerSales = function () {
        var existingMap = {};
        ($scope.CustomerSales || []).forEach(function (s) {
            existingMap[salesKey(s.DistributionChannel, s.Division)] = angular.copy(s);
        });

        $scope.CustomerSales.length = 0;

        function upsert(dc, div) {
            var k = salesKey(dc, div);
            var isNew = !existingMap[k];
            var row = existingMap[k] || {
                SalesOrg: "1400",
                DistributionChannel: dc,
                Division: div
            };
            $scope.CustomerSales.push(row);
            if (isNew && $scope.mode === "update") {
                $scope.sectionUnlocked["customersales"] = true;
            }
        }

        if ($scope.EnableSalesCommon) upsert("00", "10");
        if ($scope.EnableSalesService) {
            upsert("S0", "20");
            upsert("S0", "30");
        }

        if ($scope.CustomerSales.length > 3) {
            $scope.CustomerSales = $scope.CustomerSales.slice(0, 3);
        }
    };

    function setSalesChecklistFromRows(rows) {
        var hasCommon = false;
        var hasService = false;
        (rows || []).forEach(function (s) {
            if (s.DistributionChannel === "00" && s.Division === "10") hasCommon = true;
            if (s.DistributionChannel === "S0" && (s.Division === "20" || s.Division === "30")) hasService = true;
        });
        $scope.EnableSalesCommon = hasCommon;
        $scope.EnableSalesService = hasService;
    }

    function addDefaultBank() {
        $scope.BankList.push({
            BankCountry: null,
            BankKey: "",
            BankName: "",
            BankAccountNo: "",
            AccountHolder: "",
            PartnerBankType: "",
            Sequence_No: null,
            ddlPartnerBank: []
        });
    }

    $scope.AddBank = function () {
        if (!$scope.isReadOnly) addDefaultBank();
    };

    function normalizeBanksForSave() {
        $scope.BankList.forEach(function (b, idx) {
            b.Key = b.BankKey;
            b.Country = b.BankCountry;
            b.AccountNo = b.BankAccountNo;
            b.AccountName = b.AccountHolder;
            b.Partner = b.PartnerBankType;
            if (b.Sequence_No === undefined || b.Sequence_No === null) {
                b.Sequence_No = idx + 1;
            }
        });
    }

    function mapBanksFromServer(banks) {
        return (banks || []).map(function (x) {
            var key = x.Key || "";
            var bank = {
                BankCountry: x.Country || null,
                BankKey: key,
                BankName: bankNameMap[key] || x.BankName || "",
                BankAccountNo: x.AccountNo || "",
                AccountHolder: x.AccountName || "",
                PartnerBankType: x.Partner || "",
                Sequence_No: x.Sequence_No || null,
                ddlPartnerBank: []
            };
            // Load partner bank options for this country
            if (bank.BankCountry) {
                $http.post(
                    serviceBase + "GetPartnerBanks",
                    JSON.stringify({ countryCode: bank.BankCountry }),
                    { headers: { "Content-Type": "application/json; charset=utf-8" } }
                ).then(function (res) {
                    var data = asmxData(res);
                    bank.ddlPartnerBank = (data && !data.error) ? data : [];
                });
            }
            return bank;
        });
    }

    var FIXED_KEYS = ["CompanyCode", "PurchasingOrg"];

    function hasRealData(obj) {
        if (!obj) return false;
        return Object.keys(obj).some(function (k) {
            if (FIXED_KEYS.indexOf(k) !== -1) return false;
            var v = obj[k];
            return v !== null && v !== undefined && v !== "";
        });
    }

    function loadByItemId(itemId) {
        return $http.post(
            serviceBase + "GetBPByItemId",
            JSON.stringify({ itemId: parseInt(itemId, 10) }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            if (!data || data.error) {
                throw new Error((data && data.error) ? data.error : "No data returned");
            }

            $scope.Header = data.Header || {};
            $scope.Header.CompanyCode = "1400";
            $scope.Header.IsNonCommercial = !!$scope.Header.IsNonCommercial;
            $scope.Header.IsApps = !!$scope.Header.IsApps;
            $scope.Header.IsPPJK = !!$scope.Header.IsPPJK;
            $scope.Header.IsUnloadingFee = !!$scope.Header.IsUnloadingFee;

            $scope.Role = data.Role || {};

            $scope.VendorFinance = data.VendorFinance || {};
            $scope.VendorFinance.CompanyCode = "1400";

            $scope.VendorPurchasing = data.VendorPurchasing || {};
            $scope.VendorPurchasing.PurchasingOrg = "1400";

            $scope.CustomerFinance = data.CustomerFinance || {};
            $scope.CustomerFinance.CompanyCode = "1400";

            $scope.EnableVendorFinance = hasRealData($scope.VendorFinance);
            $scope.EnableVendorPurchasing = hasRealData($scope.VendorPurchasing);
            $scope.EnableCustomerFinance = hasRealData($scope.CustomerFinance);
            syncPaymentMethodArrays();

            $scope.BankList = mapBanksFromServer(data.Banks || []);
            if ($scope.BankList.length === 0) addDefaultBank();

            $scope.CustomerSales = data.CustomerSales || [];
            setSalesChecklistFromRows($scope.CustomerSales);
            $scope.DisableSalesChecklist = true;

            $scope.currentHeaderId = $scope.Header.HeaderID
                ? parseInt($scope.Header.HeaderID, 10) : null;
        });
    }

    function loadByItemIdWithAttachments(itemId) {
        return loadByItemId(itemId).then(function () {
            if ($scope.currentHeaderId) {
                loadAttachments($scope.currentHeaderId);
            }
            if ($scope.Header.FormNo && itemId) {
                loadHistoryLog($scope.Header.FormNo, itemId);
            }
        });
    }

    function initMode() {
        var itemId = getQueryStringValue("itemId");
        var mode = (getQueryStringValue("mode") || "create").toLowerCase();

        if (mode !== "create" && mode !== "update" && mode !== "approval" && mode !== "view") {
            mode = "view";
        }

        $scope.mode = mode;

        if (itemId) {
            $scope.itemId = itemId;
            $scope.isReadOnly = (mode === "view" || mode === "approval");
            $scope.DisableSalesChecklist = true;

            return loadByItemIdWithAttachments(itemId).catch(function (e) {
                alert((e && e.message) ? e.message : "Failed to load BP");
            });
        } else {
            $scope.itemId = null;
            $scope.isReadOnly = false;
            $scope.DisableSalesChecklist = false;
            addDefaultBank();
            return Promise.resolve();
        }
    }

    $scope.Save = function () {
        if ($scope.isSaving) return;
        if ($scope.isReadOnly) return;

        var mandatoryError = validateMandatoryFields();
        if (mandatoryError) {
            alert(mandatoryError);
            return;
        }

        if ($scope.requestMode !== "update" && $scope.taxDuplicateError) {
            alert("Tax number already exists. Please use a different tax number.");
            return;
        }
        $scope.validateTaxNumber();
        if ($scope.taxNumberError) {
            alert($scope.taxNumberError);
            return;
        }
        $scope.validateEmail();
        if ($scope.emailError) {
            alert($scope.emailError);
            return;
        }
        $scope.validatePostalCode();
        if ($scope.postalCodeError) {
            alert($scope.postalCodeError);
            return;
        }
        var custSectionError = validateEnabledSections();
        if (custSectionError) {
            alert(custSectionError);
            return;
        }
        normalizeBanksForSave();
        $scope.isSaving = true;

        var vf = ($scope.EnableVendorFinance && hasRealData($scope.VendorFinance)) ? $scope.VendorFinance : null;
        var vp = ($scope.EnableVendorPurchasing && hasRealData($scope.VendorPurchasing)) ? $scope.VendorPurchasing : null;
        var cf = ($scope.EnableCustomerFinance && hasRealData($scope.CustomerFinance)) ? $scope.CustomerFinance : null;

        var payload = {
            Header: $scope.Header,
            Role: $scope.Role,
            Sales: $scope.CustomerSales,
            Banks: $scope.BankList,
            VendorFinance: vf,
            VendorPurchasing: vp,
            CustomerFinance: cf,
            ItemId: $scope.itemId,
            IsExtend: ($scope.requestMode === "update")
        };

        // create & extend-by-BP-number => new transaction (SaveBP); revise => in-place (UpdateBP)
        var isExtend = ($scope.requestMode === "update");
        var method = (isExtend || $scope.mode === "create" || ($scope.mode === "update" && !$scope.itemId)) ? "SaveBP" : "UpdateBP";
        var listUrl = baseUrl + "/_layouts/15/Daikin.Application/Modules/BusinessPartners/BPList.aspx";

        $http.post(
            serviceBase + method,
            JSON.stringify({ model: payload }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            if (!data || data.error) {
                alert((data && data.error) ? data.error : "Save failed");
                return;
            }

            var savedFormNo = data.Form_No || data.form_No || "";
            var savedHeaderId = data.Header_ID;

            if (savedFormNo && savedHeaderId && $scope.PendingFiles.length > 0) {
                uploadPendingFiles(savedFormNo, savedHeaderId, function () {
                    alert("Saved successfully");
                    window.location.href = listUrl;
                });
            } else {
                alert("Saved successfully");
                window.location.href = listUrl;
            }
        }).catch(function () {
            alert("Error saving BP");
        }).finally(function () {
            $scope.isSaving = false;
        });
    };

    $scope.Approve = function () { approvalAction("Approve"); };
    $scope.Reject = function () { approvalAction("Reject"); };
    $scope.Revise = function () { approvalAction("Revise"); };

    function approvalAction(outcome) {
        if (!$scope.itemId) { alert("Missing itemId"); return; }

        var comment = ($scope.Header && $scope.Header.LastComments)
            ? $scope.Header.LastComments.trim() : "";

        if ((outcome === "Reject" || outcome === "Revise") && !comment) {
            alert("Comments are required when performing " + outcome + ".");
            return;
        }

        if (!confirm("Are you sure you want to " + outcome + " this request?")) return;

        $http.post(
            serviceBase + "BP_ApprovalAction",
            JSON.stringify({
                outcome: outcome,
                itemId: parseInt($scope.itemId, 10),
                comment: comment
            }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            if (data && data.Success === false) { alert(data.Message || "Action failed"); return; }
            alert(outcome + " success");
            window.location.href = baseUrl +
                "/_layouts/15/Daikin.Application/Modules/PendingTask/PendingTaskList.aspx";
        }).catch(function () {
            alert("Error performing " + outcome);
        });
    }

    $scope.Close = function () {
        window.location.href = baseUrl +
            "/_layouts/15/Daikin.Application/Modules/BusinessPartners/BPList.aspx";
    };

    $scope.triggerFileInput = function () {
        document.getElementById("bp-file-input").click();
    };

    $scope.SelectAttachment = function (files) {
        if (!files || files.length === 0) return;
        $scope.attachmentError = "";

        Array.prototype.forEach.call(files, function (file) {
            if (file.size > 4 * 1024 * 1024) {
                $scope.attachmentError = file.name + " exceeds 4MB limit.";
                return;
            }
            var exists = $scope.PendingFiles.some(function (f) { return f.name === file.name; });
            if (!exists) $scope.PendingFiles.push(file);
        });

        document.getElementById("bp-file-input").value = "";
        $scope.$apply();
    };

    $scope.RemovePending = function (file) {
        $scope.PendingFiles = $scope.PendingFiles.filter(function (f) { return f !== file; });
    };

    $scope.RemoveAttachment = function (attachment) {
        if (!confirm("Remove attachment " + attachment.File_Name + "?")) return;

        $http.post(
            serviceBase + "DeleteAttachment",
            JSON.stringify({ attachmentId: attachment.ID }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            if (data && !data.error) {
                $scope.Attachments = $scope.Attachments.filter(function (a) {
                    return a.ID !== attachment.ID;
                });
            } else {
                alert((data && data.error) ? data.error : "Failed to remove attachment");
            }
        });
    };

    function uploadPendingFiles(formNo, headerId, onComplete) {
        if ($scope.PendingFiles.length === 0) {
            if (onComplete) onComplete();
            return;
        }

        $scope.isUploading = true;
        var files = $scope.PendingFiles.slice();
        var done = 0;

        function fileFinished() {
            done++;
            if (done === files.length) {
                $scope.isUploading = false;
                $scope.PendingFiles = [];
                if (onComplete) onComplete();
            }
        }

        files.forEach(function (file) {
            var reader = new FileReader();

            reader.onload = function (e) {
                var base64 = e.target.result.split(",")[1];

                $http.post(
                    serviceBase + "UploadAttachment",
                    JSON.stringify({
                        headerId: headerId,
                        formNo: formNo,
                        fileName: file.name,
                        fileBase64: base64
                    }),
                    { headers: { "Content-Type": "application/json; charset=utf-8" } }
                ).then(function (res) {
                    var data = asmxData(res);
                    if (data && !data.error) {
                        $scope.Attachments.push({
                            ID: data.ID,
                            File_Name: file.name,
                            File_URL: data.File_URL,
                            Uploaded_By: data.Uploaded_By || "",
                            Uploaded_Date: data.Uploaded_Date || ""
                        });
                    } else {
                        $scope.attachmentError = "Failed to save " + file.name +
                            (data && data.error ? ": " + data.error : "");
                        alert($scope.attachmentError);
                    }
                }).catch(function (err) {
                    var errMsg = "HTTP " + (err && err.status) + " | " + JSON.stringify(err && err.data).substring(0, 200);
                    $scope.attachmentError = errMsg;
                    alert("Upload catch: " + errMsg);
                }).finally(function () {
                    fileFinished();
                });
            };

            reader.onerror = function () {
                $scope.attachmentError = "Failed to read file: " + file.name;
                $scope.$apply();
                fileFinished();
            };

            reader.readAsDataURL(file);
        });
    }

    function loadAttachments(headerId) {
        $http.post(
            serviceBase + "GetAttachments",
            JSON.stringify({ headerId: parseInt(headerId, 10) }),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        ).then(function (res) {
            var data = asmxData(res);
            $scope.Attachments = (data && !data.error) ? data : [];
        });
    }

    $scope.$watch("VendorFinance.TermOfPayment", function (v) {
        if (!$scope.VendorPurchasing) $scope.VendorPurchasing = {};
        $scope.VendorPurchasing.TermOfPayment = v;
    });
    $scope.$watch("VendorFinance.CorporateGroup", function (v) {
        if (!$scope.VendorPurchasing) $scope.VendorPurchasing = {};
        $scope.VendorPurchasing.CorporateGroup = v;
    });

    initLookups();
    initMode();
});