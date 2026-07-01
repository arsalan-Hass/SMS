var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var OldState = 0;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var OldState = 0;
var _InstitutionNameCenter = "";
var _ExamLevelSubjectsLevel = "";
var _Subject = "";
var _StartRollNumber = "";
var _EndRollNumber = "";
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
       
    }
    else
    {
        GetCode();                
    }

    $('#StartDate, #TentativeDate').keydown(function () {
        //not allow any text in input field
        return false;
    });

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $("#Class , #_StudentCode").kendoDropDownList({
        filter: "contains",
    });
    jQuery('#Mobile').mask('9999-9999999');
    LoadItems(OldState);
    BindValidation();
})

function SaveClassMaster() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'ClassMasterSaveAddEdit',
            data: $("form#frmSaveClassMaster").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomClassMasterAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomClassMasterAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomClassMasterAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result == 2) {
                    $('#CustomClassMasterAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomClassMasterAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomClassMasterAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/StudentInfo/StudentMaleClassMasterList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentClassMasterCounts",
        dataType: "json",
        success: function (response) {
            $('#ClassMasterCode').val(response);
            $('#ClassMasterCode').parent().addClass('input--filled');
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

   // window.location.href = "/InstitutionName/AddEdit?id=" + e
}

function GetAllStudentsByClass(val) {

    var _StudentClass = $("#Class").val();
    var _GenderType = '1'
    if (_StudentClass != "") {
        $.ajax({

            type: "GET",
            url: "GetAllStudentsByClass",
            data: { StudentClass: _StudentClass, GenderType: _GenderType },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#_StudentName').val(data[0].Name);
                    $('#_StudentName').parent().addClass('input--filled');

                    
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

function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAdmissionInfoes',
                data: { InstitutionNameCenter: _InstitutionNameCenter, ExamLevelSubjectsLevel: _ExamLevelSubjectsLevel, Subject: _Subject, StartRollNumber: _StartRollNumber, EndRollNumber: _EndRollNumber },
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
                field: "RegistrationCode",
                title: RegistrationNumbers,
                width: "100Px",
            },
            {
                field: "RollNumber",
                title: RoleNumber,
                width: "100Px",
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
                field: "ObtainedMarksExam",
                title: ObtainedMarks,
                width: "30Px",
            },
            {
                field: "VerbalMarksExam",
                title: VerbalNo,
                width: "30Px",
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
