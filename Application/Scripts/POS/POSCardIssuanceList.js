var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }

    LoadPOSCardIssuanceLists(OldState);

    $('#frmPOSCardIssuanceListDocImport').on('submit', function (e) {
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
                            $('#POSCardIssuanceListImport').modal('hide');
                            $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomPOSCardIssuanceListAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomPOSCardIssuanceListAlert').modal('show');
                        }
                        else {
                            $('#POSCardIssuanceListImport').modal('hide');
                            $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomPOSCardIssuanceListAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomPOSCardIssuanceListAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})

function SavePOSCardIssuanceListDoc() {
    $("#frmPOSCardIssuanceListDocImport").submit();
}

function LoadPOSCardIssuanceLists(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: 'GET',
                url: 'GetAllPOSCardIssuance',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListPOSCardIssuanceLists .k-grid-content table tr').length == 0)
                        $('#DivListPOSCardIssuanceLists .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of POSCardIssuanceLists
            },
            model: {
                fields: {
                    CardExpiryDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListPOSCardIssuanceLists").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,

        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#POSCardIssuanceListTemplate").html()),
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
                width: 65,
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
                field: "CardIssuancePOSCode",
                title: CardIssuancePOSCode,
                width: 70,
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
                field: "CardNumber",
                title: CardNo,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "BankAccNo",
                title: BankAccountNumber,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "UserName",
                title: UserName,
                width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "UserCode",
                title: UserCode,
                width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "CreatedAt",
                title: POSCardIssuanceListCreateddate,
                width: 70,
                template: "#= kendo.toString(Dob,'MM/dd/yyyy') #",

                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        template: function (args) {
                            args.element.kendoDatePicker({
                                format: "MM/dd/yyyy"
                            });
                        }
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
                field: "CardExpiryDate",
                title: POSCardIssuanceListExpirydate,
                width: 70,
                template: "#= kendo.toString(Dob,'MM/dd/yyyy') #",

                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        template: function (args) {
                            args.element.kendoDatePicker({
                                format: "MM/dd/yyyy"
                            });
                        }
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
                width: 100,
                headerAttributes: {
                    "class": "table-header-cell",
                    "style": "text-align: center"
                }
            }
        ],
    });
}

function POSCardIssuanceListClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var POSCardIssuanceListId = $(e).attr('data-POSCardIssuanceListId');
        window.open("/POS/POSCardIssuanceAddEdit?id=" + POSCardIssuanceListId, '_blank')
    }
}

function POSCardIssuanceListClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var POSCardIssuanceListId = $(e).attr('data-POSCardIssuanceListId');
        window.open("/POS/POSCardIssuanceAddEdit?id=" + POSCardIssuanceListId + "&&type=Edit", '_blank')
    }
}

function ConfirmDeletePOSCardIssuanceList(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var POSCardIssuanceListId = $(e).attr('data-POSCardIssuanceListId');
        $('#CustomAlertPOSCardIssuanceListDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertPOSCardIssuanceListDelete').find('#btnYes').attr("onclick", "POSCardIssuanceListDelete(" + POSCardIssuanceListId + ")")
        $('#CustomAlertPOSCardIssuanceListDelete').modal('show');
    }
}
function POSCardIssuanceListDelete(id) {
    // var POSCardIssuanceListId = $(e).attr('data-POSCardIssuanceListId');
    $.ajax({
        type: "POST",
        url: 'DeletePOSCardIssuance',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListPOSCardIssuanceLists").data('kendoGrid').dataSource.read()
                ///LoadPOSCardIssuanceLists();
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
            array.push({ ID: $(row).find('.clsPOSCardIssuanceListID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertPOSCardIssuanceListDelete').find('#divAlertMessage').html(ConfirmStatusMsg);

            $('#CustomAlertPOSCardIssuanceListDelete').modal('show');

            $('#CustomAlertPOSCardIssuanceListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertPOSCardIssuanceListDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertPOSCardIssuanceListDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertPOSCardIssuanceListDelete').modal('show');

            $('#CustomAlertPOSCardIssuanceListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomPOSCardIssuanceListAlert').modal('show');
        $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomPOSCardIssuanceListAlert').modal('show');
        $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomPOSCardIssuanceListAlert').find('#btnOk').attr('onclick', "$('#CustomPOSCardIssuanceListAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsPOSCardIssuanceListID').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'POSCardIssuancesStatus',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomPOSCardIssuanceListAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(POSCardIssuanceListStatusMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomPOSCardIssuanceListAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomPOSCardIssuanceListAlert').modal('show');
                        $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(data);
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

        $('#CustomPOSCardIssuanceListAlert').modal('show');
        $('#CustomPOSCardIssuanceListAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }
}
function btnStatus_complete_callback() {
    $('#CustomPOSCardIssuanceListAlert').modal('hide');
    // LoadPOSCardIssuanceLists();
    $("#DivListPOSCardIssuanceLists").data('kendoGrid').dataSource.read();
};

function FindPOSCardIssuanceListImportDoc(obj) {
    $('#POSCardIssuanceListImport').find('#ImportConfirm').attr('onclick', 'SavePOSCardIssuanceListDoc();');
    $('#POSCardIssuanceListImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}

function SavePOSCardIssuanceListImportDocument() {
    //$('#frmImport').submit();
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
            saveAs(blob, "POSCardIssuanceListImportTemplate.xls");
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

function btnPOSCardIssuanceListDocExport_onclick() {
    $("#POSCardIssuanceListExport").modal("show");

    if (Selection.length == 0) {
        $('#exportall').prop('checked', true)
        $("#ExOnly").hide();
    }
    else {
        $("#ExOnly").show();
        $('#exportall').prop('checked', false)
        $('#exportonly').prop('checked', true)
    }

    $('#POSCardIssuanceListExport').find('#btnYes').attr('onclick', 'btnPOSCardIssuanceListDocExport_Callback();');
}

function btnPOSCardIssuanceListDocExport_Callback() {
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
    ExcelName += "POSCardIssuanceList_Documents_"

    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "POSCardIssuanceListDocExport",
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