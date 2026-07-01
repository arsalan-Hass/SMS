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

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        if (Culture == "Urdu")
            Dateformate = "dd/MM/yyyy";
        else
            Dateformate = "MM/dd/yyyy"
        $(".datepicker").kendoDatePicker({
            format: Dateformate
        });
        $(".datepicker").parent().addClass('input--filled');

    }
    else {
        GetIndividualAccountCount()
        if (Culture == "Urdu")
            Dateformate = "dd/MM/yyyy";
        else
            Dateformate = "MM/dd/yyyy"
        $(".datepicker").kendoDatePicker({


            format: Dateformate,
            value: new Date()

        });
        $(".datepicker").parent().addClass('input--filled');
    }

    /*$('#IndividualAccountCode').mask('00-00-000-000');*/

    $("#AccountTypeCode ,#AccountGroupCode ,#AccountSubGroupCode ,#IndividualAccountCode").kendoDropDownList({
        filter: "contains",
    });

    BindValidation();
})

function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

        (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
        (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function SaveIndividualAccount() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEditIndividualAccount',
            data: $("form#frmSaveIndividualAccount").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#IndividualAccountAlert').find('#divAlertMessage').html(data.Msg);
                    $('#IndividualAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#IndividualAccountAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#IndividualAccountAlert').find('#divAlertMessage').html(data.Msg);
                    $('#IndividualAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#IndividualAccountAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function RedirectToList() {
    window.location.href = '/ChartOfAccount/IndividualAccountList';
}

function GetIndividualAccountCount() {
    $.ajax({
        type: "GET",
        url: "GetIndividualAccountCounts",
        dataType: "json",
        success: function (response) {
            $('#IndividualAccountSystemCode').val(response);
            $('#IndividualAccountSystemCode').parent().addClass('input--filled');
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

    window.location.href = "/Project/AddEdit?id=" + e
}

function GetProjectNameExist(obj) {
    var ProjectName = $(obj).val();
    if (ProjectName != "") {
        $.ajax({
            type: "GET",
            url: "GetProjectNameExist",
            data: { ProjectName },
            dataType: "json",
            success: function (response) {
                if (response == true) {
                    $('#IndividualAccountAlert').find('#divAlertMessage').html(ProTitleMsgExist);
                    $('#IndividualAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#IndividualAccountAlert').find('#btnOk').attr('onclick', "$('#IndividualAccountAlert').modal('hide')");
                    $('#Title').val('');
                    $('#Title').focus();
                }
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