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
        Dateformate = "dd/MM/yyyy hh:mm tt";
    else
        Dateformate = "MM/dd/yyyy hh:mm:tt"
    $(".datepicker").kendoDateTimePicker({
      format: Dateformate ,
      Culture:("en-US") //Set culture,

    });
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        $(".datepicker2").kendoDateTimePicker({
            format: Dateformate,
            value: ''
        });
       
    }
    else
    {
        $(".datepicker2").kendoDateTimePicker({
            format: Dateformate,
            //max: moment(new Date()).toDate(),
            //min: moment(new Date()).subtract(6, 'months').toDate(),
            value: ''
        });
        GetCode();                
    }
    $("#LevelWiseDateSheetLevel").kendoDropDownList({
        filter: "contains",
    });
    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });
    $(".datepicker2").parent().addClass('input--filled');
   
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
})

function SaveLevelWiseDateSheet() {
    if (validateData()) {
        if ($("#_isNatureOfExam").is(":checked")) {
            $("#NatureOfExam").val("true")
        }
        else {
            $("#NatureOfExam").val("false")
        }
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'LevelWiseDateSheetSaveAddEdit',
            data: $("form#frmSaveInstitutionLevelWiseDateSheet").serialize(),      //data: { List: newpar },        
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomInstitutionDateSheetAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionDateSheetAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionDateSheetAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomInstitutionDateSheetAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionDateSheetAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionDateSheetAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                    $('#CustomInstitutionDateSheetAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/InstitutionName/LevelWiseDateSheetList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetLevelWiseDateSheetCount",
        dataType: "json",
        success: function (response) {
            $('#LevelWiseDateSheetCode').val(response);
            $('#LevelWiseDateSheetCode').parent().addClass('input--filled');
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

function GetAllInfosByExamLevels(obj) {

    var _ExamLevel = obj;
    if (_ExamLevel != "") {
        $.ajax({

            type: "GET",
            url: "GetAllInfosByExamLevel",
            data: { ExamLevel: _ExamLevel },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#LevelWiseDateSheet1').val(data[0].ExamLevelSubjects1);
                    $('#LevelWiseDateSheet1').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet2').val(data[0].ExamLevelSubjects2);
                    $('#LevelWiseDateSheet2').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet3').val(data[0].ExamLevelSubjects3);
                    $('#LevelWiseDateSheet3').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet4').val(data[0].ExamLevelSubjects4);
                    $('#LevelWiseDateSheet4').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet5').val(data[0].ExamLevelSubjects5);
                    $('#LevelWiseDateSheet5').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet6').val(data[0].ExamLevelSubjects6);
                    $('#LevelWiseDateSheet6').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet7').val(data[0].ExamLevelSubjects7);
                    $('#LevelWiseDateSheet7').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet8').val(data[0].ExamLevelSubjects8);
                    $('#LevelWiseDateSheet8').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet9').val(data[0].ExamLevelSubjects9);
                    $('#LevelWiseDateSheet9').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet10').val(data[0].ExamLevelSubjects10);
                    $('#LevelWiseDateSheet10').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet11').val(data[0].ExamLevelSubjects11);
                    $('#LevelWiseDateSheet11').parent().addClass('input--filled');

                    $('#LevelWiseDateSheet12').val(data[0].ExamLevelSubjects12);
                    $('#LevelWiseDateSheet12').parent().addClass('input--filled');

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