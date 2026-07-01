$(document).ready(function () {
    $('#frmSaveDoc').on('submit', function (e) {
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
                            HidePreLoader();
                            $('#CustomAlert').modal('show');
                            $('#CustomAlert').find('#divAlertMessage').html(DocMsg);
                            $('#CustomAlert').find('#btnOk').attr('onclick', 'DocumentLoad()');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });

    if ($("#DocumentListTemplate").html() != undefined)
        GridDocumentItems();
})
function DocumentLoad() {
    window.onbeforeunload = null;
    $('#DivListDocument').data("kendoGrid").destroy();
    $('#DivListDocument').empty();
    GridDocumentItems();
    $('#frmSaveDoc :input').val('').removeClass('DataChanged').parent().removeClass('input--filled');
    $('#CustomEmployeeAlert').modal('hide');
}
$("input[type='text']:visible").each(function () {
    var textlengthcheck = $(this).val();

    if (textlengthcheck.length > 0) {
        $(this).parent().addClass("input--filled")
    }
});

function SaveDocument() {
    if (validateDocData()) {
        $("#frmSaveDoc").submit();
    }
}

function GridDocumentItems() {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: '/Base/GetAllDocument',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListDocument .k-grid-content table tr').length == 0)
                        $('#DivListDocument .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">No record found</td>');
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
        pageSize: 5
    });

    $("#DivListDocument").kendoGrid({
        dataSource: dataSource,
        // height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#DocumentListTemplate").html()),
        dataBound: function () {
            //ContextMenuStop('DivListItems'),
            // ListingHeaderSet("#DivListItems")
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)
        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)
        },
        filterable: false,

        columns: [
            //{
            //    title: "",
            //    width: 80,

            //},
            {
                field: "Title",
                title: DocTitle,
                width: 80,
                //filterable: {
                //    cell: {
                //        delay: 10,
                //        showOperators: false,
                //        operator: "contains",
                //        template: function (e) {
                //            e.element.addClass("k-textbox")
                //        }
                //    }
                //}
            },
            {
                field: "UserLoginID",
                title: createdby,
                width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                //filterable: {
                //    cell: {
                //        delay: 10,
                //        showOperators: false,
                //        operator: "contains",
                //        template: function (e) {
                //            e.element.addClass("k-textbox")
                //        }
                //    }
                //}
            },
            {
                field: "CreatedDate",
                title: DocDate,
                width: 80,
                //filterable: {
                //    cell: {
                //        delay: 10,
                //        showOperators: false,
                //        operator: "eq",
                //        template: function (e) {
                //            e.element.addClass("k-textbox")
                //        }
                //    },
                //}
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

function ConfirmDeleteDocument(e) {
    var ItemId = $(e).attr('data-ItemId');
    $('#AlterConfirm').find('#divAlertMessage').html(DocConfirmMsg);
    $('#AlterConfirm').find('#btnConfirmYes').attr("onclick", "DocumentDelete(" + ItemId + ")");
    $('#AlterConfirm').find('#btnConfirmNo').attr("onclick", " $('#AlterConfirm').modal('hide')");
    $('#AlterConfirm').modal('show');
}

function DocumentDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteDocument',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $('#AlterConfirm').modal('hide');
                GridDocumentItems();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function DocumentClickEvent(e) {
    var Item = $(e).attr('data-Document');
    window.open("" + Item + "", '_blank');
}

function ToggleButton() {
    $('.typechecking input[type="checkbox"]').each(function (row, item) {
        if ($(item).is(":checked")) {
            $(item).parent().parent().find(".inactivecheck").removeClass("active")
            $(item).parent().parent().find(".activecheck").addClass("active")
        }

        else {
            $(item).parent().parent().find(".activecheck").removeClass("active")
            $(item).parent().parent().find(".inactivecheck").addClass("active")
        }
    });

    $('.typechecking input[type="checkbox"]').change(function () {
        if (this.checked) {
            $(this).parent().siblings(".activecheck").addClass("active");
            $(this).parent().siblings(".inactivecheck").removeClass("active");
        }
        else {
            $(this).parent().siblings(".inactivecheck").addClass("active");
            $(this).parent().siblings(".activecheck").removeClass("active");
        }
    })
}

function ShowPreLoader() {
    $(".loader").show();
}

function HidePreLoader() {
    $(".loader").fadeOut("slow");
}

$(".datepicker").change(function () {
    if ($(this).val() != '') {
        $(this).parent().parent().parent().addClass("input--filled")
    }
});
$("input[type='text'] , input[type='password'],input[type='email'], textarea").focusin(function () {
    if ($(this).attr("id") == "EsgExpDate") {
        $(".error-span").remove();
        $(this).parent("span").removeClass('input-validation-error');
    }

    //    $(this).siblings("label").next("span").remove();
    //    $(this).removeClass("input-validation-error")
    //});
    //$("input[type='checkbox']").change(function () {
    //    if (this.checked) {
    //        $(this).parent().siblings(".activecheck").addClass("active");
    //        $(this).parent().siblings(".inactivecheck").removeClass("active");
    //    }
    //    else {
    //        $(this).parent().siblings(".inactivecheck").addClass("active");
    //        $(this).parent().siblings(".activecheck").removeClass("active");
    //    }
})

$("input[type='text'] , input[type='password'],input[type='email'], textarea").focusout(function () {
    //if ($(this).attr("data-required") == "true") {
    //    if ($(this).val() == '' || $(this).val() == '0') {
    //        $(this).addClass('input-validation-error');
    //        $(this).siblings("label").next("span").remove();
    //        $("<span style='color:red;'><small>Input data required</small></span>").insertAfter($(this).siblings("label"))
    //        return false;
    //    }
    //}

    $(this).val($(this).val().trim())
    if (($(this).attr("data-readonly") !== "true" && $(this).attr("data-required") == "true") || $(this).attr("data-Doc") == "true") {
        if ($(this).val() == '') {
            if ($(this).attr("id") == "EsgExpDate") {
                $(".error-span").remove();
                $(this).parent("span").addClass('input-validation-error');
                $("<span class='error-span' style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).parent("span"))
            }
            else {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'))
            }
            return false;
        }
        else {
            if ($(this).attr("id") == "EsgExpDate") {
                $(".error-span").remove();
                $(this).parent("span").removeClass('input-validation-error');
            }
            $(this).closest('div').find('label').next("span").remove();
            $(this).removeClass("input-validation-error")
        }
    }
    if ($(this).attr("data-readonly") !== "true" && $(this).attr("data-number") == "true") {
        var pattern = /^[0-9]+(\.[0-9]{1,2})?$/;  // /^\d+$/;
        if ($(this).val() !== "" && !$.isNumeric($(this).val())) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>Number required</small></span>").insertAfter($(this).siblings("label"))
            var newVal = $(this).val().replace(/[^0-9.,]/g, '')
            $(this).val(newVal);
            return false;
        }
    }
    if ($(this).attr("data-readonly") !== "true" && $(this).attr("data-email") == "true") {
        $(this).val($(this).val().trim())
        var val = $(this).val();
        var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        var tes = regex.test(val);
        if (val != "" && !tes) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + EmailFormatMsg + "</small></span>").insertAfter($(this).siblings("label"))
            return false;
        }
        else {
            $(this).removeClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
        }
    }
    if ($(this).attr("data-readonly") !== "true" && $(this).attr("minlength")) {
        if ($(this).val() !== "" && $(this).val().length < $(this).attr("minlength")) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>Minimum " + (typeof $(this).attr("masklength") !== "undefined" && $(this).attr("masklength").length > 0 ? $(this).attr("minlength") - $(this).attr("masklength") : $(this).attr("minlength")) + " length required</small></span>").insertAfter($(this).siblings("label"))
            return false;
        }
        else {
            $(this).removeClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
        }
    }
    if ($(this).attr("data-readonly") !== "true" && $(this).attr("maxlength")) {
        if ($(this).val() !== "" && $(this).val().length < $(this).attr("maxlength")) {
            //$(this).addClass('input-validation-error');
            //$(this).siblings("label").next("span").remove();
            //$("<span style='color:red;'><small>Maximum " + $(this).attr("maxlength") + " length required</small></span>").insertAfter($(this).siblings("label"))

            return false;
        }
    }
});

function TextBox_Animation() {
    // trim polyfill : https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String/Trim
    if (!String.prototype.trim) {
        (function () {
            // Make sure we trim BOM and NBSP
            var rtrim = /^[\s\uFEFF\xA0]+|[\s\uFEFF\xA0]+$/g;
            String.prototype.trim = function () {
                return this.replace(rtrim, '');
            };
        })();
    }

    [].slice.call(document.querySelectorAll('input.input__field,textarea.input__field, textarea')).forEach(function (inputEl) {
        // in case the input is already filled..
        if (inputEl.value.trim() !== '') {
            classie.add(inputEl.parentNode, 'input--filled');
        }

        // events:
        inputEl.addEventListener('focus', onInputFocus);
        inputEl.addEventListener('blur', onInputBlur);
    });

    function onInputFocus(ev) {
        classie.add(ev.target.parentNode, 'input--filled');
    }

    function onInputBlur(ev) {
        if (ev.target.value.trim() === '') {
            classie.remove(ev.target.parentNode, 'input--filled');
        }
    }
}

function TextBox_Animation_2(window) {
    'use strict';

    function classReg(className) {
        return new RegExp("(^|\\s+)" + className + "(\\s+|$)");
    }
    // classList support for class management
    // altho to be fair, the api sucks because it won't accept multiple classes at once
    var hasClass, addClass, removeClass;

    if ('classList' in document.documentElement) {
        hasClass = function (elem, c) {
            return elem.classList.contains(c);
        };
        addClass = function (elem, c) {
            elem.classList.add(c);
        };
        removeClass = function (elem, c) {
            elem.classList.remove(c);
        };
    }
    else {
        hasClass = function (elem, c) {
            return classReg(c).test(elem.className);
        };
        addClass = function (elem, c) {
            if (!hasClass(elem, c)) {
                elem.className = elem.className + ' ' + c;
            }
        };
        removeClass = function (elem, c) {
            elem.className = elem.className.replace(classReg(c), ' ');
        };
    }

    function toggleClass(elem, c) {
        var fn = hasClass(elem, c) ? removeClass : addClass;
        fn(elem, c);
    }
    var classie = {
        // full names
        hasClass: hasClass,
        addClass: addClass,
        removeClass: removeClass,
        toggleClass: toggleClass,
        // short names
        has: hasClass,
        add: addClass,
        remove: removeClass,
        toggle: toggleClass
    };
    // transport
    if (typeof define === 'function' && define.amd) {
        // AMD
        define(classie);
    } else {
        // browser global
        window.classie = classie;
    }
}

function BindValidation() {
    $("input[type='file']").bind('change', function () {
        $(this).addClass('DataChanged');
        CheckChanges();
    });

    $('.notChanged').bind('change select keyup', function (event) {
        if ($(this).attr('OriginalData') != $(this).val()) {
            $(this).addClass('DataChanged');
        } else {
            $(this).removeClass('DataChanged');
        }

        CheckChanges();
    });
}

function CheckChanges() {
    if ($('.DataChanged').length == 0) {
        window.onbeforeunload = null;
    } else {
        window.onbeforeunload = function () {
            return 'Are you sure you want to cancel? Your changes will not be saved';
        };
    }
}

function validateData() {
    var result = true;

    var check = true;
    $(".DDRequired").each(function (i) {
        if (i % 2 !== 0) {
            if ($(this).val() == '') {
                $(this).parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
                if ($(this).prev().length == 0) {
                    $("<span class='RequireLable' style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this))
                    // $(this).parent().find('.kendo-dropdown-label-custom').prev().first().remove();
                }

                result = false;
                // check = false;
            } else {
                $(this).parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error');
                //if (i == 0 || i == 2)
                //    result = true;

                //check = false;
            }
        }
    });
    $("input[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).closest('div').find('label'));

            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("textarea[data-required='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).siblings("label"))
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("select[data-required='true']:visible").each(function () {
        $(this).parent().next().next().remove();
        $(this).removeClass('input-validation-error');
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            if ($(this).attr("id") == "dllkWhTDSP" || $(this).attr("id") == "dllkWhNonTDSP") {
                $(this).parent().next().next().remove();
                $(this).addClass('input-validation-error');
                $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).parent().next())
                result = false;
            }
            else {
                if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
                    $(this).parent().next().next().remove();
                    $(this).addClass('input-validation-error');
                    $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).parent().next())

                    result = false;
                } else {
                    $(this).parent().next().next().remove();
                    $(this).removeClass('input-validation-error');
                }
            }
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("input[data-number='true']:visible").each(function () {
        var pattern = /^[0-9]+(\.[0-9]{1,2})?$/;  // /^\d+$/;
        if ($(this).attr("data-readonly") !== "true" && $(this).val() !== "" && !$.isNumeric($(this).val())) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).siblings("label"))
            result = false;
        } else {
            $(this).siblings("label").next("span").remove();
            $(this).removeClass("input-validation-error")
        }
    });

    $("input[data-phoneno='true']:visible").each(function () {
        var val = $(this).val();
        //'/^[0-9 ]+$/'
        var re = /^([0-9\n]+)$/g;
        var re1 = /^([0-9\n]+)/g;
        if ($(this).attr("data-readonly") !== "true" && re.test(val)) {
            $(this).removeClass('input-validation-error');
        } else {
            val = re1.exec(val);
            if (!val) {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>Number required</small></span>").insertAfter($(this).siblings("label"))
                result = false;
            }
        }
    });

    $("input[data-email='true']:visible").each(function () {
        var val = $(this).val();
        var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        var tes = regex.test(val);
        if ($(this).attr("data-readonly") !== "true" && val != "" && !tes) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + EmailFormatMsg + "</small></span>").insertAfter($(this).siblings("label"))
            result = false;
        } else {
            //$(this).removeClass('input-validation-error');
        }
    });

    $("input[data-number='2']:visible").each(function () {
        var val = $(this).val();
        var re = /^((\d+)(\.\d{1,2})|(\.\d{1,2}))$/g;
        var re1 = /^((\d+)(\.\d{1,2})|(\.\d{1,2}))/g;

        if ($(this).attr("data-readonly") !== "true" && re.test(val)) {
            $(this).addClass('input-validation-error');
        } else {
            val = re1.exec(val);
            if (val) {
                result = false;

                $($(this)).addClass('input-validation-error');
            } else {
                if (isNaN(val) && val != '.') {
                    result = false;

                    $(this).addClass('input-validation-error');
                }
            }
        }
    });

    if (!check) {
        $("[minlength]:visible").each(function () {
            if ($(this).attr("data-readonly") !== "true" && $(this).val() != "" && $(this).val().length < $(this).attr("minlength")) {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>Minimum " + (typeof $(this).attr("masklength") !== "undefined" && $(this).attr("masklength").length > 0 ? $(this).attr("minlength") - $(this).attr("masklength") : $(this).attr("minlength")) + " length required</small></span>").insertAfter($(this).siblings("label"))

                result = false;
            } else {
                $(this).siblings("label").next("span").remove();
                $(this).removeClass("input-validation-error")
            }
        });
    }

    focusOnValidation();
    return result;
}
$('input[name = "Path"]').blur(function () {
    if ($(this).val() != "") {
        $(this).removeClass('input-validation-error');
        $(this).next("span").remove();
    }
    else {
        $(this).addClass('input-validation-error');
        $(this).siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).siblings("label"))
    }
});
function validateDocData() {
    var result = true;

    var check = true;

    $("input[data-Doc='true']:visible").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).siblings("label"))
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });
    $("input[name='Path']").each(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this))
            result = false;
            check = false;
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    if (!check) {
        $("[minlength]:visible").each(function () {
            if ($(this).attr("data-readonly") !== "true" && $(this).val() != "" && $(this).val().length < $(this).attr("minlength")) {
                $(this).addClass('input-validation-error');
                $(this).siblings("label").next("span").remove();
                $("<span style='color:red;'><small>Minimum " + (typeof $(this).attr("masklength") !== "undefined" && $(this).attr("masklength").length > 0 ? $(this).attr("minlength") - $(this).attr("masklength") : $(this).attr("minlength")) + " length required</small></span>").insertAfter($(this).siblings("label"))

                result = false;
            } else {
                $(this).siblings("label").next("span").remove();
                $(this).removeClass("input-validation-error")
            }
        });
    }

    $(".DDRequired").each(function (i) {
        if (i % 2 !== 0) {
            if ($(this).val() == '') {
                $(this).parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
                if ($(this).prev().length == 0) {
                    $("<span class='RequireLable' style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this))
                    // $(this).parent().find('.kendo-dropdown-label-custom').prev().first().remove();
                }

                result = false;
                // check = false;
            } else {
                $(this).parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error');
                //if (i == 0 || i == 2)
                //    result = true;

                //check = false;
            }
        }
    });

    focusOnValidation();
    return result;
}
function NumericInput() {
    var result = true;
    //place a data-isNumericRestricted='true'
    //then via jquery selector apply keyup event here

    $("input[data-isNumericRestricted='true']").each(function (index, a) {
        var val = a.value;
        var re = /^((\d+)(\.\d{0,2})?)$/g;
        var re1 = /^((\d+)(\.\d{0,2})?)/g;

        if (re.test(val)) {
            $(a).removeClass('input-validation-error');
        } else {
            //console.log(val2);
            if (re1.test(val)) {
                result = false;
                $(a).addClass('input-validation-error');
            } else {
                //console.log(isNaN(a.value) && a.value != '.');
                if (isNaN(val) && val != '.') {
                    result = false;

                    $(a).addClass('input-validation-error');
                }
                else {
                    $(a).addClass('input-validation-error');
                    result = false;
                }
            }
        }
    });
    return result;
}

$(document).ready(function () {
    // Validation for numers only
    $("input[data-number='true']").keyup(function () {
        //  var pattern = /^\d+$/;
        var pattern = /^d+(\.[0-9]{1,2})?$/;
        if ($(this).attr("data-readonly") !== "true" && !$.isNumeric($(this).val())) {
            //var searctb = $(this).val();
            //$(this).val(searctb.substring(0, searctb.length - 1));
            $(this).val('');
        } else {
            if ($(this).val().indexOf('-') > -1) {
                $(this).val('');
            }
            $(this).removeClass('input-validation-error');
        }
    })

    //------###### Validations #####-------//

    // Validation for alphabets only
    $("input[data-alpha='true']:visible").keyup(function () {
        var pattern = /\`|\~|\-|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|\s/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\-|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|\s/g, '')
            //newVal = newVal.replace(/[0-9]/g, "")
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    })
    $("input[data-alpha='true']:visible").on('input propertychange paste', function () {
        var pattern = /\`|\~|\-|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\-|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/g, '')
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    // Validation for alphabets and hyphen("-") only
    $("input[data-alphahyphen='true']:visible").keyup(function () {
        var pattern = /\`|\~|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/g, '')
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    })
    $("input[data-alphahyphen='true']:visible").on('input propertychange paste', function () {
        var pattern = /\`|\~|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\_|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\""|\;|\:|[0-9]|\s/g, '')
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    // Validation for alphabets and numbers only
    $("input[data-alphanumber='true']:visible").keyup(function () {
        var pattern = /\`|\~|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\"|\;|\:/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\"|\;|\:/g, '')
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    })
    $("input[data-alphanumber='true']:visible").on('input propertychange paste', function () {
        var pattern = /\`|\~|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\"|\;|\:/;
        if ($(this).attr("data-readonly") !== "true") {
            var newVal = $(this).val().replace(/\`|\~|\!|\@|\#|\$|\%|\^|\&|\*|\(|\)|\+|\=|\[|\{|\]|\}|\||\\|\'|\<|\,|\.|\>|\?|\/|\"|\;|\:/g, '')
            $(this).val(newVal);
        } else {
            $(this).removeClass('input-validation-error');
        }
    });

    $("select[data-required='true']:visible").change(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() == '') {
            $(this).parent().next().next().remove();
            $(this).addClass('input-validation-error');
            $("<span style='color:red;'><small>" + Required + "</small></span>").insertAfter($(this).parent().next())
            result = false;
        } else {
            $(this).parent().next().next().remove();
            $(this).removeClass('input-validation-error');
        }
    });

    $(".DDRequired").change(function () {
        if ($(this).val() == '') {
            $(this).parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
            $("<span class='RequireLable' style='color:red;'><small>" + Required + "</small></span>").insertBefore($(this).parent().children().last())
            $(this).parent().find('.kendo-dropdown-label-custom').prev().first().remove()
            result = false;
            check = false;
        } else {
            $(this).parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error');
            $(this).parent().find('.RequireLable').remove();
        }
        return false;
    });
    $("[minlength]").keypress(function (e) {
        if (typeof $(this).attr("masklength") !== "undefined" && $(this).attr("masklength").length > 0) {
            if (e.which === 32)
                return false;
        }
    })

    $("[maxlength]").keyup(function () {
        if ($(this).attr("data-readonly") !== "true" && $(this).val() != "" && $(this).val().length > $(this).attr("maxlength")) {
            //$(this).addClass('input-validation-error');
            //  $(this).siblings("label").next("span").remove();
            //  $("<span style='color:red;'><small> Maximum " + $(this).attr("maxlength") + " length required</small></span>").insertAfter($(this).siblings("label"))
            return false;
        }
    })

    $('.alertdiv').hover(function () {
        //  $(this).find('.alertdivlisting').toggle();
    });

    //$(".activecheck").toggleClass("active")
    //$("input[type='checkbox']").change(function () {
    //    if (this.checked) {
    //        $(this).parent().siblings(".activecheck").addClass("active");
    //        $(this).parent().siblings(".inactivecheck").removeClass("active");
    //    }
    //    else {
    //        $(this).parent().siblings(".inactivecheck").addClass("active");
    //        $(this).parent().siblings(".activecheck").removeClass("active");
    //    }
    //})

    var result = $("#password-strength");

    $('#passwordn').keyup(function () {
        $(".bar-text").html(checkStrength($('#passwordn').val()))
    })

    function checkStrength(password) {
        //initial strength
        var strength = 0

        if (password.length == 0) {
            result.removeClass()
            return ''
        }
        //if the password length is less than 7, return message.
        //if (password.length < 2) {
        //    result.removeClass()
        //    result.addClass('normal')
        //    return 'Normal'
        //}

        //length is ok, lets continue.

        //if length is 8 characters or more, increase strength value
        if (password.length > 2) strength += 1

        //if password contains both lower and uppercase characters, increase strength value
        if (password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) strength += 1

        //if it has one special character, increase strength value
        if (password.match(/([!,%,&,@,#,$,^,*,?,_,~])/)) strength += 1

        //if it has two special characters, increase strength value
        if (password.match(/"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#\$%\^&\*])(?=.{12,})"/)) strength += 1

        //now we have calculated strength value, we can return messages

        //if value is less than 2
        if (strength <= 2) {
            result.removeClass()
            result.addClass('medium')
            return 'Medium'
        } else if (strength == 3) {
            result.removeClass()
            result.addClass('strong')
            if (password.length > 6) {
                result.removeClass()
                result.addClass('vstrong')
                return 'Very Strong'
            }
            else {
                return 'Strong'
            }
        } else {
            result.removeClass()
            result.addClass('vstrong')
            return 'Very Strong'
        }
    }
    $('#divSearchResult img').bind('contextmenu', function (e) {
        return false;
    });
});

function ShowAlert(message) {
    $('[data-label-pop="true"]').html(message);
    $('#CustomAlert').modal('show');
}

$(".selectuser2").change(function () {
    if ($(this).val() != "0") {
        $(this).prev().addClass("showselectlbl")
    }
    else {
        $(this).prev().removeClass("showselectlbl")
    }
});

(function () {
    // trim polyfill : https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String/Trim
    if (!String.prototype.trim) {
        (function () {
            // Make sure we trim BOM and NBSP
            var rtrim = /^[\s\uFEFF\xA0]+|[\s\uFEFF\xA0]+$/g;
            String.prototype.trim = function () {
                return this.replace(rtrim, '');
            };
        })();
    }

    [].slice.call(document.querySelectorAll('input.input__field,textarea')).forEach(function (inputEl) {
        // in case the input is already filled..
        if (inputEl.value.trim() !== '') {
            classie.add(inputEl.parentNode, 'input--filled');
        }

        // events:
        inputEl.addEventListener('focus', onInputFocus);
        inputEl.addEventListener('blur', onInputBlur);
    });

    function onInputFocus(ev) {
        classie.add(ev.target.parentNode, 'input--filled');
    }

    function onInputBlur(ev) {
        if (ev.target.value.trim() === '') {
            classie.remove(ev.target.parentNode, 'input--filled');
        }
    }
})();

(function (window) {
    'use strict';

    // class helper functions from bonzo https://github.com/ded/bonzo

    function classReg(className) {
        return new RegExp("(^|\\s+)" + className + "(\\s+|$)");
    }

    // classList support for class management
    // altho to be fair, the api sucks because it won't accept multiple classes at once
    var hasClass, addClass, removeClass;

    if ('classList' in document.documentElement) {
        hasClass = function (elem, c) {
            return elem.classList.contains(c);
        };
        addClass = function (elem, c) {
            elem.classList.add(c);
        };
        removeClass = function (elem, c) {
            elem.classList.remove(c);
        };
    }
    else {
        hasClass = function (elem, c) {
            return classReg(c).test(elem.className);
        };
        addClass = function (elem, c) {
            if (!hasClass(elem, c)) {
                elem.className = elem.className + ' ' + c;
            }
        };
        removeClass = function (elem, c) {
            elem.className = elem.className.replace(classReg(c), ' ');
        };
    }

    function toggleClass(elem, c) {
        var fn = hasClass(elem, c) ? removeClass : addClass;
        fn(elem, c);
    }

    var classie = {
        // full names
        hasClass: hasClass,
        addClass: addClass,
        removeClass: removeClass,
        toggleClass: toggleClass,
        // short names
        has: hasClass,
        add: addClass,
        remove: removeClass,
        toggle: toggleClass
    };

    // transport
    if (typeof define === 'function' && define.amd) {
        // AMD
        define(classie);
    } else {
        // browser global
        window.classie = classie;
    }
})(window);

$('.rightselectedplan .planboxmain ').each(function () {
    if ($(this).html().trim().length == 0) {
        $(this).addClass("emptyplandiv");
    }
});

$(function () {
    $('.imgcontainer').on('dragover', function (e) {
        e.preventDefault();
        $(this).addClass('file-over');
        //$('svg path').show();
    });

    $('.imgcontainer').on('dragleave', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).removeClass('file-over');
    });

    $('.imgcontainer').on('drop', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).addClass('file-over').stop(true, true).css({
            background: '#fff'
        });
        $('.progress').toggleClass('complete');
        $('.image-holder').addClass('move');
    });
});

$(document).ready(function () {
    //$(".brokertick").click(function (e) {
    //    $(".addnewbrokermain").show();
    //    e.stopPropagation();
    //});

    //Menu Should remain open if its clicked from navigation
    $('.mm-panels').find('a').not('.mm-fullsubopen').each(function (i, a) {
        $(this).click(function () {
            if ($(this).attr('href') === undefined) {
            } else {
                if ($(this).attr('href').indexOf('#') != -1) {
                } else {
                    try {
                        ClearFilter();
                    }
                    catch (err) {
                        // document.getElementById("demo").innerHTML = err.message;
                    }

                    localStorage["openmenu"] = "yes";
                }
            }
        });
    });
    var optionsMenu = localStorage["openmenu"];

    if (optionsMenu) {
        if (optionsMenu == "yes") {
            $('#my-icon').trigger('click');
            $("#SecondLogin").addClass("lgoutbtnblock");
            localStorage["openmenu"] = "no";
        }
    }

    $(document).click(function (e) {
        if (!$(e.target).is('.addnewbrokermain , .k-dropdown  , .k-list-scroller , #ddlBrokerCompany-list')) {
            //$(".addnewbrokermain").hide();
        }
    });
    NoTabAllowed();
    UserPrivSetter();
});
$("span[id*=multidocicon]").on("click", function () {
    $(".addnewbrokermain").hide();
    $(this).next().show();
})
// Data grid state manage
function saveGridState(gridId, list) {
    if (localStorage["grid-options"]) {
        localStorage.removeItem("grid-options-" + list);
    }
    localStorage["grid-options-" + list] = kendo.stringify($("#" + gridId).data("kendoGrid").getOptions());
}
function setGridState(gridId, list) {
    var options = localStorage["grid-options-" + list];
    if (options) {
        setTimeout(function () {
            $("#" + gridId).data("kendoGrid").setOptions(JSON.parse(options));
        }, 100)

        localStorage.removeItem("grid-options-" + list)
        return options;
    }
}

function NoTabAllowed() {
    $('.disableclass').prop('tabindex', '-1')
}

function focusOnValidation() {
    if ($(".input-validation-error").length > 0) {
        $('html, body').animate({
            scrollTop: $(".input-validation-error:first").offset().top - 70
        }, 1000);
        $('.input-validation-error:first').focus();
    }
}

function UserPrivSetter() {
    if ($('#WritePrivledges').val() == "Deny" || $('#WritePrivledges').val() == "") {
        $('[data-priv="true"]').remove()
        // For Top 4 Products
        $("#ddlSortOrder").prop('disabled', true);
    }

    ////EditProfile
    //if ($('#InnerWritePrivs').val() == "EditProfile") {
    //    $("input").prop('readonly', true);

    //    $("#btnSaveUser").hide();
    //}
    //if ($('#InnerWritePrivs').val() == "Promo") {
    //    $("input").prop('readonly', true);
    //    // For Promo Add Page
    //    $("#StateId").prop('disabled', true);
    //    $("#PromoType").prop('disabled', true);
    //    $("#CommissionType").prop('disabled', true);
    //    var dropdownlist = $("#Brokerpromo").data("kendoDropDownList");
    //    dropdownlist.readonly();
    //    var multiSelect = $("#required").data("kendoMultiSelect");
    //    multiSelect.readonly();

    //}
    //if ($('#InnerWritePrivs').val() == "PromoDisabled") {
    //    $("input").prop('disabled', 'disabled');
    //    // For Promo Add Page
    //    $("#StateId").prop('disabled', true);
    //    $("#PromoType").prop('disabled', true);
    //    $("#CommissionType").prop('disabled', true);
    //    var dropdownlist = $("#Brokerpromo").data("kendoDropDownList");
    //    dropdownlist.readonly();
    //    var multiSelect = $("#required").data("kendoMultiSelect");
    //    multiSelect.readonly();

    //}
    //if ($('#InnerWritePrivs').val() == "BrokerCompanies") {
    //    $("input").prop('disabled', true);
    //}
    //if ($('#InnerWritePrivs').val() == "BrokerList") {
    //    $("input").prop('disabled', true);
    //}
    //if ($('#InnerWritePrivs').val() == "GeneralSettings") {
    //    $("input").prop('disabled', true);
    //    $("#dllkWhTDSP").prop('disabled', true);
    //    $("#dllkWhNonTDSP").prop('disabled', true);
    //    $("#dllkWhNonTDSP").prop('disabled', true);
    //    var EsgExpDate = $("#EsgExpDate").data("kendoDatePicker");
    //    EsgExpDate.readonly();
    //    var ExperianResiExpDate = $("#ExperianResiExpDate").data("kendoDatePicker");
    //    ExperianResiExpDate.readonly();
    //    var ExperianCommExpDate = $("#ExperianCommExpDate").data("kendoDatePicker");
    //    ExperianCommExpDate.readonly();

    //}
    //if ($('#InnerWritePrivs').val() == "Charges") {
    //    $("input").prop('disabled', true);
    //}
    //if ($('#InnerWritePrivs').val() == "Holidays") {
    //    $("input").prop('disabled', true);
    //    var StartDate = $("#StartDate").data("kendoDatePicker");
    //    StartDate.readonly();
    //    var ExpireDate = $("#ExpireDate").data("kendoDatePicker");
    //    ExpireDate.readonly();
    //}
    //  if ($('#InnerWritePrivs').val() == "Users") {
    //      $("input").not('#accessaccordion input').prop('disabled', true);
    //      $("#RoleID").prop('disabled', true);

    //  }
    //  if ($('#InnerWritePrivs').val() == "Ercot") {
    //      $("input").prop('disabled', true);
    //      $("#StatusID").prop('disabled', true);
    //      $("#StatesID").prop('disabled', true);
    //      $("#PremiseType").prop('disabled', true);
    //      $("#POLRCustomerClassID").prop('disabled', true);
    //      $("#TDSPAMSIndicatior").prop('disabled', true);
    //      $("#TDSPID").prop('disabled', true);

    //  }
    //  if ($('#InnerWritePrivs').val() == "Top4Residential") {
    //      $("input").prop('disabled', true);

    //  }
    //  if ($('#InnerWritePrivs').val() == "Templates") {
    //      $("input").prop('disabled', true);
    //      $('#EmailContents').find('iframe').contents().find('body').attr('contenteditable', 'false')

    //  }

    //  if ($('#InnerWritePrivs').val() == "Product") {
    //      $("input").prop('readonly', true);
    //      $("#ProductDetails_EnrollmentTypeId").prop('readonly', true);
    //      $("#ProductDetails_UtilityId").prop('readonly', true);
    //      $("#ProductDetails_ProductTypeID").prop('readonly', true);
    //      $("#ProductDetails_Description").prop('readonly', true);
    //      $("#ProductDetails_ProductCategoryTypeId").prop('readonly', true);
    //      var EFLDate = $("#ProductDetails_EFLDate").data("kendoDatePicker");
    //      EFLDate.readonly();

    //  }
}

function ContextMenuStop(DivId) {
    $('#' + DivId + ' img').bind('contextmenu', function (e) {
        return false;
    });
}

$(window).bind("pageshow", function () {
    var form = $('form').filter('form[name="NoFilterList"]');
    if (form[0] != null) {
        form[0].reset();
    }
});

function ListingHeaderSet(DivId) {
    if ($(DivId).find('tbody').height() <= $(DivId).height()) {
        $(".k-grid-header").addClass("removepaddingtable")
    }
    else {
        $(".k-grid-header").removeClass("removepaddingtable")
    }
}
$(".no-numbers").keydown(function (e) {
    if ((e.which >= 48 && e.which <= 57) || (e.which >= 96 && e.which <= 105)) {
        return false;
    }
    else {
        return true;
    }
});

$(".no-letters").keydown(function (e) {
    if (e.which > 31 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    else {
        return true;
    }
});