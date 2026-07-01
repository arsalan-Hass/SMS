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


    if (LandDocumentRecordID_ == '') {
        GetLandDocumentRecordKey();
    }
    if (LandDocumentRecordID_ != '0' && LandDocumentRecordID_ != '') {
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

    $("#LandDocumentRecordType,#_Province,#_City").kendoDropDownList({
        filter: "contains",
    });
    $('#_Province').parent().addClass('input--filled');
    $('#_City').parent().addClass('input--filled');
})

function EditFormCheck() {
    
}

function SaveLandDocumentRecord() {
    if (validateData()) {
        window.onbeforeunload = null;

        var formData = new FormData(document.getElementById("frmSaveLandDocumentRecord"));

        $.ajax({
            type: "POST",
            url: 'LandDocumentRecordSaveAddEdit',
            data: formData,
            processData: false,  // Important! Prevent jQuery from automatically processing the data
            contentType: false,  // Important! Set content type to false as FormData will handle it
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomLandDocumentRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomLandDocumentRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLandDocumentRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit') {
                    $('#CustomLandDocumentRecordAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomLandDocumentRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomLandDocumentRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/DocumentsInfo/LandDocumentRecordAddEdit?id=" + e
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/DocumentsInfo/LandDocumentRecordAddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/DocumentsInfo/LandDocumentRecordList';
}

function GetLandDocumentRecordKey() {
    $.ajax({
        type: "GET",
        url: "GetLandDocumentRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#LandDocumentRecordCode').val(response);
            $('#LandDocumentRecordCode').parent().addClass('input--filled');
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

function HideModelCustomLandDocumentRecordAlert() {
    $('#CustomLandDocumentRecordAlert').modal('hide');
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

jQuery(document).delegate('a.add-LandDocumentRecordItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_LandDocumentRecordItemDeatils tr'),
        size = jQuery('#tbl_posts_LandDocumentRecordItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_LandDocumentRecordItemDeatils = size - 1;
    element.children()[1].children[0].name = 'LandDocumentRecordItemDeatils[' + size_LandDocumentRecordItemDeatils + '].LandDocumentRecordItemName';
    element.children()[2].children[0].name = 'LandDocumentRecordItemDeatils[' + size_LandDocumentRecordItemDeatils + '].LandDocumentRecordItemDetail';
    element.children()[3].children[0].name = 'LandDocumentRecordItemDeatils[' + size_LandDocumentRecordItemDeatils + '].WhereToSafeURL';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'recGI2-' + size);
    element.find('.delete-LandDocumentRecordItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_LandDocumentRecordItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-LandDocumentRecordItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { LandDocumentRecordItemDeatils(did) }

        $('#tbl_posts_body_LandDocumentRecordItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'LandDocumentRecordItemDeatils[' + index + '].LandDocumentRecordItemName';
            $(this).children()[2].children[0].name = 'LandDocumentRecordItemDeatils[' + index + '].LandDocumentRecordItemDetail';
            $(this).children()[3].children[0].name = 'LandDocumentRecordItemDeatils[' + index + '].LandDocumentRecordWherSafeURL';
        });
        return true;
    } else {
        return false;
    }
});

function LandDocumentRecordItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteLandDocumentRecordItemDeatils',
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