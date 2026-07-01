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
        Dateformate = "dd/MM/yyyy  h:mm tt";
    else
        Dateformate = "MM/dd/yyyy  h:mm tt"
   
    $('#ChequeDatess').kendoDateTimePicker({
        format: 'MM/dd/yyyy hh:mm tt'
    }).focus(function (e) {
        var obj = $("#" + e.target.id).data('kendoDateTimePicker');
        if (typeof (obj.options.opened) == 'undefined' || !obj.options.opened) {
            obj.open();
        }
    });
    
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        FetchByFieldCode($('#FieldCodeTT'))
        $("#ChequeDatess").kendoDateTimePicker({
            format: Dateformate,
            //value: new Date(),
            culture: ("en-US") //Set culture,

        });
    }
    else
    {
        $("#ChequeDatess").kendoDateTimePicker({
            format: Dateformate,
            value: new Date(),
            culture: ("en-US") //Set culture,

        });
        //GetCode();                
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });
    $("#DepartmentId,#AccountTypID ,#FieldCodeT").kendoDropDownList({
        filter: "contains",
    });

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
})

function SaveAttendanceRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AttendanceRecordSaveAddEdit',
            data: $("form#frmSaveAttendanceRecord").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomEmployeeRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomEmployeeRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/AttendanceRecord/AttendanceRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetEmployeeMasterRecordCount",
        dataType: "json",
        success: function (response) {
            $('#EmployeeSalCode').val(response);
            $('#EmployeeSalCode').parent().addClass('input--filled');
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

    window.location.href = "/AttendanceRecord/AttendanceRecordAddEdit?id=" + e
}

function GetList(obj) {
    var ID = $(obj).val();
    $("#FieldCodeT").val("");

    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetJamiaListbyDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#FieldCodeT").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Text",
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

function FetchByFieldCode(obj) {
    var Number = $(obj).val();
    var Type = $("#AccountTypID").val();
    if (Number != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchData2",
            data: { Number: Number, Type: Type },
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    var dep = data.DepartmentID;
                    if (Type == "5") {
                        $('#CompanyName').val(data.Accounts.AccountTitle);
                        $('#CompanyName').parent().addClass('input--filled');
                    }
                    else {
                        $("#FieldCodeDOB").kendoDatePicker({
                            format: "dd/MM/yyyy",
                            dateInput: false,
                            value: data.Accounts.FieldCodeDOB
                        });

                        //var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
                        //dropdownlist.value(dep);
                        //dropdownlist.trigger("change");

                        $('#EmployeeName').val(data.Accounts.FieldCodeName);
                        $('#FieldCodeCNIC').val(data.Accounts.FieldCodeCNIC);
                        $('#EmployeeMobileNo').val(data.Accounts.FieldCodeMobile);
                        $('#Address').val(data.Accounts.FieldCodeAddress);

                        $('#EmployeeName').parent().addClass('input--filled');
                        $('#Dob').parent().addClass('input--filled');
                        $('#FieldCodeCNIC').parent().addClass('input--filled');
                        $('#EmployeeMobileNo').parent().addClass('input--filled');
                        $('#Address').parent().addClass('input--filled');

                        
                    }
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
