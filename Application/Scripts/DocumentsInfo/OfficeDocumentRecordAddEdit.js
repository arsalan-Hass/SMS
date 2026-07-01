var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');


    if (OfficeDocumentRecordID_ == '') {
        GetOfficeDocumentRecordKey();
    }
    if (OfficeDocumentRecordID_ != '0' && OfficeDocumentRecordID_ != '') {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).add(5, 'years').toDate(),
            //min: moment(new Date()).toDate(),
        });
    }
    else {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            value: new Date()
        });
    }

    
    EditFormCheck();
    BindValidation();

    $("#DepartmentId").kendoDropDownList({
        filter: "contains",
    });
})

function EditFormCheck() {
    
}

function SaveOfficeDocumentRecord() {
    if (validateData()) {
        window.onbeforeunload = null;

        var formData = new FormData(document.getElementById("frmSaveOfficeDocumentRecord"));

        $.ajax({
            type: "POST",
            url: 'OfficeDocumentRecordSaveAddEdit',
            data: formData,
            processData: false,  // Important! Prevent jQuery from automatically processing the data
            contentType: false,  // Important! Set content type to false as FormData will handle it
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomOfficeDocumentRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomOfficeDocumentRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomOfficeDocumentRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit') {
                    $('#CustomOfficeDocumentRecordAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomOfficeDocumentRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomOfficeDocumentRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/DocumentsInfo/OfficeDocumentRecordAddEdit?id=" + e
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/DocumentsInfo/OfficeDocumentRecordAddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/DocumentsInfo/OfficeDocumentRecordList';
}

function GetOfficeDocumentRecordKey() {
    $.ajax({
        type: "GET",
        url: "GetOfficeDocumentRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#OfficeDocumentRecordSystemCode').val(response);
            $('#OfficeDocumentRecordSystemCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}

function lettersOnly() {
    var charCode = event.keyCode;

    if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8)

        return true;
    else
        return false;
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

function HideModelCustomOfficeDocumentRecordAlert() {
    $('#CustomOfficeDocumentRecordAlert').modal('hide');
}

function GetAllCity(obj) {
    $("#_City").data("kendoDropDownList").value('')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetCityByProvince",
            data: { Id: ID },
            dataType: "json",

            success: function (response) {
                $("#_City").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---'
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

jQuery(document).delegate('a.add-OfficeDocumentRecordItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_OfficeDocumentRecordItemDeatils tr'),
        size = jQuery('#tbl_posts_OfficeDocumentRecordItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_OfficeDocumentRecordItemDeatils = size - 1;
    element.children()[1].children[0].name = 'OfficeDocumentRecordItemDeatils[' + size_OfficeDocumentRecordItemDeatils + '].OfficeDocumentRecordItemName';
    element.children()[2].children[0].name = 'OfficeDocumentRecordItemDeatils[' + size_OfficeDocumentRecordItemDeatils + '].OfficeDocumentRecordItemDetail';
    element.children()[3].children[0].name = 'OfficeDocumentRecordItemDeatils[' + size_OfficeDocumentRecordItemDeatils + '].WhereToSafeURL';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'recGI2-' + size);
    element.find('.delete-OfficeDocumentRecordItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_OfficeDocumentRecordItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-OfficeDocumentRecordItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { OfficeDocumentRecordItemDeatils(did) }

        $('#tbl_posts_body_OfficeDocumentRecordItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'OfficeDocumentRecordItemDeatils[' + index + '].OfficeDocumentRecordItemName';
            $(this).children()[2].children[0].name = 'OfficeDocumentRecordItemDeatils[' + index + '].OfficeDocumentRecordItemDetail';
            $(this).children()[3].children[0].name = 'OfficeDocumentRecordItemDeatils[' + index + '].OfficeDocumentRecordWherSafeURL';
        });
        return true;
    } else {
        return false;
    }
});

function OfficeDocumentRecordItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteOfficeDocumentRecordItemDeatils',
        data: { Id: id },
        success: function (data) {
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}