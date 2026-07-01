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


    if (AudioAndVideoRecordID_ == '') {
        GetAudioAndVideoRecordKey();
    }
    if (AudioAndVideoRecordID_ != '0' && AudioAndVideoRecordID_ != '') {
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

    $("#AudioAndVideoRecordType").kendoDropDownList({
        filter: "contains",
    });
})

function EditFormCheck() {
    
}

function SaveAudioAndVideoRecord() {
    if (validateData()) {
        window.onbeforeunload = null;

        var formData = new FormData(document.getElementById("frmSaveAudioAndVideoRecord"));

        $.ajax({
            type: "POST",
            url: 'AudioAndVideoRecordSaveAddEdit',
            data: formData,
            processData: false,  // Important! Prevent jQuery from automatically processing the data
            contentType: false,  // Important! Set content type to false as FormData will handle it
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomAudioAndVideoRecordAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAudioAndVideoRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAudioAndVideoRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit') {
                    $('#CustomAudioAndVideoRecordAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomAudioAndVideoRecordAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAudioAndVideoRecordAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/DocumentsInfo/AudioAndVideoRecordAddEdit?id=" + e
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/DocumentsInfo/AudioAndVideoRecordAddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/DocumentsInfo/AudioAndVideoRecordList';
}

function GetAudioAndVideoRecordKey() {
    $.ajax({
        type: "GET",
        url: "GetAudioAndVideoRecordCounts",
        dataType: "json",
        success: function (response) {
            $('#AudioAndVideoRecordSystemCode').val(response);
            $('#AudioAndVideoRecordSystemCode').parent().addClass('input--filled');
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

function HideModelCustomAudioAndVideoRecordAlert() {
    $('#CustomAudioAndVideoRecordAlert').modal('hide');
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

jQuery(document).delegate('a.add-AudioAndVideoRecordItemDeatils', 'click', function (e) {

    e.preventDefault();
    var content = jQuery('#sample_table_AudioAndVideoRecordItemDeatils tr'),
        size = jQuery('#tbl_posts_AudioAndVideoRecordItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_AudioAndVideoRecordItemDeatils = size - 1;
    element.children()[1].children[0].name = 'AudioAndVideoRecordItemDeatils[' + size_AudioAndVideoRecordItemDeatils + '].AudioAndVideoRecordItemName';
    element.children()[2].children[0].name = 'AudioAndVideoRecordItemDeatils[' + size_AudioAndVideoRecordItemDeatils + '].AudioAndVideoRecordItemDetail';
    element.children()[3].children[0].name = 'AudioAndVideoRecordItemDeatils[' + size_AudioAndVideoRecordItemDeatils + '].WhereToSafeURL';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'recGI23-' + size);
    element.find('.delete-AudioAndVideoRecordItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_AudioAndVideoRecordItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-AudioAndVideoRecordItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI23-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { AudioAndVideoRecordItemDeatils(did) }

        $('#tbl_posts_body_AudioAndVideoRecordItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'AudioAndVideoRecordItemDeatils[' + index + '].AudioAndVideoRecordItemName';
            $(this).children()[2].children[0].name = 'AudioAndVideoRecordItemDeatils[' + index + '].AudioAndVideoRecordItemDetail';
            $(this).children()[3].children[0].name = 'AudioAndVideoRecordItemDeatils[' + index + '].AudioAndVideoRecordWherSafeURL';
        });
        return true;
    } else {
        return false;
    }
});

function AudioAndVideoRecordItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteAudioAndVideoRecordItemDeatils',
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