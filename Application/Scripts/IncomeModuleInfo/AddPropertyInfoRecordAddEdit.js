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
        GetAllPropertyByName($('#_PropertyInfoMasterID'));    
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

    $("#_Units ,#_PropertyTypeMasterID ,#_Registry ,#_City ,#_StatementOwnershipRights ,#_PayerDetailType ,#_ReceiptType,#_PropertyInfoMasterID").kendoDropDownList({
        filter: "contains",
    });
    BindValidation();
})

function SavePropertyInfoRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AddPropertyInfoRecordSaveAddEdit',
            data: $("form#frmSavePropertyInfoRecord").serialize(),      //data: { List: newpar },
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
    window.location.href = '/IncomeModuleInfo/AddPropertyInfoRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetPropertyInfoRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#PropertyRecordCode').val(response);
            $('#PropertyRecordCode').parent().addClass('input--filled');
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

function GetAllPropertyByName(val) {

    var _PropertyMasterID = $("#_PropertyTypeMasterID").val();
    if (_PropertyMasterID != "" && _PropertyMasterID != null) {
        $.ajax({

            type: "GET",
            url: "GetAllPropertyByName",
            data: { PropertyMasterID: _PropertyMasterID },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#PropertyTypeDescription').val(data[0].PropertyTypeDescriptions);
                    $('#PropertyTypeDescription').parent().addClass('input--filled');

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

