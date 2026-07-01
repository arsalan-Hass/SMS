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
        Dateformate = "dd/MM/yyyy hh:mm:ss tt";
    else
        Dateformate = "MM/dd/yyyy"
   
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            interval: 15

        });
       
    }
    else
    {
        GetCode();
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            value: new Date(),
            interval: 15


        });
        $(".datepicker").parent().addClass('input--filled');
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
    $(" #_StudentCode, #_WorkerCode ,#Violation ,#_Lesson").kendoDropDownList({
        filter: "contains",
    });
})

function SaveStudentDisciplineInfo() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'StudentDisciplineInfoSaveAddEdit',
            data: $("form#frmSaveStudentDisciplineInfo").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomLeaveRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomLeaveRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLeaveRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomLeaveRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomLeaveRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLeaveRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/DisciplineInfo/StudentDisciplineInfoList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentDisciplineInfoCounts",
        dataType: "json",
        success: function (response) {
            $('#StudentDisciplineCode').val(response);
            $('#StudentDisciplineCode').parent().addClass('input--filled');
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

    window.location.href = "/InstitutionName/AddEdit?id=" + e
}

function GetAllStudentsByCode(val) {

    var _StudentCode = $("#_StudentCode").val();
    var _GenderType = '1'
    if (_StudentCode != "" && _StudentCode != null) {
        $.ajax({

            type: "GET",
            url: "GetAllStudentsByCode",
            data: { StudentCode: _StudentCode, GenderType: _GenderType },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null && data.length > 0) {
                    $('#_StudentName').val(data[0].Name);
                    $('#_StudentName').parent().addClass('input--filled');

                    $('#_StudentFatherName').val(data[0].FatherName);
                    $('#_StudentFatherName').parent().addClass('input--filled');

                    $('#_Class').val(data[0].StdLevelWiseCurrentClass);
                    $('#_Class').parent().addClass('input--filled');

                    $('#_Area').val(data[0].CurrentAddress);
                    $('#_Area').parent().addClass('input--filled');
                   
                }

                else {
                    HidePreLoader();
                    ShowAlert('Please Try Again Later');
                    $('#_StudentName').val('');
                    $('#_StudentFatherName').val('');
                    $('#_Class').val('');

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

