NWF$(function () {
    GetCTNumber();
});


function GetCTNumber() {
    const formNo = NWF$(".form_no input").val();
    const param = {
        'Nintex_No': formNo
    };
    NWF$.ajax({
        type: "POST",
        url: '/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/GetCTNumber',
        async: false,
        cache: false,
        data: JSON.stringify(param),
        contentType: "application/json; charset=utf-8",
        success: function (data) {
            OnSuccessGetCTNumber(data)
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log('Status : ', xhr.status, 'responseText: ', xhr.responseText, '-', thrownError);
        }
    });
};

function OnSuccessGetCTNumber(data) {
    const parsedData = JSON.parse(data.d);

    const ct_number = parsedData.CT_Number;
    console.log("ct number: ", ct_number);
    NWF$(".ct_number input").val(ct_number);
};