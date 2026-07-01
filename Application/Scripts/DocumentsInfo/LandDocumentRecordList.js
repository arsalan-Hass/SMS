var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }

    LoadLandDocumentRecordLists(OldState);
    var grid = $("#DivListLandDocumentRecordLists").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
   
})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}

function LoadLandDocumentRecordLists(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetALLLandDocumentRecord',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListLandDocumentRecordLists .k-grid-content table tr').length == 0)
                        $('#DivListLandDocumentRecordLists .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    LandDocumentRecordDocumentsDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListLandDocumentRecordLists").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: true,
        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },
        detailTemplate: kendo.template($("#LandDocumentRecordListTemplate").html()),
        detailInit: LandDocumentDetailInit,
        detailExpand: function (e) {
            lastRowIndex = $(e.masterRow).index(".k-master-row");
            localStorage.setItem('ExpendRow', lastRowIndex)
        },
        dataBound: function () {
            //this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                //If expand Row exists then it will expanded
                this.expandRow(row);

            }
            else {

                //None of the Parent Grid row is expanded then,default First row is expanded
                this.expandRow(this.tbody.find("tr.k-master-row").first());


            }

        },

        columns: [
            {
                field: "LandDocumentRecordID",
            },

            {
                field: "LandDocumentRecordCode",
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
                field: "LandDocumentRecordFileNo",
                title: FileNo,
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
                field: "LandDocumentRecordLegalStatus",
                title: LegalStatus,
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
                field: "LandDocumentRecordType",
                title: Type,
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
                field: "LandDocumentRecordNature",
                title: Nature,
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
                field: "LandDocumentRecordDocumentsDate",
                title: DocumentsDate,
                width: 70,
                template: "#= kendo.toString(LandDocumentRecordDocumentsDate,'MM/dd/yyyy') #",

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
                width: "90Px",
                template: function (e) {
                    rowHtml = "";
                    rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='LandDocumentRecordListListClickEventEdit(this)'><img src='../../Images/edit-icon.svg'></span>"
                    rowHtml += "<span class='messageicon newmsgicon bg-red' title='" + Delete + "'  onclick='ConfirmDeleteLandDocumentRecordList(this)'><img src='../../Images/close.svg'></span>"
                    return rowHtml;
                }

            },
        ],
    });
}

function LandDocumentDetailInit(e) {
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'LandDocumentRecordItemDeatilByMasterId',
                data: function () {
                    return {
                        Id: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();                    
                    if ($('#PurchaseMastergrid .k-grid-content table tr').length == 0)
                        $('#PurchaseMastergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');

                },
                cache: false
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    detailRow.find(".IssuanceItemgrid").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#LandDocumentRecordItemDetailListTemplate").html()),
        dataBound: function () {
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");

                this.expandRow(row);
                //$(".IssuanceItemgrid").find('tr[data-ReqStatus="Issued"]').find('td').last().hide();

            }
            else {
                //$(".IssuanceItemgrid").find('tr[data-ReqStatus="Issued"]').find('td').last().hide();

            }
        },
        resizable: true,
        columns: [
            {
                field: "LandDocumentRecordItemName",
                title: ItemName,
                width: 350
            },
            {
                field: "LandDocumentRecordItemDetail",
                title: Detail
            },
            {
                field: "FileName",
                title: WhereSafe
            },

        ],

    });
}

function LandDocumentRecordListListClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var LandDocumentRecordListID = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        window.open("/DocumentsInfo/LandDocumentRecordAddEdit?id=" + LandDocumentRecordListID, '_blank')
    }
}

function ConfirmDeleteLandDocumentRecordList(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var LandDocumentRecordListID = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        $('#CustomAlertLandDocumentRecordListDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertLandDocumentRecordListDelete').find('#btnYes').attr("onclick", "LandDocumentRecordListDelete(" + LandDocumentRecordListID + ")")
        $('#CustomAlertLandDocumentRecordListDelete').modal('show');
    }
}

function LandDocumentRecordListDelete(id) {
    // var LandDocumentRecordListID = $(e).attr('data-LandDocumentRecordListID');
    $.ajax({
        type: "POST",
        url: 'DeleteLandDocumentRecord',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListLandDocumentRecordLists").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.clsLandDocumentRecordListID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertLandDocumentRecordListDelete').find('#divAlertMessage').html(ConfirmStatusMsg);

            $('#CustomAlertLandDocumentRecordListDelete').modal('show');

            $('#CustomAlertLandDocumentRecordListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertLandDocumentRecordListDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertLandDocumentRecordListDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertLandDocumentRecordListDelete').modal('show');

            $('#CustomAlertLandDocumentRecordListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomLandDocumentRecordListAlert').modal('show');
        $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomLandDocumentRecordListAlert').modal('show');
        $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomLandDocumentRecordListAlert').find('#btnOk').attr('onclick', "$('#CustomLandDocumentRecordListAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsLandDocumentRecordListID').val() })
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
                        $('#CustomLandDocumentRecordListAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html(POSCardIssuanceListStatusMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomLandDocumentRecordListAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomLandDocumentRecordListAlert').modal('show');
                        $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html(data);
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

        $('#CustomLandDocumentRecordListAlert').modal('show');
        $('#CustomLandDocumentRecordListAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }
}

function btnStatus_complete_callback() {
    $('#CustomLandDocumentRecordListAlert').modal('hide');
    // LoadPOSCardIssuanceLists();
    $("#DivListLandDocumentRecordLists").data('kendoGrid').dataSource.read();
};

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