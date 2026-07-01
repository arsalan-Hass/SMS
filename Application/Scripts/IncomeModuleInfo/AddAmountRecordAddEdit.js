var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";

$(document).ready(function () {
    
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({ 
      format: Dateformate ,
      Culture:("en-US") //Set culture,

    });
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        $("#frmSaveAmountRecord input, #frmSaveAmountRecord textarea")
            .prop("readonly", true);

        // Dropdown disable
        $("#frmSaveAmountRecord select")
            .prop("disabled", true);

        // Hide Save
        $("#ItemDetailsSave").hide();
       
    }
    else
    {
        GetCode();                
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    jQuery('#ReceiptMobileNumber').mask('9999-9999999');
    jQuery('#ReceiptWhatsAppNumber').mask('9999-9999999');

    jQuery('#PayerMobileNumber').mask('9999-9999999');
    jQuery('#PayerWhatsAppNumber').mask('9999-9999999');

    $("#_CurrencyID ,#_TitleInfo ,#KindOfKhums ,#_About ,#_PaymentMethodType ,#_PayerDetailType ,#_ReceiptType ,#AccountTypeCode ,#AccountGroupCode ,#AccountSubGroupCode ,#IndividualAccountCode").kendoDropDownList({
        filter: "contains",
    });
    BindValidation();
})

function SaveAmountRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AddAmountRecordSaveAddEdit',
            data: $("form#frmSaveAmountRecord").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomLoanRecordTypeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomLoanRecordTypeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLoanRecordTypeAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomLoanRecordTypeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomLoanRecordTypeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLoanRecordTypeAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}

function RedirectToList() {
    window.location.href = '/IncomeModuleInfo/AddAmountRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetAmountRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#AmountRecordCode').val(response);
            $('#AmountRecordCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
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

function RedirectOnEdit(e) {

    window.location.href = "/IncomeModuleInfo/LoanRecordTypeList?id=" + e
}

function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var _CasDepositType = 'GLAccount';

        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountByJV",
                data: { AccountNumber: AccountNumber, CurrencyID: 166, CashDepositType: _CasDepositType },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        $('#AccountTitle').val(data.Name);
                        $('#AccountTitle').parent().addClass('input--filled');
                        $('#MonthlySalaryTransferBalance').val(data.AccountBalance);
                        $('#MonthlySalaryTransferBalance').parent().addClass('input--filled');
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
        // }
        else {
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}

function FetchAccountNumber2(val) {
    if (val.length < 10) {
        $('#AccountTitle2').val('');
    }
    else {
        var AccountNumber2 = $("#AccountNumber2").val();
        var _CasDepositType = 'GLAccount';

        if (AccountNumber2 != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountByJV",
                data: { AccountNumber: AccountNumber2, CurrencyID: 166, CashDepositType: _CasDepositType },

                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#AccountTitle2').val(data.Name);
                        $('#AccountTitle2').parent().addClass('input--filled');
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

function GetAccountGroupCode(obj) {
    $("#AccountGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountGroupCodes",
            data: { Accountgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetAccountSubGroupCode(obj) {
    $("#AccountSubGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountSubGroupCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountSubGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetIndividualAccountCode(obj) {
    $("#IndividualAccountCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetIndividualAccountCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#IndividualAccountCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}
