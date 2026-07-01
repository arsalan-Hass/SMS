var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadItems(OldState);
    $('#frmDepartmentDocImport').on('submit', function (e) {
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
                            $('#ItemImport').modal('hide');
                            $('#CustomDepartmentAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomDepartmentAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomDepartmentAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomDepartmentAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomDepartmentAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomDepartmentAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})

function SaveDepartmentDoc() {
    $("#frmDepartmentDocImport").submit();
}

function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllDepartments',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListDepartments .k-grid-content table tr').length == 0)
                        $('#DivListDepartments .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListDepartments").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#DepartmentListTemplate").html()),
        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)
        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)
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
            //{
            //    title: Select,
            //    width: 80,
            //    headerAttributes: {
            //        "class": "table-header-cell",
            //        "style": "text-align: center; font-size: 14px"
            //    }

            //},
            {
                field: "DepartmentCode",
                title: Departmentcode,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },
            {
                field: "Title",
                title: unitName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },

            {
                field: "ResponseName",
                title: ResponseName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },

            {
                field: "UserLoginID",
                title: itemCreatedby,
                width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    }
                }
            },
            {
                field: "CreatedDate",
                title: itemCreateddate,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    },
                    operators: {
                        string: {
                            eq: "Equal to",
                        }
                    }
                }
            },
            {
                title: Action,
                width: 90,
                headerAttributes: {
                    "class": "table-header-cell",
                    "style": "text-align: center; font-size: 14px"
                }
            }
        ],
    });
}

function DepartClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Department/AddEdit?id=" + ItemId, '_blank');
    }
}

function ConfirmDeleteDepart(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertDepartmentDelete').find('#btnYes').attr("onclick", "DepartDelete(" + ItemId + ")")
        $('#CustomAlertDepartmentDelete').modal('show');
    }
}
function DepartDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteDepartment',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListDepartments").data('kendoGrid').dataSource.read()
                //LoadItems();
            }
            else {
                $('#CustomDepartmentAlert').find('#divAlertMessage').html(AlreadyMsg);
                $('#CustomDepartmentAlert').modal('show');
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
            array.push({ ID: $(row).find('.clsDepartmentId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertDepartmentDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertDepartmentDelete').modal('show');

            $('#CustomAlertSupplierDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertDepartmentDelete').find('#btnYes').html('Yes');
            $('#CustomAlertDepartmentDelete').modal('show');

            $('#CustomAlertDepartmentDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', "$('#CustomDepartmentAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsDepartmentId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'DepartmentAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomDepartmentAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomDepartmentAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomDepartmentAlert').modal('show');
                        $('#CustomDepartmentAlert').find('#divAlertMessage').html(data);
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

        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomDepartmentAlert').modal('hide');
    $("#DivListItems").data('kendoGrid').dataSource.read();
    //LoadItems();
};

function FindDepartmentImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveDepartmentDoc();');
    $('#ItemImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}

function SaveDepartmentImportDocument() {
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
            saveAs(blob, "DepartmentImportTemplate.xls");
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

function btnDepartmentDocExport_onclick() {
    $("#ItemExport").modal("show");

    if (Selection.length == 0) {
        $('#exportall').prop('checked', true)
        $("#ExOnly").hide();
    }
    else {
        $("#ExOnly").show();
        $('#exportall').prop('checked', false)
        $('#exportonly').prop('checked', true)
    }

    $('#ItemExport').find('#btnYes').attr('onclick', 'btnDepartmentDocExport_Callback();');
}

function btnDepartmentDocExport_Callback() {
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
    ExcelName += "Department_Documents_"

    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "DepartmentDocExport",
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