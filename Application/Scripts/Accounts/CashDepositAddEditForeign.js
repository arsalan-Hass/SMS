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

    if (CashDepositID_ == '' || CashDepositID_ == '0') {
        GetCashDepositKey();
    }
    else {
        EditFormCheck();
    }

    BindValidation();

    $(" #CurrencyID, #CashDepositType,#CompanyType").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        // $("#CashDepositDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#AccountNumber").addClass("disablefield");
        $("#CashDeposit_Slip").prop("readonly", false);
        $("#Narration").prop("readonly", false);
        $("#Amount").prop("readonly", false);
        $("#CashDepositCode").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
        $("#CashDeposit_DateTime").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
    }
    else {
        $(".datepicker2").addClass("pointernone");
        $("#CashDepositDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#CashDeposit_Slip").prop("readonly", true);
        $("#Narration").prop("readonly", true);
        $("#Amount").prop("readonly", true);
        $("#Narration").addClass("disablefield");
        $("#Amount").addClass("disablefield");
        $("#CashDeposit_Slip").addClass("disablefield");
        $("#AccountNumber").addClass("disablefield");
        $("#CashDepositCode").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
        $("#CashDeposit_DateTime").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
    }
}
function SaveCashDeposit() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CashDepositAddEdit',
            data: $("form#frmSaveCashDeposit").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 'RPTCAS04' && data != null) {
                    window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
                    RedirectToSamepage();
                }
                else if (data != 'false' && data.Msg != null) {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
                }
                else if (data == 'false') {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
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
function RedirectOnEdit(e) {
    window.location.href = "/Accounts/CashDepositAddEditForeign?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/CashDepositAddEditForeign?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/CashDepositList';
}
function RedirectToSamepage() {
    window.location.href = '/Accounts/CashDepositAddEditForeign';
}
function GetCashDepositKey() {
    $.ajax({
        type: "GET",
        url: "GetCashDepositCount",
        dataType: "json",
        success: function (response) {
            $('#CashDepositCode').val(response);
            $('#CashDepositCode').parent().addClass('input--filled');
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
        var Index = $("#CashDepositType").data("kendoDropDownList");
        if (Index.selectedIndex != 0) {
            var AccountNumber = $("#AccountNumber").val();
            var CurrencyID = $("#CurrencyID").val();
            var CashDepositType = $("#CashDepositType").val();
            if (AccountNumber != "") {
                $.ajax({
                    type: "GET",
                    url: "GetFetchByAccount",
                    data: { AccountNumber: AccountNumber, CurrencyID: CurrencyID, CashDepositType: CashDepositType },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data != null) {
                            $('#AccountTitle').val(data.Name);
                            $('#AccountTitle').parent().addClass('input--filled');
                            $('#AccountBalance').val(data.AccountBalance);
                            $('#AccountBalance').parent().addClass('input--filled');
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
        else {
            $('#CustomCashDepositAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
function HideModel() {
    $('#CustomCashDepositAlert').modal('hide');
}