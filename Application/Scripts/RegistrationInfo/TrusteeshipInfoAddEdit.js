var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var Dateformate = "";
var editForm = 0;
/*Fuzil */
$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
   
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');

    jQuery('#Phone2').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999-9999999');
    jQuery('#Mobile2').mask('9999 9999999');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NIC2').mask('99999-9999999-9');
    $('#myphoneNumber').mask('(999) 99999999');
 
    $("#_StudentCode").kendoDropDownList({
        filter: "contains",
    });
    if (CheckView != 'Edit') {
        GetTrusteeshipInfoKey();
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(1, 'years').toDate(),
            value: new Date()
        });
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            min: moment(new Date()).subtract(1, 'years').toDate(),
            value: ''
        });

    }
    else {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(1, 'years').toDate(),
            value:''
        });
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            min: moment(new Date()).subtract(1, 'years').toDate(),
            value: ''
        });
        GetAllStudentsByCode($("#_StudentCode").val());
    }
})
var StdID = "";

function SaveTrusteeshipInfo() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'TrusteeshipInfoSaveAddEdit',
            data: $("form#frmSaveTrusteeshipInfo").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomTrusteeShipInfosInfoAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomTrusteeShipInfosInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomTrusteeShipInfosInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomTrusteeShipInfosInfoAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomTrusteeShipInfosInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomTrusteeShipInfosInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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


function EditFormCheck() {
    $('input[data-val="' + Examstatus__ + '"]').prop('checked', true);
    $('input[data-val="' + FeeType__ + '"]').prop('checked', true);
    $('#_InstitutionName').data("kendoDropDownList").text(InstituitionName__);
}

function RedirectOnEdit(e) {
    window.location.href = "/StudentInfo/AddEditforMale?id=" + e
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/StudentInfo/AddEditforMale?id=" + e
}

function RedirectToList() {
    window.location.href = '/RegistrationFormInfo/TrusteeshipInfoList';
}

function GetTrusteeshipInfoKey() {
    $.ajax({
        type: "GET",
        url: "GetTrusteeshipInfoCounts",
        dataType: "json",
        success: function (response) {
            $('#SerialNumber').val(response);
            $('#SerialNumber').parent().addClass('input--filled');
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

function checkNICNO1(val, Msg, type) {
    if (val.length < $('#NIC1').attr('maxlength') && val.length >= 1) {
        $('#NIC1').addClass('input-validation-error');
        $('#NIC1').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
        return false;
    }
    else {
        $('#NIC1').removeClass('input-validation-error');
        $('#NIC1').siblings("label").next("span").remove();
        return true;
    }
}
function checkNICNO2(val, Msg, type) {
    if (val.length < $('#NIC2').attr('maxlength') && val.length >= 1) {
        $('#NIC2').addClass('input-validation-error');
        $('#NIC2').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + BformValidMsg + "</small></span>").insertAfter($('#NIC2').siblings("label"))
        return false;
    }
    else {
        $('#NIC2').removeClass('input-validation-error');
        $('#NIC2').siblings("label").next("span").remove();
        return true;
    }
}

function lettersOnly() {
    var charCode = event.keyCode;

    if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8)

        return true;
    else
        return false;
}
function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}

$(".nic-format").keypress(function (e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    var curchr = this.value.length;
    var curval = $(this).val();
    if (curchr == 5) {
        $(this).val(curval + "-");
    }
    else if (curchr == 13) {
        $(this).val(curval + "-");
    }
});
$(".mobile-format").keypress(function (e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    var curchr = this.value.length;
    var curval = $(this).val();
    if (curchr == 4 && curval.indexOf("(") <= -1) {
        $(this).val("(" + curval + ")" + "-");
    } else if (curchr == 4 && curval.indexOf("(") > -1) {
        $(this).val(curval + ")-");
    } else if (curchr == 5 && curval.indexOf(")") > -1) {
    } else if (curchr == 9) {
        $(this).attr('maxlength', '15');
    }
});
$(".phone-format").keypress(function (e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    var curchr = this.value.length;
    var curval = $(this).val();
    if (curchr == 4 && curval.indexOf("(") <= -1) {
        $(this).val("(" + curval + ")" + "-");
    } else if (curchr == 5 && curval.indexOf("(") > -1) {
        $(this).val(curval + ")-");
    } else if (curchr == 6 && curval.indexOf(")") > -1) {
    } else if (curchr == 9) {
        $(this).attr('maxlength', '14');
    }
});


function focusOnValidation() {
    if ($(".input-validation-error").length > 0) {
        $('html, body').animate({
            scrollTop: $(".input-validation-error:first").offset().top - 70
        }, 1000);
        $('.input-validation-error:first').focus();
    }
}

function imageDelete(eventCheck) {
    var Imagecheck = "";
    var attr = $('#image-holder').attr('src');

    if ((typeof attr !== typeof undefined && attr !== false) || attr != "") {
        Imagecheck = $('#image-holder').attr('src')
    }

    if (eventCheck == 'check') {
        if (attr == undefined)
            Imagecheck = "";
        if (Imagecheck.length > 0) {
            // $('.removeprofileimg').show()
            $('.delpicStd').css('display', 'block');
            $('.imgcontainerSTD:hover ~  .removeprofileimg , .delpicStd:hover + .removeprofileimg , .removeprofileimg:hover').css('display', 'block');
        }
        else {
            $('.delpicStd').css('display', 'none');
        }
    }
    else if (eventCheck == 'hide') {
        $('.removeprofileimg').hide()
    }
}
function FetchNic(val) {
    if (val.length < 15) {
    }
    else {
        var Nic = $("#NIC1").val();
        if (Nic != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByNic",
                data: { Nic: Nic },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data == true && data != null) {
                        $("#NIC1").val("");
                        HidePreLoader();
                        ShowAlert(MsgAccountExits);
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
        else {
            HidePreLoader();
            ShowAlert(MsgAccountTypeSelect);
        }
    }
}

$(".no-numbers").keydown(function (e) {
    if ((e.which >= 48 && e.which <= 57) || (e.which >= 96 && e.which <= 105)) {
        return false;
    }
    else {
        return true;
    }
});

$(".no-letters").keydown(function (e) {
    if (e.which > 31 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    else {
        return true;
    }
});

function SaveStdDocument() {
    if (validateDocData()) {
        $("#frmStdSaveDoc").submit();
    }
}

function GridDocumentStdItems() {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllDocumentStd',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListDocumentStd .k-grid-content table tr').length == 0)
                        $('#DivListDocumentStd .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">No record found</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 5
    });

    $("#DivListDocumentStd").kendoGrid({
        dataSource: dataSource,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        rowTemplate: kendo.template($("#DocumentStdListTemplate").html()),
        dataBound: function () {
        },
        sort: function (e) {
            setTimeout(function () {
            }, 10)
        },
        page: function (e) {
            setTimeout(function () {
            }, 10)
        },
        filterable: false,

        columns: [

            {
                field: "Title",
                title: DocTitle2,
                width: 80,
            },
             {
                 field: "Description",
                 title: DocDescription,
                 width: 80,
             },
            {
                field: "UserLoginID",
                title: createdby,
                width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
            },
            {
                field: "CreatedDate",
                title: DocDate,
                width: 80,
            },
            {
                title: Action,
                width: 90,
                headerAttributes: {
                    "class": "table-header-cell",
                    "style": "text-align: center"
                }
            }
        ],
    });
}

function ConfirmDeleteDocumentStd(e) {
    var ItemId = $(e).attr('data-ItemId');
    $('#AlterConfirm').find('#divAlertMessage').html(DocConfirmMsg);
    $('#AlterConfirm').find('#btnConfirmYes').attr("onclick", "DocumentStdDelete(" + ItemId + ")");
    $('#AlterConfirm').find('#btnConfirmNo').attr("onclick", " $('#AlterConfirm').modal('hide')");
    $('#AlterConfirm').modal('show');
}

function DocumentStdDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteDocumentStd',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $('#AlterConfirm').modal('hide');
                GridDocumentStdItems();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function DocumentStdClickEvent(e) {
    var Item = $(e).attr('data-Document');
    window.open("" + Item + "", '_blank');
}

function DocumentStdLoad() {
    window.onbeforeunload = null;
    $('#DivListDocumentStd').data("kendoGrid").destroy();
    $('#DivListDocumentStd').empty();
    GridDocumentStdItems();
    $('#frmStdSaveDoc :input').val('').removeClass('DataChanged').parent().removeClass('input--filled');
    $('#CustomEmployeeAlert').modal('hide');
}

function ModelHide() {
    $('#CustomStudentInfoAlert').modal('hide');
}

function GetAllStudentsByCode(val) {

    var _StudentCode = $("#_StudentCode").val();
    var _GenderType = '1'
    if (_StudentCode != "") {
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
                    $('#Name').val(data[0].Name);
                    $('#Name').parent().addClass('input--filled');

                    $('#FatherName').val(data[0].FatherName);
                    $('#FatherName').parent().addClass('input--filled');

                    $('#Phone').val(data[0].EmergencyPhone);
                    $('#Phone').parent().addClass('input--filled');

                    $('#GPhoneN').val(data[0].GuardianPhone);
                    $('#GPhoneN').parent().addClass('input--filled');

                    $("#DOB").kendoDatePicker({
                        format: "dd/MM/yyyy",
                        dateInput: true,
                        value: (data[0].Dob)
                    }); 
                    $('#DOB').parent().addClass('input--filled');

                    $('#CurrentAddress').val(data[0].CurrentAddress);
                    $('#CurrentAddress').parent().addClass('input--filled');

                    $('#PermanentAddress').val(data[0].PermanentAddress);
                    $('#PermanentAddress').parent().addClass('input--filled');

                    $('#NIC1').val(data[0].FatherNic);
                    $('#NIC1').parent().addClass('input--filled');

                    $('#NIC2').val(data[0].FatherNic);
                    $('#NIC2').parent().addClass('input--filled');

                    $('#Class').val(data[0].Class);
                    $('#Class').parent().addClass('input--filled');
                  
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

function FetchCardNumbers(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var CardNumber = $("#CardNumber").val();

        if (CardNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByCardNumbers",
                data: { CardNumber: CardNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                       
                        if (data.Code != "") {
                            var dropdownlist = $("#_StudentCode").data("kendoDropDownList");
                            dropdownlist.value(data.Code);
                            dropdownlist.trigger("change");
                        }
                        GetAllStudentsByCode($("#_StudentCode").val());
                        $("#CardNumber").parent().parent().addClass('input--filled');
                        $('#CardNumber').addClass('disablefield');
                        $("#CardNumber").prop("readonly", true);
                       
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
}

$("#reset").click(function () {
    $('#CardNumber').val('');
    $("#CardNumber").parent().parent().removeClass('input--filled');
    $('#CardNumber').removeClass('disablefield');
    $("#CardNumber").prop("readonly", false);
    $('#_StudentCode').data("kendoDropDownList").text('All');

    $('#Name').val('');
    $('#FatherName').val('');
    $('#CurrentAddress').val('');
    $('#NIC1').val('');
    $('#Phone').val('');
  
});

