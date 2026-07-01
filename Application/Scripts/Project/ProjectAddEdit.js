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
        if ($('#StartDate').val() != "") {
            _Date = $('#StartDate').val().split(' ')
            _DateFormat = _Date[0].replace(/\//g, "-");
            $('#StartDate').val(_DateFormat);
        }
        if ($('#TentativeDate').val() != "") {
            _Date = $('#TentativeDate').val().split(' ')
            _DateFormat = _Date[0].replace(/\//g, "-");
            $('#TentativeDate').val(_DateFormat);
        }
    }
    else
    {
        GetCode();
        $('#StartDate').val('').parent().parent().parent().removeClass('input--filled');
       
      
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
})

function SaveProject() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveProject").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomProjectAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomProjectAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomProjectAlert').find('#btnOk').attr('onclick', 'RedirectOnEdit("' + data.id + '")');
                }
                else if (data.result == 2) {
                    $('#CustomProjectAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomProjectAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomProjectAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/Project/ProjectList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetProjectCount",
        dataType: "json",
        success: function (response) {
            $('#ProjectCode').val(response);
            $('#ProjectCode').parent().addClass('input--filled');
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
                    $('#CustomProjectAlert').find('#divAlertMessage').html(ProTitleMsgExist);
                    $('#CustomProjectAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomProjectAlert').find('#btnOk').attr('onclick', "$('#CustomProjectAlert').modal('hide')");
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