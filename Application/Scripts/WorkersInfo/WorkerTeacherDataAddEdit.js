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
    //$("#JamiaLeavingDate").parent().parent().parent().addClass('input--filled');  
    jQuery('#Phone2').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999-9999999');
    jQuery('#Mobile2').mask('9999 9999999');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NIC2').mask('99999-9999999-9');
    $('#myphoneNumber').mask('(999) 99999999');
    //$("#DOB").parent().parent().parent().addClass('input--filled');
    //$("#RegistrationDate").parent().parent().parent().addClass('input--filled');
    $("#DocTitle").kendoDropDownList({
        filter: "contains",
    });
    $("#TeacherCode , #WorkerCode ,#StudentCode ,#WorkerTeacherDataType ,#Department").kendoDropDownList({
        filter: "contains",
    });
    if (CheckView != 'View') {
      
        $('#TeacherCode').data("kendoDropDownList").wrapper.hide();
        $('#WorkerCode').data("kendoDropDownList").wrapper.hide();
        $('#StudentCode').data("kendoDropDownList").wrapper.hide();
    }
    if (CheckView != 'Edit') {
        GetWorkerTeacherDataInfoKey();
      
    }
    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.Stdimgcontainer').css('background', 'white');
    }
    if (StdID__ != '0' && StdID__ != '') {
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).subtract(3, 'years').toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate()
            /*value: new Date()*/
        });
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate(),
        });
       
        EditFormCheck();
    } else {
        //GetWorkerTeacherDataInfoKey();
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).subtract(3, 'years').toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate(),
            //value: new Date()
        });
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            //max: moment(new Date()).toDate(),
            //min: moment(new Date()).subtract(100, 'years').toDate(),
            //value: new Date()
        });
   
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

    if (CheckView = 'View') {
        //$("#CardNumber").prop("readonly", false);
        //$('#CardNumber').removeClass('disablefield');
        $('#CardNumber').select();
    }

    $('#WorkerTeacherDataType').on('change', function () {
        if ($('#WorkerTeacherDataType').val() == 'TeacherCard') {
            $('#TeacherCode').data("kendoDropDownList").wrapper.show();
            $('#WorkerCode').data("kendoDropDownList").wrapper.hide();
            $('#StudentCode').data("kendoDropDownList").wrapper.hide();
            $('#CurrentDesignation').val('معلم');   
            $('#CurrentDesignation').parent().addClass('input--filled');
            $('#CodeNumber').hide();
        }
        else if ($('#WorkerTeacherDataType').val() == 'WorkerCard') {
            $('#WorkerCode').data("kendoDropDownList").wrapper.show();  
            $('#TeacherCode').data("kendoDropDownList").wrapper.hide();
            $('#StudentCode').data("kendoDropDownList").wrapper.hide();
            $('#CurrentDesignation').val('کارکن');
            $('#CurrentDesignation').parent().addClass('input--filled');
            $('#CodeNumber').hide();

        }
        else if ($('#WorkerTeacherDataType').val() == 'StudentCard') {
            $('#StudentCode').data("kendoDropDownList").wrapper.show();
            $('#WorkerCode').data("kendoDropDownList").wrapper.hide();
            $('#TeacherCode').data("kendoDropDownList").wrapper.hide();
            $('#CurrentDesignation').val('طالب علم');
            $('#CurrentDesignation').parent().addClass('input--filled');
            $('#CodeNumber').hide();

        }
        else {
            $('#TeacherCode').data("kendoDropDownList").wrapper.hide();
            $('#WorkerCode').data("kendoDropDownList").wrapper.hide();
            $('#StudentCode').data("kendoDropDownList").wrapper.hide();
            $('#CodeNumber').show();
            $('#CodeNumber').val()
            $('#CurrentDesignation').val(''); 
            $('#CurrentDesignation').parent().addClass('input--filled');

        }
    });
   
})
var StdID = "";

function SaveRegistrationInfo() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'WorkerTeacherDataSaveAddEdit',
            data: $("form#frmSaveWorkerTeacherData").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomWorkerTeacherDataInfosInfoAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomWorkerTeacherDataInfosInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomWorkerTeacherDataInfosInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomWorkerTeacherDataInfosInfoAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomWorkerTeacherDataInfosInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomWorkerTeacherDataInfosInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/WorkersInfo/WorkerTeacherDataList';
}

function checkRegistrationInfoEmail(val, Msg, type) {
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
     
    }
    return EmailCheck;
}

function GetWorkerTeacherDataInfoKey() {
    $.ajax({
        type: "GET",
        url: "GetWorkerTeacherDataInfoCounts",
        dataType: "json",
        success: function (response) {
            $('#WorkerTeacherDataCode').val(response);
            $('#WorkerTeacherDataCode').parent().addClass('input--filled');        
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

function ModelHide() {
    $('#CustomStudentInfoAlert').modal('hide');
}


function GetWorkerInfoByCode(val) {

    var _WorkerCode = $("#WorkerCode").val();
    if (_WorkerCode != "") {
        $.ajax({

            type: "GET",
            url: "GetSWorkerInfoByCode",
            data: { WorkerCode: _WorkerCode },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#Name').val(data[0].WorkerName);
                    $('#Name').parent().addClass('input--filled');

                    $('#FatherName').val(data[0].WorkerFatherName);
                    $('#FatherName').parent().addClass('input--filled');

                    $('#Mobile').val(data[0].WorkerMobileNo);
                    $('#Mobile').parent().addClass('input--filled');
                   

                    $("#DOB").kendoDatePicker({
                        format: "dd/MM/yyyy",
                        dateInput: true,
                        value: (data[0].WorkerDOB)
                    }); 
                    $('#DOB').parent().addClass('input--filled');

                    $('#CurrentAddress').val(data[0].WorkerCurrentAddress);
                    $('#CurrentAddress').parent().addClass('input--filled');

                    $('#PermanentAddress').val(data[0].WorkerPermanentAddress);
                    $('#PermanentAddress').parent().addClass('input--filled');

                    $('#NIC1').val(data[0].WorkerNIC);
                    $('#NIC1').parent().addClass('input--filled');
                  

                    $('#Email').val(data[0].WorkerEmail);
                    $('#Email').parent().addClass('input--filled');

                    $('#WorkerArea').val(data[0].WorkerArea);
                    $('#WorkerArea').parent().addClass('input--filled');

                    $('#CurrentEducation').val(data[0].WorkerEducation);
                    $('#CurrentEducation').parent().addClass('input--filled');

                    $('#image-holder').attr('src',data[0].WorkerProfilePictureURL);
                    $('#image-holder').addClass('move');
                    $('.Stdimgcontainer').css('background', 'white');

                    $('#WorkerTeacherDataInfos_CodeNumber').val(_WorkerCode);
                    $('#PictureSrc').val($('#image-holder').attr('src'));
                  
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

function GetTeacherInfoByCode(val) {

    var _TeacherCode = $("#TeacherCode").val();
    if (_TeacherCode != "") {
        $.ajax({

            type: "GET",
            url: "GetTeacherInfoByCode",
            data: { TeacherCode: _TeacherCode },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#Name').val(data[0].FirstName);
                    $('#Name').parent().addClass('input--filled');

                    $('#FatherName').val(data[0].FatherName);
                    $('#FatherName').parent().addClass('input--filled');

                    $('#Mobile').val(data[0].Mobile);
                    $('#Mobile').parent().addClass('input--filled');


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

                    $('#NIC1').val(data[0].NIC);
                    $('#NIC1').parent().addClass('input--filled');


                    $('#Email').val(data[0].Email);
                    $('#Email').parent().addClass('input--filled');

                    //$('#WorkerArea').val(data[0].WorkerArea);
                    //$('#WorkerArea').parent().addClass('input--filled');

                    $('#CurrentEducation').val(data[0].CurrentEducation);
                    $('#CurrentEducation').parent().addClass('input--filled');

                    $('#image-holder').attr('src', data[0].StaffProfilePictureURL);
                    $('#image-holder').addClass('move');
                    $('.Stdimgcontainer').css('background', 'white');

                    $('#WorkerTeacherDataInfos_CodeNumber').val(_TeacherCode);
                    $('#PictureSrc').val($('#image-holder').attr('src'));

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

function GetStudentInfoByCode(val) {

    var _StudentCode = $("#StudentCode").val();
    if (_StudentCode != "") {
        $.ajax({

            type: "GET",
            url: "GetStudentInfoByCode",
            data: { StudentCode: _StudentCode },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#Name').val(data[0].Name);
                    $('#Name').val().replace(/[ ]+$/g, '');
                    $('#Name').parent().addClass('input--filled');

                    $('#FatherName').val(data[0].FatherName).val().replace(/[ ]+$/g, '');
                    $('#FatherName').parent().addClass('input--filled');

                    $('#Mobile').val(data[0].EmergencyPhone);
                    $('#Mobile').parent().addClass('input--filled');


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

                    $('#NIC1').val(data[0].NIC);
                    $('#NIC1').parent().addClass('input--filled');


                    $('#Email').val(data[0].Email);
                    $('#Email').parent().addClass('input--filled');

                    $('#WorkerArea').val(data[0].Nationality);
                    $('#WorkerArea').parent().addClass('input--filled');

                    $('#CurrentEducation').val(data[0].Class);
                    $('#CurrentEducation').parent().addClass('input--filled');

                    $("#DateOfJoin").kendoDatePicker({
                        format: "dd/MM/yyyy",
                        dateInput: true,
                        value: (data[0].AdmissionDate)
                    });
                    $('#DateOfJoin').parent().addClass('input--filled');

                    $('#image-holder').attr('src', data[0].StdProfilePictureURL);
                    $('#image-holder').addClass('move');
                    $('.Stdimgcontainer').css('background', 'white');

                    $('#WorkerTeacherDataInfos_CodeNumber').val(_StudentCode);
                    $('#PictureSrc').val($('#image-holder').attr('src'));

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

function FetchCardNumber(val) {   
       var CardNumber = $("#CardNumber").val();
        if (CardNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByCardNumber",
                data: { CardNumber: CardNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        if (data[0].StdProfilePictureURL != "" && data[0].StdProfilePictureURL != null) {
                            $('#image-holder').attr('src', data[0].StdProfilePictureURL);
                            $('#image-holder').addClass('move');
                            $('.imgcontainer').css('background', 'white');
                        }
                        else {
                            $('#image-holder').attr('src', '');
                            $('#image-holder').removeClass('move');
                            $('.imgcontainer').css('background', '#0080ff');
                        }

                        $('#Name').val(data[0].Name);
                        $('#Name').parent().addClass('input--filled');
                        $("#Name").prop("readonly", true);

                        $('#FatherName').val(data[0].FatherName);
                        $('#FatherName').parent().addClass('input--filled');
                        $("#FatherName").prop("readonly", true);

                        $('#Mobile').val(data[0].Mobile);
                        $('#Mobile').parent().addClass('input--filled');
                        $("#Mobile").prop("readonly", true);


                        $("#DOB").kendoDatePicker({
                            format: "dd/MM/yyyy",
                            dateInput: true,
                            value: (data[0].Dob)
                        });
                        $('#DOB').parent().addClass('input--filled');

                        $("#DateOfJoin").kendoDatePicker({
                            format: "dd/MM/yyyy",
                            dateInput: true,
                            value: (data[0].DateOfJoin)
                        });
                        $('#DODateOfJoinB').parent().addClass('input--filled');

                        $('#CurrentAddress').val(data[0].CurrentAddress);
                        $('#CurrentAddress').parent().addClass('input--filled');
                        $("#CurrentAddress").prop("readonly", true);

                        $('#PermanentAddress').val(data[0].PermanentAddress);
                        $('#PermanentAddress').parent().addClass('input--filled');
                        $("#PermanentAddress").prop("readonly", true);

                        $('#Notes').val(data[0].Notes);
                        $('#Notes').parent().addClass('input--filled');
                        $("#Notes").prop("readonly", true);

                        $('#NIC1').val(data[0].NIC);
                        $('#NIC1').parent().addClass('input--filled');
                        $("#NIC1").prop("readonly", true);


                        $('#Email').val(data[0].Email);
                        $('#Email').parent().addClass('input--filled');
                        $("#Email").prop("readonly", true);

                        $('#WorkerArea').val(data[0].Area);
                        $('#WorkerArea').parent().addClass('input--filled');
                        $("#WorkerArea").prop("readonly", true);

                        $('#Departments').val(data[0].DpartmentName);
                        $('#Departments').parent().addClass('input--filled');
                        $("#Departments").prop("readonly", true);

                        $('#CurrentEducation').val(data[0].CurrentEducation);
                        $('#CurrentEducation').parent().addClass('input--filled');
                        $("#CurrentEducation").prop("readonly", true);

                        $('#WorkerTeacherDataTypes').val(data[0].WorkerTeacherDataType);
                        $('#WorkerTeacherDataTypes').parent().addClass('input--filled');
                        $("#WorkerTeacherDataTypes").prop("readonly", true);

                        $('#CodeNumber').val(data[0].CodeNumber);
                        $('#CodeNumber').parent().addClass('input--filled');
                        $("#CodeNumber").prop("readonly", true);

                        $('#CurrentDesignation').val(data[0].CurrentDesignation);
                        $('#CurrentDesignation').parent().addClass('input--filled');
                        $("#CurrentDesignation").prop("readonly", true);

                        $('#Status').val(data[0].Status);
                        $('#Status').parent().addClass('input--filled');
                        $("#Status").prop("readonly", true);
                        
                       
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

function GetCardNumber(val) {
    var CodeNumber = $("#CodeNumber").val();
    $('#WorkerTeacherDataInfos_CodeNumber').val(CodeNumber);
   
}