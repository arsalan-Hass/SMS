var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#Date_").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        //  value: new Date()
    });
    $("#CurrencyID").parent().addClass('input--filled');
    BindValidation();

    $("#CurrencyID").kendoDropDownList({
        filter: "contains",
    });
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

function GetData() {
    var Search_Currency = $("#CurrencyID").val();
    var Search_Date = $("#Date_").val();

    if (Search_Currency != "") {
        $.ajax({
            type: "GET",
            url: "GetDatabyCurrencyDate",
            data: { Search_Currency: Search_Currency, Search_Date: "" },
            dataType: "json",
            success: function (data) {
                if (data != null && data != 'false') {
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
                    $('#TotalAmount').val(data["TotalAmount"]);
                    $('#CashVaultsAmount').val(data["CashVaultsAmount"]);
                    $('#CashTillsAmount1').val(data["CashTillsAmount1"]);
                    $('#CashTillsAmount2').val(data["CashTillsAmount2"]);
                    $('#CashTillsAmount3').val(data["CashTillsAmount3"]);
                    $('#CashTillsAmount4').val(data["CashTillsAmount4"]);
                    $('#CashTillsAmount5').val(data["CashTillsAmount5"]);

                    $("#TotalAmount").parent().addClass('input--filled');
                    $("#CashVaultsAmount").parent().addClass('input--filled');
                    $("#CashTillsAmount1").parent().addClass('input--filled');
                    $("#CashTillsAmount2").parent().addClass('input--filled');
                    $("#CashTillsAmount3").parent().addClass('input--filled');
                    $("#CashTillsAmount4").parent().addClass('input--filled');
                    $("#CashTillsAmount5").parent().addClass('input--filled');
                }
                else if (data == 'false') {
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
                    $('#TotalAmount').val("");
                    $('#CashVaultsAmount').val("");
                    $('#CashTillsAmount1').val("");
                    $('#CashTillsAmount2').val("");
                    $('#CashTillsAmount3').val("");
                    $('#CashTillsAmount4').val("");
                    $('#CashTillsAmount5').val("");


                    $("#TotalAmount").parent().removeClass('input--filled');
                    $("#CashVaultsAmount").parent().removeClass('input--filled');
                    $("#CashTillsAmount").parent().removeClass('input--filled');
                    $("#CashTillsAmount1").parent().removeClass('input--filled');
                    $("#CashTillsAmount2").parent().removeClass('input--filled');
                    $("#CashTillsAmount3").parent().removeClass('input--filled');
                    $("#CashTillsAmount4").parent().removeClass('input--filled');
                    $("#CashTillsAmount5").parent().removeClass('input--filled');

                    $('#CustomCashTillAlert').find('#divAlertMessage').html(MsgCurrencyUserAuthorized_);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else {
                    HidePreLoader();
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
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

$("#bt_Search").click(function () {
    if (validateData()) {
        GetData();
    }
})
function HideModel() {
    $('#CustomCashTillAlert').modal('hide');
}