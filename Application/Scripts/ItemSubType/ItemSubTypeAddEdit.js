var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();
    if (CheckView != 'Edit')
        GetCode();

        //  $("#Title").keypress(function (key) {
        //if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
        //  });
          $("#ItemTypeId ,#Department").kendoDropDownList({
              filter: "contains",
          });
    BindValidation();
})


function SaveItemSubType() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveItemSubType").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomISTAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomISTAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomISTAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomISTAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetItemSubTypeCount",
        dataType: "json",
        success: function (response) {
            $('#ItemSubTypeCode').val(response);
            $('#ItemSubTypeCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/ItemSubType/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/ItemSubType/ItemSubTypeList';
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

function GetItemType(obj) {
    $("#ItemTypeId").data("kendoDropDownList").value('')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetItemTypeByDept",
            data: { Id: ID },
            dataType: "json",

            success: function (response) {
                $("#ItemTypeId").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---'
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
