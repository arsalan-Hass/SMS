var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    $('#CurrencyID').val('166');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    $(" #CurrencyID, #CashDepositType,#CompanyType ,#SupplierId,#AccountTypeCode,#AccountGroupCode,#AccountSubGroupCode,#IndividualAccountCode").kendoDropDownList({
        filter: "contains",
    });
    if (CashDepositID_ == '' || CashDepositID_ == '0') {
        GetAccountLedgerKey();
        GetGLAccountLedgerKey();
    }
    else {
        EditFormCheck();
    }
    $('#isCreditChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#CreditAmount').show();
        }
        else {
            $('#CreditAmount').hide();
           
        }
    });
    BindValidation();
    $("#SupplierId").data("kendoDropDownList").wrapper.hide()
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        // $("#AccLedgerDetailSave").hide();
        $("#LedgerAccount").prop("readonly", true);
        $("#LedgerAccount").prop("onkeyup", false);
        $("#LedgerAccount").addClass("disablefield");
        if ($("#CreditAmounts").val()) { $('#CreditAmount').show(); }
        else { $('#CreditAmount').hide() }
        
    }
    else {
        $("#AccLedgerDetailSave").hide();
        $("#LedgerAccount").prop("readonly", true);
        $("#LedgerAccount").prop("onkeyup", false);
        $("#CreditAmounts").prop("readonly", true);
        $("#CreditAmounts").prop("onkeypress", false);
        $("#LedgerAccount").addClass("disablefield");
        $("#CreditAmounts").addClass("disablefield");
        $("#Gen_Led_Code").addClass("disablefield");
        $("#Gen_Led_Tiltle").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
        if ($("#CreditAmounts").val()) { $('#CreditAmount').show(); }
        else { $('#CreditAmount').hide() }

    }
}
function SaveAccountLedgerOpening() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AccountLedgerOpeningAddEdit',
            data: $("form#frmSaveAccountLedgerOpening").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomAccLedgerAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAccLedgerAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAccLedgerAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/LedgerAccount/AccountLedgerOpeningAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/LedgerAccount/AccountLedgerOpeningAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/LedgerAccount/AccountLedgerOpeningList';
}
function RedirectToSamepage() {
    window.location.href = '/LedgerAccount/AccountLedgerOpeningAddEdit';
}
function GetAccountLedgerKey() {
    $.ajax({
        type: "GET",
        url: "GetAccountLedgerCount",
        dataType: "json",
        success: function (response) {
            $('#Gen_Led_Code').val(response);
            $('#Gen_Led_Code').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetGLAccountLedgerKey() {
    $.ajax({
        type: "GET",
        url: "GetGLAccountLedgerCounts",
        dataType: "json",
        success: function (response) {
            $('#LedgerAccount').val(response);
            $('#LedgerAccount').parent().addClass('input--filled');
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
        $('#Gen_Led_Tiltle').val('');
    }
    else {
        var LedgerAccount = $("#LedgerAccount").val();
        var CurrencyID = $("#CurrencyID").val();
        if (LedgerAccount != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { LedgerAccount: LedgerAccount, CurrencyID: CurrencyID },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        $('#Gen_Led_Tiltle').val(data.Name);
                        $('#Gen_Led_Tiltle').parent().addClass('input--filled');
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

$(".check").change(function () {
        if ($(this).prop("checked")) {
            $("#SupplierId").data("kendoDropDownList").wrapper.show();
            $("#Gen_Led_Tiltle").hide();
            $('#Gen_Led_Tiltle').attr("readonly", true);
            $('#Gen_Led_Tiltle').parent().addClass('input--filled');
            $(this).val(true);
        }
        else {
            $("#SupplierId").data("kendoDropDownList").wrapper.hide();
            $("#Gen_Led_Tiltle").show();
            $('#Gen_Led_Tiltle').attr("readonly", false);
            $(this).val(false);
        }       
});

function GetGenLedTittle(obj) {
    $('#SupplierIDs').val(obj.value);
    $('#Gen_Led_Tiltle').val($("#SupplierId").data("kendoDropDownList").text());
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