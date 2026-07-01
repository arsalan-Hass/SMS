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
})
function EditFormCheck() {
    
}
function SaveCurrentVault() {
    if (validateData()) {
        //if ($('#Diff').val() == '0') {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveCurrentVaultAddEdit',
            data: $("form#frmSaveCurrentVault").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == '1' && data.Msg != null) {
                    $('#CustomCashVaultAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashVaultAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
                }               
                else {
                    HidePreLoader();
                    $('#CustomCashVaultAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashVaultAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
        //    $('#CustomCashVaultAlert').find('#divAlertMessage').html(MsgDiff_);
        //    $('#CustomCashVaultAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        //    $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'HideModel()');
        //}
    }
}



function RedirectToSamepage() {
    window.location.href = '/Cash/CashCurrentVaultAddEdit';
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
    $('#CustomCashVaultAlert').modal('hide');
}