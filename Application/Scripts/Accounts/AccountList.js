var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadItems(OldState);
    $('#frmAccountDocImport').on('submit', function (e) {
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
                            $('#CustomAccountAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomAccountAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomAccountAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomAccountAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomAccountAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomAccountAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
    $("#AccountStatus2").kendoDropDownList({
        filter: "contains",
    });
})
function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllAccounts',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListAccount .k-grid-content table tr').length == 0)
                        $('#DivListAccount .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    CreatedAt: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListAccount").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#AccountListTemplate").html()),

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
                field: "AccountStatus",
                title: AccountStatus,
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
            field: "AccountCode",
            title: AccountCode,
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
            field: "AccountNumber",
            title: AccountNumber,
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
            field: "AccountTitle",
            title: AccountTitle,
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
            field: "AccountTypeName",
            title: AccountTypeName,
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
            field: "FieldCode",
            title: FieldCode_,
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
            field: "Nic",
            title: NIC_,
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
        //{
        //    field: "AccountStatus",
        //    title: AccountStatus_,
        //    width: 80,
        //    filterable: {
        //        cell: {
        //            delay: 10,
        //            showOperators: false,
        //            operator: "contains",
        //            template: function (e) {
        //                e.element.addClass("k-textbox")
        //            }
        //        }
        //    }
        //},
        {
            field: "Balance",
            title: Balance_,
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
        //{
        //    field: "CurrencyName",
        //    title: CurrencyName_,
        //    width: 80,
        //    hidden: true,
        //    filterable: {
        //        cell: {
        //            delay: 10,
        //            showOperators: false,
        //            operator: "contains",
        //            template: function (e) {
        //                e.element.addClass("k-textbox")
        //            }
        //        }
        //    }
        //},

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
function AccountClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/AccountAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}
function ConfirmDeleteAccount(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertAccountDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertAccountDelete').find('#btnYes').attr("onclick", "AccountDelete(" + ItemId + ")")
        $('#CustomAlertAccountDelete').modal('show');
    }
}
function AccountDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteAccount',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListAccount").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.AccountId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertAccountDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertAccountDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertAccountDelete').modal('show');

            $('#CustomAlertAccountDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertAccountDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertAccountDelete').modal('show');

            $('#CustomAlertAccountDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertAccountDelete').modal('show');
        $('#CustomAlertAccountDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomAccountAlert').modal('show');
        $('#CustomAccountAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomAccountAlert').find('#btnOk').attr('onclick', "$('#CustomAccountAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.AccountId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'AccountAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomAccountAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomAccountAlert').find('#divAlertMessage').html(AccountDeleteMsg);
                        }
                        $('#CustomAccountAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomAccountAlert').modal('show');
                        $('#CustomAccountAlert').find('#divAlertMessage').html(data);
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

        $('#CustomAccountAlert').modal('show');
        $('#CustomAccountAlert').find('#divAlertMessage').html(Atleastone);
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

function SaveAccountDoc() {
    $("#frmAccountDocImport").submit();
}

function FindAccountImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveAccountDoc();');
    $('#ItemImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}
function SaveAccountImportDocument() {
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
            saveAs(blob, "AccountImportTemplate.xls");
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

function AccountClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/AccountAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}

function AccountClickEventClosed(e) {
    var AccountNumber = $(e).parent().parent().parent().children()[2].innerText
    var AccountBalance = $(e).parent().parent().parent().children()[7].innerText
    $('#CustomAccountClosed').find('#AccountNumber').html(AccountNumber);
    $('#CustomAccountClosed').find('#AccountBalance').html(AccountBalance);
    // $('#CustomAccountClosed').find('#AccountBalance').html("");

    $("#Remarks").val("");
    $('#CustomAccountClosed').find('#btnOk').attr('onclick', 'SaveAccountClosing("' + AccountNumber + '");');
    $('#CustomAccountClosed').modal('show');
}

function SaveAccountClosing(AccountNumber) {
    if (validateData()) {
        var Reason = $("#Remarks").val();
        $.ajax({
            type: "POST",
            url: 'AccountClosing',
            data: { AccountNumber: AccountNumber, Reason: Reason },     //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data == true) {
                    $('#CustomAccountClosed').modal('hide');
                    $('#CustomAccountAlert').find('#divAlertMessage').html('Successfully');
                    $('#CustomAccountAlert').modal('show');
                    $('#CustomAccountAlert').find('#btnOk').attr("onclick", " reloadGrid()")
                    //$('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(data.Msg);
                    //$('#CustomChequeBookIssueAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    //$('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }

                else {
                    $('#CustomAccountClosed').modal('hide');
                    $('#CustomAccountAlert').find('#divAlertMessage').html('Please Try Again Later');
                    $('#CustomAccountAlert').modal('show');
                    $('#CustomAccountAlert').find('#btnOk').attr("onclick", " reloadGrid()")
                    HidePreLoader();

                    //  ShowAlert('Please Try Again Later');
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
function reloadGrid() {
    $('#CustomAccountAlert').modal('hide');
    $("#DivListAccount").data('kendoGrid').dataSource.read();
}
function AccountClickEventActivation(e) {
    var AccountNumber = $(e).parent().parent().parent().children()[2].innerText
    var AccountTitle = $(e).parent().parent().parent().children()[3].innerText
    var AccountBalance = $(e).parent().parent().parent().children()[7].innerText
    var CurrencyName = $(e).parent().parent().parent().children()[8].innerText

    $('#CustomAccountActivation').find('#AccountNumber').html(AccountNumber);
    $('#CustomAccountActivation').find('#AccountTitle').html(AccountTitle);
    $('#CustomAccountActivation').find('#AccountBalance').html(AccountBalance);
    $('#CustomAccountActivation').find('#CurrencyName').html(CurrencyName);
    //$('#CustomAccountActivation').find('#AccountStatustwo').value(0);

    // $('#CustomAccountClosed').find('#AccountBalance').html("");

    $("#Remarks2").val("");

    //$('#AccountStatustwo').kendoDropDownList({
    //    select: function (e) {
    //        var index = e.item.index();
    //    }
    //});
    var dropdownlist = $('#AccountStatustwo').kendoDropDownList({
        dataTextField: "text",
        dataValueField: "value",
    });

    dropdownlist.select(0);
    $('#CustomAccountActivation').find('#btnOk').attr('onclick', 'SaveAccountActivation("' + AccountNumber + '");');
    $('#CustomAccountActivation').modal('show');
}
function SaveAccountActivation(AccountNumber) {
    if (validateData()) {
        var Reason = $("#Remarks2").val();
        var AccountStatus = $("#AccountStatustwo").val();
        $.ajax({
            type: "POST",
            url: 'AccountActivation',
            data: { AccountNumber: AccountNumber, Reason: Reason, AccountStatus: AccountStatus },     //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data == true) {
                    $('#CustomAccountActivation').modal('hide');
                    $('#CustomAccountAlert').find('#divAlertMessage').html('Successfully');
                    $('#CustomAccountAlert').modal('show');
                    $('#CustomAccountAlert').find('#btnOk').attr("onclick", "reloadGrid()")
                }
                else {
                    $('#CustomAccountActivation').modal('hide');
                    $('#CustomAccountAlert').find('#divAlertMessage').html('Please Try Again Later');
                    $('#CustomAccountAlert').modal('show');
                    $('#CustomAccountAlert').find('#btnOk').attr("onclick", "reloadGrid()")
                    HidePreLoader();

                    //  ShowAlert('Please Try Again Later');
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