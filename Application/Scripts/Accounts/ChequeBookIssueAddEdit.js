var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    if (Culture == "ur-PK")
    { Dateformate = "dd/MM/yyyy"; }
    else
    { Dateformate = "MM/dd/yyyy" }

    $(".datepicker").parent().addClass('input--filled');

    if (ChequeBookIssueID_ != '0' && ChequeBookIssueID_ != '') {
        EditFormCheck();
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: ''
        });
    }
    else {
        GetChequeBookIssueKey();
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: ''
        });
    }

    BindValidation();
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        $('#WithdrawalInstrument_Type').attr("disabled", false);
        //$('#CurrencyID').attr("disabled", true);
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#ChequeBookCharges").prop("readonly", false);
        $("#ChequeBookNoFrom").prop("readonly", false);
        $("#ChequeBookNoTo").prop("readonly", false);
        $("#Narration").prop("readonly", false);
        $("#AccountNumber").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
    }
    else {
        $(".datepicker").addClass("pointernone");
        $("#ChequeBookIssueDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#ChequeBookCharges").prop("readonly", true);
        $("#ChequeBookNoFrom").prop("readonly", true);
        $("#ChequeBookNoTo").prop("readonly", true);
        $(".notChanged").addClass("disablefield");
    }
}
function SaveChequeBookIssue() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'ChequeBookIssueAddEdit',
            data: $("form#frmChequeBookIssueAddEdit").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomChequeBookIssueAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/Accounts/ChequeBookIssueAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/ChequeBookIssueAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/ChequeBookIssueList';
}
function GetChequeBookIssueKey() {
    $.ajax({
        type: "GET",
        url: "GetChequeBookIssueCount",
        dataType: "json",
        success: function (response) {
            $('#ChequeBookIssueCode').val(response);
            $('#ChequeBookIssueCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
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

$(".no-numbers").keydown(function (e) {
    if ((e.which >= 48 && e.which <= 57) || (e.which >= 96 && e.which <= 105)) {
        return false;
    }
    else {
        return true;
    }
});

$(".no-letters").keydown(function (e) {
    if (e.which > 31 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    else {
        return true;
    }
});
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
                data: { AccountNumber: AccountNumber, CurrencyID: 166, CashDepositType: 'CUAccount' },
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
        else {
            $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomChequeBookIssueAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}
function HideModelCustomCashDepositAlert() {
    $('#CustomChequeBookIssueAlert').modal('hide');
}
function FetchChequeNumber(Obj) {
    if (Obj.length < 10) {
        //  $('#' + type).val('');
    }
    else {
        var ChequeNumber = $(Obj).val();
        var type = $(Obj).attr('id');
        if (ChequeNumber != "") {
            $.ajax({
                type: "GET",
                url: "FetchChequeNumber",
                data: { ChequeNumber: ChequeNumber, type: type },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.CheckPoint == true) {
                        $(Obj).val('');
                        $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(MsgChequeBookAlreadyUsed);
                        $('#CustomChequeBookIssueAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick','HideModelCustomCashDepositAlert()');
                        //$('#AccountTitle').val(data.Name);
                        //$('#AccountTitle').parent().addClass('input--filled');
                        //$('#AccountBalance').val(data.AccountBalance);
                        //$('#AccountBalance').parent().addClass('input--filled');
                    }
                    else {
                        HidePreLoader();
                        //ShowAlert('Please Try Again Later');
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
        else {
            //$('#CustomChequeBookIssueAlert').find('#divAlertMessage').html("SelectType");
            //$('#CustomChequeBookIssueAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            //$('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}