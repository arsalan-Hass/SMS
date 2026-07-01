var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var Dateformate = "";
var fTab1 = 0, fTab2 = 0, fTab3 = 0, fTab4 = 0, fTab5 = 0, fTab6 = 0, fTab7 = 0, fTab8 = 0, fTab9 = 0;
var editForm = 0;
/*Fuzil */
$(document).ready(function () {
    if (Culture == "ur-PK")
    { Dateformate = "dd/MM/yyyy"; }
    else
    { Dateformate = "MM/dd/yyyy" }
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');
    $("#JamiaLeavingDate").parent().parent().parent().addClass('input--filled');  
    jQuery('#Phone2').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#Mobile2').mask('9999 9999999');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NIC2').mask('99999-9999999-9');
    jQuery('#NIC3').mask('99999-9999999-9');
    $('#myphoneNumber').mask('(999) 99999999');
    $("#DOB").parent().parent().parent().addClass('input--filled');
    $("#AdmissionDate", "#AdmisionAdaptedDate", "#AdmisionNotAdaptedDate").parent().parent().parent().addClass('input--filled');
    $("#DocTitle").kendoDropDownList({
        filter: "contains",
    });
    $("#_City ,#_Province").kendoDropDownList({
        filter: "contains",
    });
    $("#CurrentStatus").kendoDropDownList({
        filter: "contains",
    });
    if (Gender_ == 'female') {
        $('#StudentCode').val('UK-');
        $('#StudentCode').parent().addClass('input--filled');
    }
    if (CheckView != 'Edit') { GetStudentInfoKey(); }
    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.Stdimgcontainer').css('background', 'white');
    }
    if (StdID__ != '0' && StdID__ != '') {
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).subtract(3, 'years').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate()
            /*value: new Date()*/
        });
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
        });
       
        EditFormCheck();
    } else {
        GetStudentInfoKey();

        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).subtract(3, 'years').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: moment(new Date()).subtract(3, 'years').toDate()
        });
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: new Date()
        });
        $(".datepicker3").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: new Date()
        });
        $("#JamiaLeavingDate").val('');
    }
    var tab_selector = $('.nav-tabs > li.active > a').attr('href');
    if (tab_selector == '#tab1') { $('.UploadDocument').css('display', 'none'); }
    $('#frmStdSaveDoc').on('submit', function (e) {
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
                            $('#CustomAlert').find('#btnOk').attr('onclick', 'DocumentStdLoad()');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
    if ($("#DocumentStdListTemplate").html() != undefined)
    { GridDocumentStdItems(); }
   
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
var StdID = "";

function SaveStudentInfo(tab) {
    tabdiv = tab;
    var data;
    data = $("form#frmSaveStudentInfo").serializeArray();
    data.push({ name: 'TabType', value: tab });
    data.push({ name: 'editForm', value: editForm });

    if (tab == '2') {
        data.push({ name: 'StdParentDetail.StdID', value: StdID });
        data.push({ name: 'StdParentDetail.IsParentAlive', value: $('input[name="ParentsAlive"]:checked').val() });
        data.push({ name: 'StdParentDetail.ParFinancialStatus', value: $('input[name="FamilyFStatus"]:checked').val() });
        data.push({ name: 'StdParentDetail.ParReligionStatus', value: $('input[name="FamilyRStatus"]:checked').val() });
        data.push({ name: 'StdParentDetail.ParCultureStatus', value: $('input[name="FamilyCStatus"]:checked').val() });
    }
    if (tab == '3') {
        var WhatLikeBecome2Array = [];
        $.each($("input[name='WhatLikeBecome2']:checked"), function () {
            WhatLikeBecome2Array.push($(this).val());
        });
        var WhatLikeBecome2Val = WhatLikeBecome2Array.join(',');

        data.push({ name: 'StdEducationalDetail.StdID', value: StdID });
        data.push({ name: 'StdEducationalDetail.WhatYouLikeToBeInFuture', value: WhatLikeBecome2Val });
    }
    if (tab == '4') {
        var Activities2Array = [];
        $.each($("input[name='Activities2']:checked"), function () {
            Activities2Array.push($(this).val());
        });
        var Activities2Val = Activities2Array.join(',');
        data.push({ name: 'StdInterestDetail.StdID', value: StdID });
        data.push({ name: 'StdInterestDetail.Activities', value: Activities2Val });
        data.push({ name: 'StdInterestDetail.AttendNamazJuma', value: $('input[name="ActivitiesPCFP"]:checked').val() });
    }
    if (tab == '5') {
        data.push({ name: 'StdForeignTravelDetail.StdID', value: StdID });
        data.push({ name: 'StdHealthSafety.StdID', value: StdID });
    }
    if (tab == '6') {
        data.push({ name: 'StdIntroducer[0].StdID', value: StdID });
        data.push({ name: 'StdIntroducer[1].StdID', value: StdID });
        data.push({ name: 'StdIntroducerComittment[0].StdID', value: StdID });
        data.push({ name: 'StdIntroducerComittment[1].StdID', value: StdID });

        var sign = signaturePad.toDataURL();
        sign = sign.replace('data:image/png;base64,', '');
        var sign2 = signaturePad2.toDataURL();
        sign2 = sign2.replace('data:image/png;base64,', '');
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        if (sign != Check_Sign) {
            data.push({ name: 'StdIntroducer[0].IntroducerSign', value: sign });
        }
        if (sign2 != Check_Sign) {
            data.push({ name: 'StdIntroducer[1].IntroducerSign', value: sign2 });
        }
    }
    if (tab == '7') {
        data.push({ name: 'StdComittment.StdID', value: StdID });
        data.push({ name: 'StdParentComittment.StdID', value: StdID });
        data.push({ name: 'StdGuarrentyComittment.StdID', value: StdID });
        data.push({ name: 'StdAuthorizeContactDetail[0].StdID', value: StdID });
        data.push({ name: 'StdAuthorizeContactDetail[1].StdID', value: StdID });
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        var signC1 = signaturePadC1.toDataURL();
        signC1 = signC1.replace('data:image/png;base64,', '');
        var signC2 = signaturePadC2.toDataURL();
        signC2 = signC2.replace('data:image/png;base64,', '');
        var signC3 = signaturePadC3.toDataURL();
        signC3 = signC3.replace('data:image/png;base64,', '');

        if (signC1 != Check_Sign) { data.push({ name: 'StdComittment.TalbaSign', value: signC1 }); }
        if (signC2 != Check_Sign) {
            data.push({ name: 'StdParentComittment.ParentSign', value: signC2 });
        }
        if (signC3 != Check_Sign) {
            data.push({ name: 'StdGuarrentyComittment.GuarentierSign', value: signC3 });
        }
    }
    if (tab == '8') {
        data.push({ name: 'StdComittment.StdID', value: StdID });
        data.push({ name: 'Student.isKnowledge', value: true });
    }
    if (tab == '9') {
        var sign = signaturePadad1.toDataURL();
        sign = sign.replace('data:image/png;base64,', '');
        var sign2 = signaturePadad2.toDataURL();
        sign2 = sign2.replace('data:image/png;base64,', '');
        var sign3 = signaturePadad3.toDataURL();
        sign3 = sign3.replace('data:image/png;base64,', '');
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        if (sign != Check_Sign) {
            data.push({ name: 'StdResponsibleAdmission.AdmisionAdaptedSignature', value: sign });
        }
        if (sign2 != Check_Sign) {
            data.push({ name: 'StdResponsibleAdmission.AdmisionNotAdaptedSignature', value: sign2 });
        }
        if (sign3 != Check_Sign) {
            data.push({ name: 'StdResponsibleAdmission.SignatureEditor', value: sign3 });
        }
    }

    data = $.param(data);

    window.onbeforeunload = null;
    $.ajax({
        type: "POST",
        url: 'SaveAddEdit',
        data: data,
        dataType: "json",
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            StdID = data.Id;
            if (tab == '8' && data.result == 2) {
                $('#CustomStudentInfoAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomStudentInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
            }
            else if (data.result == 1 || data.result == 2) {
                $('#CustomStudentInfoAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomStudentInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', '$("#CustomStudentInfoAlert").modal("hide")');
                window['fTab' + tab] = 1;
                editForm = 1;
                $('.nav-tabs > .active').next('li').removeClass('disabled');
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            } else if (data == "false") {
                HidePreLoader();
                $('#CustomStudentInfoAlert').modal('show');
                $('#CustomStudentInfoAlert').find('#divAlertMessage').html("Something Wrong ");
                $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'ModelHide()');
            }
            else {
                window['fTab' + tab] = 1;
                $('.nav-tabs > .active').next('li').removeClass('disabled');
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            /*
            else if (data.result == 2) {
                $('#CustomStudentInfoAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomStudentInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
            }
            else {
                HidePreLoader();
                ShowAlert('Please Try Again Later');
            }
            */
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

function EditFormCheck() {
    if (StdID__ != '0' && StdID__ != '') {
        fTab1 = 1, fTab2 = 1, fTab3 = 1, fTab4 = 1, fTab5 = 1, fTab6 = 1, fTab7 = 1, fTab8 = 1;
        editForm = 1;
        $('.nav-tabs > .active').siblings('li').removeClass('disabled');
    }
    if (IsParentAlive_ != "") {
        $('input[name*="ParentsAlive"][value="' + IsParentAlive_ + '"]').attr('checked', true);
    }
    if (ParFinancialStatus_ != "") {
        $('input[name*="FamilyFStatus"][value="' + ParFinancialStatus_ + '"]').attr('checked', true);
    } if (ParReligionStatus_ != "") {
        $('input[name*="FamilyRStatus"][value="' + ParReligionStatus_ + '"]').attr('checked', true);
    } if (ParCultureStatus_ != "") {
        $('input[name*="FamilyCStatus"][value="' + ParCultureStatus_ + '"]').attr('checked', true);
    }
    if (WhatLikeBecome_ != "") {
        var names = WhatLikeBecome_;
        var nameArr = names.split(',');
        $.each(nameArr, function (i) {
            $('input[name*="WhatLikeBecome2"][value="' + nameArr[i] + '"]').attr('checked', true);
        });
    }
    if (Activities_ != "") {
        var Activities_names = Activities_;
        var Activities_nameArr = Activities_names.split(',');
        $.each(Activities_nameArr, function (i) {
            $('input[name*="Activities2"][value="' + Activities_nameArr[i] + '"]').attr('checked', true);
        });
    }
    if (ActivitiesPCFP_ != "") {
        $('input[name*="ActivitiesPCFP"][value="' + ActivitiesPCFP_ + '"]').attr('checked', true);
    }
    if ($("#ActivitiesSADS_Y").is(":checked")) {
        $("#ActivitiesDiseasesName").show();
    }
    if ($("#ActivitiesParentsSD_Y").is(":checked")) {
        $("#ActivitiesNameD").show();
    }
    if ($("#ActivitiesSpecialDF_Y").is(":checked")) {
        $("#ActivitiesNameD2").show();
    }
    if ($("#ParentsAlive_Y").is(":checked")) {
        $("#div_ParentsAlive").show();
    }

    if (Isknowledge_ == "True") { $("#chk_TermsConditions").attr("disabled", true); $("#chk_TermsConditions").attr("checked", true); }
    $("#NIC1").prop("readonly", true);
    $('#NIC1').removeAttr('onkeyup');
}

function RedirectOnEdit(e) {
    window.location.href = "/StudentInfo/AddEditforMale?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/StudentInfo/AddEditforMale?id=" + e
}

function RedirectToList() {
    window.location.href = '/StudentInfo/StudentListMale';
}

function checkStudentInfoEmail(val, Msg, type) {
    var EmailCheck = false;
    if (val) {
        if (type == 'Email') {
            /*Check valid email*/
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
        /*
        $.ajax({
            type: "GET",
            url: '/StudentInfo/CheckDuplicate',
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

        */
    }
    return EmailCheck;
}

function GetStudentInfoKey() {
    $.ajax({
        type: "GET",
        url: "GetStudentCount",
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

$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    if (name == 'WhatLikeBecome2' || name == 'Activities2') {
    }
    else {
        var len = $('input[name="' + this.name + '"]:checked').length;
        if (len >= 1) {
            $(this).parent().siblings('.col-md-8 ').hide();
        }
    }
});

$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    if (name == 'WhatLikeBecome2' || name == 'Activities2') {
    }
    else {
        $('input[name="' + this.name + '"]').not(this).prop('checked', false);
    }
});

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
function checkNICNO3(val, Msg, type) {
    if (val.length < $('#NIC3').attr('maxlength') && val.length >= 1) {
        $('#NIC3').addClass('input-validation-error');
        $('#NIC3').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC3').siblings("label"))
        return false;
    }
    else {
        $('#NIC3').removeClass('input-validation-error');
        $('#NIC3').siblings("label").next("span").remove();
        return true;
    }
}

jQuery(document).delegate('a.add-StdFamilyDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StdFamilyDetail tr'),
    size = jQuery('#tbl_posts_StdFamilyDetail >tbody >tr').length + 1,
     element = null,

    element = content.clone(true, true);
    var size_StdFamilyDetail = size - 1;
    element.children()[1].children[0].name = 'StdFamilyDetail[' + size_StdFamilyDetail + '].RelativeName';
    element.children()[2].children[0].name = 'StdFamilyDetail[' + size_StdFamilyDetail + '].Relation';
    element.children()[3].children[0].name = 'StdFamilyDetail[' + size_StdFamilyDetail + '].RelativeContact';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'rec-' + size);
    element.find('.delete-StdFamilyDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StdFamilyDetail');
    element.find('.sn').html(size);
});
//function ConfirmDialog(message) {
//    var flag = false;
//    $('<div></div>').appendTo('body')
//      .html('<div><h6>' + message + '?</h6></div>')
//      .dialog({
//          modal: true,
//          title: 'Delete message',
//          zIndex: 10000,
//          autoOpen: true,
//          width: 'auto',
//          resizable: false,
//          buttons: {
//              Yes: function () {
//                  // $(obj).removeAttr('onclick');
//                  // $(obj).parents('.Parent').remove();
//                     $(this).dialog("close");
//                     flag= true;

//              },
//              No: function () {
//                  $(this).dialog("close");
//                  return false;
//              }
//          },
//          close: function (event, ui) {
//              $(this).remove();
//          }
//      });
//    return flag;
//};
jQuery(document).delegate('a.delete-StdFamilyDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StdFamilyDetail(did) }
        //regnerate index number on table
        $('#tbl_posts_body_StdFamilyDetail tr').each(function (index) {
            //alert(index);
            $(this).find('span.sn').html(index + 1);
            $(this).children()[1].children[0].name = 'StdFamilyDetail[' + index + '].RelativeName';
            $(this).children()[2].children[0].name = 'StdFamilyDetail[' + index + '].Relation';
            $(this).children()[3].children[0].name = 'StdFamilyDetail[' + index + '].RelativeContact';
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

jQuery(document).delegate('a.add-StdFamilyFamDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StdFamilyFamDetail tr'),
    size = jQuery('#tbl_posts_StdFamilyFamDetail >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_StdFamilyFamDetail = size - 1;
    element.children()[1].children[0].name = 'StdFamilyFamDetail[' + size_StdFamilyFamDetail + '].FamRelativeName';
    element.children()[2].children[0].name = 'StdFamilyFamDetail[' + size_StdFamilyFamDetail + '].FamRelation';
    element.children()[3].children[0].name = 'StdFamilyFamDetail[' + size_StdFamilyFamDetail + '].FamRelativeContact';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-StdFamilyFamDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StdFamilyFamDetail');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-StdFamilyFamDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StdFamilyFamDetail(did) }
        //regnerate index number on table
        $('#tbl_posts_body_StdFamilyFamDetail tr').each(function (index) {
            //alert(index);
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'StdFamilyFamDetail[' + index + '].ScholarRelativeName';
            $(this).children()[2].children[0].name = 'StdFamilyFamDetail[' + index + '].ScholarRelation';
            $(this).children()[3].children[0].name = 'StdFamilyFamDetail[' + index + '].ScholarRelativeContact';
        });
        return true;
    } else {
        return false;
    }
});

function StdFamilyFamDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdFamilyFamDetail',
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

jQuery(document).delegate('a.add-StdFamilyScholarDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StdFamilyScholarDetail tr'),
    size = jQuery('#tbl_posts_StdFamilyScholarDetail >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_StdFamilyFamDetail = size - 1;
    element.children()[1].children[0].name = 'StdFamilyScholarDetail[' + size_StdFamilyFamDetail + '].ScholarRelativeName';
    element.children()[2].children[0].name = 'StdFamilyScholarDetail[' + size_StdFamilyFamDetail + '].ScholarRelation';
    element.children()[3].children[0].name = 'StdFamilyScholarDetail[' + size_StdFamilyFamDetail + '].ScholarRelativeContact';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'rec3-' + size);
    element.find('.delete-StdFamilyScholarDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StdFamilyScholarDetail');
    element.find('.sn3').html(size);
});

jQuery(document).delegate('a.delete-StdFamilyScholarDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec3-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StdFamilyScholarDetail(did) }
        //regnerate index number on table
        $('#tbl_posts_body_StdFamilyScholarDetail tr').each(function (index) {
            //alert(index);
            $(this).find('span.sn3').html(index + 1);
            $(this).children()[1].children[0].name = 'StdFamilyScholarDetail[' + index + '].FamRelativeName';
            $(this).children()[2].children[0].name = 'StdFamilyScholarDetail[' + index + '].FamRelation';
            $(this).children()[3].children[0].name = 'StdFamilyScholarDetail[' + index + '].FamRelativeContact';
        });
        return true;
    } else {
        return false;
    }
});
function StdFamilyScholarDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdFamilyScholarDetail',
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

jQuery(document).delegate('a.add-StdReligionInstDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StdReligionInstDetail tr'),
    size = jQuery('#tbl_posts_StdReligionInstDetail >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_StdReligionInstDetail = size - 1;
    element.children()[1].children[0].name = 'StdReligionInstDetail[' + size_StdReligionInstDetail + '].MadarsaName';
    element.children()[2].children[0].name = 'StdReligionInstDetail[' + size_StdReligionInstDetail + '].YearsOfPass';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.attr('id', 'rec4-' + size);
    element.find('.delete-StdReligionInstDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StdReligionInstDetail');
    element.find('.sn4').html(size);
});

jQuery(document).delegate('a.delete-StdReligionInstDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec4-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StdReligionInstDetail(did) }
        //regnerate index number on table
        $('#tbl_posts_body_StdReligionInstDetail tr').each(function (index) {
            //alert(index);
            $(this).find('span.sn4').html(index + 1);
            $(this).children()[1].children[0].name = 'StdReligionInstDetail[' + index + '].MadarsaName';
            $(this).children()[2].children[0].name = 'StdReligionInstDetail[' + index + '].YearsOfPass';
        });
        return true;
    } else {
        return false;
    }
});
function StdReligionInstDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdReligionInstDetail',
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

$("#ParentsAlive_Y").click(function () {
    if ($(this).is(":checked")) {
        $("#div_ParentsAlive").show();
    }
});
$("#ParentsAlive_N").click(function () {
    if ($(this).is(":checked")) {
        $("#div_ParentsAlive").hide();
    }
});

$("#ActivitiesSADS_Y").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesDiseasesName").show();
    }
});
$("#ActivitiesSADS_N").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesDiseasesName").hide();
    }
});

$("#ActivitiesParentsSD_Y").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesNameD").show();
    }
});
$("#ActivitiesParentsSD_N").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesNameD").hide();
    }
});

$("#ActivitiesSpecialDF_Y").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesNameD2").show();
    }
});
$("#ActivitiesSpecialDF_N").click(function () {
    if ($(this).is(":checked")) {
        $("#ActivitiesNameD2").hide();
    }
});

function validateDataTab1() {
    var result = true;
    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));

            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });
    if ($("#Email")) {
        //Check valid email
        var val = $("#Email").val();
        var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        var tes = regex.test(val);
        if (val !== "" && !tes) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Msg + "</small></span>").insertAfter($(this).siblings("label"))
            result = false;
        }
    }
    //var val2 = $("#NIC1").val();
    //if (val2.length < $('#NIC1').attr('maxlength')) {
    //    $('#NIC1').addClass('input-validation-error');
    //    $('#NIC1').siblings("label").next("span").remove();
    //    $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
    //    result = false;
    //}
    //var val3 = $("#Phone").val();
    //if (val3.length < $('#Phone').attr('maxlength')) {
    //    $('#Phone').addClass('input-validation-error');
    //    $('#Phone').siblings("label").next("span").remove();
    //    $("<span style='color:red;'><small>" + PhoneNumber + "</small></span>").insertAfter($('#Phone').siblings("label"))
    //    result = false;
    //}

    focusOnValidation();
    return result;
}
function validateDataTab2() {
    var result = true;

    if ($("input[name='FamilyFStatus']").filter(':checked').length < 1) {
        $('#FamilyFStatus').show();
        $('#FamilyFStatus').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#FamilyFStatus').children("label"));
        result = false;
    }
    if ($("input[name='FamilyRStatus']").filter(':checked').length < 1) {
        $('#FamilyRStatus').show();
        $('#FamilyRStatus').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#FamilyRStatus').children("label"));
        result = false;
    }
    if ($("input[name='FamilyFStatus']").filter(':checked').length < 1) {
        $('#FamilyCStatus').show();
        $('#FamilyCStatus').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#FamilyCStatus').children("label"));
        result = false;
    }

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));

            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("input[id='RelativeContact2']").each(function () {
        var val3 = $(this).val();
        if (val3 != "") {
            if (val3.length < 12) {
                $(this).addClass('input-validation-error');
                result = false;
            } else {
                $(this).removeClass('input-validation-error');
            }
        }
    });

    focusOnValidation();

    return result;
}
function validateDataTab3() {
    var result = true;

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));

            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    if ($("input[name='WhatLikeBecome2']").filter(':checked').length < 1) {
        $('#WhatLikeBecome').show();
        $('#WhatLikeBecome').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#WhatLikeBecome').children("label"));
        result = false;
    }
    focusOnValidation();

    return result;
}
function validateDataTab4() {
    var result = true;

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));

            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    if ($("input[name='Activities2']").filter(':checked').length < 1) {
        $('#Activities').show();
        $('#Activities').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#Activities').children("label"));
        result = false;
    }
    if ($("input[name='ActivitiesPCFP']").filter(':checked').length < 1) {
        $('#ActivitiesPCFP').show();
        $('#ActivitiesPCFP').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#ActivitiesPCFP').children("label"));
        result = false;
    }
    focusOnValidation();
    return result;
}
function validateDataTab5() {
    var result = true;

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    if ($('input[name="StdHealthSafety.IsSmokeAddict"]:checked').length == 0) {
        $('#div_Smoking').show();
        result = false;
    }
    else {
        $('#div_Smoking').hide();
    }

    if ($('input[name="StdHealthSafety.IsAnyDisease"]:checked').length == 0) {
        $('#ActivitiesSADS').show();
        result = false;
    }
    else {
        $('#ActivitiesSADS').hide();
    } if ($('input[name="StdHealthSafety.IsAnyParentDisease"]:checked').length == 0) {
        $('#ActivitiesParentsSD').show();
        result = false;
    }
    else {
        $('#ActivitiesParentsSD').hide();
    } if ($('input[name="StdHealthSafety.IsAnyFamilyDisease"]:checked').length == 0) {
        $('#ActivitiesSpecialDF').show();
        result = false;
    }
    else {
        $('#ActivitiesSpecialDF').hide();
    }

    focusOnValidation();
    return result;
}
function validateDataTab6() {
    var result = true;

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("input[id='IntroducerNIC6']").each(function () {
        var val = $(this).val();
        if (val != "") {
            if (val.length < 14) {
                $(this).addClass('input-validation-error');
                result = false;
            } else {
                $(this).removeClass('input-validation-error');
            }
        }
    });

    focusOnValidation();
    return result;
}
function validateDataTab7() {
    var result = true;
    //if (signaturePadC1.isEmpty() || signaturePadC2.isEmpty() || signaturePadC3.isEmpty()) {
    //                            alert("Please provide signature first.");

    //    result = false;

    //}
    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("input[id='IntroducerNIC7']").each(function () {
        var val = $(this).val();
        if (val != "") {
            if (val.length < 14) {
                $(this).addClass('input-validation-error');
                result = false;
            } else {
                $(this).removeClass('input-validation-error');
            }
        }
    });
    $("input[id='RelativeContact7']").each(function () {
        var val3 = $(this).val();
        if (val3 != "") {
            if (val3.length < 11) {
                $(this).addClass('input-validation-error');
                result = false;
            } else {
                $(this).removeClass('input-validation-error');
            }
        }
    });
    focusOnValidation()
    return result;
}
function validateDataTab8() {
    var result = true;

    if ($("input[name='TermsConditions']").filter(':checked').length < 1) {
        $('#div_TermsConditions').show();
        $('#div_TermsConditions').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + CheckedPlzMsg + "</small></span>").insertAfter($('#div_TermsConditions').children("label"));
        result = false;
    }
    return result;
}
function validateDataTab9() {
    var result = true;

    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    focusOnValidation();
    return result;
}
$('.btnNext').click(function () {
    var tabid = $('.nav-tabs > .active').children('a').attr("href");

    switch (tabid) {
        case '#tab1':
            if (fTab1 == 0) {
                if (validateDataTab1()) {
                    SaveStudentInfo(1);
                }
            } else if (fTab1 == 1 && StdID__ != '0') {
                if (validateDataTab1()) {
                    SaveStudentInfo(1);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab2':
            if (fTab2 == 0) {
                //if (validateDataTab2()) {
                SaveStudentInfo(2);
                // }
            } else if (fTab2 == 1 && StdID__ != '0') {
                // if (validateDataTab2()) {
                SaveStudentInfo(2);
                // }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break; case '#tab3':
                if (fTab3 == 0) {
                    //  if (validateDataTab3()) {
                    SaveStudentInfo(3);
                    //}
                } else if (fTab3 == 1 && StdID__ != '0') {
                    //  if (validateDataTab3()) {
                    SaveStudentInfo(3);
                    //  }
                }
                else {
                    $('.nav-tabs > .active').next('li').find('a').trigger('click');
                }
                break;
        case '#tab4':
            if (fTab4 == 0) {
                // if (validateDataTab4()) {
                SaveStudentInfo(4);
                // }
            } else if (fTab4 == 1 && StdID__ != '0') {
                //  if (validateDataTab4()) {
                SaveStudentInfo(4);
                //  }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab5':
            if (fTab5 == 0) {
                // if (validateDataTab5()) {
                SaveStudentInfo(5);
                // }
            } else if (fTab5 == 1 && StdID__ != '0') {
                //if (validateDataTab5()) {
                SaveStudentInfo(5);
                //}
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab6':
            if (fTab6 == 0) {
                //if (validateDataTab6()) {
                SaveStudentInfo(6);
                //if (signaturePad.isEmpty() || signaturePad2.isEmpty()) {
                //    alert("Please provide signature first.");
                //} else {
                //    SaveStudentInfo(6);
                //}
                // }
            } else if (fTab6 == 1 && StdID__ != '0') {
                // if (validateDataTab6()) {
                SaveStudentInfo(6);
                //if (signaturePad.isEmpty() || signaturePad2.isEmpty()) {
                //    alert("Please provide signature first.");
                //} else {
                //    SaveStudentInfo(6);
                //}
                // }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab7':
            if (fTab7 == 0) {
                //  if (validateDataTab7()) {
                SaveStudentInfo(7);
                //  }
            }
            else if (fTab7 == 1 && StdID__ != '0') {
                //  if (validateDataTab7()) {
                SaveStudentInfo(7);
                //  }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab8':

            if (fTab8 == 0) {
                // if (validateDataTab8()) {
                SaveStudentInfo(8);
                // }
            }
            else if (fTab8 == 1 && StdID__ != '0') {
                //   if (validateDataTab8()) {
                SaveStudentInfo(8);
                // }
            }
            break;
        case '#tab9':
            if (fTab9 == 0) {
                if (validateDataTab7()) {
                    SaveStudentInfo(9);
                }
            }
            else if (fTab9 == 1 && StdID__ != '0') {
                if (validateDataTab9()) {
                    SaveStudentInfo(9);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        default:
            alert('Something is wrong!');
    }
});

$('.btnPrevious').click(function () {
    $('.nav-tabs > .active').prev('li').find('a').trigger('click');
});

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
        $(this).attr('maxlength', '14');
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

var signaturePad = new SignaturePad(document.getElementById('signature-pad'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButton = document.getElementById('clear');

cancelButton.addEventListener('click', function (event) {
    signaturePad.clear();
    $('#divsignature-pad').css('display', 'none').children().attr('src', '');
    $('#signature-pad').css('display', 'block');
});

try {
    if (StdIntroducerSign1_ != '') {
        $('#divsignature-pad').css('display', 'block').children().attr('src', StdIntroducerSign1_);
        $('#signature-pad').css('display', 'none');
        signaturePad.fromDataURL(StdIntroducerSign1_);
        signaturePad.toDataURL(StdIntroducerSign1_);
    }
}
catch (e) {
}
var signaturePad2 = new SignaturePad(document.getElementById('signature-pad-2'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButton2 = document.getElementById('clear-2');

cancelButton2.addEventListener('click', function (event) {
    signaturePad2.clear();
    $('#divsignature-pad-2').css('display', 'none').children().attr('src', '');
    $('#signature-pad-2').css('display', 'block');
});
try {
    if (StdIntroducerSign2_ != '') {
        $('#divsignature-pad-2').css('display', 'block').children().attr('src', StdIntroducerSign2_);
        $('#signature-pad-2').css('display', 'none');
        signaturePad.fromDataURL(StdIntroducerSign2_);
        signaturePad.toDataURL(StdIntroducerSign2_);
    }
}
catch (e) {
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

try {
    if (StdIntroducerSignC1_ != '') {
        $('#divsignature-pad-C1').css('display', 'block').children().attr('src', StdIntroducerSignC1_);
        $('#signature-pad-C1').css('display', 'none');
        signaturePad.fromDataURL(StdIntroducerSignC1_);
        signaturePad.toDataURL(StdIntroducerSignC1_);
    }
}
catch (e) {
}
try {
    if (StdIntroducerSignC2_ != '') {
        $('#divsignature-pad-C2').css('display', 'block').children().attr('src', StdIntroducerSignC2_);
        $('#signature-pad-C2').css('display', 'none');
        signaturePad.fromDataURL(StdIntroducerSignC2_);
        signaturePad.toDataURL(StdIntroducerSignC2_);
    }
}
catch (e) {
}
try {
    if (StdIntroducerSignC3_ != '') {
        $('#divsignature-pad-C3').css('display', 'block').children().attr('src', StdIntroducerSignC3_);
        $('#signature-pad-C3').css('display', 'none');
        signaturePad.fromDataURL(StdIntroducerSignC3_);
        signaturePad.toDataURL(StdIntroducerSignC3_);
    }
}
catch (e) {
}

var signaturePadad1 = new SignaturePad(document.getElementById('signature-pad-ad1'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonad1 = document.getElementById('clear-ad1');

cancelButtonad1.addEventListener('click', function (event) {
    signaturePadad1.clear();
    $('#divsignature-pad-ad1').css('display', 'none').children().attr('src', '');
    $('#signature-pad-ad1').css('display', 'block');
});
try {
    if (StdResponsibleAdmissionSign1_ != '') {
        $('#divsignature-pad-ad1').css('display', 'block').children().attr('src', StdResponsibleAdmissionSign1_);
        $('#signature-pad-ad1').css('display', 'none');
        signaturePadad1.fromDataURL(StdResponsibleAdmissionSign1_);
        signaturePadad1.toDataURL(StdResponsibleAdmissionSign1_);
    }
}
catch (e) {
}

var signaturePadad2 = new SignaturePad(document.getElementById('signature-pad-ad2'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonad2 = document.getElementById('clear-ad2');

cancelButtonad2.addEventListener('click', function (event) {
    signaturePadad2.clear();
    $('#divsignature-pad-ad2').css('display', 'none').children().attr('src', '');
    $('#signature-pad-ad2').css('display', 'block');
});
try {
    if (StdResponsibleAdmissionSign2_ != '') {
        $('#divsignature-pad-ad2').css('display', 'block').children().attr('src', StdResponsibleAdmissionSign2_);
        $('#signature-pad-ad2').css('display', 'none');
        signaturePadad2.fromDataURL(StdResponsibleAdmissionSign2_);
        signaturePadad2.toDataURL(StdResponsibleAdmissionSign2_);
    }
}
catch (e) {
}

var signaturePadad3 = new SignaturePad(document.getElementById('signature-pad-ad3'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButtonad3 = document.getElementById('clear-ad3');

cancelButtonad3.addEventListener('click', function (event) {
    signaturePadad3.clear();
    $('#divsignature-pad-ad3').css('display', 'none').children().attr('src', '');
    $('#signature-pad-ad3').css('display', 'block');
});
try {
    if (StdResponsibleAdmissionSign3_ != '') {
        $('#divsignature-pad-ad3').css('display', 'block').children().attr('src', StdResponsibleAdmissionSign3_);
        $('#signature-pad-ad3').css('display', 'none');
        signaturePadad3.fromDataURL(StdResponsibleAdmissionSign3_);
        signaturePadad3.toDataURL(StdResponsibleAdmissionSign3_);
    }
}
catch (e) {
}

$("#chk_TermsConditions").click(function () {
    if ($(this).is(":checked")) {
        $("#div_TermsConditions").show();
    } else {
        $("#div_TermsConditions").hide();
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

if (Gender_ == 'male') {
    document.getElementById("StudentCode").tabIndex = 1;
    document.getElementById("SerialNumber").tabIndex = 2;
    document.getElementById("AdmissionDate").tabIndex = 3;
    document.getElementById("CurrentClass").tabIndex = 4;
    document.getElementById("AdmissionFee").tabIndex = 5;
    document.getElementById("Name").tabIndex = 6;
    document.getElementById("FatherName").tabIndex = 7;
    document.getElementById("MotherName").tabIndex = 8;
    document.getElementById("GuardianName").tabIndex = 9;
    document.getElementById("DOB").tabIndex = 10;
    document.getElementById("PlaceofBirth").tabIndex = 11;
    document.getElementById("LastEducation").tabIndex = 12;
    document.getElementById("EducationalInstitutionName").tabIndex = 13;
    document.getElementById("PreviousExamNumber").tabIndex = 14;
    document.getElementById("NIC1").tabIndex = 15;
    document.getElementById("NIC2").tabIndex = 16;
    document.getElementById("NIC3").tabIndex = 17;
    document.getElementById("IdentityMark").tabIndex = 18;
    document.getElementById("MaritalStatus").tabIndex = 19;
    document.getElementById("Nationality").tabIndex = 20;
    document.getElementById("HPhoneN").tabIndex = 21;
    document.getElementById("Phone").tabIndex = 22;
    document.getElementById("GPhoneN").tabIndex = 23;
    document.getElementById("EmergencyPhone").tabIndex = 24;
    document.getElementById("Email").tabIndex = 25;
    document.getElementById("CurrentAddress").tabIndex = 26;
    document.getElementById("PermanentAddress").tabIndex = 27;
    document.getElementById("next1").tabIndex = 28;
}
else if (Gender_ == 'female') {
    document.getElementById("StudentCode").tabIndex = 1;
    document.getElementById("SerialNumber").tabIndex = 2;
    document.getElementById("AdmissionDate").tabIndex = 3;
    document.getElementById("CurrentClass").tabIndex = 4;
    document.getElementById("AdmissionFee").tabIndex = 5;
    document.getElementById("Name").tabIndex = 6;
    document.getElementById("FamilyName").tabIndex = 7;
    document.getElementById("FatherName").tabIndex = 8;
    document.getElementById("MotherName").tabIndex = 9;
    document.getElementById("Guardian").tabIndex = 10;
    document.getElementById("DOB").tabIndex = 11;
    document.getElementById("LastEducation").tabIndex = 12;
    document.getElementById("EducationalInstitutionName").tabIndex = 13;
    document.getElementById("PreviousExamNumber").tabIndex = 14;
    document.getElementById("NIC1").tabIndex = 15;
    document.getElementById("NIC2").tabIndex = 16;
    document.getElementById("NIC3").tabIndex = 17;
    document.getElementById("IdentityMark").tabIndex = 18;
    document.getElementById("MaritalStatus").tabIndex = 19;
    document.getElementById("Nationality").tabIndex = 20;
    document.getElementById("HPhoneN").tabIndex = 21;
    document.getElementById("Phone").tabIndex = 22;
    document.getElementById("GPhoneN").tabIndex = 23;
    document.getElementById("EmergencyPhone").tabIndex = 24;
    document.getElementById("Email").tabIndex = 25;
    document.getElementById("CurrentAddress").tabIndex = 26;
    document.getElementById("PermanentAddress").tabIndex = 27;
    document.getElementById("next1").tabIndex = 28;
}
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

//$('.nav-tabs > .active').children('a').attr("href")
$('.nav-tabs > li > a').click(function (event) {
    var active_tab_selector = $('.nav-tabs > li.active > a').attr('href');
    if (active_tab_selector == '#tab8') {
        DivShow_ = 'Show'
    }
    else { DivShow_ = 'none' }
})

function DocumentStdLoad() {
    window.onbeforeunload = null;
    $('#DivListDocumentStd').data("kendoGrid").destroy();
    $('#DivListDocumentStd').empty();
    GridDocumentStdItems();
    $('#frmStdSaveDoc :input').val('').removeClass('DataChanged').parent().removeClass('input--filled');
    $('#CustomEmployeeAlert').modal('hide');
}
$('.nav-tabs > li > a').click(function (event) {
    setTimeout(function () {
        var active_tab_selector = $('.nav-tabs > li.active > a').attr('href');
        if (active_tab_selector == '#tab8') { $('.UploadDocument').show(); }
        else { $('.UploadDocument').css('display', 'none'); }
    }, 300);
});

function ModelHide() {
    $('#CustomStudentInfoAlert').modal('hide');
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

function handleInput() {
    var inputElement = document.getElementById('StudentCode');
    var inputValue = inputElement.value;

    if (!inputValue.startsWith('UK-')) {
        inputElement.value = 'UK-' + inputValue.replace(/[^0-9]/g, '');
    }
}