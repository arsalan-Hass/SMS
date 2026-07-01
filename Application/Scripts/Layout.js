$(document).ready(function () {
    var $menu = $("#menu").mmenu({

        "slidingSubmenus": false,
        navbar: {
            title: "New title"
        }
    });
    var $icon = $("#my-icon");
    var API = $menu.data("mmenu");
    //need to do here.
   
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

    $('#filterdate').daterangepicker({
        "autoApply": true,
        "autoUpdateInput": false,
        "startDate": "10/25/2017",
        "endDate": "10/31/2017",
        "opens": "left"
    }, function (start, end, label) {
       
    });
});






