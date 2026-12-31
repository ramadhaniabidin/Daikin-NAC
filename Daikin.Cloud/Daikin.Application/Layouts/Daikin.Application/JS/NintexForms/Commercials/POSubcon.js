NWF$(function () {
    const moduleCode = 'M019';
    const formNo = String(NWF$('.form-no input').val());
    const transactionId = 0;

    NWF$('.number').blur(function () {
        if (NWF$(this).val().length > 0) {
            NWF$(this).val(NWF$(this).val().replace(/,/g, ''));
            var amount = NWF$(this).val();
            NWF$(this).val(addCommas(amount));
        }
    });

    NWF$('.number').keypress(function (evt) {
        OnlyNumberAlsoDecimals(evt)
    });

    NWF$('.btnApproval input[type="radio"]').prop('checked', false);

    fetchHistoryLog(formNo, moduleCode, transactionId);
});


function fetchHistoryLog(formNo, moduleCode, transactionId) {
    const param = {
        'Form_No': formNo,
        'Transaction_ID': transactionId,
        'Module_Code': moduleCode
    };

    NWF$.ajax({
        type: 'POST',
        url: '/_layouts/15/Daikin.Application/WebServices/Master.asmx/GetHistoryLog',
        async: false,
        cache: false,
        data: JSON.stringify(param),
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            onSuccessFetchHistoryLog(response);
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log('Status : ', xhr.status, 'responseText: ', xhr.responseText, '-', thrownError);
        }
    });
};


function onSuccessFetchHistoryLog(response) {
    let trHTML = '';
    const parsedData = JSON.parse(response.d);
    const TotalRows = $("#tblHistory").find("tr:not(:first)").length;
    if (TotalRows > 0) {
        $("#tblHistory").find("tr:not(:first)").remove();
    }

    if (parsedData.Logs && Array.isArray(parsedData.Logs)) {
        parsedData.Logs.forEach(e => {
            trHTML += '<tr><td>' + e.Personal_Name + '</td>';
            trHTML += '<td>' + e.Position + '</td>';
            trHTML += '<td>' + e.Comments + '</td>';
            trHTML += '<td>' + e.Action_Name + '</td>';
            trHTML += '<td>' + e.Action_Date + '</td></tr>';
        });
    };

    $("#tblHistory > tbody").append(trHTML);
};