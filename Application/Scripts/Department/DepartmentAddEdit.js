var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();
    
    if (CheckView != 'Edit')
        GetCode();

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $("#UnitId, #DivisionId").kendoDropDownList({
        filter: "contains",
    });
    BindValidation();
})


function SaveDepartment() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveDepartment").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomDepartmentAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomDepartmentAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', 'RedirectOnEdit("' + data.id + '")');
                }
                else if (data.result == 2) {
                    $('#CustomDepartmentAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomDepartmentAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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
    window.location.href = "/Department/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/Department/DepartmentList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetDepartmentCount",
        dataType: "json",
        success: function (response) {
            $('#DepartmentCode').val(response);
            $('#DepartmentCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetDivision(obj) {

    var ID = $(obj).val();
    if(ID != ""){
    $.ajax({
        type: "GET",
        url: "GetDivision",
        data: { Id: ID },
        dataType: "json",
        success: function (response) {
            //$('#DivisionId').empty().append('<option value> --Select-- </option>');
            //$.each(response, function () {
            //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
            //});

            $("#DivisionId").kendoDropDownList({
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

    window.location.href = "/Department/AddEdit?id=" + e
}

function GetDepartmentNameExist(obj) {
    
    var DepartmentName = $(obj).val();
    if (DepartmentName != "") {
        $.ajax({
            type: "GET",
            url: "GetDepartmentNameExist",
            data: { DepartmentName },
            dataType: "json",
            success: function (response) {
                if (response == true) {
                    $('#CustomDepartmentAlert').find('#divAlertMessage').html(DepTitleMsgExist);
                    $('#CustomDepartmentAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', "$('#CustomDepartmentAlert').modal('hide')");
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
