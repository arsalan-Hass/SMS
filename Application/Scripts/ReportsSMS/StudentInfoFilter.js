$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $('#frmStudentInfoReport').on('submit', function (e) {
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
                        if (dat == "RPTSTD01") {
                            window.open("/Files/AccountPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomStudentInfoAlert').find('#divAlertMessage').html(IssuanceReceivedItemMasg);
                            $('#CustomStudentInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomStudentInfoAlert').modal('show');
                            HidePreLoader();
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });

    $("#_JamiaCode ,#_JamiaStdName ,#_City ,#_Province ,#_Class ,#_StudentStatus").kendoDropDownList({
        filter: "contains",
    });
    function startChange() {
        var startDate = startduration.value();

        if (startDate) {
            startDate = new Date(startDate);
            startDate.setDate(startDate.getDate());
        } else if (endDate) {
            startduration.max(new Date(endDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            endduration.min(endDate);
        }
    }

    var startduration = $("#AdmissionDate").kendoDatePicker({
        change: startChange,
        // value: new Date()
    }).data("kendoDatePicker");

    $(".datepicker").parent().addClass('input--filled');
})

function PrintStudentInfo() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmStudentInfoReport').submit();
    }
}