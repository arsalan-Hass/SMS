$(document).ready(function () { 
    $('#frmComprehensiveExpenseFilter').on('submit', function (e) {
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
                        if (dat == "RPTEXP01") {
                            window.open("/Files/IssuanceItemPrint/" + dat + ".pdf", "_blank");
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


 $("#PurchaseItem, #ServicesType , #AssetType, #Section, #Department, #IssuanceProcess ,#_Supplier ,#ExpensePaymentTitle").kendoDropDownList({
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

    $('#ServicesType').data("kendoDropDownList").wrapper.hide();
    $('#AssetType').data("kendoDropDownList").wrapper.hide();
    $('#ExpensePaymentTitle').data("kendoDropDownList").wrapper.hide();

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

     $('#IssuanceProcess').on('change', function () {
    if ($('#IssuanceProcess').val() == '2')
        {
            $('#PurchaseItem').data("kendoDropDownList").wrapper.show();
            $('#ServicesType').data("kendoDropDownList").wrapper.hide();
            $('#AssetType').data("kendoDropDownList").wrapper.hide();
            $('#ExpensePaymentTitle').data("kendoDropDownList").wrapper.hide();
            $('#PurchaseItem').data("kendoDropDownList").enable(true);
            $("#LabelItemService").attr("data-content", POItemName)
            
        }
    else if ($('#IssuanceProcess').val() == '1')
        {
          
        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.hide();
        $('#ExpensePaymentTitle').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.show();
        $("#LabelItemService").attr("data-content", ServicesType)
            
    }
    else if ($('#IssuanceProcess').val() == '3') {

        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.hide();
        $('#ExpensePaymentTitle').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.show();
        $("#LabelItemService").attr("data-content", AssetName);
    }
    else if ($('#IssuanceProcess').val() == '4') {

        $('#ExpensePaymentTitle').data("kendoDropDownList").wrapper.show();
        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.hide();
        $("#LabelItemService").attr("data-content", ExpenseHeadType);
    }
    });

});

function PrintOrder(obj) {

    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportComprehensiveExpenseReport',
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

function GetEmployee(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployee",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#OrderBy").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function SearchComprehensiveExpense() {
    if (validateData()) {
        ShowPreLoader();
    $('#frmComprehensiveExpenseFilter').submit();
    }
   
}

function GetItemDepartmentWise(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetSectionByDepartments",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#Section").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}
