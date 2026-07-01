var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var OldState = 0;
var _InstitutionNameCode = '';
$(document).ready(function () {
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    $("#_GenderType").kendoDropDownList({
        filter: "contains",
    });
    $("#_InstitutionName").kendoDropDownList({
        filter: "contains",
    });
    LoadItems(OldState);
    $('#frmAttendanceRecordInfoDocImport').on('submit', function (e) {
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                ShowPreLoader();
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;
                        var dat = JSON.parse(res);
                        if (dat.resultID == 1) {
                            HidePreLoader();
                            $('#ItemImport').modal('hide');
                            $('#CustomStudentInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomStudentInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomStudentInfoAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomStudentInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomStudentInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomStudentInfoAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})
function SaveAttendanceRecordInfoDoc() {
    $("#frmAttendanceRecordInfoDocImport").submit();
}
function LoadItems(State, _GenderType) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAttendanceMasterRecordInfo',               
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
                    Dob: { type: "date" },
                    AttendanceDate: { type: "date" }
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
                field: "Status",
                title: Status,
                width: 60,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operators: {
                            string: {
                                contains: "Contains",
                                eq: "Is equal to",
                                special: "Contains special characters",
                            }
                        },
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            },

           {
               field: "JamiaCode",
               title: Code,
               width: 70,     
               filterable: {
                       cell: {
                           delay: 10,
                           showOperators: false,
                           operator: "contains",
                           template: function (e) {
                               e.element.addClass("k-textbox")
                       },
                           
                   }
               }
            },

           {
               field: "Name",
               title: Name,
               width: 90,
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
               field: "DepartmentName",
               title: DeptTitle,
               width: 110,
               headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
               field: "AttendanceDateTime",
               title: Dates,
               width: 110,
               template: "#= kendo.toString(AttendanceDateTime,'dd/MM/yyyy') #",
               filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                    },
                   template: function (args) {
                       args.element.kendoDatePicker({
                           format: "dd/MM/yyyy"
                       });
                   },
                    operators: {
                        string: {
                            eq: "Equal to",

                        }
                    }
                }
            },

           {
                field: "AttendanceDate",
                title: Dates,
                width: 110,
                template: "#= kendo.toString(AttendanceDateTime,'MM/dd/yyyy') #",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                    },
                    template: function (args) {
                        args.element.kendoDatePicker({
                            format: "MM/dd/yyyy"
                        });
                    },
                    operators: {
                        string: {
                            eq: "Equal to",

                        }
                    }
                }
            },

           {
               field: "LocationID",
               title: JamiaLocation,
               width: 60,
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
                field: "IDNumber",
                title: IdentityCardNumber,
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
                field: "WorkCode",
                title: WorkersCode,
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
                field: "VerifyCode",
                title: Verifier,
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
               field: "CardNo",
               title: CardNo,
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
               width: 130,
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
        window.location.href = "/AttendanceRecord/AttendanceRecordAddEdit?id=" + ItemId
        
    }
}
function ConfirmDeleteRegistrationInfo(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertStudentInfoDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertStudentInfoDelete').find('#btnYes').attr("onclick", "RegistrationInfoDelete(" + ItemId + ")")
        $('#CustomAlertStudentInfoDelete').modal('show');
    }
}
function RegistrationInfoDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteRegistrationInfos',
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
    window.open("/RegistrationFormInfo/RegistrationAddEdit");
}

function FindAttendanceRecordInfoImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveAttendanceRecordInfoDoc();');
    $('#ItemImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}
function SaveRegistrationInfoImportDocument() {
    $('#frmImport').submit();
}
function FileCheck() {
    $("input:file").change(function () {
        var fileName = $(this).val();
        if (fileName.length > 0) {
            var fileExtension = ['xls', 'xlsx'];
            if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                $("#IncorrectionExtension").css('display', 'inherit');
                $('#ImportConfirm').attr('disabled', 'true');
            }
            else {
                $("#IncorrectionExtension").css('display', 'none');
                $('#ImportConfirm').removeAttr('disabled');
            }
        }
    });
}
function btn_SampleDownload() {
    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "ImportTemplate",
        beforeSend: function () {
            ShowPreLoader()
            //$('#ImportModal').find('#TemplateDownloadButton').prop('onclick', '')
            //$('#ImportModal').find('#TemplateDownloadButton').attr('data-dl', true)
        },
        success: function (data) {
            HidePreLoader();

            var blob = new Blob([data], { type: 'application/vnd.ms-excel' });
            saveAs(blob, "RegistrationInfoImportTemplate.xls");
        },
        complete: HidePreLoader(),
        error: function (xhr, textStatus, errorThrown) {
            HidePreLoader();
        }
    });
}
function TemplateDownloadRebind() {
    if ($('#TemplateDownloadButton').attr('data-dl') == "true" || $('#TemplateDownloadButton').attr('data-dl') == true) {
        $('#ImportModal').find('#TemplateDownloadButton').bind('click', function () { btn_SampleDownload() })
        $('#ImportModal').find('#TemplateDownloadButton').attr('data-dl', false)
    }
}
function ResetImportModal() {
    $('#ImportFileUpload').val('')
    $("#IncorrectionExtension").css('display', 'none');
    $('#ImportConfirm').attr('disabled', 'true');
}
function btnRegInfosDocExport_onclick() {
    $("#RegistrationInfoExport").modal("show");

    if (Selection.length == 0) {
        $('#exportall').prop('checked', true)
        $("#ExOnly").hide();
    }
    else {
        $("#ExOnly").show();
        $('#exportall').prop('checked', false)
        $('#exportonly').prop('checked', true)
        
    }

    $('#RegistrationInfoExport').find('#btnYes').attr('onclick', 'btnRegInFoDocExport_Callback();');

}

function btnRegInFoDocExport_Callback() {
    if (validateData()) {
    _InstitutionNameCode = $('#_InstitutionName').val();
    var urlExport = "";
    var urlExportAll = "";
    //var value = $(".PromoCodeType").val();

    ShowPreLoader();

    var date_ = new Date();

    var _month = date_.getMonth() + 1;
    var _day = date_.getDate();
    var _year = date_.getFullYear();
    var _FileDate = +_month + '_' + _day + '_' + _year;


    var newpar = "";
    var ExcelName = "";
    ExcelName += "RegistrationInfo_Documents_"

    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "RegistrationInfoDocExport",
        data: {
            InstitutionNameCode: _InstitutionNameCode
        },
        success: function (data) {

            HidePreLoader();

            var blob = new Blob([data], { type: 'application/vnd.ms-excel' });
            saveAs(blob, ExcelName + _FileDate + ".xls");
        },
        error: function (xhr, textStatus, errorThrown) {
            HidePreLoader();

        }
    });
    }
}
function focusOnValidation() {
    if ($(".input-validation-error").length > 0) {
        $('html, body').animate({
            scrollTop: $(".input-validation-error:first").offset().top - 70
        }, 1000);
        $('.input-validation-error:first').focus();
    }
}