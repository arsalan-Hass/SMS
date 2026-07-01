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
    $('#frmregistrationInfoDocImport').on('submit', function (e) {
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
                            $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomAdmissionInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomAdmissionInfoAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomAdmissionInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomAdmissionInfoAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})
function SaveRegistrationInfoDoc() {
    $("#frmregistrationInfoDocImport").submit();
}
function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAdmissionInfos',                
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListAdmissionInfo .k-grid-content table tr').length == 0)
                        $('#DivListAdmissionInfo .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListAdmissionInfo").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#AdmissionInfoListTemplate").html()),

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
               field: "SerialNo",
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
               field: "RegistrationCode",
               title: RegistrationNumbers,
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
               width: 90,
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
               field: "Mobile",
               title: Mobile,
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
               field: "CurrentAddress",
               title: Address,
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
                field: "InstitutionAffiliateNumber",
                title: AffiliateNumber,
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
                field: "ExamStatus",
                title: ExamStatus,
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
                field: "FeeType",
                title: FeeType,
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
               field: "FeeAmount",
               title: FeeAmount,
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
                field: "RollNumber",
                title: Role,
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
               title: Action,
               width: 110,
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
        window.open("/AdmissionFormInfo/AdmissionAddEdit?id=" + ItemId, '_blank');
        
    }
}
function ConfirmDeleteAdmissionInfo(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertAdmissionInfoDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertAdmissionInfoDelete').find('#btnYes').attr("onclick", "AdmissionInfoDelete(" + ItemId + ")")
        $('#CustomAlertAdmissionInfoDelete').modal('show');
    }
}
function AdmissionInfoDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteAdmissionInfos',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListAdmissionInfo").data('kendoGrid').dataSource.read()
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
            $('#CustomAlertAdmissionInfoDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertAdmissionInfoDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertAdmissionInfoDelete').modal('show');

            $('#CustomAlertAdmissionInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertAdmissionInfoDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertAdmissionInfoDelete').modal('show');

            $('#CustomAlertAdmissionInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertAdmissionInfoDelete').modal('show');
        $('#CustomAlertAdmissionInfoDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomAdmissionInfoAlert').modal('show');
        $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomAdmissionInfoAlert').find('#btnOk').attr('onclick', "$('#CustomAdmissionInfoAlert').modal('hide')");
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
                        $('#CustomAdmissionInfoAlert').modal('show');
                        if (actions = 'Delete') {
                            $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(StudentInfoDeleteMsg);
                        }
                        $('#CustomAdmissionInfoAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomAdmissionInfoAlert').modal('show');
                        $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(data);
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

        $('#CustomAdmissionInfoAlert').modal('show');
        $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomAdmissionInfoAlert').modal('hide');
    //LoadItems();
    $("#DivListAdmissionInfo").data('kendoGrid').dataSource.read()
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
                    $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomAdmissionInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomAdmissionInfoAlert').modal('show');
                } else {
                    $('#CustomAdmissionInfoAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomAdmissionInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomAdmissionInfoAlert').modal('show');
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
function OpenAdmissionFormAdd_onclick(e) {
    window.open("/AdmissionFormInfo/AdmissionAddEdit");
}

function FindStudentInfoImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveRegistrationInfoDoc();');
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
function btnAdmissionInfosDocExport_onclick() {
    $("#AdmissionInfoExport").modal("show");

    if (Selection.length == 0) {
        $('#exportall').prop('checked', true)
        $("#ExOnly").hide();
    }
    else {
        $("#ExOnly").show();
        $('#exportall').prop('checked', false)
        $('#exportonly').prop('checked', true)
        
    }

    $('#AdmissionInfoExport').find('#btnYes').attr('onclick', 'btnAdmissionInFoDocExport_Callback();');

}

function btnAdmissionInFoDocExport_Callback() {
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
        ExcelName += "AdmissionInfo_Documents_"

    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "AdmissionInfoDocExport",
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