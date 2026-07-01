$(document).ready(function () {
    $("#Unit, #Job, #Department").kendoDropDownList({
        filter: "contains",
    });
})

function GetDivision(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetDivision",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#Division").kendoDropDownList({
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

function GetJob(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetJob",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#Job").kendoDropDownList({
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

function SearchEmployee() {
    $('#frmEmployeeFilter').submit();
}