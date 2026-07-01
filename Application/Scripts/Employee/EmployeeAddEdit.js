var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();
   // $('#DivisionId').html('');
    
    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
   // GridDocumentItems();
    if (CheckView != 'Edit')
        GetEmployeeKey();

    BindValidation();
    //$("#FirstName, #LastName").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});

    $("#UnitId, #DivisionId, #DepartmentId").kendoDropDownList({
        filter: "contains",
    });
    //$("#JobTitleId").kendoMultiSelect({
    //    filter: "contains",
    //});
    $('.select2').select2({
        placeholder: " ",
        allowClear: true,
        multiple: true,
    });
    if (CheckView == 'Edit')
    {       
        if (JobTitles.length > 0) {
            $('#JobTitleId').select2().val(JobTitles).trigger('change');
        }
    }
    

    $("#DivisionId").data("kendoDropDownList").readonly();
    //$("#DepartmentId").data("kendoDropDownList").readonly();
    //$("#JobTitleId").data("kendoDropDownList").readonly(); 
  
})


function SaveEmployee() {
    
    if (validateData()) {
    window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveEmployee").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomEmployeeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeAlert').find('#btnOk').attr('onclick', 'RedirectOnEdit("' + data.Id + '")');
                }
                else if (data.result == 2) {
                    $('#CustomEmployeeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 3) {
                    $('#CustomEmployeeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeAlert').find('#btnOk').attr('onclick', '$("#CustomEmployeeAlert").modal("hide")');
                    $('#NIC').addClass('input-validation-error');
                    $('#NIC').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($('#NIC').siblings("label"))
                }
                else if (data.result == 4) {
                    $('#CustomEmployeeAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomEmployeeAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomEmployeeAlert').find('#btnOk').attr('onclick', '$("#CustomEmployeeAlert").modal("hide")');
                    $('#Email').addClass('input-validation-error');
                    $('#Email').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($('#Email').siblings("label"))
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
function RedirectOnEdit(e) {

    window.location.href = "/Employee/AddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Employee/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/Employee/EmployeeList';
}

function GetDivision(obj) {

    $("#DivisionId").data("kendoDropDownList").value('')
    $("#DepartmentId").data("kendoDropDownList").value('')
   // $("#JobTitleId").data("kendoMultiSelect").value('')
    var ID = $(obj).val();
    if (ID != "") {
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
                    
                    change: function (e) {
                        var dropdownlist = $("#DepartmentId").data("kendoDropDownList");                        
                        this.value().length ? dropdownlist.enable(true) : dropdownlist.enable(false)

                    }
                });
                if (response.length) {
                    $("#DivisionId").data("kendoDropDownList").enable(true)
                }
                else {
                    $("#DivisionId").data("kendoDropDownList").enable(false)
                    //$("#DepartmentId").data("kendoDropDownList").enable(false)
                   // $("#JobTitleId").data("kendoDropDownList").enable(false)
                   // $("#DepartmentId").data("kendoDropDownList").value('')
                   // $("#JobTitleId").data("kendoDropDownList").value('')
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
function GetJobtitle(obj) {

    //$("#JobTitleId").data("kendoMultiSelect").value('')
    var _DivisionId = $("#DivisionId").data("kendoDropDownList").value()
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAllJobTitlebyDepart",
            data: { Id: ID, DivisionId: _DivisionId },
            dataType: "json",
            success: function (response) {

                $('#JobTitleId').empty();

                datasource = [];

                $.each(response, function () {
                    //datasource.push({ Text: this['Text'], Value: this['Value'] });
                    console.log(this['Value'],this['Text'])
                    $('#JobTitleId').append($("<option></option>").val(this['Value']).html(this['Text']));
                });



                $('.select2').select2({
                    placeholder: " ",
                    allowClear: true,
                    multiple: true,
                  

                });
                
                 //if (response.length) {
                 //    $("#JobTitleId").data("kendoMultiSelect").enable(true);
                 //}
                 //else {
                 //    $("#JobTitleId").data("kendoMultiSelect").enable(false);
                 //}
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
function GetDept(obj) {

    $("#DepartmentId").data("kendoDropDownList").value('')
   // $("#JobTitleId").data("kendoMultiSelect").value('')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetDept",
            data: { Id: ID },
            dataType: "json",
            
            success: function (response) {
                $("#DepartmentId").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,                   
                    filter: "contains",
                    optionLabel: '---Select---'
                });                
                  response.length ? true :$("#DepartmentId").data("kendoDropDownList").enable(false)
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

function checkEmployeeEmail(val, Msg, type) {
    
    var EmailCheck = false;
    if (val) {
        if (type == 'Email') {
            //Check valid email
            var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            var tes = regex.test(val);
            if (val !== "" && !tes) {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>" + Msg + "</small></span>").insertAfter($(this).siblings("label"))
                return false;
            }
        }
        if (val.length < $('#NIC').attr('maxlength')) {
            $('#NIC').addClass('input-validation-error');
            $('#NIC').siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC').siblings("label"))
            return false;
        }
        $.ajax({
            type: "GET",
            url: '/Employee/CheckDuplicate',
            data: { Name: val, ID: empid__, Type: type },
            success: function (data) {
                if (data.result) {
                    if (type == 'Email') {
                        $('#Email').addClass('input-validation-error');
                        $('#Email').siblings("label").next("span").remove();
                        $("<span style='color:red;'><small>" + data.Msg + "</small></span>").insertAfter($('#Email').siblings("label"))
                    }
                    else {
                        $('#NIC').addClass('input-validation-error');
                        $('#NIC').siblings("label").next("span").remove();
                        $("<span style='color:red;'><small>" + data.Msg + "</small></span>").insertAfter($('#NIC').siblings("label"))

                    }
                    isValidEmail = false;
                }
                else {
                    isValidEmail = true;
                    $('#Email').siblings("label").next("span").remove();
                    $('#Email').removeClass("input-validation-error")
                    EmailCheck = true;
                }
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                return false;
            }
        });
    }
    //return EmailCheck;
}

function GetEmployeeKey() {
    $.ajax({
        type: "GET",
        url: "GetEmployeeCount",
        dataType: "json",
        success: function (response) {
            $('#EmployeeCode').val(response);
            $('#EmployeeCode').parent().addClass('input--filled');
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
        $('#btnConfirmNo').click(function() {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
      RedirectToList();
}