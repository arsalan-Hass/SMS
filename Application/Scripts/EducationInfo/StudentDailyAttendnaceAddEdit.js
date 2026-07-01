var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var OldState = 0;
var _InstitutionNameCenter ="";
var _ExamLevelSubjectsLevel ="";
var _Subject = "";
var _StartRollNumber = "";
var _EndRollNumber = "";
var SNO = 1;
var _AttendanceDate = "";
var _EducationSystem = "";
var _CurrentSection = "";

$(document).ready(function () {
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({ 
      format: Dateformate ,
      Culture:("en-US") //Set culture,

    });
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            value: ''
        });
       
    }
    else
    {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: new Date()
        });
        GetCode();
        
    }
  
    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });
    $(".datepicker2").parent().addClass('input--filled');
    LoadItems(OldState);
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
    $("#ExamGetMarkSubjectsRegNo, #_ExamLevelSubjectsLevel,#_Subject,#_InstitutionNameCenter,#StudentDailyAttendanceEducationSystem ,#StudentDailyAttendanceCurrentSection ,#StdLevelWiseClassAttend").kendoDropDownList({
        filter: "contains",
    });
    $('#StdLevelWiseClassAttend').data("kendoDropDownList").wrapper.hide();
    $('#SubjectAttendName').hide();
})

function SaveStudentDailyAttendance() {
    if (validateData()) {
        window.onbeforeunload = null;
        var array = [];
        $('[data-save="true"]').each(function (index, row) {

            if ($(this).children().eq(0).attr('data-ItemId') != '') {
                array.push({ StudentCode: $(this).children().eq(1).text(), StudentName: $(this).children().eq(2).text(), FatherName: $(this).children().eq(3).text(), StudentDailyAttendanceDate: $(this).children().eq(4).text(), StudentAttendaceStatus: $(row).find('select[name="LastEducation"]').val()})
            }
        });
        var newpar = JSON.stringify(array);
        if (array.length > 0) {
        $.ajax({
            type: "POST",
            url: 'StudentDailyAttendanceSaveAddEdit',
            data: $("form#frmSaveStudentDailyAttendance").serialize() + "&List=" + newpar,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 0) {
                    $('#CustomInstitutionExamGetMarkAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionExamGetMarkAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionExamGetMarkAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result < 0) {
                    $('#CustomInstitutionExamGetMarkAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomInstitutionExamGetMarkAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomInstitutionExamGetMarkAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                    $('#CustomInstitutionExamGetMarkAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
        else {
            ShowAlert('Please give atleast one access.');
        }
    }
}

//function Stay(e) {
//    _flagFormChanged = false;
//    window.location.href = "/Item/AddEdit?id=" + e
//}

function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAdmissionInfoes',
                data: { InstitutionNameCenter: _InstitutionNameCenter, ExamLevelSubjectsLevel: _ExamLevelSubjectsLevel, Subject: _Subject, StartRollNumber: _StartRollNumber, EndRollNumber: _EndRollNumber, AttendanceDate: _AttendanceDate, EducationSystem: _EducationSystem ,CurrentSection: _CurrentSection },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#RequirementItemDetailgrid .k-grid-content table tr').length == 0)
                        $('#RequirementItemDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    Dob: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });
    $("#RequirementItemDetailgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: false,
       
        noRecords: {
            template: "No data available"
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
       
        rowTemplate: kendo.template($("#RequirementItemDetailTemplate").html()),
        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
        },
       
        columns: [
            {
                field: "SNo",
                title: Number,
                width: "70Px",
            },            
            {
                field: "StdCode",
                title: RoleNumber,
                width: "150Px",
            },
            {
                field: "Name",
                title: StdName,
                width: "150Px",
            },
            {
                field: "FatherName",
                title: FatherName,
                width: "150Px",
            },
            {
                field: "CreatedAt",
                title: AttendanceDate,
                width: "150Px",
            },
            {
                field: "LastEducation",
                title: AttendanceStatus,
                width: "150Px",
            },

            //{
            //    field: " ",
            //    title: Action,

            //}

        ]
    });
    setTimeout(function () {
        var dataSource = $("#RequirementItemDetailgrid").data("kendoGrid").dataSource,
            total = dataSource.total();
        dataSource.pageSize(total);
    }, 5000);
}

function RedirectToList() {
    window.location.href = '/EducationInfo/StudentDailyAttendnaceList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentDailyAttendanceCounts",
        dataType: "json",
        success: function (response) {
            $('#ExamGetMarkSubjectsCode').val(response);
            $('#ExamGetMarkSubjectsCode').parent().addClass('input--filled');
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

function RedirectOnEdit(e) {

    window.location.href = "/InstitutionName/AddEdit?id=" + e
}

function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}

function GetAllInfoByRegistrationNo(obj) {

    var _RegistrationCode = obj;
    if (_RegistrationCode != "") {
        $.ajax({

            type: "GET",
            url: "GetAllInfosByRegistrationNo",
            data: { RegistrationCode: _RegistrationCode },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#ExamGetMarkSubjectsStdName').val(data[0].Name);
                    $('#ExamGetMarkSubjectsStdName').parent().addClass('input--filled');

                    $('#ExamGetMarkSubjectsInstituionName').val(data[0].InstitutionName);
                    $('#ExamGetMarkSubjectsInstituionName').parent().addClass('input--filled');

                    $('#ExamLevelSubjectsLevel').val(data[0].ExamStatus);
                    $('#ExamLevelSubjectsLevel').parent().addClass('input--filled');

                    GetAllInfosByExamLevels($('#ExamLevelSubjectsLevel').val(data[0].ExamStatus));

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

function GetAllInfosByExamLevels(obj) {

    var _ExamLevel = $(obj).val();
    if (_ExamLevel != "") {
        $.ajax({

            type: "GET",
            url: "GetAllInfosByExamLevel",
            data: { ExamLevel: _ExamLevel },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#ExamLevelSubjects1').val(data[0].ExamLevelSubjects1);
                    $('#ExamLevelSubjects1').parent().addClass('input--filled');

                    $('#ExamLevelSubjects2').val(data[0].ExamLevelSubjects2);
                    $('#ExamLevelSubjects2').parent().addClass('input--filled');

                    $('#ExamLevelSubjects3').val(data[0].ExamLevelSubjects3);
                    $('#ExamLevelSubjects3').parent().addClass('input--filled');

                    $('#ExamLevelSubjects4').val(data[0].ExamLevelSubjects4);
                    $('#ExamLevelSubjects4').parent().addClass('input--filled');

                    $('#ExamLevelSubjects5').val(data[0].ExamLevelSubjects5);
                    $('#ExamLevelSubjects5').parent().addClass('input--filled');

                    $('#ExamLevelSubjects6').val(data[0].ExamLevelSubjects6);
                    $('#ExamLevelSubjects6').parent().addClass('input--filled');

                    $('#ExamLevelSubjects7').val(data[0].ExamLevelSubjects7);
                    $('#ExamLevelSubjects7').parent().addClass('input--filled');

                    $('#ExamLevelSubjects8').val(data[0].ExamLevelSubjects8);
                    $('#ExamLevelSubjects8').parent().addClass('input--filled');

                    $('#ExamLevelSubjects9').val(data[0].ExamLevelSubjects9);
                    $('#ExamLevelSubjects9').parent().addClass('input--filled');

                    $('#ExamLevelSubjects10').val(data[0].ExamLevelSubjects10);
                    $('#ExamLevelSubjects10').parent().addClass('input--filled');

                    $('#ExamLevelSubjects11').val(data[0].ExamLevelSubjects11);
                    $('#ExamLevelSubjects11').parent().addClass('input--filled');

                    $('#ExamLevelSubjects12').val(data[0].ExamLevelSubjects12);
                    $('#ExamLevelSubjects12').parent().addClass('input--filled');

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

function SaveGridState(e) {
    localStorage.page = JSON.stringify(e.page())
    localStorage.filter = JSON.stringify(e.filter())
    localStorage.sort = JSON.stringify(e.sort())
}

function GetGridState() {
    var page = '';
    var sort = '';
    var filter = '';
    if (localStorage.page && localStorage.page != "undefined") {
        page = JSON.parse(localStorage.page);
    }
    if (localStorage.sort && localStorage.sort != "undefined") {
        sort = JSON.parse(localStorage.sort);
    }
    if (localStorage.filter && localStorage.filter != "undefined") {
        filter = JSON.parse(localStorage.filter);
    }
    return { page, filter, sort }
}

function IssuanceDateFilter() {
    if (validateData()) {
        _InstitutionNameCenter = $('#_InstitutionNameCenter').val();
        if ($('#_ExamLevelSubjectsLevel').val() != "") {
            _ExamLevelSubjectsLevel = $('#_ExamLevelSubjectsLevel').val();
        }
        else {
            _ExamLevelSubjectsLevel = $('#StdLevelWiseClassAttend').val();
        }
        _Subject = $('#_Subject').val();
        _StartRollNumber = $('#StartRollNumber').val();
        _EndRollNumber = $('#EndRollNumber').val();
        _AttendanceDate = $('#StudentDailyAttendanceCurrentDate').val();
        _EducationSystem = $('#StudentDailyAttendanceEducationSystem').val();
        _CurrentSection = $('#StudentDailyAttendanceCurrentSection').val();

        $("#RequirementItemDetailgrid").kendoGrid('destroy').empty();
        SNO = 1;
        LoadItems(OldState);
    }
}

function GetSubjects(obj) {
    $('#_Subject').removeAttr('readonly')
    var _ExamLevelSubject = $(obj).val();
    if (_ExamLevelSubject != "") {
        $.ajax({
            type: "GET",
            url: "GetSubjectByExamLevel",
            data: { ExamLevelSubject: _ExamLevelSubject },
            dataType: "json",
            success: function (response) {

                $("#_Subject").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function handleDropdownChange(dropdown) {
    const selectedValue = dropdown.value;
    console.log('Selected value:', selectedValue);
    // You can also perform other actions here
}

function GetAllClassLevelWiseAttendance(e) {
    var selectedValue = $(e).val();

    var ddlSchool = $('#StdLevelWiseClassAttend').data("kendoDropDownList"); // School List
    var ddlField = $('#_ExamLevelSubjectsLevel').data("kendoDropDownList");        // Field List
    var ddlSubjectExam = $('#_Subject').data("kendoDropDownList");        // Field List

    function showEnable(widget) {
        widget.wrapper.show();           // Show UI
        widget.element.prop("disabled", false); // 💥 Allow form to POST value
    }

    function hideDisable(widget) {
        widget.wrapper.hide();           // Hide UI
        widget.element.prop("disabled", true); // 💥 Prevent serialization
        widget.value('');                // Clear widget selected UI
        widget.element.val('');          // Clear form value
    }

    // Reset both first
    hideDisable(ddlSchool);
    hideDisable(ddlField);
    hideDisable(ddlSubjectExam);

    // Handle based on selected value
    if (selectedValue === "School" || selectedValue === "صراط سکول") {
        showEnable(ddlSchool);
        $('#SubjectAttendName').show();
    }
    else if (selectedValue === "Field" || selectedValue === "حوزوی") {
        showEnable(ddlField);
        showEnable(ddlSubjectExam);
        $('#SubjectAttendName').val('');
        $('#SubjectAttendName').hide();
    }
}