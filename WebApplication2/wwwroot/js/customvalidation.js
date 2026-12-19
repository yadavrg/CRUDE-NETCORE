function requiredcheck() {

    var count = 1;
    var flag = "true";
    $(".required").each(function () {
        var resid = this.id;
        try {
            if ($("#" + resid).val() == "") {

                $("#" + resid).addClass("requiredalert");
                flag = "false";

            }
            else {
                if ($("#" + resid).hasClass("requiredalert")) {
                    $("#" + resid).removeClass("requiredalert");
                }

            }
        }
        catch
        {
        }

    });


    if (flag == "false") {

        return false;
    }
    else {

        return true;
    }

}
function ValidateEmail() {

    var flag = "true";
    $(".email").each(function ()
    {

        var resid = this.id;
        try {
            var email = $("#" + resid).val();

            if (email != "")
            {
                var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
                if (!regex.test(email))
                {
                    $("#" + resid).addClass("requiredalert");
                    flag = "false";
                }
                else
                {
                    if ($("#" + resid).hasClass("requiredalert"))
                    {
                        $("#" + resid).removeClass("requiredalert");
                    }
                }

            }
        } catch
        {
        }
   });
    if (flag == "true")
    {
      

        return true;
    }
    else
    {
       
        return false;
    }
}