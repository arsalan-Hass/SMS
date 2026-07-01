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
    $(".datepicker").parent().addClass('input--filled');

    EditFormCheck();
    BindValidation();

    $("#CurrencyID").kendoDropDownList({
        filter: "contains",
    });

    if (CashTillID_ == '') {
        GetCashTillKey();
    }
})
function EditFormCheck() {
    if (Page_ == "edit") {
        $(".kendo-dropdown-custom").addClass("pointernone");
        var amt = $("#Amount").val();
        $("#total").val(amt);
        $("#Diff").val('0');
    }
    else if (Page_ == "view") {
        $("#CashTillDetailsSave").hide();
        $("#Amount").prop("readonly", true);
        $("#Note1").prop("readonly", true);
        $("#Note1").prop("readonly", true);
        $("#Note2").prop("readonly", true);
        $("#Note5").prop("readonly", true);
        $("#Note10").prop("readonly", true);
        $("#Note20").prop("readonly", true);
        $("#Note50").prop("readonly", true);
        $("#Note100").prop("readonly", true);
        $("#Note200").prop("readonly", true);
        $("#Note500").prop("readonly", true);
        $("#Note1000").prop("readonly", true);
        $("#Note5000").prop("readonly", true);
        $("#Amount").addClass("disablefield");
        $("#Note1").addClass("disablefield");
        $("#Note2").addClass("disablefield");
        $("#Note5").addClass("disablefield");
        $("#Note10").addClass("disablefield");
        $("#Note20").addClass("disablefield");
        $("#Note50").addClass("disablefield");
        $("#Note100").addClass("disablefield");
        $("#Note200").addClass("disablefield");
        $("#Note500").addClass("disablefield");
        $("#Note1000").addClass("disablefield");
        $("#Note5000").addClass("disablefield");
        $("#total").addClass("disablefield");
        $("#Diff").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
        var amt = $("#Amount").val();
        $("#total").val(amt);
        $("#Diff").val('0');
    }
}
function SaveCashTill() {
    if (validateData()) {
        //if ($('#Diff').val() == '0') {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CashInTillAddEdit',
            data: $("form#frmSaveCashTill").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == '1' && data.Msg != null) {
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result != '1' && data.Msg != null) {
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(data.Msg);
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
            complete: function () {
                _flagFormChanged = false;
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
        //}
        //else {
        //    $('#CustomCashTillAlert').find('#divAlertMessage').html(MsgDiff_);
        //    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        //    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
        //}
    }
}
function RedirectOnEdit(e) {
    window.location.href = "/Cash/CashInTillAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Cash/CashInTillAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Cash/CashInTillList';
}
function RedirectToSamepage() {
    window.location.href = '/Cash/CashInTillAddEdit';
}
function GetCashTillKey() {
    $.ajax({
        type: "GET",
        url: "GetCashInTillCount",
        dataType: "json",
        success: function (response) {
            $('#CashTillCode').val(response);
            $('#CashTillCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();

        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#AccountTitle').val(data.AccountTitle);
                        $('#AccountTitle').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
                        ShowAlert('Please Try Again Later');
                    }
                },
                complete: function () {
                    _flagFormChanged = false;
                    HidePreLoader();
                },
                error: function (xhr, status, error) {
                    HidePreLoader();
                    var err = eval("(" + xhr.responseText + ")");
                    console.log(err.message);
                }
            });
        }
    }
}
function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}
function lettersOnly() {
    var charCode = event.keyCode;

    if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8)

        return true;
    else
        return false;
}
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

$('#dynamicDiv').on('input', '.getAmount', function (event) {
    var total = 0;
    var input = 0;
    var inputtitle = 0;
    var inputFinal = 0;
    var Amount = parseInt($('#Amount').val(), 10) || 0;
    var Diff = 0;
    $('.getAmount').each(function () {
        //  total += parseInt(this.value, 10) || 0;
        input = parseInt(this.value, 10) || 0;
        inputtitle = parseInt(this.title, 10) || 0;
        inputFinal = input * inputtitle;
        total += inputFinal;
        Diff = Amount - total;

        //consider || condition as `parseInt('')` is `NaN` or use `Number(this.value)`
    });
    $('.totalAmount').val(total);
    $('.differentAmount').val(Diff);
    if (Diff == 0 && Amount == total) {
        $("#Diff").attr('style', 'background-color:lightgreen');
        $("#total").attr('style', 'background-color:lightgreen');
    } else {
        $("#Diff").attr('style', 'background-color:antiquewhite');
        $("#total").attr('style', 'background-color:antiquewhite');
    }
})
$('#dynamicDiv2').on('input', '.getAmount', function (event) {
    var total = parseInt($('.totalAmount').val(), 10) || 0;
    var Amount = parseInt($('#Amount').val(), 10) || 0;
    var Diff = 0;
    $('.getAmount').each(function () {
        Diff = Amount - total;
        //consider || condition as `parseInt('')` is `NaN` or use `Number(this.value)`
    });
    $('.differentAmount').val(Diff);
    if (Diff == 0 && Amount == total) {
        $("#Diff").attr('style', 'background-color:lightgreen');
        $("#total").attr('style', 'background-color:lightgreen');
    } else {
        $("#Diff").attr('style', 'background-color:antiquewhite');
        $("#total").attr('style', 'background-color:antiquewhite');
    }
})
function HideModel() {
    $('#CustomCashTillAlert').modal('hide');
}