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
    var grid = $("#DivListExamGetMarkMonthly").data("kendoGrid");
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
                            $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomExamGetMarktAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomExamGetMarktAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomExamGetMarktAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomExamGetMarktAlert').modal('show');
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
                url: 'GetAllStudentObtainedMarksMonthlyWiseMasters',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListExamGetMarkMonthly .k-grid-content table tr').length == 0)
                        $('#DivListExamGetMarkMonthly .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        //filter: State.filter,
        //page: State.page,
        //sort: State.sort,
    });

    $("#DivListExamGetMarkMonthly").kendoGrid({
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
        detailTemplate: kendo.template($("#StdDailyAttendMasterListTemplate").html()),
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
                field: "StudentObtainedMarksMonthlyWiseMasterID",
            },

            {
                field: "StudentObtainedMarksMonthlyWiseCode",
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
                field: "StudentObtainedMarksMonthlyWiseType",
                title: Type,
                width: 80,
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
                field: "StudentObtainedMarksMonthlyWiseCenter",
                title: InstitutionName,
                width: 80,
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
                field: "StudentObtainedMarksMonthlyWiseLevel",
                title: Rank,
                width: 80,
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
                field: "StudentObtainedMarksMonthlyWiseSubjects",
                title: Subject,
                width: 80,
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
                field: "CreatedDate",
                title: CreatedAt,
                width: 80,
                template: "#= kendo.toString(CreatedDate,'MM/dd/yyyy') #",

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
                width:110,
                template: function (e) {
                    if (UserID == 3103) {
                        rowHtml = "";
                        //rowHtml += "<span class='messageicon newmsgicon bg-green' title='" + Edit + "' onclick='POSPaymentClickEventEdit(this)'><img src='../../Images/edit-icon.svg'></span>"
                        //rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"
                        rowHtml += "<span class='messageicon newmsgicon bg-gray' title='" + Print + "' onclick='PrintPOSPayment(this)'><img src='../../images/print-icon.png'></span>"
                        return rowHtml;
                    }
                    else {
                        rowHtml = "";
                        //rowHtml += "<span class='messageicon newmsgicon' title='" + View + "'  onclick='POSPaymentClickEvent(this)'><img src='../../Images/eye-1.svg'></span>"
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
                url: 'GetAllStudentObtainedMarksMonthlyWiseByMasterIds',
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
        filterable: {
            mode: "row"
        },
        rowTemplate: kendo.template($("#ExamGetMarkMonthlyDetailListTemplate").html()),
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
                field: "StudentObtainedMarksMonthlyWiseStdCode",
                title: StudentCode,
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
                field: "StudentObtainedMarksMonthlyWiseStdName",
                title: StdName,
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
                field: "StudentObtainedMarksMonthlyWiseFatherName",
                title: FatherName,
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
                field: "StudentObtainedMarksMonthlyWiseVerbalNumber",
                title: VerbalNo,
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
                field: "StudentObtainedMarksMonthlyWiseTotalNumber",
                title: TotalNumber,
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
                field: "StudentObtainedMarksMonthlyWiseObtainedNumber",
                title: ObtainedMarks,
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
                field: "StudentObtainedMarksMonthlyWisePercentageNumber",
                title: PerNumber,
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

function ConfirmDeleteObtainedMarksExam(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertExamGetMarkMonthlyDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertExamGetMarkMonthlyDelete').find('#btnYes').attr("onclick", "ObtainedMarksExamDelete(" + ItemId + ")")
        $('#CustomAlertExamGetMarkMonthlyDelete').modal('show');
    }
}

function ObtainedMarksExamDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteInstitutionExamGetMarkSubjects',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListExamGetMarkMonthly").data('kendoGrid').dataSource.read()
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
            $('#CustomAlertExamGetMarkMonthlyDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertExamGetMarkMonthlyDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertExamGetMarkMonthlyDelete').modal('show');

            $('#CustomAlertExamGetMarkMonthlyDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertExamGetMarkMonthlyDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertExamGetMarkMonthlyDelete').modal('show');

            $('#CustomAlertExamGetMarkMonthlyDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertExamGetMarkMonthlyDelete').modal('show');
        $('#CustomAlertExamGetMarkMonthlyDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomExamGetMarktAlert').modal('show');
        $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomExamGetMarktAlert').find('#btnOk').attr('onclick', "$('#CustomExamGetMarktAlert').modal('hide')");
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
                        $('#CustomExamGetMarktAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(POSPaymentDeleteMsg);
                        }
                        $('#CustomExamGetMarktAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomExamGetMarktAlert').modal('show');
                        $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(data);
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

        $('#CustomExamGetMarktAlert').modal('show');
        $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(Atleastone);
    }
}

function btnStatus_complete_callback() {
    $('#CustomExamGetMarktAlert').modal('hide');
    //LoadItems();
    $("#DivListExamGetMarkMonthly").data('kendoGrid').dataSource.read()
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
                    $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomExamGetMarktAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomExamGetMarktAlert').modal('show');
                } else {
                    $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomExamGetMarktAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomExamGetMarktAlert').modal('show');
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
        url: 'POSPaymentPrint',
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

function UpdateObtainedNO(obj) {
    $('#UpdateObtainedVerbalNo').modal('show');
    $('#UpdateObtainedMark').val($(obj).parent().parent().children()[4].innerText);
    $('#UpdateVerbalNumber').val($(obj).parent().parent().children()[5].innerText);
    $('#ItemId').val($(obj).attr('data-ItemId'));
    
}

function UpdateObtainedNOWise() {
    var _UpdateObtainedMark = $('#UpdateObtainedMark').val().trim();
    var _UpdateVerbalNumber = $('#UpdateVerbalNumber').val();
    var _ItemDetailId = $('#ItemId').val();
  
    $.ajax({
        type: "POST",
        url: 'UpdatePriceItemWiseOrder',
        data: { Id: _ItemDetailId, UpdateObtainedMark: _UpdateObtainedMark, UpdateVerbalNumber: _UpdateVerbalNumber},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateObtainedVerbalNo').modal('hide');
                $('#CustomExamGetMarktAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomExamGetMarktAlert').find('#btnOk').unbind('click');
                $('#CustomExamGetMarktAlert').find('#btnOk').attr("onclick", "LoadItems()")

                $('#CustomExamGetMarktAlert').modal('hide');
            }

        },
        complete: function () {
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
    location.reload()    
 }