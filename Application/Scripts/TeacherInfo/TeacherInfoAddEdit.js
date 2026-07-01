var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var fTab1 = 0, fTab2 = 0, fTab3 = 0, fTab4 = 0;

$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").parent().addClass('input--filled');
    $("#DOB").parent().addClass('input--filled');
    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#Mobile2').mask('9999 9999999');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NIC2').mask('99999-9999999-9');
    if (CheckView != 'Edit')
        GetTeacherInfoKey();
    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }
    if (StaffID__ != '0' && StaffID__ != '') {
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).subtract(3, 'years').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate()
            /*value: new Date()*/
        });

        EditFormCheck();
    } else {
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).subtract(3, 'years').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: moment(new Date()).subtract(3, 'years').toDate()
        });
    }
    /*BindValidation();*/
})
var StaffID = "";
function SaveTeacherInfo(tab) {
    var data;
    data = $("form#frmSaveTeacherInfo").serializeArray();
    data.push({ name: 'TabType', value: tab });
    if (tab == '2') {
        var QuesSBTArray = [];
        $.each($("input[name='QuesSBT']:checked"), function () {
            QuesSBTArray.push($(this).val());
        });
        var QuesSBT2Val = QuesSBTArray.join(',');

        data.push({ name: 'StafInterestDetail.StaffID', value: StaffID });
        data.push({ name: 'StafInterestDetail.FavWorks', value: QuesSBT2Val });
    }
    if (tab == '3') {
        data.push({ name: 'StafHealthSafety.StaffID', value: StaffID });
        data.push({ name: 'StafHealthSafety.IsAnyDisease', value: $('input[name="ActivitiesSADS"]:checked').val() });
        data.push({ name: 'StafHealthSafety.IsAnyParentDisease', value: $('input[name="ActivitiesParentsSD"]:checked').val() });
        data.push({ name: 'StafHealthSafety.IsAnyFamilyDisease', value: $('input[name="ActivitiesSpecialDF"]:checked').val() });
    }
    if (tab == '4') {
        data.push({ name: 'StafIntroducer[0].StaffID', value: StaffID });
        data.push({ name: 'StafIntroducer[1].StaffID', value: StaffID });
        data.push({ name: 'StafIntroducerComittment[0].StaffID', value: StaffID });
        data.push({ name: 'StafIntroducerComittment[1].StaffID', value: StaffID });

        var sign = signaturePad.toDataURL();
        sign = sign.replace('data:image/png;base64,', '');
        var sign2 = signaturePad2.toDataURL();
        sign2 = sign2.replace('data:image/png;base64,', '');
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        if (sign != Check_Sign) {
            data.push({ name: 'StafIntroducer[0].IntroducerSign', value: sign });
        }
        if (sign2 != Check_Sign) {
            data.push({ name: 'StafIntroducer[1].IntroducerSign', value: sign2 });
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
            StaffID = data.Id;
            if (data.result == 1 || data.result == 2) {
                $('#CustomTeacherInfoAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomTeacherInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                $('#CustomTeacherInfoAlert').find('#btnOk').attr('onclick', '$("#CustomTeacherInfoAlert").modal("hide")');
                window['fTab' + tab] = 1;
                $('.nav-tabs > .active').next('li').removeClass('disabled');
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            } else if (data == "false") {
                HidePreLoader();
                $('#CustomTeacherInfoAlert').modal('show');
                $('#CustomTeacherInfoAlert').find('#divAlertMessage').html("Something Wrong ");
                $('#CustomTeacherInfoAlert').find('#btnOk').attr('onclick', 'ModelHide()');
            } else {
                window['fTab' + tab] = 1;
                $('.nav-tabs > .active').next('li').removeClass('disabled');
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            //else {
            //    HidePreLoader();
            //    ShowAlert('Please Try Again Later');
            //}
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
    if (StaffID__ != '0' && StaffID__ != '') {
        fTab1 = 1, fTab2 = 1, fTab3 = 1, fTab4 = 1;
        $('.nav-tabs > .active').siblings('li').removeClass('disabled');
    }
    if (FavWorks_ != "") {
        var names = FavWorks_;
        var nameArr = names.split(',');
        $.each(nameArr, function (i) {
            $('input[name*="QuesSBT"][value="' + nameArr[i] + '"]').attr('checked', true);
        });
    }

    if (Activities_ != "") {
        $('input[name*="Activities"][value="' + Activities_ + '"]').attr('checked', true);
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
    if ($("#ActivitiesSpecialDF_Y").is(":checked")) {
        $("#div_Other").show();
    }
    $("#NIC1").prop("readonly", true);
}
function RedirectOnEdit(e) {
    window.location.href = "/TeacherInfo/AddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/TeacherInfo/AddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/TeacherInfo/TeacherList';
}
function GetTeacherInfoKey() {
    $.ajax({
        type: "GET",
        url: "GetStaffCount",
        dataType: "json",
        success: function (response) {
            $('#StaffCode').val(response);
            $('#StaffCode').parent().addClass('input--filled');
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
/*Fuzil */
$('input[type="checkbox"]').on('change', function () {
    var name = this.name;
    if (name == 'QuesSBT') {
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
    if (name == 'QuesSBT') {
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
jQuery(document).delegate('a.add-StafEducationalDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafEducationalDetail tr'),
    size = jQuery('#tbl_posts_StafEducationalDetail >tbody >tr').length + 1,
     element = null,
    element = content.clone(true, true);
    var size_StafEducationalDetail = size - 1;
    element.children()[1].children[0].name = 'StafEducationalDetail[' + size_StafEducationalDetail + '].InstitutionName';
    element.children()[2].children[0].name = 'StafEducationalDetail[' + size_StafEducationalDetail + '].YearsOfStudy';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.attr('id', 'rec-' + size);
    element.find('.delete-StafEducationalDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StafEducationalDetail');
    element.find('.sn').html(size);
});
jQuery(document).delegate('a.delete-StafEducationalDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafEducationalDetail(did) }

        $('#tbl_posts_body_StafEducationalDetail tr').each(function (index) {
            $(this).find('span.sn').html(index + 1);
            $(this).children()[1].children[0].name = 'StafEducationalDetail[' + index + '].InstitutionName';
            $(this).children()[2].children[0].name = 'StafEducationalDetail[' + index + '].YearsOfStudy';
        });
        return true;
    } else {
        return false;
    }
});
function StafEducationalDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafEducationalDetail',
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
jQuery(document).delegate('a.add-StafReligionInstDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafReligionInstDetail tr'),
    size = jQuery('#tbl_posts_StafReligionInstDetail >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_StafReligionInstDetail = size - 1;
    element.children()[1].children[0].name = 'StafReligionInstDetail[' + size_StafReligionInstDetail + '].MadarsaName';
    element.children()[2].children[0].name = 'StafReligionInstDetail[' + size_StafReligionInstDetail + '].Lessons';
    element.children()[3].children[0].name = 'StafReligionInstDetail[' + size_StafReligionInstDetail + '].ProfessorName';
    element.children()[4].children[0].name = 'StafReligionInstDetail[' + size_StafReligionInstDetail + '].YearsOfPass';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-StafReligionInstDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StafReligionInstDetail');
    element.find('.sn2').html(size);
});
jQuery(document).delegate('a.delete-StafReligionInstDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafReligionInstDetail(did) }

        $('#tbl_posts_body_StafReligionInstDetail tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'StafReligionInstDetail[' + index + '].MadarsaName';
            $(this).children()[2].children[0].name = 'StafReligionInstDetail[' + index + '].Lessons';
            $(this).children()[3].children[0].name = 'StafReligionInstDetail[' + index + '].ProfessorName';
            $(this).children()[4].children[0].name = 'StafReligionInstDetail[' + index + '].YearsOfPass';
        });
        return true;
    } else {
        return false;
    }
});
function StafReligionInstDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafReligionInstDetail',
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
jQuery(document).delegate('a.add-StafCourseExpertiseDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafCourseExpertiseDetail tr'),
    size = jQuery('#tbl_posts_StafCourseExpertiseDetail >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_StafCourseExpertiseDetail = size - 1;
    element.children()[1].children[0].name = 'StafCourseExpertiseDetail[' + size_StafCourseExpertiseDetail + '].CourseName';
    element.children()[2].children[0].name = 'StafCourseExpertiseDetail[' + size_StafCourseExpertiseDetail + '].ExpertiseLevel';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.attr('id', 'rec3-' + size);
    element.find('.delete-StafCourseExpertiseDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StafCourseExpertiseDetail');
    element.find('.sn3').html(size);
});
jQuery(document).delegate('a.delete-StafCourseExpertiseDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec3-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafCourseExpertiseDetail(did) }

        $('#tbl_posts_body_StafCourseExpertiseDetail tr').each(function (index) {
            $(this).find('span.sn3').html(index + 1);
            $(this).children()[1].children[0].name = 'StafCourseExpertiseDetail[' + index + '].CourseName';
            $(this).children()[2].children[0].name = 'StafCourseExpertiseDetail[' + index + '].ExpertiseLevel';
        });
        return true;
    } else {
        return false;
    }
});
function StafCourseExpertiseDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafCourseExpertiseDetail',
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
jQuery(document).delegate('a.add-StafLanguageExpertDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafLanguageExpertDetail tr'),
    size4 = jQuery('#tbl_posts_StafLanguageExpertDetail >tbody >tr').length + 1,
     element = null,
    element = content.clone(true, true);
    var size_StafLanguageExpertDetail = size4 - 1;
    element.children()[1].children[0].name = 'StafLanguageExpertDetail[' + size_StafLanguageExpertDetail + '].LanguageName';
    element.children()[2].children[0].name = 'StafLanguageExpertDetail[' + size_StafLanguageExpertDetail + '].ExpertiseLevel';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.attr('id', 'rec4-' + size4);
    element.find('.delete-StafLanguageExpertDetail').attr('data-id', size4);
    element.appendTo('#tbl_posts_body_StafLanguageExpertDetail');
    element.find('.sn4').html(size4);
});
jQuery(document).delegate('a.delete-StafLanguageExpertDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec4-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafLanguageExpertDetail(did) }

        $('#tbl_posts_body_StafLanguageExpertDetail tr').each(function (index) {
            $(this).find('span.sn4').html(index + 1);
            $(this).children()[1].children[0].name = 'StafLanguageExpertDetail[' + index + '].LanguageName';
            $(this).children()[2].children[0].name = 'StafLanguageExpertDetail[' + index + '].ExpertiseLevel';
        });
        return true;
    } else {
        return false;
    }
});
function StafLanguageExpertDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafLanguageExpertDetail',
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
jQuery(document).delegate('a.add-StafBookReadDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafBookReadDetail tr'),
    size = jQuery('#tbl_posts_StafBookReadDetail >tbody >tr').length + 1,
     element = null,
    element = content.clone(true, true);
    var size_StafBookReadDetail = size - 1;
    element.children()[1].children[0].name = 'StafBookReadDetail[' + size_StafBookReadDetail + '].BookName';
    element.children()[2].children[0].name = 'StafBookReadDetail[' + size_StafBookReadDetail + '].AuthorName';
    element.children()[3].children[0].name = 'StafBookReadDetail[' + size_StafBookReadDetail + '].AnySpecialLesson';

    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';

    element.attr('id', 'rec5-' + size);
    element.find('.delete-StafBookReadDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StafBookReadDetail');
    element.find('.sn5').html(size);
});
jQuery(document).delegate('a.delete-StafBookReadDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec5-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafBookReadDetail(did) }

        $('#tbl_posts_body_StafBookReadDetail tr').each(function (index) {
            $(this).find('span.sn5').html(index + 1);
            $(this).children()[1].children[0].name = 'StafBookReadDetail[' + index + '].BookName';
            $(this).children()[2].children[0].name = 'StafBookReadDetail[' + index + '].AuthorName';
            $(this).children()[3].children[0].name = 'StafBookReadDetail[' + index + '].AnySpecialLesson';
        });
        return true;
    } else {
        return false;
    }
});
function StafBookReadDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafBookReadDetail',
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
jQuery(document).delegate('a.add-StafTeachingExpertiseDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StafTeachingExpertiseDetail tr'),
    size = jQuery('#tbl_posts_StafTeachingExpertiseDetail >tbody >tr').length + 1,
     element = null,
    element = content.clone(true, true);
    var size_StafTeachingExpertiseDetail = size - 1;
    element.children()[1].children[0].name = 'StafTeachingExpertiseDetail[' + size_StafTeachingExpertiseDetail + '].BookName';
    element.children()[2].children[0].name = 'StafTeachingExpertiseDetail[' + size_StafTeachingExpertiseDetail + '].Lesson';
    element.children()[3].children[0].name = 'StafTeachingExpertiseDetail[' + size_StafTeachingExpertiseDetail + '].YearsOfExperience';
    element.children()[4].children[0].name = 'StafTeachingExpertiseDetail[' + size_StafTeachingExpertiseDetail + '].InstitutionName';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec6-' + size);
    element.find('.delete-StafTeachingExpertiseDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StafTeachingExpertiseDetail');
    element.find('.sn6').html(size);
});
jQuery(document).delegate('a.delete-StafTeachingExpertiseDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec6-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StafTeachingExpertiseDetail(did) }

        $('#tbl_posts_body_StafTeachingExpertiseDetail tr').each(function (index) {
            $(this).find('span.sn6').html(index + 1);
            $(this).children()[1].children[0].name = 'StafTeachingExpertiseDetail[' + index + '].BookName';
            $(this).children()[2].children[0].name = 'StafTeachingExpertiseDetail[' + index + '].Lesson';
            $(this).children()[3].children[0].name = 'StafTeachingExpertiseDetail[' + index + '].YearsOfExperience';
            $(this).children()[4].children[0].name = 'StafTeachingExpertiseDetail[' + index + '].InstitutionName';
        });
        return true;
    } else {
        return false;
    }
});
function StafTeachingExpertiseDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStafTeachingExpertiseDetail',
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

//$("input[name=QuesSBT]").click(function () {
//    if ($(this).val() == "Other") {
//        $("#div_Other").show();
//    }
//    else {
//        $("#div_Other").hide();
//    }
//    if ($(this).val() == "Other" && $(this).is(":checked") == false) {
//        $("#div_Other").hide();
//    }
//});

$("#ActivitiesSADS_Y").click(function () {
    if ($(this).is(":checked")) {
        //$("#div_NameDiseaseIllnesses").show();
        $("#ActivitiesDiseasesName").show();
    }
});
$("#ActivitiesSADS_N").click(function () {
    if ($(this).is(":checked")) {
        //$("#div_NameDiseaseIllnesses").hide();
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

    focusOnValidation();
    return result;
}
function validateDataTab2() {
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
    if ($('input[name="StdHealthSafety.IsSmokeAddict"]:checked').length == 0) {
        $('#ActivitiesPCFP').show();
        $('#ActivitiesPCFP').children("label").next("span").remove();
        $("<span style='color:red;'><small>" + SelectAnyOne + "</small></span>").insertAfter($('#ActivitiesPCFP').children("label"));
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
    $("input[id='IntroducerNIC4']").each(function () {
        var val = $(this).val();
        if (val != "") {
            if (val.length < 14) {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));
                result = false;
            } else {
                $(this).removeClass('input-validation-error');
            }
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
                    SaveTeacherInfo(1);
                }
            } else if (fTab1 == 1 && StaffID__ != '0') {
                if (validateDataTab1()) {
                    SaveTeacherInfo(1);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab2':
            if (fTab2 == 0) {
                if (validateDataTab2()) {
                    SaveTeacherInfo(2);
                }
            } else if (fTab2 == 1 && StaffID__ != '0') {
                if (validateDataTab2()) {
                    SaveTeacherInfo(2);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab3':
            if (fTab3 == 0) {
                if (validateDataTab3()) {
                    SaveTeacherInfo(3);
                }
            } else if (fTab3 == 1 && StaffID__ != '0') {
                if (validateDataTab3()) {
                    SaveTeacherInfo(3);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab4':
            if (fTab4 == 0) {
                if (validateDataTab4()) {
                    SaveTeacherInfo(4);
                    /*if (signaturePad.isEmpty() || signaturePad2.isEmpty()) {
                        alert("Please provide signature first.");
                    } else {
                        SaveTeacherInfo(4);
                    }*/
                }
            } else if (fTab4 == 1 && StaffID__ != '0') {
                if (validateDataTab4()) {
                    SaveTeacherInfo(4);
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
$(".phone-format").keypress(function (e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    var curchr = this.value.length;
    var curval = $(this).val();
    if (curchr == 3 && curval.indexOf("(") <= -1) {
        $(this).val("(" + curval + ")" + "-");
    } else if (curchr == 4 && curval.indexOf("(") > -1) {
        $(this).val(curval + ")-");
    } else if (curchr == 5 && curval.indexOf(")") > -1) {
    } else if (curchr == 9) {
        $(this).attr('maxlength', '14');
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
    if (StafIntroducerSign1_ != '') {
        $('#divsignature-pad').css('display', 'block').children().attr('src', StafIntroducerSign1_);
        $('#signature-pad').css('display', 'none');
        signaturePad.fromDataURL(StafIntroducerSign1_);
        signaturePad.toDataURL(StafIntroducerSign1_);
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
    if (StafIntroducerSign2_ != '') {
        $('#divsignature-pad-2').css('display', 'block').children().attr('src', StafIntroducerSign2_);
        $('#signature-pad-2').css('display', 'none');
        signaturePad2.fromDataURL(StafIntroducerSign2_);
        signaturePad2.toDataURL(StafIntroducerSign2_);
    }
}
catch (e) {
}
function focusOnValidation() {
    if ($(".input-validation-error").length > 0) {
        $('html, body').animate({
            scrollTop: $(".input-validation-error:first").offset().top - 70
        }, 1000);
        $('.input-validation-error:first').focus();
    }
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
document.getElementById("StaffCode").tabIndex = 1;
document.getElementById("Name").tabIndex = 2;
document.getElementById("FamilyName").tabIndex = 3;
document.getElementById("FatherName").tabIndex = 4;
document.getElementById("MotherName").tabIndex = 5;
document.getElementById("Guardian").tabIndex = 6;
document.getElementById("DOB").tabIndex = 7;
document.getElementById("CurrentEducation").tabIndex = 8;
document.getElementById("EducationalInstitutionName").tabIndex = 9;
document.getElementById("Nationality").tabIndex = 10;
document.getElementById("NIC1").tabIndex = 11;
document.getElementById("NIC2").tabIndex = 12;
document.getElementById("PreviousExamNumber").tabIndex = 13;
document.getElementById("HPhoneN").tabIndex = 14;
document.getElementById("PhoneNumber").tabIndex = 15;
document.getElementById("GPhoneN").tabIndex = 16;
document.getElementById("EmergencyPhone").tabIndex = 17;
document.getElementById("Email").tabIndex = 18;
document.getElementById("CurrentAddress").tabIndex = 19;
document.getElementById("PermanentAddress").tabIndex = 20;