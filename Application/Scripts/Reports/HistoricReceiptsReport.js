
var Dateformate = "";
$(document).ready(function () {
 $('#frmHistoricReceiptsReport').on('submit', function (e) {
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
                        if (dat == "RPTPUR07") {
                            window.open("/Files/OrderPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomHistoricReceiptsReportAlert').find('#divAlertMessage').html(HistoricReceiptsMsg);
                            $('#CustomHistoricReceiptsReportAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomHistoricReceiptsReportAlert').modal('show');
                            HidePreLoader();
                        }
                        }
                };
                xhr.send(new FormData(form));
               
            }
        } 
        
 });
 
 $("#Items, #Department, #ddlListRequestOrderNo").kendoDropDownList({
        filter: "contains",
    });
    function startChange() {
        var startDate = start.value(),
        endDate = end.value();

        if (startDate) {
            startDate = new Date(startDate);
            startDate.setDate(startDate.getDate());
            end.min(startDate);
        } else if (endDate) {
            start.max(new Date(endDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            end.min(endDate);
        }
    }

    function endChange() {
        var endDate = end.value(),
        startDate = start.value();

        if (endDate) {
            endDate = new Date(endDate);
            endDate.setDate(endDate.getDate());
            start.max(endDate);
        } else if (startDate) {
            end.min(new Date(startDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            end.min(endDate);
        }
    }
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "dd/MM/yyyy"
    var start = $("#DateStart").kendoDatePicker({
        change: startChange,
        format: Dateformate
       // value: new Date()
    }).data("kendoDatePicker");

    var end = $("#DateEnd").kendoDatePicker({
        change: endChange,
        format: Dateformate
       // value: new Date()
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#DateStart, #DateEnd").parent().parent().parent().addClass('input--filled');
  
    $('#DateStart, #DateEnd').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });

});

function PrintOrder(obj) {
    if (validateData()) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportHistoricReceiptsReport',
        data: { IssuanceId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/IssuanceItemPrint/" + data + ".pdf", "_blank");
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

function SearchHistoricReceiptsReport() {
 if (validateData()) {
    ShowPreLoader();
    $('#frmHistoricReceiptsReport').submit();
    }
   
}
