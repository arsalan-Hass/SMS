var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK") {
        Dateformate = "dd/MM/yyyy";
    }
    else {
        Dateformate = "MM/dd/yyyy"
    }
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,
        max: moment(new Date()).toDate(),
        min: moment(new Date()).subtract(100, 'years').toDate(),
        value: new Date()
    });
    $(".datepicker2").parent().addClass('input--filled');

    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    // GridDocumentItems();

    if (SpecimenSignatureID_ == '') {
        $('#CurrencyID').val('166');
        //GetSpecimenSignatureKey();
    }

    EditFormCheck();
    BindValidation();

    $(" #CurrencyID, #SpecimenSignatureType,#CompanyType").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (SpecimenSignatureID_ != '0' && SpecimenSignatureID_ != '') {
        $("#SpecimenSignatureDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $('#CurrencyID').attr("disabled", true);
        $("#SpecimenSignature_Slip").prop("readonly", true);
        $("#Narration").prop("readonly", true);
        $("#Amount").prop("readonly", true);
    }
}
function SaveSpecimenSignature() {
    if (validateData()) {
        if ($("input[name='ToBeOperate']").filter(':checked').length < 1) {
            $('#ToBeOperate').show();
            $('#ToBeOperate').children("label").next("span").remove();
            $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#ToBeOperate').children("label"));
            result = false;
        }
        else {
            window.onbeforeunload = null;
            var data;
            data = $("form#frmSaveSpecimenSignature").serializeArray();
            //data.push({ name: 'SpecimenSignatures.AccountTitle', value: $('#AccountTitle1').val() });

            var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';

            var signC1 = signaturePadC1.toDataURL();
            signC1 = signC1.replace('data:image/png;base64,', '');
            if (signC1 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SpecimenSignatureStamp1', value: signC1 });
            }
            var signC2 = signaturePadC2.toDataURL();
            signC2 = signC2.replace('data:image/png;base64,', '');
            if (signC2 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SpecimenSignatureStamp2', value: signC2 });
            }
            var signC3 = signaturePadC3.toDataURL();
            signC3 = signC3.replace('data:image/png;base64,', '');
            if (signC3 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SpecimenSignatureStamp3', value: signC3 });
            }
            var signC4 = signaturePadC4.toDataURL();
            signC4 = signC4.replace('data:image/png;base64,', '');
            if (signC4 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SpecimenSignatureStamp4', value: signC4 });
            }
            var signC5 = signaturePadC5.toDataURL();
            signC5 = signC5.replace('data:image/png;base64,', '');
            if (signC5 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SignatureWithJointly', value: signC5 });
            }
            var signC6 = signaturePadC6.toDataURL();
            signC6 = signC6.replace('data:image/png;base64,', '');
            if (signC6 != Check_Sign) {
                data.push({ name: 'SpecimenSignatures.SignatureApprovedBy', value: signC6 });
            }
            if ($("input[name='ToBeOperate']").filter(':checked').length == 1) {
                data.push({ name: 'SpecimenSignatures.ToBeOperated', value: $('input[name="ToBeOperate"]:checked').val() });
            }
            $.ajax({
                type: "POST",
                url: 'SpecimenSignature',
                data: data,      //data: { List: newpar },
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.result != 0) {
                        $('#CustomSpecimenSignatureAlert').find('#divAlertMessage').html(data.Msg);
                        $('#CustomSpecimenSignatureAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomSpecimenSignatureAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function RedirectOnEdit(e) {
    window.location.href = "/Accounts/SpecimenSignatureAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/SpecimenSignatureAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/SpecimenSignatureList';
}
function GetSpecimenSignatureKey() {
    $.ajax({
        type: "GET",
        url: "GetSpecimenSignatureCount",
        dataType: "json",
        success: function (response) {
            $('#SpecimenSignatureCode').val(response);
            $('#SpecimenSignatureCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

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
                data: { AccountNumber: AccountNumber, CurrencyID: 166, CashDepositType: 'CUAccount' },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.Name != "") {
                        $('#AccountTitle1').val(data.Name);
                        $('#AccountTitle1').parent().addClass('input--filled');
                        $('#AccountTitle2').val(data.Name);
                        $('#AccountTitle2').parent().addClass('input--filled');
                        $('#AccountTitle3').val(data.Name);
                        $('#AccountTitle3').parent().addClass('input--filled');
                        $('#AccountTitle4').val(data.Name);
                        $('#AccountTitle4').parent().addClass('input--filled');
                        $('#AccountTitle5').val(data.Name);
                        $('#AccountTitle5').parent().addClass('input--filled');
                        $('#AccountTitle6').val(data.Name);
                        $('#AccountTitle7').parent().addClass('input--filled');
                       
                        try {
                            if (data.signatureBase64 != '') {
                                $('#clear-C1').hide();
                                $('#divsignature-pad-C1').css('display', 'block').children().attr('src', data.signatureBase64);
                                $('#signature-pad-C1').css('display', 'none');
                                signaturePad.fromDataURL(data.signatureBase64);
                                signaturePad.toDataURL(data.signatureBase64);
                               
                            }
                        }
                        catch (e) {
                        }
                        try {
                            if (data.signatureBase64 != '') {
                                $('#clear-C2').hide();
                                $('#divsignature-pad-C2').css('display', 'block').children().attr('src', data.signatureBase64);
                                $('#signature-pad-C2').css('display', 'none');
                                signaturePad.fromDataURL(data.signatureBase64);
                                signaturePad.toDataURL(data.signatureBase64);
                            }
                        }
                        catch (e) {
                        }
                        try {
                            if (data.signatureBase64 != '') {
                                $('#clear-C3').hide();
                                $('#divsignature-pad-C3').css('display', 'block').children().attr('src', data.signatureBase64);
                                $('#signature-pad-C3').css('display', 'none');
                                signaturePad.fromDataURL(data.signatureBase64);
                                signaturePad.toDataURL(data.signatureBase64);
                            }
                        }
                        catch (e) {
                        }
                        try {
                            if (data.signatureBase64 != '') {
                                $('#clear-C4').hide();
                                $('#divsignature-pad-C4').css('display', 'block').children().attr('src', data.signatureBase64);
                                $('#signature-pad-C4').css('display', 'none');
                                signaturePad.fromDataURL(data.signatureBase64);
                                signaturePad.toDataURL(data.signatureBase64);
                            }
                        }
                        catch (e) {
                        }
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

//try {
//    if (StdSpecimenSignC1_ != '') {
//        $('#divsignature-pad-C1').css('display', 'block').children().attr('src', StdSpecimenSignC1_);
//        $('#signature-pad-C1').css('display', 'none');
//        signaturePad.fromDataURL(StdSpecimenSignC1_);
//        signaturePad.toDataURL(StdSpecimenSignC1_);
//    }
//}
//catch (e) {
//}
try {
    if (StdSpecimenSignC2_ != '') {
        $('#divsignature-pad-C2').css('display', 'block').children().attr('src', StdSpecimenSignC2_);
        $('#signature-pad-C2').css('display', 'none');
        signaturePad.fromDataURL(StdSpecimenSignC2_);
        signaturePad.toDataURL(StdSpecimenSignC2_);
    }
}
catch (e) {
}
try {
    if (StdSpecimenSignC3_ != '') {
        $('#divsignature-pad-C3').css('display', 'block').children().attr('src', StdSpecimenSignC3_);
        $('#signature-pad-C3').css('display', 'none');
        signaturePad.fromDataURL(StdSpecimenSignC3_);
        signaturePad.toDataURL(StdSpecimenSignC3_);
    }
}
catch (e) {
}

var signaturePadC4 = new SignaturePad(document.getElementById('signature-pad-C4'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC4 = document.getElementById('clear-C4');

cancelButtonC4.addEventListener('click', function (event) {
    signaturePadC4.clear();
    $('#divsignature-pad-C4').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C4').css('display', 'block');
});
try {
    if (StdSpecimenSignC4_ != '') {
        $('#divsignature-pad-C4').css('display', 'block').children().attr('src', StdSpecimenSignC4_);
        $('#signature-pad-C4').css('display', 'none');
        signaturePad.fromDataURL(StdSpecimenSignC4_);
        signaturePad.toDataURL(StdSpecimenSignC4_);
    }
}
catch (e) {
}
var signaturePadC5 = new SignaturePad(document.getElementById('signature-pad-C5'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC5 = document.getElementById('clear-C5');

cancelButtonC5.addEventListener('click', function (event) {
    signaturePadC5.clear();
    $('#divsignature-pad-C5').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C5').css('display', 'block');
});
try {
    if (StdSpecimenSignC5_ != '') {
        $('#divsignature-pad-C5').css('display', 'block').children().attr('src', StdSpecimenSignC5_);
        $('#signature-pad-C5').css('display', 'none');
        signaturePad.fromDataURL(StdSpecimenSignC5_);
        signaturePad.toDataURL(StdSpecimenSignC5_);
    }
}
catch (e) {
}
var signaturePadC6 = new SignaturePad(document.getElementById('signature-pad-C6'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonC6 = document.getElementById('clear-C6');

cancelButtonC6.addEventListener('click', function (event) {
    signaturePadC6.clear();
    $('#divsignature-pad-C6').css('display', 'none').children().attr('src', '');
    $('#signature-pad-C6').css('display', 'block');
});
try {
    if (StdSpecimenSignC6_ != '') {
        $('#divsignature-pad-C6').css('display', 'block').children().attr('src', StdSpecimenSignC6_);
        $('#signature-pad-C6').css('display', 'none');
        signaturePad.fromDataURL(StdSpecimenSignC6_);
        signaturePad.toDataURL(StdSpecimenSignC6_);
    }
}
catch (e) {
}

$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    if (name == 'ToBeOperate') {
        var len = $('input[name="' + this.name + '"]:checked').length;
        if (len >= 1) {
            $(this).parent().siblings('.col-md-8 ').hide();
        }
    }
});
$('input[type="checkbox"]').on('change', function () {
    var valueCheck = $('input[name="' + this.name + '"]:checked').val();

    var name = this.name;
    if (this.value == "Jointly with the signatories") {
        $('#div_Name').show();
    }
    else if (this.value == "مشترکہ طور پر دستخط کنندگان کے ساتھ") {
        $('#div_Name').show();
    }
    else { $('#div_Name').hide(); }

    if (name == 'ToBeOperate') {
        $('input[name="' + this.name + '"]').not(this).prop('checked', false);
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
        $(this).attr('maxlength', '14');
    }
});