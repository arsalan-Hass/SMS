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
        GetAllCommodityByName($('#_CommodityInfoMasterID'));
        GetAllAboutByName($('#_About'));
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

    $("#_Units ,#_TitleInfo ,#_PropertySale ,#_About ,#_PropertySold ,#_PayerDetailType ,#_ReceiptType,#_CommodityInfoMasterID").kendoDropDownList({
        filter: "contains",
    });
    BindValidation();
})

function SaveCommodityInfoRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AddCommodityInfoRecordSaveAddEdit',
            data: $("form#frmSaveCommodityInfoRecord").serialize(),      //data: { List: newpar },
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
    window.location.href = '/IncomeModuleInfo/AddCommodityInfoRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetCommodityInfoRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#CommodityRecordCode').val(response);
            $('#CommodityRecordCode').parent().addClass('input--filled');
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

function GetAllCommodityByName(val) {

    var _CommodityMasterID = $("#_CommodityInfoMasterID").val();
    if (_CommodityMasterID != "" && _CommodityMasterID != null) {
        $.ajax({

            type: "GET",
            url: "GetAllCommodityByName",
            data: { CommodityMasterID: _CommodityMasterID },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#CommodityDescription').val(data[0].CommodityTypeDescriptions);
                    $('#CommodityDescription').parent().addClass('input--filled');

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

function GetAllAboutByName(val) {

    var _AboutMasterID = $("#_About").val();
    if (_AboutMasterID != "" && _AboutMasterID != null) {
        $.ajax({

            type: "GET",
            url: "GetAllAboutByName",
            data: { AboutMasterID: _AboutMasterID },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#AboutDetails').val(data[0].AboutInfoDetailDescriptions);
                    $('#AboutDetails').parent().addClass('input--filled');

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
