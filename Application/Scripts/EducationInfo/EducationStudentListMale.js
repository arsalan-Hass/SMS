var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var OldState = 0;
var _CurrentStatus = '';
$(document).ready(function () {
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    $("#_GenderType").kendoDropDownList({
        filter: "contains",
    });
    $("#_ReceiverPerson").kendoDropDownList({
        filter: "contains",
    });
    LoadItems(OldState);
   
})

function LoadItems(State, _GenderType) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllEducationStudentInfos',
                data: {
                    GenderType: '1'
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListStudentInfo .k-grid-content table tr').length == 0)
                        $('#DivListStudentInfo .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListStudentInfo").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#StudentInfoListTemplate").html()),

        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
        },
        filterable: {
            mode: "row"
        },
        pageable: {
            messages: {
                empty: ""
            }
        },

        columns: [

           {
                field: "EducationStdCode",
               title: SystemCode,
               width: 80,
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "StdCode",
               title: JamiaCode,
               width: 80,
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "Name",
               title: Name,
               width: 80,
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "FatherName",
               title: Father2,
               width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "StdCurrentStatus",
               title: CurrentStatus,
               width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "StdLevelWiseCurrentClass",
               title: Rank,
               width: 80,
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
           },
           {
               field: "Class",
               title: Class,
               width: 80,
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                       operator: "contains",
                       template: function (e) {
                           e.element.addClass("k-textbox")
                       }
                   }
               }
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
function DateTimeFilter(control) {
    $(control).kendoDateTimePicker({
        format: "MM/dd/yyyy",
    });
}
function StudentInfoClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');        
        window.open("/EducationInfo/EducationStudentAddEditforMale?id=" + ItemId, '_blank');
    }
}
function ConfirmDeleteEducationStudentInfo(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertStudentInfoDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertStudentInfoDelete').find('#btnYes').attr("onclick", "EducationStudentInfoDelete(" + ItemId + ")")
        $('#CustomAlertStudentInfoDelete').modal('show');
    }
}
function EducationStudentInfoDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteEducationStudentInfo',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListStudentInfo").data('kendoGrid').dataSource.read()
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}
function ActionButtons(actions) {
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.StudentInfoId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertStudentInfoDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertStudentInfoDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertStudentInfoDelete').modal('show');

            $('#CustomAlertStudentInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertStudentInfoDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertStudentInfoDelete').modal('show');

            $('#CustomAlertStudentInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertStudentInfoDelete').modal('show');
        $('#CustomAlertStudentInfoDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomStudentInfoAlert').modal('show');
        $('#CustomStudentInfoAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', "$('#CustomStudentInfoAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.StudentInfoId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'StudentInfoAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomStudentInfoAlert').modal('show');
                        if (actions = 'Delete') {
                            $('#CustomStudentInfoAlert').find('#divAlertMessage').html(StudentInfoDeleteMsg);
                        }
                        $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomStudentInfoAlert').modal('show');
                        $('#CustomStudentInfoAlert').find('#divAlertMessage').html(data);
                        HidePreLoader();
                    }
                },
                error: function (xhr, status, error) {
                    HidePreLoader();
                    var err = eval("(" + xhr.responseText + ")");
                    console.log(err.message);
                }
            });
        }
    } else {
        HidePreLoader();

        $('#CustomStudentInfoAlert').modal('show');
        $('#CustomStudentInfoAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomStudentInfoAlert').modal('hide');
    //LoadItems();
    $("#DivListStudentInfo").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetStudentInfoInfo',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomStudentInfoAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomStudentInfoAlert').modal('show');
                } else {
                    $('#CustomStudentInfoAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomStudentInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomStudentInfoAlert').modal('show');
                }
            } else {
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
function GetGenderTypesList(obj) {
    var GenderType = $("#_GenderType").val();
    LoadItems(OldState, GenderType)
}
function OpenMaleFemaleForm_onclick(e) {
    window.open("/EducationInfo/EducationStudentAddEditforMale");
}


function focusOnValidation() {
    if ($(".input-validation-error").length > 0) {
        $('html, body').animate({
            scrollTop: $(".input-validation-error:first").offset().top - 70
        }, 1000);
        $('.input-validation-error:first').focus();
    }
}