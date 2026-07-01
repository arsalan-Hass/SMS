var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var rowHtml = "";
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }

    LoadItems(OldState);
    var grid = $("#DivListJournalVoucher").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
    $('#frmPOSPaymentDocImport').on('submit', function (e) {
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
                            $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomJournalVoucherAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomJournalVoucherAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomJournalVoucherAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomJournalVoucherAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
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
                url: 'GetAllJournalVoucherList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListJournalVoucher .k-grid-content table tr').length == 0)
                        $('#DivListJournalVoucher .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    MonthlySalaryTransferDateTime: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        //filter: State.filter,
        //page: State.page,
        //sort: State.sort,
    });

    $("#DivListJournalVoucher").kendoGrid({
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
        detailTemplate: kendo.template($("#JournalVoucherListTemplate").html()),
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
                field: "MonthlySalaryTransferID",
            },

            {
                field: "MonthlySalaryTransferCode",
                title: POSPaymentCodes,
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
                field: "MonthlySalaryTransferNarration",
                title: Detail,
                    width: 150,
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
                field: "CurrencyCode",
                title: Currency,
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

                field: "MonthlySalaryTransferDateTime",
      title: CreatedAt,
      width: 80,
                template: "#= kendo.toString(MonthlySalaryTransferDateTime,'MM/dd/yyyy') #",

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
                       /* rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='POSPaymentClickEventEdit(this)'><img src='../../Images/edit-icon.svg'></span>"*/
                        /*rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"*/
                        rowHtml += "<span class='messageicon newmsgicon bg-gray' title='" + Print + "' onclick='PrintPOSPayment(this)'><img src='../../images/print-icon.png'></span>"
                        return rowHtml;
                    }
                    else {
                        rowHtml = "";
                        /*rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"*/
                        rowHtml += "<span class='messageicon newmsgicon bg-gray' title='" + Print + "' onclick='PrintPOSPayment(this)'><img src='../../images/print-icon.png'></span>"
                        return rowHtml;

                    }
                    return "";
                }
                
            },
        ]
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
                url: 'GetAllJournalVoucherByMasterId',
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
        rowTemplate: kendo.template($("#JournalVoucherDetailListTemplate").html()),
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
                field: "MonthlySalaryAccountNo",
                title: AccCode
               
            },
            {
                field: "MonthlySalaryAccountTitle",
                title: Name
            },
            {
                field: "MonthlySalaryTransferAmount",
                title: PaymentAmount
            },
            {
                field: "MonthlySalaryTransferType",
                title: Type
            },         
        ],

    });
}

function DateTimeFilter(control) {
    $(control).kendoDateTimePicker({
        format: "MM/dd/yyyy",
    });
}

function POSPaymentClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        window.open("/POS/POSPaymentAddEdit?id=" + ItemId + "&&type=View", '_blank');
        // GridDocumentItems(ItemId);
    }
}

function POSPaymentClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = e.parentElement.parentElement.firstChild.nextElementSibling.textContent;
        window.open("/POS/POSPaymentAddEdit?id=" + ItemId + "&&type=Edit", '_blank')
    }
}

function ConfirmDeletePOSPayment(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertJournalVoucherDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertJournalVoucherDelete').find('#btnYes').attr("onclick", "POSPaymentDelete(" + ItemId + ")")
        $('#CustomAlertJournalVoucherDelete').modal('show');
    }
}

function POSPaymentDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeletePOSPayment',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListJournalVoucher").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.POSPaymentId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertJournalVoucherDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertJournalVoucherDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertJournalVoucherDelete').modal('show');

            $('#CustomAlertJournalVoucherDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertJournalVoucherDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertJournalVoucherDelete').modal('show');

            $('#CustomAlertJournalVoucherDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertJournalVoucherDelete').modal('show');
        $('#CustomAlertJournalVoucherDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomPOSPaymentAlert').modal('show');
        $('#CustomPOSPaymentAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomPOSPaymentAlert').find('#btnOk').attr('onclick', "$('#CustomJournalVoucherAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.POSPaymentId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'POSPaymentAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomJournalVoucherAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(POSPaymentDeleteMsg);
                        }
                        $('#CustomJournalVoucherAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomJournalVoucherAlert').modal('show');
                        $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(data);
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

        $('#CustomJournalVoucherAlert').modal('show');
        $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(Atleastone);
    }
}

function btnStatus_complete_callback() {
    $('#CustomJournalVoucherAlert').modal('hide');
    //LoadItems();
    $("#DivListJournalVoucher").data('kendoGrid').dataSource.read()
};

function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetPOSPayment',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomJournalVoucherAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomJournalVoucherAlert').modal('show');
                } else {
                    $('#CustomJournalVoucherAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomJournalVoucherAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomJournalVoucherAlert').modal('show');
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

function PrintPOSPayment(obj) {
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    $.ajax({
        type: "GET",
        url: 'JournalVoucherPrint',
        data: { SpecimenSignatureID: Id },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
        },
        complete: function () {
            // _flagFormChanged = false;
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}