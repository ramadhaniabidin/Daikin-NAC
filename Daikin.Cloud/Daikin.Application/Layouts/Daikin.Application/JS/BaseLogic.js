function addCommas(nStr) {
    nStr += '';
    var x = nStr.split('.');
    var x1 = x[0];
    var x2 = x.length > 1 ? '.' + x[1] : '';
    var rgx = /(\d+)(\d{3})/;
    while (rgx.test(x1)) {
        x1 = x1.replace(rgx, '$1' + ',' + '$2');
    }
    return x1 + x2;
};

function GenerateGuid() {
    return ([1e7] + -1e3 + -4e3 + -8e3 + -1e11).replace(/[018]/g, c =>
        (c ^ crypto.getRandomValues(new Uint8Array(1))[0] & 15 >> c / 4).toString(16)
    );
};

function OnlyNumberAlsoDecimals(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if (charCode != 46 && charCode > 31
    && (charCode < 45 || charCode > 57)) {
        evt.preventDefault();
        return false;
    }
    return true;
}

function IsFileSizeExceeded(maxSizeInMB) {
    var isValid = false;
    for (var i = 0; i < NWF$('input[type=file]').length; i++) {
        if (NWF$('input[type=file]')[i].files.length > 0 && NWF$('input[type=file]')[i].files[0] !== null && NWF$('input[type=file]')[i].files[0] !== undefined) {
            if (NWF$('input[type=file]')[i].files[0].size > (maxSizeInMB * 1048600)) {
                var sizeInMB = Math.round(NWF$('input[type=file]')[i].files[0].size / 10486) / 100; // # MB with two decimal places
                isValid = true;
                //alert("The maximum file size is " + maxSizeInMB + "MB, but the file " + NWF$('input[type=file')[i].files[0].name + " is " + sizeInMB + "MB. Please reduce the file size before uploading.");
                break;
            }
        }
    }
    return isValid;
}


function IsEmpty(str) {
    return (!str || 0 === str.length);
}

function GetQueryString() {
    const params = {};
    const query = window.location.search.substring(1);

    if (!query) return params;

    query.split('&').forEach(pair => {
        const [key, value] = pair.split('=');
        params[key] = value;
    });
    console.log(params);
    return params;
};

function DateFormat_ddMMyyyy(date) {
    var monthNames = [
  "01", "02", "03",
  "04", "05", "06", "07",
  "08", "09", "10",
  "11", "12"
    ];

    var day = date.getDate();
    var monthIndex = date.getMonth();
    var year = date.getFullYear();
    var jam = date.getHours();
    var menit = date.getMinutes();

    var formatDate = day + '-' + monthNames[monthIndex] + '-' + year.toString();

    return formatDate;
}

function DateFormat_ddMMyyyy2(date) {
    var monthNames = [
  "01", "02", "03",
  "04", "05", "06", "07",
  "08", "09", "10",
  "11", "12"
    ];

    var day = date.getDate();
    var monthIndex = date.getMonth();
    var year = date.getFullYear();
    var jam = date.getHours();
    var menit = date.getMinutes();

    if (day < 10) {
        day += "0" + day;
    }

    var formatDate = day + '-' + monthNames[monthIndex] + '-' + year.toString();

    return formatDate;
}


function DateFormat_ddMMMyyyy(date) {
    var monthNames = [
  "Jan", "Feb", "Mar",
  "Apr", "May", "Jun", "Jul",
  "Aug", "Sep", "Oct",
  "Nov", "Dec"
    ];

    var day = date.getDate();
    var monthIndex = date.getMonth();
    var year = date.getFullYear();
    var jam = date.getHours();
    var menit = date.getMinutes();

    var formatDate = day + '-' + monthNames[monthIndex] + '-' + year.toString();

    //var strDateTime = [formatDate, [AddZero(jam), AddZero(menit)].join(":"), jam >= 12 ? "PM" : "AM"].join(" ");
    //var strDateTime = [formatDate, [AddZero(jam), AddZero(menit)].join(":")].join(" ");

    return formatDate;
}


function DateFormat_dMyy(date) {
    let monthNames = [
      "Jan", "Feb", "Mar",
      "Apr", "May", "Jun", "Jul",
      "Aug", "Sep", "Oct",
      "Nov", "Dec"
    ];

    let day = date.getDate();
    let monthIndex = date.getMonth();
    let year = date.getFullYear();
    let jam = date.getHours();
    let menit = date.getMinutes();

    let formatDate = day + ' ' + monthNames[monthIndex] + ' ' + year.toString();

    return formatDate;
};

function JSONDateToJavaScript(jsonDateString) {
    var d = new Date(parseInt(jsonDateString.replace('/Date(', '')));
    var result = DateFormat_ddMMMyyyy(d);
    return result;
}

//$.datepicker._gotoToday = function (id) {
//    var target = $(id);
//    var inst = this._getInst(target[0]);
//    if (this._get(inst, 'gotoCurrent') && inst.currentDay) {
//        inst.selectedDay = inst.currentDay;
//        inst.drawMonth = inst.selectedMonth = inst.currentMonth;
//        inst.drawYear = inst.selectedYear = inst.currentYear;
//    }
//    else {
//        var date = new Date();
//        inst.selectedDay = date.getDate();
//        inst.drawMonth = inst.selectedMonth = date.getMonth();
//        inst.drawYear = inst.selectedYear = date.getFullYear();
//        // the below two lines are new
//        this._setDateDatepicker(target, date);
//        this._selectDate(id, this._getDateDatepicker(target));
//    }
//    this._notifyChange(inst);
//    this._adjustDate(target);
//}