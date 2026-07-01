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
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,
        value: ''
    });
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');

    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    // GridDocumentItems();

    if (CashTransferID_ == '') {
        $('#CurrencyID').val('166');
        $('#CurrencyID2').val('166');
        GetCashTransferKey();
    }

    //  EditFormCheck();
    BindValidation();

    $(" #CurrencyID, #CurrencyID2, #Acc_Transfer_Type").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
    }
    else {
        $("#CashTransferDetailsSave").hide();

        $("#GLAccountNumberFrom").prop("readonly", true);
        $("#GLAccountNumberFrom").prop("onkeyup", false);

        $("#GLAccountNumberTo").prop("readonly", true);
        $("#GLAccountNumberTo").prop("onkeyup", false);

        $("#AccountNumber2").prop("readonly", true);
        $("#AccountNumber2").prop("onkeyup", false);

        $('#CurrencyID').attr("disabled", true);
        $('#CurrencyID2').attr("disabled", true);

        $("#GLAmount").prop("readonly", true);
        $("#GLAmount").prop("onkeyup", true);

        $("#Amount2").prop("readonly", true);

        $("#GLPurpose").prop("readonly", true);
        $("#GLPurpose_Credit").prop("readonly", true);
    }
}
function SaveGLAccTransfer() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'GLAccTransferAddEdit',
            data: $("form#frmSaveGLAccountTransfer").serialize(), //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomCashTransferAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/LedgerAccount/LedgerAccountTransferAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/LedgerAccount/LedgerAccountTransferAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/LedgerAccount/LedgerAccountTransferList';
}
function GetCashTransferKey() {
    $.ajax({
        type: "GET",
        url: "GetGLAccTransferCount",
        dataType: "json",
        success: function (response) {
            $('#GLAccTransferCode').val(response);
            $('#GLAccTransferCode').parent().addClass('input--filled');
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
        var AccountNumber = $("#GLAccountNumberFrom").val();
        var CurrencyID = $("#CurrencyID").val();
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber, CurrencyID: CurrencyID, CashDepositType: 'GLAccount' },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.Name != "") {
                        $('#GLAccountTitleFrom').val(data.Name);
                        $('#GLAccountTitleFrom').parent().addClass('input--filled');

                        $('#GLAccountBalance').val(data.AccountBalance);
                        $('#GLAccountBalance').parent().addClass('input--filled');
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
function FetchAccountNumber2(val) {
    if (val.length < 10) {
        $('#AccountTitle2').val('');
    }
    else {
        var AccountNumber2 = $("#GLAccountNumberTo").val();

        if (AccountNumber2 != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber2, CurrencyID: '166', CashDepositType: 'GLAccount' },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.Name != "") {
                        $('#GLAccountTitleTo').val(data.Name);
                        $('#GLAccountTitleTo').parent().addClass('input--filled');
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
function AmountCopy(val) {
    $('#Amount2').parent().addClass('input--filled');
    $("#Amount2").val($("#GLAmount").val());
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