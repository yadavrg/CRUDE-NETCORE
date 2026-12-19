
$(document).on("click", "body", function () {
    document.getElementById("htmlbodytag").style.paddingRight = "0px";
});

function getBinaryFlag(number) {

    var ret = [];
    var maxnumver = 1;
    while (maxnumver <= number - 1) {
        maxnumver = maxnumver * 2;
    }
    while (number > 0) {
        if (maxnumver <= number) {
            number = number - maxnumver;
            ret.push(maxnumver);
        }
        maxnumver = maxnumver / 2;
    }
    return ret;
}

window.onload = function () {
    try {
        $.ajax({
            type: "POST",
            url: "/Base/GetNavMenuAndNavMenuItem",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    var lstNavMenu = response.lstNavMenu;
                    var lstNavMenuItem = response.lstNavMenuItem;


                    if (lstNavMenu != null && lstNavMenu.length > 0) {
                        $("#sidemenuui").empty();

                        $("#uitopbar").empty();

                        $("#sidemenuui").append("<li class='nav-item'><a class='nav-link' href='/Home/Allform'><i class='nav-icon icon-speedometer'></i> Dashboard</a></li><li class='nav-title'>Designer</li>");

                        for (var n = 0; n < lstNavMenu.length; n++) {

                            var MenuLocation = getBinaryFlag(lstNavMenu[n].menuLocation);
                            if (MenuLocation.includes(1)) {       /// 1 for side bar

                                /*
                                var li_tag = document.createElement("LI");
                                li_tag.classList = "nav-item nav-dropdown";
                                li_tag.id = "menuId_" + lstNavMenu[n].menuId + "";

                                var a_tag = document.createElement("A");
                                a_tag.classList = "nav-link nav-dropdown-toggle";

                                var i_tag = document.createElement("I");
                                i_tag.classList = "nav-icon icon-" + lstNavMenu[n].glyph;

                                var ul_tag = document.createElement("UL");
                                ul_tag.classList = "nav-dropdown-items";
                                ul_tag.id = "ulmenuid_" + lstNavMenu[n].menuId;

                                a_tag.appendChild(i_tag);
                                a_tag.append(lstNavMenu[n].title);

                                li_tag.appendChild(a_tag);
                                li_tag.appendChild(ul_tag);

                                console.log(li_tag);

                                document.getElementById("sidemenuui").appendChild(li_tag);
                                */

                                $("#sidemenuui").append("<li class='nav-item nav-dropdown' id='menuId_" + lstNavMenu[n].menuId + "'><a class='nav-link nav-dropdown-toggle' href='#' ><i class='nav-icon icon-" + lstNavMenu[n].glyph + "'></i> " + lstNavMenu[n].title + "</a><ul class='nav-dropdown-items' id=ulmenuid_" + lstNavMenu[n].menuId + "></ul></li>");

                                if (lstNavMenuItem != null && lstNavMenuItem.length > 0) {
                                    for (var mi = 0; mi < lstNavMenuItem.length; mi++) {
                                        if (lstNavMenu[n].menuId == lstNavMenuItem[mi].menuID) {

                                            /*
                                            var li_child_tag = document.createElement("LI");
                                            li_child_tag.classList = "nav-item";

                                            var a_child_tag = document.createElement("A");
                                            a_child_tag.classList = "nav-link";
                                            a_child_tag.setAttribute('href', lstNavMenuItem[mi].navUri);

                                            var i_child_tag = document.createElement("i");
                                            i_child_tag.classList = "nav-icon icon-" + lstNavMenuItem[mi].glyph;

                                            a_child_tag.appendChild(i_child_tag);
                                            a_child_tag.append(lstNavMenuItem[mi].label);

                                            li_child_tag.appendChild(a_child_tag);

                                            console.log(li_child_tag);

                                            document.getElementById("ulmenuid_" + lstNavMenuItem[mi].menuID).appendChild(li_child_tag);
                                            */
                                            if (lstNavMenuItem[mi].viewID != null && lstNavMenuItem[mi].viewID != undefined && lstNavMenuItem[mi].viewID > 0) {
                                                $("#ulmenuid_" + lstNavMenuItem[mi].menuID).append("<li class='nav-item'><a class='nav-link' href='/Home/Index/" + lstNavMenuItem[mi].viewID + "'><i class='nav-icon icon-" + lstNavMenuItem[mi].glyph + "'></i> " + lstNavMenuItem[mi].label + "</a></li>");
                                            }
                                            else {
                                                $("#ulmenuid_" + lstNavMenuItem[mi].menuID).append("<li class='nav-item'><a class='nav-link' href='" + lstNavMenuItem[mi].navUri + "'><i class='nav-icon icon-" + lstNavMenuItem[mi].glyph + "'></i> " + lstNavMenuItem[mi].label + "</a></li>");
                                            }
                                        }
                                    }
                                }

                            }
                            if (MenuLocation.includes(2)) {    //// 2 for Top Bar

                                $("#uitopbar").append("<li class='nav-item px-1 dropdown'><a class='nav-link dropdown-toggle mr-md-2' href='#' id='versions' data-toggle='dropdown' aria-haspopup='true' aria-expanded='false'>" + lstNavMenu[n].title + "</a><div class='dropdown-menu dropdown-menu-right' aria-labelledby='versions' id='topmanubar_" + lstNavMenu[n].menuId + "'></div></li>");
                                if (lstNavMenuItem != null && lstNavMenuItem.length > 0) {
                                    for (var mi = 0; mi < lstNavMenuItem.length; mi++) {
                                        if (lstNavMenu[n].menuId == lstNavMenuItem[mi].menuID) {

                                            if (lstNavMenuItem[mi].viewID != null && lstNavMenuItem[mi].viewID != undefined && lstNavMenuItem[mi].viewID > 0) {
                                                $("#topmanubar_" + lstNavMenuItem[mi].menuID).append("<a class='dropdown-item' href='/Home/Index/" + lstNavMenuItem[mi].viewID + "'>" + lstNavMenuItem[mi].label + "</a>");
                                            }
                                            else {
                                                $("#topmanubar_" + lstNavMenuItem[mi].menuID).append("<a class='dropdown-item' href='" + lstNavMenuItem[mi].navUri + "'>" + lstNavMenuItem[mi].label + "</a>");
                                            }
                                        }
                                    }
                                }
                            }
                            if (MenuLocation.includes(4)) {    //// 4 for Opposite side Bar

                            }
                        }

                        $('.nav-dropdown-toggle').dropdown();

                    }
                }
            }
        });
    }
    catch (e) {
        alert(e);
    }
}

