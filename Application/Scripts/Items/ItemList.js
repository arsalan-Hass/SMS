var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
       OldState =  GetGridState();
    }
    
    LoadItems(OldState);

     $('#frmItemDocImport').on('submit', function (e) {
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
                            $('#CustomItemAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomItemAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomItemAlert').modal('show');                               
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomItemAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomItemAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomItemAlert').modal('show');
                        }
                        }
                };
                xhr.send(new FormData(form));
            }
        }

    });
})

function SaveItemDoc() {
    $("#frmItemDocImport").submit();

}

function LoadItems(State) {
    
        var dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    type: 'GET',
                    url: 'GetAllItems',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    complete: function () {
                        HidePreLoader();
                        //EntireRowClickable();

                        if ($('#DivListItems .k-grid-content table tr').length == 0)
                            $('#DivListItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
  


    $("#DivListItems").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
    
       
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#ItemListTemplate").html()),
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
                field: "ItemCode",
                title: itemcode,
                width: 75,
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
                field: "ItemName",
                title: itemName,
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
                field: "Price",
                title: itemPrice,
                width: 60, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "UnitMeasures",
                title: itemUnitMeasures,
                width: 50, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                 field: "LocationInStoreId",
                 title: LocationInStore,
                 width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                  field: "ItemInStock",
                  title: ItemInStock,
                width: 65, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                 field: "DepartmentName",
                 title: DeptTitle,
                 width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                  field: "ItemTypeName",
                  title: ItemTypeName,
                  width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                   field: "ItemSubType",
                   title: ItemSubTypeName,
                   width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                    field: "ItemInStoreType",
                    title: Store,
                    width: 68, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "JamiaLocation",
                title: JamiaLoaction,
                width: 75, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                title: itemCreateddate,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        template: function (args) {
                            args.element.kendoDatePicker({
                                format: "dd/MM/yyyy"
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
                width: 90,
                headerAttributes: {
                    "class": "table-header-cell",
                    "style": "text-align: center"
                }

            }
        ],
       
        
    });


}

function ItemClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow")
    {
    var ItemId = $(e).attr('data-ItemId');
    window.open("/Item/AddEdit?id=" + ItemId, '_blank')
    }
}


function ConfirmDeleteItem(e)
{
    if ($('#WritePrivledges').val() == "Allow") {
    var ItemId = $(e).attr('data-ItemId');
    $('#CustomAlertItemDelete').find('#divAlertMessage').html(DeleteMsg);
    $('#CustomAlertItemDelete').find('#btnYes').attr("onclick", "ItemDelete(" + ItemId + ")")
    $('#CustomAlertItemDelete').modal('show');
    }
}
function ItemDelete(id) {
   // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteItem',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListItems").data('kendoGrid').dataSource.read()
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

function ActionButtons(actions) {
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {

        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsItemID').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertItemDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
           
            $('#CustomAlertItemDelete').modal('show');

            $('#CustomAlertItemDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertItemDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertItemDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertItemDelete').modal('show');

            $('#CustomAlertItemDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomItemAlert').find('#btnOk').attr('onclick', "$('#CustomItemAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsItemID').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'ItemsStatus',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomItemAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomItemAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomItemAlert').find('#divAlertMessage').html(ItemStatusMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomItemAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomItemAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomItemAlert').modal('show');
                        $('#CustomItemAlert').find('#divAlertMessage').html(data);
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

        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }


}
function btnStatus_complete_callback() {
    $('#CustomItemAlert').modal('hide');
    // LoadItems();
    $("#DivListItems").data('kendoGrid').dataSource.read();

};


function FindItemImportDoc(obj) {
    $('#ItemImport').find('#ImportConfirm').attr('onclick', 'SaveItemDoc();');
    $('#ItemImport').modal({ backdrop: 'static', keyboard: false }, 'show');
    FileCheck();
}

function SaveItemImportDocument() {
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
            saveAs(blob, "ItemImportTemplate.xls");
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

function btnItemDocExport_onclick() {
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

    $('#ItemExport').find('#btnYes').attr('onclick', 'btnItemDocExport_Callback();');

}

function btnItemDocExport_Callback() {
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
    ExcelName += "Item_Documents_"

    $.ajax({
        type: "GET",
        xhrFields: {
            responseType: 'arraybuffer'
        },
        url: "ItemDocExport",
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