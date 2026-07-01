$(document).ready(function () {


    var $menu = $("#menu").mmenu({
        "slidingSubmenus": false,
        navbar: {
            title: Menutitle
        }

    });
    var $icon = $("#my-icon");
    var API = $menu.data("mmenu");

    $icon.on("click", function () {
  
        API.open();
    });

    API.bind("open:finish", function () {
        setTimeout(function () {
            $icon.addClass("is-active");
        }, 100);
    });
    API.bind("close:finish", function () {
        setTimeout(function () {
            $icon.removeClass("is-active");
        }, 100); 
    });

  
    $('#enrollmentfilterdate').daterangepicker({
       // "autoApply": true,
      //  "autoUpdateInput": false,
      //  "startDate": "10/25/2017",
      //  "endDate": "10/31/2017",
      //  "opens": "left"
    }, function (start, end, label) {
        console.log("New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')");
    });


    

    $('.date-picker').daterangepicker({
        // "autoApply": true,
        //  "autoUpdateInput": false,
        //  "startDate": "10/25/2017",
        //  "endDate": "10/31/2017",
        //  "opens": "left"
    }, function (start, end, label) {
        console.log("New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')");
    });


    $('#effectivefilterdate').daterangepicker({
        // "autoApply": true,
        //  "autoUpdateInput": false,
      //  "startDate": "10/25/2017",
      //  "endDate": "10/31/2017",
        //  "opens": "left"
    }, function (start, end, label) {
        console.log("New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')");
    });

    $('#menu').removeAttr('style');
});

$('input[name="EnrollmentDate"]').on('cancel.daterangepicker', function (ev, picker) {
    $(this).val('');
    $(this).attr({ 'placeholder': 'Select date(s)' })
});

$('input[name="EffectiveDate"]').on('cancel.daterangepicker', function (ev, picker) {
    $(this).val('');
    $(this).attr({ 'placeholder': 'Select date(s)' })
});



$(".selectuser2").change(function () {
    if ($(this).val() != "0") {
        $(this).prev().addClass("showselectlbl")

    }
    else {
        $(this).prev().removeClass("showselectlbl")
    }


});


// $(".alertdiv ").hover(function(){
//     $('.alertdivlisting').show();
// },function(){
//     $('.alertdivlisting').hide();
// });

$(document).ready(function () {
    
});


$(document).ready(function () {
    //$(".activecheck").toggleClass("active")

    //$('.typechecking input[type="checkbox"]').click(function () {

    //    if ($(this).prop("checked") == true) {
    //        $(".activecheck").removeClass("active")
    //        $(".inactivecheck").toggleClass("active")


    //    }

    //    else if ($(this).prop("checked") == false) {
    //        $(".inactivecheck").removeClass("active")
    //        $(".activecheck").toggleClass("active")


    //    }

    //});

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

    $('.Stdimgcontainer').on('dragover', function (e) {
        e.preventDefault();
        $(this).addClass('file-over');
        //$('svg path').show();
    });

    $('.Stdimgcontainer').on('dragleave', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).removeClass('file-over');
    });

    $('.Stdimgcontainer').on('drop', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).addClass('file-over').stop(true, true).css({
            background: '#fff'
        });
        $('.Stdprogress').toggleClass('complete');
        $('.Stdimage-holder').addClass('move');
    });



    var dropzone = document.getElementById("container");

    //FileReaderJS.setupDrop(dropzone, {
    //    readAsDefault: "DataURL",
    //    on: {
    //        load: function (e, file) {
    //            var img = document.getElementById("image-holder");
    //            img.onload = function () {
    //                document.getElementById("image-holder").appendChild(img);
    //            };
    //            img.src = e.target.result;
    //        }
    //    }
    //});

});


$(document).ready(function () {
    var result = $("#password-strength");

    $('#UserPassword').keyup(function () {
        $(".bar-text").html(checkStrength($('#UserPassword').val()))
    })

    function checkStrength(password) {

        //initial strength
        var strength = 0

        if (password.length == 0) {
            result.removeClass()
            return ''
        }
        //if the password length is less than 7, return message.
        if (password.length < 9) {
            result.removeClass()
            result.addClass('normal')
            return 'Weak'
        }

        //length is ok, lets continue.

        //if length is 8 characters or more, increase strength value
        if (password.length > 9) strength += 1

        //if password contains both lower and uppercase characters, increase strength value
        if (password.match(/([a-z].*[A-Z])|([A-Z].*[a-z])/)) strength += 1

        //if it has one special character, increase strength value
        if (password.match(/([!,%,&,@,#,$,^,*,?,_,~])/)) strength += 1

        //if it has two special characters, increase strength value
        if (password.match(/(.*[!,%,&,@,#,$,^,*,?,_,~].*[!,",%,&,@,#,$,^,*,?,_,~])/)) strength += 1

        //now we have calculated strength value, we can return messages

        //if value is less than 2
        if (strength < 2) {
            result.removeClass()
            result.addClass('medium')
            return 'Medium'
        } else if (strength == 2) {
            result.removeClass()
            result.addClass('strong')
            return 'Strong'
        } else {
            result.removeClass()
            result.addClass('vstrong')
            return 'Very Strong'
        }
    }

    $('.imgcontainer').click(function () {
        $('#file-input').click();
        if ($('.removeprofileimg').css('display') == 'block') {
            $('.removeprofileimg').css('display', 'none');
        }
    });
    $('.Stdimgcontainer').click(function () {
        $('#file-input').click();
        if ($('.removeprofileimg').css('display') == 'block') {
            $('.removeprofileimg').css('display', 'none');
        }
    });
})

function encodeImagetoBase64(element) {

    var file = element.files[0];
    if (file.type == 'image/jpeg' || file.type == 'image/gif' || file.type == 'image/png' || file.type == 'image/jpg') {
        var reader = new FileReader();

        var baseString;
        reader.onloadend = function () {
            baseString = reader.result;
        }
        reader.readAsDataURL(file);
        //$('#image-holder').removeAttr('src');
        //$("#PictureSrc").val('');
        var Interval = setInterval(function (e) {

            $('.progress').toggleClass('complete');
            $('#image-holder').attr('src', baseString);
            $('.image-holder').addClass('move');
            $('.Stdimage-holder').addClass('move');
            $("#PictureSrc").val(baseString);
            $('.imgcontainer').addClass('file-over').css({
                background: '#fff'
            });
            $('#PictureSrc').addClass('DataChanged');
            $('.DataChanged').bind(CheckChanges());
            localStorage.setItem("GetImageUrl", $('#PictureSrc').val(reader.result));
            clearInterval(Interval);
        }, 1000)

        if ($('.removeprofileimg').css('display') == 'block') {
            $('.removeprofileimg').css('display', 'none');
        }
    }
    else {
        ShowAlert('selected file is not an image. Please select image file.');
    }

}

function encodeImageSTDtoBase64(element) {

    var file = element.files[0];
    if (file.type == 'image/jpeg' || file.type == 'image/gif' || file.type == 'image/png' || file.type == 'image/jpg') {
        var reader = new FileReader();

        var baseString;
        reader.onloadend = function () {
            baseString = reader.result;
        }
        reader.readAsDataURL(file);
        //$('#image-holder').removeAttr('src');
        //$("#PictureSrc").val('');
        var Interval = setInterval(function (e) {

            $('.progress').toggleClass('complete');
            $('#image-holder').attr('src', baseString);
            $('.image-holder').addClass('move');
            $('.Stdimage-holder').addClass('move');
            $("#PictureSrc").val(baseString);
            $('.imgcontainerSTD').addClass('file-over').css({
                background: '#fff'
            });
            $('#PictureSrc').addClass('DataChanged');
            $('.DataChanged').bind(CheckChanges());
            localStorage.setItem("GetImageUrl", $('#PictureSrc').val(reader.result));
            clearInterval(Interval);
        }, 1000)

        if ($('.removeprofileimg').css('display') == 'block') {
            $('.removeprofileimg').css('display', 'none');
        }
    }
    else {
        ShowAlert('selected file is not an image. Please select image file.');
    }

}