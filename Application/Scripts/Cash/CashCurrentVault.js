var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $("#Amount").parent().addClass('input--filled');

    // EditFormCheck();
    BindValidation();

    $("#CurrencyID").kendoDropDownList({
        filter: "contains",
    });

    //if (CashDepositID_ == '') {
    //    GetCashDepositKey();
    //}
})
function UnsaveChanges() {
    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToList();
            return true;
        });
        $('#btnConfirmNo').unbind("click");
        $('#btnConfirmNo').click(function () {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
        RedirectToList();
}

function GetData(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetDatabyCurrency",
            data: { Id: ID },
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    $('#Note1').val(data["Note1"]);
                    $('#Note2').val(data["Note2"]);
                    $('#Note5').val(data["Note5"]);
                    $('#Note10').val(data["Note10"]);
                    $('#Note20').val(data["Note20"]);
                    $('#Note50').val(data["Note50"]);
                    $('#Note100').val(data["Note100"]);
                    $('#Note200').val(data["Note200"]);
                    $('#Note500').val(data["Note500"]);
                    $('#Note1000').val(data["Note1000"]);
                    $('#Note5000').val(data["Note5000"]);
                    $('#Amount').val(data["Amount"]);
                }
                else {
                    $('#Note1').val("");
                    $('#Note2').val("");
                    $('#Note5').val("");
                    $('#Note10').val("");
                    $('#Note20').val("");
                    $('#Note50').val("");
                    $('#Note100').val("");
                    $('#Note200').val("");
                    $('#Note500').val("");
                    $('#Note1000').val("");
                    $('#Note5000').val("");
                    $('#Amount').val("");
                }
            },
            failure: function (data) {
                alert(data.responseText);
            },
            error: function (data) {
                alert(data.responseText);
            }
        });
    }
}