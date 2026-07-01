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
    $('#frmWorkersInfoDocImport').on('submit', function (e) {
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
                            $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomWorkersInfoAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomWorkersInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomWorkersInfoAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})

function SaveWorkersInfoDoc() {
    $("#frmWorkersInfoDocImport").submit();
}

function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllWorkers',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListWorkersInfo .k-grid-content table tr').length == 0)
                        $('#DivListWorkersInfo .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListWorkersInfo").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#WorkersInfoListTemplate").html()),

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
                field: "WorkerCode",
                title: WorkerCode,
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
                field: "JamiaCode",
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
                 field: "WorkerName",
                 title: WorkerName,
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
                field: "WorkerFatherName",
                title: FatherName,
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
                 field: "WorkerMobileNo",
                 title: WorkerMobileNo,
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
                field: "ac",
                title: DepartName,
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
function WorkersInfoClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/WorkersInfo/AddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}

function ConfirmDeleteWorkersInfo(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertWorkersInfoDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertWorkersInfoDelete').find('#btnYes').attr("onclick", "WorkersInfoDelete(" + ItemId + ")")
        $('#CustomAlertWorkersInfoDelete').modal('show');
    }
}
function WorkersInfoDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteWorkersInfo',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListWorkersInfo").data('kendoGrid').dataSource.read()
                //LoadItems();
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
            array.push({ ID: $(row).find('.WorkersInfoId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertWorkersInfoDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertWorkersInfoDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertWorkersInfoDelete').modal('show');

            $('#CustomAlertWorkersInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertWorkersInfoDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertWorkersInfoDelete').modal('show');

            $('#CustomAlertWorkersInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertWorkersInfoDelete').modal('show');
        $('#CustomAlertWorkersInfoDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomWorkersInfoAlert').modal('show');
        $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', "$('#CustomWorkersInfoAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.WorkersInfoId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'WorkersInfoAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomWorkersInfoAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(WorkersInfoDeleteMsg);
                        }
                        $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomWorkersInfoAlert').modal('show');
                        $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(data);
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

        $('#CustomWorkersInfoAlert').modal('show');
        $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomWorkersInfoAlert').modal('hide');
    //LoadItems();
    $("#DivListWorkersInfo").data('kendoGrid').dataSource.read()
};

function FindWorkersInfoImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveWorkersInfoDoc();');
    $('#ItemImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}

function SaveWorkersInfoImportDocument() {
    $('#frmImport').submit();
}

function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetWorkersInfo',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomWorkersInfoAlert').modal('show');
                } else {
                    $('#CustomWorkersInfoAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomWorkersInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomWorkersInfoAlert').modal('show');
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
            saveAs(blob, "WorkersInfoImportTemplate.xls");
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