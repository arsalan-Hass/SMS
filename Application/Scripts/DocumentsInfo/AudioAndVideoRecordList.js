var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }

    LoadAudioAndVideoRecordLists(OldState);
    var grid = $("#DivListAudioAndVideoRecordLists").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
   
})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}

function LoadAudioAndVideoRecordLists(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetALLAudioAndVideoRecord',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListAudioAndVideoRecordLists .k-grid-content table tr').length == 0)
                        $('#DivListAudioAndVideoRecordLists .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    AudioAndVideoRecordLessonDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListAudioAndVideoRecordLists").kendoGrid({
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
        detailTemplate: kendo.template($("#AudioAndVideoRecordListTemplate").html()),
        detailInit: AudioAndVideoRecordDetailInit,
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
                field: "AudioAndVideoRecordID",
            },

            {
                field: "AudioAndVideoRecordSystemCode",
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
                field: "AudioAndVideoRecordCode",
                title: Code,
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
                field: "AudioAndVideoRecordLessonNo",
                title: LessonNo,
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
                field: "AudioAndVideoRecordRelevance",
                title: Relevance,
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
                field: "AudioAndVideoRecordTopic",
                title: Topic,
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
                field: "AudioAndVideoRecordType",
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
                field: "AudioAndVideoRecordLessonDate",
                title: LessonDate,
                width: 70,
                template: "#= kendo.toString(AudioAndVideoRecordLessonDate,'MM/dd/yyyy') #",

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
                    rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='AudioAndVideoRecordListListClickEventEdit(this)'><img src='../../Images/edit-icon.svg'></span>"
                    rowHtml += "<span class='messageicon newmsgicon bg-red' title='" + Delete + "'  onclick='ConfirmDeleteAudioAndVideoRecordList(this)'><img src='../../Images/close.svg'></span>"
                    return rowHtml;

                }

            },
        ],
    });
}

function AudioAndVideoRecordDetailInit(e) {
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'AudioAndVideoRecordItemDeatilByMasterId',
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
        rowTemplate: kendo.template($("#AudioAndVideoRecordItemDetailListTemplate").html()),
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
                field: "AudioAndVideoRecordItemName",
                title: ItemName,
                width: 350
            },
            {
                field: "AudioAndVideoRecordItemDetail",
                title: Detail
            },
            {
                field: "FileName",
                title: WhereSafe
            },

        ],

    });
}

function AudioAndVideoRecordListListClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var AudioAndVideoRecordListID = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        window.open("/DocumentsInfo/AudioAndVideoRecordAddEdit?id=" + AudioAndVideoRecordListID, '_blank')
    }
}

function AudioAndVideoRecordWhereSafeListClickEvent(e) {
   
        var AudioAndVideoRecordListID = $(e).attr('data-AudioAndVideoRecordListID');
        window.open("" + AudioAndVideoRecordListID +"")
    
}

function ConfirmDeleteAudioAndVideoRecordList(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var AudioAndVideoRecordListID = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        $('#CustomAlertAudioAndVideoRecordListDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertAudioAndVideoRecordListDelete').find('#btnYes').attr("onclick", "AudioAndVideoRecordListDelete(" + AudioAndVideoRecordListID + ")")
        $('#CustomAlertAudioAndVideoRecordListDelete').modal('show');
    }
}

function AudioAndVideoRecordListDelete(id) {
    // var AudioAndVideoRecordListID = $(e).attr('data-AudioAndVideoRecordListID');
    $.ajax({
        type: "POST",
        url: 'DeleteAudioAndVideoRecord',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListAudioAndVideoRecordLists").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.clsAudioAndVideoRecordListID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertAudioAndVideoRecordListDelete').find('#divAlertMessage').html(ConfirmStatusMsg);

            $('#CustomAlertAudioAndVideoRecordListDelete').modal('show');

            $('#CustomAlertAudioAndVideoRecordListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertAudioAndVideoRecordListDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertAudioAndVideoRecordListDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertAudioAndVideoRecordListDelete').modal('show');

            $('#CustomAlertAudioAndVideoRecordListDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAudioAndVideoRecordListAlert').modal('show');
        $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomAudioAndVideoRecordListAlert').modal('show');
        $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomAudioAndVideoRecordListAlert').find('#btnOk').attr('onclick', "$('#CustomAudioAndVideoRecordListAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsAudioAndVideoRecordListID').val() })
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
                        $('#CustomAudioAndVideoRecordListAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html(POSCardIssuanceListStatusMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomAudioAndVideoRecordListAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomAudioAndVideoRecordListAlert').modal('show');
                        $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html(data);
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

        $('#CustomAudioAndVideoRecordListAlert').modal('show');
        $('#CustomAudioAndVideoRecordListAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }
}

function btnStatus_complete_callback() {
    $('#CustomAudioAndVideoRecordListAlert').modal('hide');
    // LoadPOSCardIssuanceLists();
    $("#DivListAudioAndVideoRecordLists").data('kendoGrid').dataSource.read();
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