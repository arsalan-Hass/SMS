var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {


    //$(document).ready(function () {
    //    $('#signArea').signaturePad({ drawOnly: true, drawBezierCurves: true, lineTop: 0 });
    //});

    // Clear the Signaturepad
    //$('#clear').click(function () {
    //    $('#signArea').signaturePad().clearCanvas();
    //});


    //var cut = document.getElementById('clear');
    //cut.addEventListener('click', function () {
    //    signaturePad1.clear();
    //});

    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,
        value: ""
    });
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');

    $('#CompanyType').val('1');
    $('#CurrencyID').val('166');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');
    jQuery('#Phone2').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#FieldCodeMobile').mask('(9999) 9999999');
    jQuery('#FieldCodeCNIC').mask('99999-9999999-9');

    jQuery('#NIC').mask('99999-9999999-9');
    if (AccountID_ == '' || AccountID_ == '0') {
        GetAccountKey();
        GetAccountNumberKey();
        CreateSignBox("signature-pad_1");
    }
    else {
        EditFormCheck();      
    }

    BindValidation();

    $(" #CurrencyID, #AccountTypID,#CompanyType,#DepartmentId,#FieldCodeT").kendoDropDownList({
        filter: "contains",
    });
    //$("#DivisionId").data("kendoDropDownList").readonly();
    //$("#CurrencyID").data("kendoDropDownList").readonly();
    //$("#AccountType").data("kendoDropDownList").readonly();

    $('#frmSMSSaveDoc').on('submit', function (e) {
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;
                        var dat = JSON.parse(res);
                        if (dat.resultID == 1) {
                            HidePreLoader();
                            $('#CustomAlert').modal('show');
                            $('#CustomAlert').find('#divAlertMessage').html(DocMsg);
                            $('#CustomAlert').find('#btnOk').attr('onclick', 'DocumentSMSLoad()');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
    if ($("#DocumentSMSListTemplate").html() != undefined)
    { GridDocumentAccItems(); }
    if (picturesSource_ != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }
    $('#isCreditChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#OpnBal').removeClass('disablefield');
            $("#OpnBal").prop("readonly", false);
        }
        else {
            $('#OpnBal').addClass('disablefield');
            $("#OpnBal").prop("readonly", true);
        }
    });


    



})
//jQuery(document).delegate('a.add-StafEducationalDetail', 'click', function (e) {
//    e.preventDefault();
//    var content = jQuery('#sample_table_StafEducationalDetail tr'),
//    size = jQuery('#tbl_posts_StafEducationalDetail >tbody >tr').length + 1,
//     element = null,
//    element = content.clone(true, true);
//    var size_StafEducationalDetail = size - 1;
//    element.children()[1].children[0].name = 'BankSpecimenSignature[' + size_StafEducationalDetail + '].AccountTitle';
//    element.children()[2].children[0].name = 'BankSpecimenSignature[' + size_StafEducationalDetail + '].SpecimenSignatureStamp1';
//    element.children()[1].children[0].value = '';
//    element.children()[2].children[0].value = '';
//    element.attr('id', 'rec-' + size);
//    //element.find('#signature-pad1').attr('id', 'signature-pad' + size);
//    //element.find('#divsignature-pad1').attr('id', 'divsignature-pad' + size);
//    //element.find('#clear1').attr('id', 'clear' + size);
//    element.find('.delete-StafEducationalDetail').attr('data-id', size);
//    element.appendTo('#tbl_posts_body_StafEducationalDetail');
//    element.find('.sn').html(size);


function EditFormCheck() {
    if (AccountID_ != '0' && AccountID_ != '') {
        //$("#AccountTypID").prop("disabled", true);
        $('#AccountTypID').removeClass('DDRequired');
        //$("#FieldCode").prop("disabled", true);
        //$("#FieldCode").val(FieldCode_);
        //$("#CurrencyID").prop("disabled", true);
        $("#DepartmentId").prop("disabled", true);
        $("#NIC1").prop("onkeyup", false);
        $("#Phone").prop("onkeyup", false);
        $("#NIC1").prop("readonly", true);
        $("#NIC1").prop("readonly", true);
        $("#AccountNumber").prop("readonly", true);
        $("#Phone").prop("readonly", true);
        $('#DepartmentId').removeClass('DDRequired');
        $('#AccountNumber').addClass('disablefield');
        $('#CurrencyID').addClass('disablefield');
        $('#FieldCodeT').addClass('disablefield');
        $('#AccountTypID').addClass('disablefield');
        GetList($("#AccountTypID"))
        FetchByFieldCode($('#FieldCodeTT'))

    }
    if ($('#AccountTypID').val() == '1' || $('#AccountTypID').val() == '2' || $('#AccountTypID').val() == '3' || $('#AccountTypID').val() == '4') {
        if ($('#AccountTypID').val() == '1') { $("#LabelItemService").attr("data-content", MaleStd); }
        else if ($('#AccountTypID').val() == '2') { $("#LabelItemService").attr("data-content", FemaleStdDetails); }
        else if ($('#AccountTypID').val() == '3') { $("#LabelItemService").attr("data-content", TeacherDetails); }
        else if ($('#AccountTypID').val() == '4') { $("#LabelItemService").attr("data-content", WorkerDetails); }

        $("#StudentDetails").show();
        $("#div_NTN").hide();
        $("#JointAccount").hide();
        $("#Sign2").hide();
        $("#CompanyDetails").hide();
        $("#FieldCodeT").prop("disabled", false);
        $("#FieldCodeT").prop("data_required", true);
        $("#FieldCodeT").parent().addClass("DDRequired");
        $("#FieldCodeHidden").show();
        $("#CompanyHeader").hide();
    }
    if ($('#AccountTypID').val() == '5') {
        $("#LabelItemService").attr("data-content", CurrentAccDetail);
        $("#StudentDetails").show();
        $("#JointAccount").hide();
        $("#div_NTN").hide();
        $("#Sign2").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
    }

    else if ($('#AccountTypID').val() == '8') {
        $("#div_NTN").show();
        $("#LabelItemService").attr("data-content", IndividualOwnerDetail);
        $("#StudentDetails").show();
        $("#JointAccount").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
        $("#Sign2").hide();
    }
    else if ($('#AccountTypID').val() == '7') {
        $("#StudentDetails").hide();
        $("#JointAccount").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
        $("#div_NTN").show();
        $("#CompanyDetails").show();
        $("#CompanyHeader").show();
        $("#Sign2").hide();
    }
    else if ($('#AccountTypID').val() == '6' || $('#AccountTypID').val() == '9') {
        $("#StudentDetails").hide();
        $("#JointAccount").show();

        if ($('#AccountTypID').val() == '6') { $("#LabelJointAcc").attr("data-content", JointAccDetail); }
        else { $("#LabelJointAcc").attr("data-content", Either_SurvDetail); }

        $("#div_NTN").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", false);
        $("#FieldCodeT").prop("data_required", true);
        $("#FieldCodeT").parent().addClass("DDRequired");
        $("#FieldCodeHidden").show();
        $("#Sign2").show();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
    }
}

function SaveAccount() {
    if (validateData()) {
        window.onbeforeunload = null;
        data = $("form#frmSaveAccount").serializeArray();
        //signatureList = [];
        //if (signaturePad.length > 1) {
        //    sign.push(signaturePad[1]);
        //}
        //var sign = signaturePad.toDataURL();
        //sign = sign.replace('data:image/png;base64,', '');
        //var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        //if (sign != Check_Sign) {
        //    signs = [i];
        //    for (var i = 0; i < 5; i++) {
        //        signs.push(sign);
        //    }

        //    data.push({ name: 'Accounts.AccSampleSignature', value: sign });
        //    data.push({ name: 'Accounts.SpecimenSignatureStamp1', value: sign[1] });
        //    data.push({ name: 'Accounts.SpecimenSignatureStamp2', value: sign });
        //    data.push({ name: 'Accounts.SpecimenSignatureStamp3', value: sign });
        //    data.push({ name: 'Accounts.SpecimenSignatureStamp4', value: sign });
        //    //signatureList.push({
        //    //    'SpecimenSignatureStamp1': signs[1],
        //    //    'SpecimenSignatureStamp2': signs[2],
        //    //    'SpecimenSignatureStamp3': signs[3],
        //    //    'SpecimenSignatureStamp4': signs[4]
        //    //});


        //    data.push({ name: 'Accounts.BankSpecimenSignature', value: signatureList });

        //}
        //else {
        //    data.push({ name: 'Accounts.AccSampleSignature', value: sign });
        //}



        if (signaturePads != null && signaturePads.length > 0) {
            signaturePads.forEach(function (s, index) {
                var dbIndex = parseInt(s.signID.split("_")[1]) - 1;
                var sign = s.signObject.toDataURL();
                sign = sign.replace('data:image/png;base64,', '');
                data.push({ name: 'BankSpecimenSignature[' + dbIndex + '].SpecimenSignaturePath', value: sign });
            });
        }


        $.ajax({
            type: "POST",
            url: 'AccountAddEdit',
            data: data,
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.MsgFinance != null) {
                    $('#CustomAccountAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAccountAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                    //$('#CustomAccountAlert').find('#btnOk').attr('onclick', 'RedirectToFinanceForm("' + data.MsgFinance + '");');
                    //window.location.href = data.MsgFinance;
                    //window.open("/Files/AccountPrint/RPTAS03.pdf", "_blank");
                    //window.open(data.MsgFinance, "_self");
                }
                else if (data.result == -2 || data.result == -3 || data.result == -4) {
                    $('#CustomAccountAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAccountAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result != 1) {
                    $('#CustomAccountAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAccountAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomAccountAlert').find('#btnOk').attr('onclick', '$("#CustomAccountAlert").modal("hide")');
                }

                else {
                    HidePreLoader();
                    ShowAlert(data.Msg);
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
    window.location.href = "/Accounts/AccountAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/AccountAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/AccountList';
}
function RedirectToFinanceForm(e) {
    window.location.href = e;
    window.open("/Files/AccountPrint/RPTAS03.pdf", "_blank");
}
function checkAccountEmail(val, Msg, type) {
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
            url: '/Accounts/CheckDuplicate',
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
function GetAccountKey() {
    $.ajax({
        type: "GET",
        url: "GetAccountCount",
        dataType: "json",
        success: function (response) {
            $('#AccountCode').val(response);
            $('#AccountCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetAccountNumberKey() {
    $.ajax({
        type: "GET",
        url: "GetAccountNumberCounts",
        dataType: "json",
        success: function (response) {
            $('#AccountNumber').val(response);
            $('#AccountNumber').parent().addClass('input--filled');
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

function checkNICNO1(val, Msg, type, id) {
    if (val.length < $('#' + id).attr('maxlength')) {
        $('#' + id).addClass('input-validation-error');
        $('#' + id).siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#' + id).siblings("label"))
        return false;
    }
}
function FetchNic(val) {
    if (val.length < 15) {
    }
    else {
        var Nic = $("#NIC1").val();
        var Phone = $("#Phone").val();
        var AcctType = $("#AccountType").val();
        if (Nic != "" && AcctType != "0" && AcctType != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByNic",
                data: { Nic: Nic, AcctType: AcctType },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "" && data.AccountTitle != null) {
                        $('#AccountTitle').val(data.AccountTitle);
                        $('#AccountTitle').parent().addClass('input--filled');
                    }
                    if (data.CurrAddress != "" && data.CurrAddress != null) {
                        $('#CurrAddress').val(data.CurrAddress);
                        $('#CurrAddress').parent().addClass('input--filled');
                    }
                    if (data.Phone != "" && data.Phone != null) {
                        $('#Phone').val(data.Phone);
                        $('#Phone').parent().addClass('input--filled');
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
function FetchPhone(val) {
    if (val.length < 14) {
    }
    else {
        var Phone = $("#Phone").val();
        var Nic = $("#NIC1").val();
        var AcctType = $("#AccountType").val();
        if (Phone != "" && AcctType != "0" && AcctType != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByPhone",
                data: { Phone: Phone },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "" && data.AccountTitle != null) {
                        $('#AccountTitle').val(data.AccountTitle);
                        $('#AccountTitle').parent().addClass('input--filled');
                    }
                    if (data.CurrAddress != "" && data.CurrAddress != null) {
                        $('#CurrAddress').val(data.CurrAddress);
                        $('#CurrAddress').parent().addClass('input--filled');
                    }
                    if (data.Nic != "" && data.Nic != null) {
                        $('#NIC1').val(data.Nic);
                        $('#NIC1').parent().addClass('input--filled');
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
$("#AccountTypID").change(function () {
    if ($(this).val() == '1' || $(this).val() == '2' || $(this).val() == '3' || $(this).val() == '4') {
        if ($(this).val() == '1') { $("#LabelItemService").attr("data-content", MaleStd); }
        else if ($(this).val() == '2') { $("#LabelItemService").attr("data-content", FemaleStdDetails); }
        else if ($(this).val() == '3') { $("#LabelItemService").attr("data-content", TeacherDetails); }
        else if ($(this).val() == '4') { $("#LabelItemService").attr("data-content", WorkerDetails); }

        $("#StudentDetails").show();
        $("#div_NTN").hide();
        $("#JointAccount").hide();
        $("#Sign2").hide();
        $("#CompanyDetails").hide();
        $("#FieldCodeT").prop("disabled", false);
        $("#FieldCodeT").prop("data_required", true);
        //$("#FieldCodeT").parent().addClass("DDRequired");
        $("#FieldCodeHidden").show();
        $("#CompanyHeader").hide();
        $('#CurrencyID').val('166');
    }
    if ($(this).val() == '5') {
        $("#LabelItemService").attr("data-content", CurrentAccDetail);
        $("#StudentDetails").show();
        $("#JointAccount").hide();
        $("#div_NTN").hide();
        $("#Sign2").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
    }

    else if ($(this).val() == '8') {
        $("#div_NTN").show();
        $("#LabelItemService").attr("data-content", IndividualOwnerDetail);
        $("#StudentDetails").show();
        $("#JointAccount").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
        $("#Sign2").hide();
    }
    else if ($(this).val() == '7') {
        $("#StudentDetails").hide();
        $("#JointAccount").hide();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
        $("#div_NTN").show();
        $("#CompanyDetails").show();
        $("#CompanyHeader").show();
        $("#Sign2").hide();
    }
    else if ($(this).val() == '6' || $(this).val() == '9') {
        $("#StudentDetails").hide();
        $("#JointAccount").show();

        if ($(this).val() == '6') { $("#LabelJointAcc").attr("data-content", JointAccDetail); }
        else { $("#LabelJointAcc").attr("data-content", Either_SurvDetail); }

        $("#div_NTN").hide();
        $("#CompanyDetails").hide();
        $("#CompanyHeader").hide();
        $("#FieldCodeT").prop("disabled", false);
        $("#FieldCodeT").prop("data_required", true);
        $("#FieldCodeT").parent().addClass("DDRequired");
        $("#FieldCodeHidden").show();
        $("#Sign2").show();
        $("#FieldCodeT").prop("disabled", true);
        $("#FieldCodeT").prop("data_required", false);
        $("#FieldCodeT").parent().removeClass("DDRequired");
        $("#FieldCodeHidden").hide();
    }
});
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

                        var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
                        dropdownlist.value(dep);
                        dropdownlist.trigger("change");

                        $('#FieldCodeName').val(data.Accounts.FieldCodeName);
                        $('#FieldCodeFatherName').val(data.Accounts.FieldCodeFatherName);
                        $('#FieldCodeMotherName').val(data.Accounts.FieldCodeMotherName);
                        $('#FieldCodeCNIC').val(data.Accounts.FieldCodeCNIC);
                        $('#FieldCodeMobile').val(data.Accounts.FieldCodeMobile);
                        $('#FieldCodeAddress').val(data.Accounts.FieldCodeAddress);
                        $('#AccountTitle').val(data.Accounts.AccountTitle);
                        $('#AccountTitle_1').val(data.Accounts.AccountTitle);

                        $('#FieldCodeName').parent().addClass('input--filled');
                        $('#FieldCodeFatherName').parent().addClass('input--filled');
                        $('#FieldCodeMotherName').parent().addClass('input--filled');
                        $('#Dob').parent().addClass('input--filled');
                        $('#FieldCodeCNIC').parent().addClass('input--filled');
                        $('#FieldCodeMobile').parent().addClass('input--filled');
                        $('#FieldCodeAddress').parent().addClass('input--filled');
                        $('#AccountTitle').parent().addClass('input--filled');
                        $('#AccountTitle_1').parent().addClass('input--filled');
                        if (data.Accounts.ProfilePictureURL != "" && data.Accounts.ProfilePictureURL != null) {
                            $('#image-holder').attr('src', data.Accounts.PictureSrc);
                            $('#image-holder').addClass('move');
                            $('.imgcontainer').css('background', 'white');
                            $('#PictureSrc').attr('value', data.Accounts.PictureSrc);
                        }
                        else {
                            //$('#image-holder').attr('src', '');
                            //$('#image-holder').removeClass('move');
                            //$('.imgcontainer').css('background', '#0080ff');
                            //$('#PictureSrc').attr('value', '');
                        }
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





function SaveSMSDocument() {
    if (validateDocData()) {
        $("#frmSMSSaveDoc").submit();
    }
}
function GridDocumentAccItems() {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllDocumentAcc',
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

    $("#DivListDocumentSMS").kendoGrid({
        dataSource: dataSource,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        rowTemplate: kendo.template($("#DocumentSMSListTemplate").html()),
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
                title: Title,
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
function ConfirmDeleteDocumentSMS(e) {
    var ItemId = $(e).attr('data-ItemId');
    $('#AlterConfirm').find('#divAlertMessage').html(DocConfirmMsg);
    $('#AlterConfirm').find('#btnConfirmYes').attr("onclick", "DocumentSMSDelete(" + ItemId + ")");
    $('#AlterConfirm').find('#btnConfirmNo').attr("onclick", " $('#AlterConfirm').modal('hide')");
    $('#AlterConfirm').modal('show');
}
function DocumentSMSDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteDocumentSMS',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $('#AlterConfirm').modal('hide');
                GridDocumentAccItems();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}
function DocumentSMSClickEvent(e) {
    var Item = $(e).attr('data-Document');
    window.open("" + Item + "", '_blank');
}
function DocumentSMSLoad() {
    window.onbeforeunload = null;
    $('#DivListDocumentSMS').data("kendoGrid").destroy();
    $('#DivListDocumentSMS').empty();
    GridDocumentAccItems();
    $('#frmSMSSaveDoc :input').val('').removeClass('DataChanged').parent().removeClass('input--filled');
    $('#CustomEmployeeAlert').modal('hide');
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

//jQuery(document).delegate('a.add-StdFamilyDetail', 'click', function (e) {
//    e.preventDefault();
//    var content = jQuery('#sample_table_StdFamilyDetail table'),
//    size = jQuery('#tbl_posts_StdFamilyDetail table').length + 1,
//     element = null,

//    element = content.clone(true, true);
//    var size_StdFamilyDetail = size - 1;
//    var check = $('#tbl_posts_body_StdFamilyDetail table');
//    element.children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[1].children[2].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[1].children[3].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[2].children[0].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[2].children[1].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[2].children[2].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[2].children[3].children[0].children[0].children[0].name = 'AccountsList[' + size_StdFamilyDetail + '].CurrAddress';
//    element.children()[0].children[1].children[3].children[0].children[0].children[0].id = 'DepartmentId' + size_StdFamilyDetail;
//    var DepartmentIdNo = '#DepartmentId' + size_StdFamilyDetail;
//    $(DepartmentIdNo).kendoDropDownList({
//        filter: "contains",
//    });
//    //element.children()[0].children[0].children[1].value = '';
//    //element.children()[0].children[0].children[2].value = '';
//    //element.children()[0].children[0].children[3].value = '';
//    element.attr('id', 'rec-' + size);
//    element.find('.delete-StdFamilyDetail').attr('data-id', size);
//    element.appendTo('#tbl_posts_body_StdFamilyDetail');
//    element.find('.sn').html(size);
//});

//jQuery(document).delegate('a.delete-StdFamilyDetail', 'click', function (e) {
//    e.preventDefault();
//    var didConfirm = confirm(ItemDeleteMsg);
//    if (didConfirm == true) {
//        var id = jQuery(this).attr('data-id');
//        var targetDiv = jQuery(this).attr('targetDiv');
//        jQuery('#rec-' + id).remove();
//        var did = $(this).attr('id');
//        if (did != "0" && did != "") { StdFamilyDetail(did) }
//        //regnerate index number on table
//        $('#tbl_posts_body_StdFamilyDetail table').each(function (index) {
//            //alert(index);
//            $(this).find('span.sn').html(index + 1);

//            $(this).children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[1].children[2].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[1].children[3].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[2].children[0].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[2].children[1].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[2].children[2].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//            $(this).children()[0].children[2].children[3].children[0].children[0].children[0].name = 'AccountsList[' + index + '].CurrAddress';
//        });
//        return true;
//    } else {
//        return false;
//    }
//});

jQuery(document).delegate('a.add-CompanyDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_CompanyDetail table'),
    size = jQuery('#tbl_posts_CompanyDetail table').length + 1,
     element = null,

    element = content.clone(true, true);
    var size_CompanyDetail = size - 1;
    var check = $('#tbl_posts_body_CompanyDetail table');
    element.children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeName';
    element.children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeCNIC';
    element.children()[0].children[1].children[2].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeAddress';
    element.children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeFatherName';
    element.children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeMotherName';
    element.children()[0].children[2].children[2].children[0].children[0].children[0].name = 'AccountsList[' + size_CompanyDetail + '].FieldCodeMobile';

    element.attr('id', 'rec-' + size);
    element.find('.delete-CompanyDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_CompanyDetail');
    element.find('.sn').html(size);
});

jQuery(document).delegate('a.delete-CompanyDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StdFamilyDetail(did) }
        //regnerate index number on table
        $('#tbl_posts_body_CompanyDetail table').each(function (index) {
            //alert(index);
            $(this).find('span.sn').html(index + 1);
            $(this).children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeName';
            $(this).children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeCNIC';
            $(this).children()[0].children[1].children[2].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeAddress';
            $(this).children()[0].children[1].children[0].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeFatherName';
            $(this).children()[0].children[1].children[1].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeMotherName';
            $(this).children()[0].children[2].children[2].children[0].children[0].children[0].name = 'AccountsList[' + index + '].FieldCodeMobile';
        });
        return true;
    } else {
        return false;
    }
});

function StdFamilyDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdFamilyDetail',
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


function AddNewSignatureRow() {
    try {
        var newIndex = $("#tbl_posts_body_StafEducationalDetail tr").length + 1;
        var row = $("#tbl_posts_body_StafEducationalDetail tr").first().clone();
        row.appendTo("#tbl_posts_body_StafEducationalDetail");

        var lastRow = $("#tbl_posts_body_StafEducationalDetail tr").last();
        $(lastRow).attr("id", "rec_" + newIndex);

        $(lastRow).find(".sn").text(newIndex);

        $(lastRow).find("#AccountTitle_1")
                  .attr("id", "AccountTitle_" + newIndex)
                  .attr("name", "BankSpecimenSignature[" + (newIndex - 1) + "].AccountTitle");
       
        var oldSignatureText = "signature-pad_1";
        var matchCase = new RegExp(oldSignatureText, "g");
        $("#rec_" + newIndex).html($("#rec_" + newIndex).html().replace(matchCase, "signature-pad_" + newIndex));


        var clearID = $(lastRow).find("#clear_1").attr("id", "clear_" + newIndex);
        var DeleteBtnID = $(lastRow).find("#Del_1").attr("id", "Del_" + newIndex);

        CreateSignBox("signature-pad_" + newIndex);
      
        //DeleteSignBox("Del_1" + newIndex)

    } catch (e) {
        console.log(e);
    }
}
function ClearSign(e, type) {
    //var a = e.attributes["pad1"].textContent;
    var signID = e.attributes["pad2"].textContent;
    var obj = signaturePads.filter(s => s.signID == signID)[0];
    if (obj != null && obj != undefined) {
        obj.signObject.clear();
        $("#div" + signID).css('display', 'none').children().attr('src', '');
        //signaturePads = signaturePads.filter(s => s.signID != signID);
        $("#" + signID).show();
    }
    //if (CheckView != 'Edit') {

    //    var newValueA = type == "New" ? b : a;
    //    var newValueB = type == "New" ? a : b;
    //    a = newValueA;
    //    b = newValueB;
    //    $("#" + a).css('display', 'none').children().attr('src', '');
    //    $("#" + a).show();
    //    $("#" + b).hide();


    //}
    //else {
    //    $("#" + a).css('display', 'none').children().attr('src', '');
    //    $("#" + b).show();
    //    var newValueA = type == "New" ? b : a;
    //    var newValueB = type == "New" ? a : b;
    //    a = newValueA;
    //    b = newValueB;
    //    $("#" + a).css('display', 'none').children().attr('src', '');
    //    $("#" + b).show();
    //    $("#" + a).hide();

    //}

}

var signaturePads = [];

var signaturePad = [];


function CreateSignBox(signatureID) {

    signaturePad = new SignaturePad(document.getElementById(signatureID), {
        backgroundColor: 'rgb(255, 255, 255)',
        penColor: 'rgb(0, 0, 0)'
    });

    signaturePads.push({
        signID: signatureID,
        signObject: signaturePad,

    });
    
}
function DeleteSignBox(e)
{
    //var newIndex = $("#tbl_posts_body_StafEducationalDetail tr").length - 1;
    var rowID = $(e).attr("id");
    var lastRow = $("#tbl_posts_body_StafEducationalDetail tr").last();
    var rowtoremove = $(lastRow).find("#clear_1").attr("id", "clear_" + rowID);

    if (rowID != "Del_1")
    {
        lastRow.remove();
    }


}
