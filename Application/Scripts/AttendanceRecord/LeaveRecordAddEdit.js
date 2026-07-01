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
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
    $(" #LeaveRecordJamiaCode").kendoDropDownList({
        filter: "contains",
    });
})

function SaveStaffLeaveRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'StaffLeaveRecordDetailSaveAddEdit',
            data: $("form#frmSaveStaffLeaveRecord").serialize(),      //data: { List: newpar },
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
    window.location.href = '/AttendanceRecord/LeaveRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStaffLeaveRecordDetailCount",
        dataType: "json",
        success: function (response) {
            $('#LeaveRecordCode').val(response);
            $('#LeaveRecordCode').parent().addClass('input--filled');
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

function FetchByFieldCode(obj) {
    var JamiaCode = $(obj).val();
    if (JamiaCode != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchDatabyJamiaCode",
            data: { JamiaCode: JamiaCode},
            dataType: "json",
            success: function (data) {
                if (data != null) {
                                                             
                    $('#LeaveRecordName').val(data.Name);
                    $('#LeaveRecordDeptTitle').val(data.DepartmentName);
                    $('#JamiaLocation').val(data.LocationID);
                       

                    $('#LeaveRecordName').parent().addClass('input--filled');                      
                    $('#LeaveRecordDeptTitle').parent().addClass('input--filled');
                    $('#JamiaLocation').parent().addClass('input--filled');                       

                    }
                

                else {
                    HidePreLoader();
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
