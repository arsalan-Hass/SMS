$(document).ready(function () {
 $('#frmDisciplineInfoSummaryDetailFilter').on('submit', function (e) {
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
                        if (dat == "RPTSTDD02") {
                            window.open("/Files/AccountPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomIssuanceReceivedItemAlert').find('#divAlertMessage').html(IssuanceReceivedItemMasg);
                            $('#CustomIssuanceReceivedItemAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomIssuanceReceivedItemAlert').modal('show');
                            HidePreLoader();
                        }
                        }
                };
                xhr.send(new FormData(form));
               
            }
        }      
 });
    $("#_JamiaCode , #_JamiaClass ,#StdLevelWiseCurrentClassTypeST,#StdLevelWiseCurrentClassST,#StdLevelWiseClassST").kendoDropDownList({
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

    var start = $("#DateStart").kendoDatePicker({
        change: startChange,
       // value: new Date()
    }).data("kendoDatePicker");

    var end = $("#DateEnd").kendoDatePicker({
        change: endChange,
       // value: new Date()
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#DateStart, #DateEnd").parent().parent().parent().addClass('input--filled');
  
    $('#DateStart, #DateEnd').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });
    $('#StdLevelWiseClassST').data("kendoDropDownList").wrapper.hide();
});

function PrintOrder(obj) {

    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportReportDisciplineInfoSummaryDetail',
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


function SearchIssuanceReceivedItem() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmDisciplineInfoSummaryDetailFilter').submit();
    }
   
}

function GetAllClassLevelWise(e) {
    var selectedValue = $(e).val();

    var ddlSchool = $('#StdLevelWiseClassST').data("kendoDropDownList"); // School List
    var ddlField = $('#StdLevelWiseCurrentClassST').data("kendoDropDownList");        // Field List

    function showEnable(widget) {
        widget.wrapper.show();           // Show UI
        widget.element.prop("disabled", false); // 💥 Allow form to POST value
    }

    function hideDisable(widget) {
        widget.wrapper.hide();           // Hide UI
        widget.element.prop("disabled", true); // 💥 Prevent serialization
        widget.value('');                // Clear widget selected UI
        widget.element.val('');          // Clear form value
    }

    // Reset both first
    hideDisable(ddlSchool);
    hideDisable(ddlField);

    // Handle based on selected value
    if (selectedValue === "School" || selectedValue === "صراط سکول") {
        showEnable(ddlSchool);
    }
    else if (selectedValue === "Field" || selectedValue === "حوزوی") {
        showEnable(ddlField);
    }
}