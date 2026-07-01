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
    var grid = $("#DivListEmpDailyBasis").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}

function LoadItems(State) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllEmployeeWorkOnDailyBasisInfos',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListEmpDailyBasis .k-grid-content table tr').length == 0)
                        $('#DivListEmpDailyBasis .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    CreatedAt: { type: "date" },
                    StartDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });
    $("#DivListEmpDailyBasis").kendoGrid({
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
        detailTemplate: kendo.template($("#EmpWorkDailyBasisTemplate").html()),
        detailInit: PurchaseDetailInit,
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
                field: "EmpWorkDailyBasisID",
            },

            {
                field: "EmpWorkDailyBasisCode",
                title: SystemCode,
                width: 110,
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
                field: "AccountTypeName_ur",
                title: Type,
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
                field: "Code",
                 title: Code,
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
                 field: "Name",
                 title:  Name,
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
                field: "Title",
                title: DepartName,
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
                field: "EmpWorkDailyBasisStatus",
                title: Status1,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "CreatedAt",
                title: CreatedAt,
                width: 80,
                template: "#= kendo.toString(CreatedAt,'MM/dd/yyyy') #",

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
                    if (UserID == 3109) {
                        rowHtml = "";
                        rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='ClickEvent(this)'><img src='../../Images/edit-icon.svg'></span>"
                        rowHtml += "<span class='messageicon newmsgicon bg-red' title='" + Delete + "' onclick='ConfirmDeleteEmpWorkDailyBasis(this)'><img src='../../Images/close.svg'></span>"
                        /*rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"*/
                        /*rowHtml += "<span class='messageicon newmsgicon bg-gray' title='" + Print + "' onclick='PrintPOSPayment(this)'><img src='../../images/print-icon.png'></span>"*/
                        return rowHtml;
                    }
                    else {
                        rowHtml = "";
                        rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='ClickEvent(this)'><img src='../../Images/edit-icon.svg'></span>"
                        rowHtml += "<span class='messageicon newmsgicon bg-red' title='" + Delete +"' onclick='ConfirmDeleteEmpWorkDailyBasis(this)'><img src='../../Images/close.svg'></span>"
                        //rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"
                        //rowHtml += "<span class='messageicon newmsgicon bg-gray' title='" + Print + "' onclick='PrintPOSPayment(this)'><img src='../../images/print-icon.png'></span>"
                        return rowHtml;

                    }
                    return "";
                }

            },
        ],


    });


}

function ClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).parent().parent().find('td:hidden').text();
        window.open("/WorkersInfo/EmployeeWorkOnDailyBasisAddEdit?id=" + ItemId, '_blank')
    }
}

function ConfirmDeleteEmpWorkDailyBasis(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertEmpWorkDailyBasisDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertEmpWorkDailyBasisDelete').find('#btnYes').attr("onclick", "EmpWorkDailyBasisDelete(" + ItemId + ")")
        $('#CustomAlertEmpWorkDailyBasisDelete').modal('show');
    }
}

function EmpWorkDailyBasisDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteEmpWorkDailyBasisInfos',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListEmpDailyBasis").data('kendoGrid').dataSource.read()
                ///LoadItems();
            }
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

function PrintStudentContMsg(obj) {
    var Id = $(obj).attr('data-ItemId');;
    $.ajax({
        type: "GET",
        url: 'PrintSTDContMsg',
        data: { STDContMsgID_: Id },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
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

function PurchaseDetailInit(e) {
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllEmployeeWorkOnDailyBasisDetails',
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
        rowTemplate: kendo.template($("#EmpWorkDailyBasisDetailListTemplate").html()),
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
                field: "Name",
                title: Name,
            },
            {
                field: "EmpWorkHistoryDate",
                title: WorkHistoryDate,
            },
            {
                field: "EmpWorkDailyBasisHours",
                title: TimeRequired,
            },
            {
                field: "EmpWorkDailyBasisWork",
                title: JobDescription,
            },
            {
                field: "EmpWorkDailyBasisPerformanceStatus",
                title: PerformanceStatus,
            },
            {
                field: "EmpWorkDailyBasisDurationTime",
                title: DurationOfTime,
            },
            {
                field: "EmpWorkDailyBasisNatureWork",
                title: NatureOfWork,
            },
            {
                field: "EmpWorkDailyBasisApproval",
                title: Approval,
            },
            {
                field: "EmpWorkDailyBasisPriority",
                title: Priority,
            },
            {
                field: "EmpWorkDailyBasisStartDate",
                title: StartDate,
            },
            {
                field: "EmpWorkDailyBasisEndDate",
                title: DateEnd,
            },
            
        ]

    });
}