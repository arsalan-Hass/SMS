var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var PaymentType = '';
var PaymentTypeAffairs = '';
$(document).ready(function () {
    
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy hh:mm:ss tt";
    else
        Dateformate = "MM/dd/yyyy";
   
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
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            interval: 15

        });
    }
    else
    {
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            value: new Date(),
            interval: 15

        });
        $(".datepicker").parent().addClass('input--filled');
        GetCode();                
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });
    $("#DepartmentId,#AccountTypID ,#FieldCodeT").kendoDropDownList({
        filter: "contains",
    });

    $('.wasoliradiodiv').change(function (event) {
        PaymentType = event.target.value;
        if (PaymentType == '1') {
            $('#InOutRecordMasters_InOutRecordStatusType').val("Arrival")
           
        }
        else if (PaymentType == '2') {
         
            $('#InOutRecordMasters_InOutRecordStatusType').val("Exit")
            
        }
    });
    $('.wasoliradiodivaffairs').change(function (event) {
        PaymentTypeAffairs = event.target.value;
        if (PaymentTypeAffairs == '1') {
            $('#InOutRecordMasters_InOutRecordStatusAffairs').val("PersonalesAffairs")

        }
        else if (PaymentTypeAffairs == '2') {

            $('#InOutRecordMasters_InOutRecordStatusAffairs').val("AdministrativosAffairs")

        }
    });
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
    EditFormCheck();
})

function EditFormCheck() {
    if (InOutRecordID_ != '0' && InOutRecordID_ != '' && CheckView == 'Edit') {

        var $PaymentType = $('input:radio[name=InOutRecordStatusType]');
        if ($('#InOutRecordMasters_InOutRecordStatusType').val() == 'Exit') {
            $PaymentType.filter('[value=2]').attr('checked', true);
        }
        else {
            $PaymentType.filter('[value=1]').attr('checked', true);
        }

        var $PaymentTypeAffairs = $('input:radio[name=InOutRecordStatusAffairs]');
        if ($('#InOutRecordMasters_InOutRecordStatusAffairs').val() == 'AdministrativosAffairs') {
            $PaymentTypeAffairs.filter('[value=2]').attr('checked', true);
        }
        else {
            $PaymentTypeAffairs.filter('[value=1]').attr('checked', true);
        }

    }

}

function SaveInOutRecord() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'InOutRecordSaveAddEdit',
            data: $("form#frmSaveInOutRecord").serialize(),      //data: { List: newpar },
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
    window.location.href = '/VisitorInfo/InOutRecordList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetInOutRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#InOutRecordSystemCode').val(response);
            $('#InOutRecordSystemCode').parent().addClass('input--filled');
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

    window.location.href = "/VisitorInfo/InOutRecordAddEdit?id=" + e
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

function FetchCardNumber(val) {
    var CardNumber = $("#InOutRecordCardNumber").val();
    if (CardNumber != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchByCardNumberInOut",
            data: { CardNumber: CardNumber },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    

                    $('#InOutRecordName').val(data[0].Name);
                    $('#InOutRecordName').parent().addClass('input--filled');
                    $('#InOutRecordName').prop("readonly", true);

                    $('#InOutRecordCode').val(data[0].CodeNumber);
                    $('#InOutRecordCode').parent().addClass('input--filled');
                    $('#InOutRecordCode').prop("readonly", true);
                   
                    $('#InOutRecordDeptName').val(data[0].DpartmentName);
                    $('#InOutRecordDeptName').parent().addClass('input--filled');
                    $('#InOutRecordDeptName').prop("readonly", true);

                    $('#WorkerTeacherDataTypes').val(data[0].WorkerTeacherDataType);
                    $('#WorkerTeacherDataTypes').parent().addClass('input--filled');
                    $('#WorkerTeacherDataTypes').prop("readonly", true);
                 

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
