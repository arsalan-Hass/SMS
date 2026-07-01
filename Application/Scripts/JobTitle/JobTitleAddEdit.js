var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";

$(document).ready(function () {
    if (CheckView != 'Edit')
        GetCode();
  //  GridDocumentItems();

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $("#DepartmentId").kendoDropDownList({
        filter: "contains",
    });

    BindValidation();
})


function SaveJobTitle() {
   
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveJobTitle").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomJobTitleAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomJobTitleAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomJobTitleAlert').find('#btnOk').attr('onclick', 'RedirectOnEdit("' + data.id + '")');
                }
                else if (data.result == 2) {
                    $('#CustomJobTitleAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomJobTitleAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomJobTitleAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 3) {
                    $('#CustomJobTitleAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomJobTitleAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomJobTitleAlert').find('#btnOk').attr('onclick', '$("#CustomJobTitleAlert").modal("hide")');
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
    window.location.href = "/Section/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/JobTitle/JobTitleList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetJobTitleCount",
        dataType: "json",
        success: function (response) {
            $('#JobCode').val(response);
            $('#JobCode').parent().addClass('input--filled');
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
   
    window.location.href = "/JobTitle/AddEdit?id=" + e
}

