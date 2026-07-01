var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var FormType = "";

$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        max: moment(new Date()).toDate(),
        min: moment(new Date()).subtract(100, 'years').toDate(),
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');

    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999-9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    // GridDocumentItems();

    if (FinancialID_ == '') {
        $('#CurrencyID').val('166');
        GetFinancialKey();
    }
    if (picturesSource != '') {
        $('#image-holder').attr('src', picturesSource);
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
        //if (PictureSrc_ != '') {
        //    $('#image-holder').attr('src', dataPictureSrc_);
        //    $('#image-holder').addClass('move');
        //    $('.imgcontainer').css('background', 'white');
        //}
    }

    EditFormCheck();
    BindValidation();

    $(" #CurrencyID, #FinancialType2,#CompanyType").kendoDropDownList({
        filter: "contains",
    });

    var dropzone = document.getElementById("container");
    FileReaderJS.setupDrop(dropzone, {
        readAsDefault: "DataURL",
        on: {
            beforestart: function (e, file) {
                var size = parseInt(e.size)
                if (size > 1024000) {
                    ShowAlert("Maximum file size allowed for upload 1mb")
                    return false;
                }
            },
            load: function (e, file) {
                var IsvalidImage = true;
                var img = document.getElementById("image-holder");

                img.onload = function () {
                    document.getElementById("image-holder").appendChild(img);
                };
                if (IsvalidImage) {
                    img.src = e.target.result;
                    $('#PictureSrc').val(e.target.result);
                    _flagFormChanged = true;
                }
            },
        }
    });
})
function EditFormCheck() {
    if (FinancialID_ != '0' && FinancialID_ != '') {
        //$("#FinancialDetailsSave").hide();
        $("#CodeNo").prop("readonly", true);
        $("#CodeNo").prop("onkeyup", false);
        //$("#Narration").prop("readonly", true);
        //$("#Amount").prop("readonly", true);
        //$('table input[type=checkbox]').attr('disabled', 'true');
        //$('.FinancialType2').removeAttr('disabled');
        $('input[name="FinancialType2"]').each(
        function () {
            $(this).attr("disabled", "disabled")
        }
    );
    }
}
function SaveFinancial() {
    if ($("input[name='FinancialType2']").filter(':checked').length < 1) {
        $('#FinancialType22').show();
        $('#FinancialType22').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#FinancialType22').children("label"));
        result = false;
    }
    else if (validateData()) {
        window.onbeforeunload = null;
        var data;
        data = $("form#frmSaveFinancial").serializeArray();
        data.push({ name: 'Financials.AccountTypID', value: $('input[name="FinancialType2"]:checked').val() });

        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';

        var signC1 = signaturePadC1.toDataURL();
        signC1 = signC1.replace('data:image/png;base64,', '');
        if (signC1 != Check_Sign) {
            data.push({ name: 'Financials.IntroductorySign', value: signC1 });
        }
        var signC2 = signaturePadC2.toDataURL();
        signC2 = signC2.replace('data:image/png;base64,', '');
        if (signC2 != Check_Sign) {
            data.push({ name: 'Financials.NominatorSign', value: signC2 });
        }
        var signC3 = signaturePadC3.toDataURL();
        signC3 = signC3.replace('data:image/png;base64,', '');
        if (signC3 != Check_Sign) {
            data.push({ name: 'Financials.OfficeSign', value: signC3 });
        }
        $.ajax({
            type: "POST",
            url: 'FinancialAddEdit',
            data: data,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomFinancialAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomFinancialAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomFinancialAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/Accounts/FinancialAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/FinancialAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/FinancialList';
}
function GetFinancialKey() {
    $.ajax({
        type: "GET",
        url: "GetFinancialCount",
        dataType: "json",
        success: function (response) {
            $('#FinancialCode').val(response);
            $('#FinancialCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
//var val2 = $("#NIC1").val();
//if (val2.length < $('#NIC1').attr('maxlength')) {
//    $('#NIC1').addClass('input-validation-error');
//    $('#NIC1').siblings("label").next("span").remove();
//    $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
//        result = false;
//}
function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();

        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#AccountTitle').val(data.AccountTitle);
                        $('#AccountTitle').parent().addClass('input--filled');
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
$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    FormType = this.value;
    if (name == 'FinancialType2') {
        var len = $('input[name="' + this.name + '"]:checked').length;
        if (len >= 1) {
            $(this).parent().siblings('.col-md-8 ').hide();
        }
    }
});
$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    if (name == 'FinancialType2') {
        $('input[name="' + this.name + '"]').not(this).prop('checked', false);
    }
});

var signaturePadC1 = new SignaturePad(document.getElementById('signature-pad-C1'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC1 = document.getElementById('clear-C1');

cancelButtonC1.addEventListener('click', function (event) {
    signaturePadC1.clear();
    $('#divsignature-pad-C1').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C1').css('display', 'block');
});

var signaturePadC2 = new SignaturePad(document.getElementById('signature-pad-C2'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC2 = document.getElementById('clear-C2');

cancelButtonC2.addEventListener('click', function (event) {
    signaturePadC2.clear();
    $('#divsignature-pad-C2').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C2').css('display', 'block');
});
var signaturePadC3 = new SignaturePad(document.getElementById('signature-pad-C3'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC3 = document.getElementById('clear-C3');

cancelButtonC3.addEventListener('click', function (event) {
    signaturePadC3.clear();
    $('#divsignature-pad-C3').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C3').css('display', 'block');
});

try {
    if (StdSpecimenSignC1_ != '') {
        $('#divsignature-pad-C1').css('display', 'block').children().attr('src', StdSpecimenSignC1_);
        $('#signature-pad-C1').css('display', 'none');
        signaturePadC1.fromDataURL(StdSpecimenSignC1_);
        signaturePadC1.toDataURL(StdSpecimenSignC1_);
    }
}
catch (e) {
}
try {
    if (StdSpecimenSignC2_ != '') {
        $('#divsignature-pad-C2').css('display', 'block').children().attr('src', StdSpecimenSignC2_);
        $('#signature-pad-C2').css('display', 'none');
        signaturePadC2.fromDataURL(StdSpecimenSignC2_);
        signaturePadC2.toDataURL(StdSpecimenSignC2_);
    }
}
catch (e) {
}
try {
    if (StdSpecimenSignC3_ != '') {
        $('#divsignature-pad-C3').css('display', 'block').children().attr('src', StdSpecimenSignC3_);
        $('#signature-pad-C3').css('display', 'none');
        signaturePadC3.fromDataURL(StdSpecimenSignC3_);
        signaturePadC3.toDataURL(StdSpecimenSignC3_);
    }
}
catch (e) {
}
if (FinancialType2_ != "") {
    $('input[name*="FinancialType2"][value="' + FinancialType2_ + '"]').attr('checked', true);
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

function FetchAccountNumber(val) {
    if (val.length < 4) {
        //$('#AccountTitle').val('');
    }
    else {
        var CodeNo = $("#CodeNo").val();

        if (CodeNo != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByCodeNo",
                data: { FormType: FormType, CodeNo: CodeNo },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != "") {
                        $('#Name').val(data.Name);
                        $('#FatherName').val(data.FatherName);
                        $('#Address').val(data.Address);
                        $('#Mobile').val(data.Mobile);
                        $("#Dob").data("kendoDatePicker").value(data.Dob);
                        // $('#AccountTitle').val(data.AccountTitle);

                        //$('#AccountTitle').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
                        //ShowAlert('Please Try Again Later');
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