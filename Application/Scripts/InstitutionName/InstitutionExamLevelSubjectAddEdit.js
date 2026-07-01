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
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            value: ''
        });
       
    }
    else
    {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).toDate(),
            //min: moment(new Date()).subtract(6, 'months').toDate(),
            value: ' '
        });
        GetCode();                
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });
    $(".datepicker2").parent().addClass('input--filled');
   
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
})

function SaveInstitutionExamLevel() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'InstitutionExamLevelSubjectSaveAddEdit',
            data: $("form#frmSaveInstitutionExamLevelSubject").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomInstitutionExamAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionExamAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionExamAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomInstitutionExamAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionExamAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionExamAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                    $('#CustomInstitutionExamAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

//function Stay(e) {
//    _flagFormChanged = false;
//    window.location.href = "/Item/AddEdit?id=" + e
//}

function RedirectToList() {
    window.location.href = '/InstitutionName/InstitutionExamLevelSubjectList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetInstitutionExamLevelSubjectCount",
        dataType: "json",
        success: function (response) {
            $('#ExamLevelSubjectsCode').val(response);
            $('#ExamLevelSubjectsCode').parent().addClass('input--filled');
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

function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}