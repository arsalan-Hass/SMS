var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var fTab1 = 0, fTab2 = 0, fTab3 = 0, fTab4 = 0;

$(document).ready(function () {
    if (Culture == "ur-PK") {
        Dateformate = "dd/MM/yyyy";
    }
    else {
        Dateformate = "MM/dd/yyyy"
    }
    $("#DOB").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');
    $("#SysDate").parent().parent().parent().addClass('input--filled');
    $("#VerificationDate", "#FinalApprovalDate", "#Date1", "#Date2").parent().parent().parent().addClass('input--filled');
    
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
    $("#DocTitle ,#DepartmentId").kendoDropDownList({
        filter: "contains",
    });

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#Mobile2').mask('9999 9999999');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NIC2').mask('99999-9999999-9');

    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }
    if (WorkersID__ != '0' && WorkersID__ != '') {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).subtract(3, 'years').toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate()
            /*value: new Date()*/
        });
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).subtract(3, 'years').toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate()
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
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: new Date()
        });
        GetWorkersInfoKey();
    }
    /*BindValidation();*/
})
var WorkersID = "";
function SaveWorkersInfo(tab) {
    var data;
    data = $("form#frmSaveWorkersInfo").serializeArray();
    data.push({ name: 'TabType', value: tab });
    if (tab == '2') {
    }
    if (tab == '3') {
        data.push({ name: 'WorkersIntroducerInfo[0].WorkerIntroducerName', value: $("#WorkerIntroducerName0").val() });
        data.push({ name: 'WorkersIntroducerInfo[1].WorkerIntroducerName', value: $("#WorkerIntroducerName1").val() });
        data.push({ name: 'WorkersIntroducerInfoComittment[0].WorkerIntroducemobile', value: $("#WorkerIntroducemobile0").val() });
        data.push({ name: 'WorkersIntroducerInfoComittment[1].WorkerIntroducemobile', value: $("#WorkerIntroducemobile1").val() });
        data.push({ name: 'WorkersIntroducerInfoComittment[0].WorkerIntroducerNIC', value: $("#WorkerIntroducerNIC0").val() });
        data.push({ name: 'WorkersIntroducerInfoComittment[1].WorkerIntroducerNIC', value: $("#WorkerIntroducerNIC1").val() });

        var sign = signaturePad.toDataURL();
        sign = sign.replace('data:image/png;base64,', '');
        var sign2 = signaturePad2.toDataURL();
        sign2 = sign2.replace('data:image/png;base64,', '');
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        if (sign != Check_Sign) {
            data.push({ name: 'WorkersIntroducerInfo[0].WorkersIntroducerSign', value: sign });
        }
        if (sign2 != Check_Sign) {
            data.push({ name: 'WorkersIntroducerInfo[1].WorkersIntroducerSign', value: sign2 });
        }
    }
    if (tab == '4') {
        //data.push({ name: 'WorkersInfos.WorkersInfoID', value: WorkersID });
        data.push({ name: 'WorkersVerificationFinalApproval[0].DepartmentalName', value: $("#DepartmentalName").val() });
        data.push({ name: 'WorkersVerificationFinalApproval[0].Notes', value: $("#Notes").val() });
        data.push({ name: 'WorkersVerificationFinalApproval[0].FinalDepartmentalName', value: $("#FinalDepartmentalName").val() });
        data.push({ name: 'WorkersVerificationFinalApproval[0].FinalApprovalDate', value: $("#FinalApprovalDate").val() });
        data.push({ name: 'WorkersVerificationFinalApproval[0].VerificationDate', value: $("#VerificationDate").val() });

        var sign3 = signaturePad.toDataURL();
        sign3 = sign3.replace('data:image/png;base64,', '');
        var sign4 = signaturePad2.toDataURL();
        sign4 = sign4.replace('data:image/png;base64,', '');
        var Check_Sign = 'iVBORw0KGgoAAAANSUhEUgAAAZAAAADICAYAAADGFbfiAAABTUlEQVR4nO3BgQAAAADDoPlTX+AIVQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDOMEAAHwsPujAAAAAElFTkSuQmCC';
        if (sign3 != Check_Sign) {
            data.push({ name: 'WorkersVerificationFinalApproval[0].SignatureManager', value: sign3 });
        }
        if (sign4 != Check_Sign) {
            data.push({ name: 'WorkersVerificationFinalApproval[0].WorkersVerificationSign', value: sign4 });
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
            WorkersID = data.Id;
            if (data.result == 1 || data.result == 2) {
                $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomWorkersInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', '$(                 "#CustomWorkersInfoAlert").modal("hide")');
                window['fTab' + tab] = 1;
                $('.nav-tabs > .active').next('li').removeClass('disabled');
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            } else if (data == "false") {
                HidePreLoader();
                $('#CustomWorkersInfoAlert').modal('show');
                $('#CustomWorkersInfoAlert').find('#divAlertMessage').html("Something Wrong ");
                $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', 'ModelHide()');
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
    if (WorkersID__ != '0' && WorkersID__ != '') {
        fTab1 = 1, fTab2 = 1, fTab3 = 1, fTab4 = 1;
        $('.nav-tabs > .active').siblings('li').removeClass('disabled');
    }
    //$("#NIC1").prop("readonly", true);
}
function RedirectOnEdit(e) {
    window.location.href = "/WorkersInfo/AddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/WorkersInfo/AddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/WorkersInfo/WorkersList';
}
function GetWorkersInfoKey() {
    $.ajax({
        type: "GET",
        url: "GetWorkersCount",
        dataType: "json",
        success: function (response) {
            $('#WorkerCode').val(response);
            $('#WorkerCode').parent().addClass('input--filled');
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

function checkNICNO1(val, Msg, type) {
    if (val.length < $('#NIC1').attr('maxlength')) {
        $('#NIC1').addClass('input-validation-error');
        $('#NIC1').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
        return false;
    }
}
function checkNICNO2(val, Msg, type) {
    if (val.length < $('#NIC2').attr('maxlength')) {
        $('#NIC2').addClass('input-validation-error');
        $('#NIC2').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + BformValidMsg + "</small></span>").insertAfter($('#NIC2').siblings("label"))
        return false;
    }
}
jQuery(document).delegate('a.add-WorkersEducationalDetail', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_WorkersEducationalDetail tr'),
    size = jQuery('#tbl_posts_WorkersEducationalDetail >tbody >tr').length + 1,
     element = null,
    element = content.clone(true, true);
    var size_WorkersEducationalDetail = size - 1;

    element.children()[1].children[0].name = 'WorkersEducationalDetail[' + size_WorkersEducationalDetail + '].WorkerEduDegree';
    element.children()[2].children[0].name = 'WorkersEducationalDetail[' + size_WorkersEducationalDetail + '].InstitutionName';
    element.children()[3].children[0].name = 'WorkersEducationalDetail[' + size_WorkersEducationalDetail + '].YearsOfStudy';
    element.children()[4].children[0].name = 'WorkersEducationalDetail[' + size_WorkersEducationalDetail + '].Grade';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';

    element.attr('id', 'rec-' + size);
    element.find('.delete-WorkersEducationalDetail').attr('data-id', size);
    element.appendTo('#tbl_posts_body_WorkersEducationalDetail');
    element.find('.sn').html(size);
});
jQuery(document).delegate('a.delete-WorkersEducationalDetail', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { WorkersEducationalDetail(did) }

        $('#tbl_posts_body_WorkersEducationalDetail tr').each(function (index) {
            $(this).find('span.sn').html(index + 1);
            $(this).children()[1].children[0].name = 'WorkersEducationalDetail[' + index + '].WorkerEduDegree';
            $(this).children()[2].children[0].name = 'WorkersEducationalDetail[' + index + '].InstitutionName';
            $(this).children()[3].children[0].name = 'WorkersEducationalDetail[' + index + '].YearsOfStudy';
            $(this).children()[4].children[0].name = 'WorkersEducationalDetail[' + index + '].Grade';
        });
        return true;
    } else {
        return false;
    }
});
function WorkersEducationalDetail(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteWorkersEducationalDetail',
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
jQuery(document).delegate('a.add-WorkersExperienceDetailS', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_WorkersExperienceDetailS tr'),
    size = jQuery('#tbl_posts_WorkersExperienceDetailS >tbody >tr').length + 1,
    element = null,
    element = content.clone(true, true);
    var size_WorkersExperienceDetailS = size - 1;
    element.children()[1].children[0].name = 'WorkersExperienceDetailS[' + size_WorkersExperienceDetailS + '].OrganizationName';
    element.children()[2].children[0].name = 'WorkersExperienceDetailS[' + size_WorkersExperienceDetailS + '].YearsOfDuration';
    element.children()[3].children[0].name = 'WorkersExperienceDetailS[' + size_WorkersExperienceDetailS + '].Designation';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-WorkersExperienceDetailS').attr('data-id', size);
    element.appendTo('#tbl_posts_body_WorkersExperienceDetailS');
    element.find('.sn2').html(size);
});
jQuery(document).delegate('a.delete-WorkersExperienceDetailS', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { WorkersExperienceDetailS(did) }

        $('#tbl_posts_body_WorkersExperienceDetailS tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'WorkersExperienceDetailS[' + index + '].OrganizationName';
            $(this).children()[2].children[0].name = 'WorkersExperienceDetailS[' + index + '].YearsOfDuration';
            $(this).children()[3].children[0].name = 'WorkersExperienceDetailS[' + index + '].Designation';
        });
        return true;
    } else {
        return false;
    }
});
function WorkersExperienceDetailS(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteWorkersExperienceDetailS',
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
    var val2 = $("#NIC1").val();
    if (val2.length < $('#NIC1').attr('maxlength')) {
        $('#NIC1').addClass('input-validation-error');
        $('#NIC1').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
        result = false;
    }

    //focusOnValidation();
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
    $("input[id='WorkerIntroducerNIC0']").each(function () {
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
    $("input[id='WorkerIntroducerNIC1']").each(function () {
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
    focusOnValidation();
    return result;
}
$('.btnNext').click(function () {
    var tabid = $('.nav-tabs > .active').children('a').attr("href");
    switch (tabid) {
        case '#tab1':
            if (fTab1 == 0) {
                if (validateDataTab1()) {
                    SaveWorkersInfo(1);
                }
            } else if (fTab1 == 1 && WorkersID__ != '0') {
                if (validateDataTab1()) {
                    SaveWorkersInfo(1);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab2':
            if (fTab2 == 0) {
                if (validateDataTab2()) {
                    SaveWorkersInfo(2);
                }
            } else if (fTab2 == 1 && WorkersID__ != '0') {
                if (validateDataTab2()) {
                    SaveWorkersInfo(2);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab3':
            if (fTab3 == 0) {
                if (validateDataTab3()) {
                    SaveWorkersInfo(3);
                }
            } else if (fTab3 == 1 && WorkersID__ != '0') {
                if (validateDataTab3()) {
                    SaveWorkersInfo(3);
                }
            }
            else {
                $('.nav-tabs > .active').next('li').find('a').trigger('click');
            }
            break;
        case '#tab4':
            if (fTab4 == 0) {
                if (validateDataTab4()) {
                    SaveWorkersInfo(4);
                }
            } else if (fTab4 == 1 && WorkersID__ != '0') {
                if (validateDataTab4()) {
                    SaveWorkersInfo(4);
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
    if (WorkersIntroducerInfoSign1_ != '') {
        $('#divsignature-pad').css('display', 'block').children().attr('src', WorkersIntroducerInfoSign1_);
        $('#signature-pad').css('display', 'none');
        signaturePad.fromDataURL(WorkersIntroducerInfoSign1_);
        signaturePad.toDataURL(WorkersIntroducerInfoSign1_);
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
    if (WorkersIntroducerInfoSign2_ != '') {
        $('#divsignature-pad-2').css('display', 'block').children().attr('src', WorkersIntroducerInfoSign2_);
        $('#signature-pad-2').css('display', 'none');
        signaturePad2.fromDataURL(WorkersIntroducerInfoSign2_);
        signaturePad2.toDataURL(WorkersIntroducerInfoSign2_);
    }
}
catch (e) {
}
var signaturePad3 = new SignaturePad(document.getElementById('signature-pad-3'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButton3 = document.getElementById('clear-3');
cancelButton3.addEventListener('click', function (event) {
    signaturePad3.clear();
    $('#divsignature-pad-3').css('display', 'none').children().attr('src', '');
    $('#signature-pad-3').css('display', 'block');
});
try {
    if (WorkersIntroducerInfoSign3_ != '') {
        $('#divsignature-pad-3').css('display', 'block').children().attr('src', WorkersIntroducerInfoSign3_);
        $('#signature-pad-3').css('display', 'none');
        signaturePad3.fromDataURL(WorkersIntroducerInfoSign3_);
        signaturePad3.toDataURL(WorkersIntroducerInfoSign3_);
    }
}
catch (e) {
}
var signaturePad4 = new SignaturePad(document.getElementById('signature-pad-4'), {
    backgroundColor: 'rgba(255, 255, 255, 0)',
    penColor: 'rgb(0, 0, 0)'
});
var cancelButton4 = document.getElementById('clear-4');
cancelButton4.addEventListener('click', function (event) {
    signaturePad4.clear();
    $('#divsignature-pad-4').css('display', 'none').children().attr('src', '');
    $('#signature-pad-4').css('display', 'block');
});
try {
    if (WorkersIntroducerInfoSign4_ != '') {
        $('#divsignature-pad-4').css('display', 'block').children().attr('src', WorkersIntroducerInfoSign4_);
        $('#signature-pad-4').css('display', 'none');
        signaturePad4.fromDataURL(WorkersIntroducerInfoSign4_);
        signaturePad4.toDataURL(WorkersIntroducerInfoSign4_);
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
document.getElementById("WorkerCode").tabIndex = 1;
document.getElementById("WorkerName").tabIndex = 2;
document.getElementById("WorkerFatherName").tabIndex = 3;
document.getElementById("WorkerNationality").tabIndex = 4;
document.getElementById("WorkerArea").tabIndex = 5;
document.getElementById("DOB").tabIndex = 6;
document.getElementById("WorkerEducation").tabIndex = 7;
document.getElementById("NIC1").tabIndex = 8;
document.getElementById("WorkerMaritalstatus").tabIndex = 9;
document.getElementById("WorkerNoOfChildren").tabIndex = 10;
document.getElementById("WorkerFinancialResponsibility").tabIndex = 11;
document.getElementById("WorkerReligion").tabIndex = 12;
document.getElementById("Email").tabIndex = 13;
document.getElementById("PhoneNumber").tabIndex = 14;
document.getElementById("HPhoneN").tabIndex = 15;
document.getElementById("CurrentAddress").tabIndex = 16;
document.getElementById("PermanentAddress").tabIndex = 17;
document.getElementById("FamilyFinancialSituation").tabIndex = 18;
document.getElementById("EmergencyContactName1").tabIndex = 19;
document.getElementById("FamilyFinancialSituation").tabIndex = 20;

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
                        $('#DivListDocumentStd .k-grid-content table').html('<td colspan=       "5" style="background-color:white; text-align: center">No record found</td>');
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

$('.nav-tabs > li > a').click(function (event) {
    setTimeout(function () {
        var active_tab_selector = $('.nav-tabs > li.active > a').attr('href');
        if (active_tab_selector == '#tab4') { $('.UploadDocument').show(); }
        else { $('.UploadDocument').css('display', 'none'); }
    }, 300);
});
$('.nav-tabs > li > a').click(function (event) {
    var active_tab_selector = $('.nav-tabs > li.active > a').attr('href');
    if (active_tab_selector == '#tab4') {
        DivShow_ = 'Show'
    }
    else { DivShow_ = 'none' }
})
function ModelHide() {
    $('#CustomStudentInfoAlert').modal('hide');
}