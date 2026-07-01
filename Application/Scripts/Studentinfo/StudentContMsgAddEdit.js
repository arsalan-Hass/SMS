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

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        GetAllStudentsByCode($("#_StudentCode").val());
        $('#CurrentStatus').attr("disabled", "disabled");
        $('#CurrentStatus').trigger('change');
        $(".datepicker").kendoDatePicker({
            format: Dateformate

        });
    }
    else
    {
        GetCode();
        $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date()

    });
    $(".datepicker").parent().addClass('input--filled');
    }
    $("#_StudentCode ,#_StaffName ,#CurrentStatus").kendoDropDownList({
        filter: "contains",
    });
   

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
})

function SaveStudentContMsg() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'StudentContMsgSaveAddEdit',
            data: $("form#frmSaveStudentContMsg").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomStudentContMsgAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomStudentContMsgAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentContMsgAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomStudentContMsgAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomStudentContMsgAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentContMsgAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/StudentInfo/StudentContMsgList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentContactMessageCounts",
        dataType: "json",
        success: function (response) {
            $('#StudentContMsgCode').val(response);
            $('#StudentContMsgCode').parent().addClass('input--filled');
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

    window.location.href = "/StudentInfo/StudentContMsgAddEdit?id=" + e
}

function GetAllStudentsByCode(val) {

    var _StudentCode = $("#_StudentCode").val();
    var _GenderType =  '1'
    if (_StudentCode != "")
    {
        $.ajax({

                    type: "GET",
                    url: "GetAllStudentsByCode",
                    data: { StudentCode: _StudentCode, GenderType: _GenderType },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data != null) {
                            $('#_StudentName').val(data[0].Name);
                            $('#_StudentName').parent().addClass('input--filled');

                            $('#_StudentFatherName').val(data[0].FatherName);
                            $('#_StudentFatherName').parent().addClass('input--filled');

                            $('#_Class').val(data[0].class);
                            $('#_Class').parent().addClass('input--filled');

                            $('#_Area').val(data[0].CurrentAddress);
                            $('#_Area').parent().addClass('input--filled');

                            $('#_ContactNo1').val(data[0].HomePhone);
                            $('#_ContactNo1').parent().addClass('input--filled');

                            $('#_ContactNo2').val(data[0].EmergencyPhone);
                            $('#_ContactNo2').parent().addClass('input--filled');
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

$('#CurrentStatus').on('change', function () {
    if ($('#CurrentStatus').val() == 'Contact') {
        document.getElementById('ContactDivList').style.display = "block";
        document.getElementById('ContactDivList1').style.display = "block";
        document.getElementById('MessageDivList').style.display = "none";
        document.getElementById('MessageDivList1').style.display = "none";


    } else {
        document.getElementById('ContactDivList').style.display = "none";
        document.getElementById('ContactDivList1').style.display = "none";
        document.getElementById('MessageDivList').style.display = "block";
        document.getElementById('MessageDivList1').style.display = "block";
    }
});