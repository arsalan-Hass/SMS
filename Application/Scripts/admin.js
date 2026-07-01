$(document).ready(function () {
   


    var pageheight = $(document).height();
    var loginpagelogoheight = $(".topheader").height();
    var footertxtheight = $(".footertxt").height();
    var totalheight = pageheight - loginpagelogoheight - footertxtheight;

    $("input, textarea").on("blur", function () {
        if ($(this).val() !='') {
            $(this).parent().addClass('input--filled');
        } else {
            $(this).parent().removeClass('input--filled');
        }
       
      
    })
    $(".loginpagebody").css("height", totalheight)


  


});