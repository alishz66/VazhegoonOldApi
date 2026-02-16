/// <reference path="jquery.js" />


//----------------------------RootUrl--------------------------------//
window.rootUrl = function (arg) {
    var baseUrl = location.href;
    console.log(baseUrl);
    var rootUrl = baseUrl.substring(0, baseUrl.indexOf('/', 7));
    console.log(rootUrl);
    if (baseUrl.indexOf('localhost') != -1) {
        if (location.port == "" || location.port == undefined) {
            rootUrl = baseUrl.substring(0, baseUrl.indexOf('/', 17));
        }
        else {
            rootUrl = baseUrl.substring(0, baseUrl.indexOf('/', 7));
        };
    }
    else {
        if (baseUrl.substring(7, baseUrl.indexOf('/', 7)).indexOf("Revenue") == -1) {
            rootUrl = baseUrl.substring(0, baseUrl.indexOf('/', 7 + baseUrl.substring(7, baseUrl.indexOf('/', 7)).length + 1));
        }
    }
    if (arg == undefined) return rootUrl + "/";
    else {
        if (arg.indexOf("/") == 0) return rootUrl + arg;
        else return rootUrl + "/" + arg;
    }
}
//----------------------------End RootUrl--------------------------------//


//----------------------------Numeric TextBox--------------------------------//
function returnnumber(evt) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else
            return true;
    }
}

function returnFloatnumber(evt) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39 || keyCode == 46)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39 || keyCode == 46)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else
            return true;
    }
}

function returnRial(arg) {
    var stringLength = $(arg).val().replace(/,/g, "").length;
    var strOrig = $(arg).val().replace(/,/g, "");
    var temp = 0;
    var result = "";
    for (var i = 0; i < stringLength; i++) {
        if (i % 3 == 0 && i != 0) {
            result = "," + strOrig.substring(stringLength - i, stringLength - temp) + result;
            temp = i;
        }
    }
    result = strOrig.substring(0, stringLength - temp) + result;
    $(arg).val(result);
}


function returnToRial(arg) {
    var stringLength = arg.toString().replace(/,/g, "").length;
    var strOrig = arg.toString().replace(/,/g, "");
    var temp = 0;
    var result = "";
    for (var i = 0; i < stringLength; i++) {
        if (i % 3 == 0 && i != 0) {
            result = "," + strOrig.substring(stringLength - i, stringLength - temp) + result;
            temp = i;
        }
    }
    result = strOrig.substring(0, stringLength - temp) + result;
    return result;
}

function disablePaste() {
    if (!parseInt(window.clipboardData.getData("text"))) {
        return false;
    }
    else {
        return true;
    }
}
//----------------------------End Numeric TextBox--------------------------------//


//-------------------DateTextBoxScript--------------------//
function returnnumberforminute(evt, arg) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "5" && keyCode > 57)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 5)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "5" && keyCode > 57)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 2)
            return false;
        else
            return true;
    }
}

function returnnumberforhour(evt, arg) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "2" && keyCode > 51)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 2)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "2" && keyCode > 51)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 2)
            return false;
        else
            return true;
    }
}
function returnnumberforday(evt, arg) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "3" && keyCode > 49)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 3)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && arg.value == "3" && keyCode > 49)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 3)
            return false;
        else
            return true;
    }
}
function returnnumberformonth(evt, arg) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 1)
            return false
        else if (arg.value.length == 1 && arg.value == "1" && keyCode > 50)
            return false;
        else
            return true;
    }
    else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39)
            return true;
        if (parseInt(keyCode) < 48 || parseInt(keyCode) > 57)
            return false;
        else if (arg.value.length == 1 && parseInt(arg.value) > 1)
            return false
        else if (arg.value.length == 1 && arg.value == "1" && keyCode > 50)
            return false;
        else
            return true;
    }
}
function datekeydown(evt, arg) {
    if (window.event) {
        keyCode = window.event.keyCode;
        if (keyCode == 9)
            $(arg).attr('keydown', '0');
        else
            $(arg).attr('keydown', '1');
    } else {
        keyCode = evt.keyCode || evt.which;
        if (keyCode == 9)
            $(arg).attr('keydown', '0');
        else
            $(arg).attr('keydown', '1');
    }
}

function degreeblur(arg) {
    if (arg.value.length == 1)
        arg.value = "0" + arg.value;
    else if (arg.value.length == 0)
        arg.value = "00";
}

function dayblur(arg) {
    if (arg.value.length == 1)
        arg.value = "0" + arg.value;
    else if (arg.value.length == 0)
        arg.value = "01";
    else if (arg.value == "00")
        arg.value = "01";
}
function monthblur(arg) {
    if (arg.value.length == 1)
        arg.value = "0" + arg.value;
    else if (arg.value.length == 0)
        arg.value = "01";
    else if (arg.value == "00")
        arg.value = "01";
}
function timeblur(arg) {
    if (arg.value.length == 1)
        arg.value = "0" + arg.value;
    else if (arg.value.length == 0)
        arg.value = "00";
}
function validateDateTextBox(source, arguments) {
    arguments.IsValid = false;
    arguments.Value = $(source).parent().parent().find('.txtDateYear').val() + "/" + $(source).parent().parent().find('.txtDateMonth').val() + "/" + $(source).parent().parent().find('.txtDateDay').val()
    var maxdate_year = $(source).parent().parent().attr("maxdate").split("/")[0];
    var maxdate_month = $(source).parent().parent().attr("maxdate").split("/")[1];
    var maxdate_day = $(source).parent().parent().attr("maxdate").split("/")[2];
    var mindate_year = $(source).parent().parent().attr("mindate").split("/")[0];
    var mindate_month = $(source).parent().parent().attr("mindate").split("/")[1];
    var mindate_day = $(source).parent().parent().attr("mindate").split("/")[2];
    if ($(source).parent().parent().attr("ED") == "D") {
        arguments.IsValid = true;
        return;
    }
    if (arguments.Value.length != 10) {
        showMessage("فرمت صحيح تاريخ به شكل : روز(2رقم)/ماه(2رقم)/سال(4رقم) مي باشد. مثال :‌1395/01/01", 'Warning', 4500, '', true);
        return;
    }
    for (var index = 0; index < arguments.Value.length; index++) {
        if ((arguments.Value.substring(index, index + 1) != '/' && (index == 4 || index == 7)) || ((index != 4 && index != 7) && isNaN(parseInt(arguments.Value.substring(index, index + 1))))) {
            return;
        }
    }
    var year = (arguments.Value.substring(0, 4));
    var month = (arguments.Value.substring(5, 7));
    var day = (arguments.Value.substring(8, 10));
    if (parseInt(year, 10) < parseInt(mindate_year, 10)) {
        showMessage("فيلد سال بايد حتما چهار رقمي وارد شود. <br /> متال :‌1395/01/01", 'Warning', 4000, '', true);
        return;
    }
    else if (parseInt(year, 10) == parseInt(mindate_year, 10)) {
        if (parseInt(month, 10) < parseInt(mindate_month, 10))
            return;
        else if (parseInt(month, 10) == parseInt(mindate_month, 10))
            if (parseInt(day, 10) < parseInt(mindate_day, 10))
                return;
    }
    if (parseInt(year, 10) > parseInt(maxdate_year, 10)) {
        return;
    }
    else if (parseInt(year, 10) == parseInt(maxdate_year, 10)) {
        if (parseInt(month, 10) > parseInt(maxdate_month, 10))
            return;
        else if (parseInt(month, 10) == parseInt(maxdate_month, 10))
            if (parseInt(day, 10) > parseInt(maxdate_day, 10))
                return;
    }
    if ((year < 1000) || (year > 9999)) {
        showMessage("فيلد سال بايد حتما چهار رقمي وارد شود. <br /> متال :‌1395/01/01", 'Warning', 4000, '', true);
        return;
    }
    if ((month < 1) || (month > 12))
        return;
    if ((day < 1) || (day > 31))
        return;
    if ((month > 6) && (day > 30))
        return;
    if (((year % 4) != 3) && (month == 12) && (day == 30))
        return;
    arguments.IsValid = true;
}
function getDateTextBoxValue(arg) {
    return $("div[cid=" + arg + "] div:first").find(".txtDateYear").val() + "/" + $("div[cid=" + arg + "] div:first").find(".txtDateMonth").val() + "/" + $("div[cid=" + arg + "] div:first").find(".txtDateDay").val();
}
//--------------------------------------------------------------//


//-------------------ListView Checkboxes and Delete Confirm-------------------//
function checkAll(arg) {
    if (arg)
        $("input.chbItem").attr("checked", "checked");
    else
        $("input.chbItem").attr("checked", "");
}
function ListViewConfirmDelete() {
    if ($("input.chbItem:checked").size() < 1)
        return false;
    return confirm("آیا برای حذف مطمئن هستید؟");
}
function ConfirmDelete() {
    return confirm("آیا برای حذف مطمئن هستید؟");
}
function checkCheckBox() {
    return $('.checkBoxColumn input:checked:checked').size() > 0;
}
//---------------------------------------------------------------------------//


//----------------------------BrowserDetect--------------------------------//
var BrowserDetect = {
    init: function () {
        this.browser = this.searchString(this.dataBrowser) || "An unknown browser";
        this.version = this.searchVersion(navigator.userAgent)
			|| this.searchVersion(navigator.appVersion)
			|| "an unknown version";
        this.OS = this.searchString(this.dataOS) || "an unknown OS";
    },
    searchString: function (data) {
        for (var i = 0; i < data.length; i++) {
            var dataString = data[i].string;
            var dataProp = data[i].prop;
            this.versionSearchString = data[i].versionSearch || data[i].identity;
            if (dataString) {
                if (dataString.indexOf(data[i].subString) != -1)
                    return data[i].identity;
            }
            else if (dataProp)
                return data[i].identity;
        }
    },
    searchVersion: function (dataString) {
        var index = dataString.indexOf(this.versionSearchString);
        if (index == -1) return;
        return parseFloat(dataString.substring(index + this.versionSearchString.length + 1));
    },
    dataBrowser: [
		{
		    string: navigator.userAgent,
		    subString: "Chrome",
		    identity: "Chrome"
		},
		{
		    string: navigator.userAgent,
		    subString: "OmniWeb",
		    versionSearch: "OmniWeb/",
		    identity: "OmniWeb"
		},
		{
		    string: navigator.vendor,
		    subString: "Apple",
		    identity: "Safari",
		    versionSearch: "Version"
		},
		{
		    prop: window.opera,
		    identity: "Opera"
		},
		{
		    string: navigator.vendor,
		    subString: "iCab",
		    identity: "iCab"
		},
		{
		    string: navigator.vendor,
		    subString: "KDE",
		    identity: "Konqueror"
		},
		{
		    string: navigator.userAgent,
		    subString: "Firefox",
		    identity: "Firefox"
		},
		{
		    string: navigator.vendor,
		    subString: "Camino",
		    identity: "Camino"
		},
		{		// for newer Netscapes (6+)
		    string: navigator.userAgent,
		    subString: "Netscape",
		    identity: "Netscape"
		},
		{
		    string: navigator.userAgent,
		    subString: "MSIE",
		    identity: "Explorer",
		    versionSearch: "MSIE"
		},
		{
		    string: navigator.userAgent,
		    subString: "Gecko",
		    identity: "Mozilla",
		    versionSearch: "rv"
		},
		{ 		// for older Netscapes (4-)
		    string: navigator.userAgent,
		    subString: "Mozilla",
		    identity: "Netscape",
		    versionSearch: "Mozilla"
		}
    ],
    dataOS: [
		{
		    string: navigator.platform,
		    subString: "Win",
		    identity: "Windows"
		},
		{
		    string: navigator.platform,
		    subString: "Mac",
		    identity: "Mac"
		},
		{
		    string: navigator.userAgent,
		    subString: "iPhone",
		    identity: "iPhone/iPod"
		},
		{
		    string: navigator.platform,
		    subString: "Linux",
		    identity: "Linux"
		}
    ]

};
BrowserDetect.init();
//----------------------------End BrowserDetect--------------------------------//


//----------------------------Ajax Loading Block--------------------------------//
function blockLoading(elmId, options) {
    var bgColor = (options == undefined || options.bgColor == undefined) ? "White" : options.bgColor;
    var imageUrl = (options == undefined || options.imageUrl == undefined) ? rootUrl("Images/Loading-1.gif") : options.imageUrl;
    if (elmId != 'body') {
        //$('#' + elmId + ' select').each(function () { if ($(this).css('display') != 'none') { $(this).css('visibility', 'hidden').attr('hidden', '1'); } });
        $("<div class='divBlockLoading_" + elmId + "' style='z-Index:1000003; background-color:" + bgColor + "; position:absolute; top:0; opacity:0; filter:alpha(opacity=0); text-align:center'><img src='" + imageUrl + "' style='margin-top:auto; margin-bottom:auto' class='imgBlockLoading' /></div>").appendTo('body').width($('#' + elmId).width()).height($('#' + elmId).height()).css('left', $('#' + elmId).position().left).css('top', $('#' + elmId).position().top).css('opacity', '0.6').css('filter', 'alpha(Opacity=60)').show();
        $('.imgBlockLoading').css("margin-top", ($('#' + elmId).height() / 2) - ($('.imgBlockLoading').height() / 2));
        window.onresize = function () { $('.divBlockLoading_' + elmId).width($('#' + elmId).width()).height($('#' + elmId).height()).css('left', $('#' + elmId).position().left).css('top', $('#' + elmId).position().top); }
    }
    if (elmId == 'body') {
        if (BrowserDetect.browser == 'Explorer') {
            $("<div class=divBlock style='z-Index:1000; background-color:" + bgColor + "; position:absolute; top:0; opacity:0; filter:alpha(opacity=0);text-align:center;'><img src='" + imageUrl + "' style='margin-top:auto; margin-bottom:auto;' class='imgBlockLoading' /></div>").appendTo('form').width($('body').width()).height($('body').height()).css('left', $('body').position().left).css('opacity', '0.6').css('filter', 'alpha(Opacity=60)').show();
            $('.imgBlockLoading').css("margin-top", ($('body').height() / 2) - ($('.imgBlockLoading').height() / 2));
            window.onresize = function () { $('.divBlock').width($('body').width()).height($('body').height()).css('left', $('body').position().left); }
        }
        else {
            var pos = ($('body').attr('direction') == 'rtl') ? 'right' : 'left';
            $("<div class=divBlock style='z-Index:1000; background-color:" + bgColor + "; position:absolute; top:0; opacity:0; filter:alpha(opacity=0);text-align:center;'><img src='" + imageUrl + "' style='margin-top:auto; margin-bottom:auto' class='imgBlockLoading' /></div>").appendTo('form').width($(document).width()).height($(document).height()).css(pos, 0).css('opacity', '0.6').css('filter', 'alpha(Opacity=60)').show();
            $('.imgBlockLoading').css("margin-top", ($('body').height() / 2) - ($('.imgBlockLoading').height() / 2));
            window.onresize = function () { $('.divBlock').width($(document).width()).height($(document).height()); }
        }
    }
}
function unblockLoading(elmId) {
    if (elmId == "body") {
        $('.divBlock').remove();
    }
    else {
        $('.divBlockLoading_' + elmId).remove();
    }
}
//----------------------------End Ajax Loading Block--------------------------------//


//----------------------------ShowMessage--------------------------------//
function showMessage(message, type, delay, imageUrl, autoHide) {
    /// <summary>This method used for show messages in top of the page.</summary>
    /// <param name="message" type="String">
    ///     text of message. it can be a plain text or html text.
    ///     Plain Text Sample : this is a Message.
    ///     Html Sample :<b>This is a bold Message</b>
    /// </param>
    /// <param name="type" type="String">
    ///     Message Type.  Message Type must be "Error" or "Warning" or "Information".
    /// </param>
    /// <param name="delay" type="int">
    ///     Delay to hide. after delay message disapear automaticly. this is in miliseccond.
    /// </param>
    /// <param name="imageUrl" type="String">
    ///     Url of image of message. for example : '/Imagefolder/warning.png'
    /// </param>
    /// <param name="autoHide" type="Boolean">
    ///     Auto hide option. if set true message disapear after specified delay.
    /// </param>
    $('.divMessageShow').remove();
    message = message.replace(/Cot99/g, "\"");
    message = message.replace(/Cot98/g, "'");
    autoHide = (autoHide == undefined) ? true : autoHide;
    if (BrowserDetect.browser == 'Explorer' && parseInt(BrowserDetect.version) <= 6) {
        $("<center><div dir='rtl' class='divMessageShow message" + type + "' style='margin-top:2px; margin-right:auto; margin-left:auto; height:50px; position:absolute;bottom:auto;top:expression(eval(document.documentElement.scrollTop));right:auto;left:expression(eval(document.documentElement.scrollLeft+document.documentElement.clientWidth-this.offsetWidth)-(parseInt(this.currentStyle.marginLeft,10)||0)-(parseInt(this.currentStyle.marginRight,10)||0)); z-Index:100001; top:0; text-align:right'><table width='98%' cellpadding=0 cellspacing=0 style='height:40px; padding-right:10px; text-align:right; float:right'><tr><td valign='top' width='40px'><img src='" + rootUrl("/App_Javascript/pngfix.gif") + "' style=\"filter: progid:DXImageTransform.Microsoft.AlphaImageLoader(src='" + imageUrl + "' sizingMethod='scale'); margin-top:7px;\" width='30px' height='30px' /></td><td style='padding-right:5px;padding-top:7px;'><p style='width:90%'>" + message + "</p></td></tr></table>" + ((autoHide) ? "" : ("<img style='float:left; margin:3px; color:red; cursor:pointer;position:absolute' onclick='hideMessage()' src='" + rootUrl("/Images/closeMessage.png") + "' title='بستن'/>")) + "</div></center>").appendTo('form').fadeIn('slow');
    }
    else {
        $("<div dir='rtl' class='divMessageShow message" + type + "' style='margin-top: 2px; margin-right: auto; margin-left: auto; position: fixed; z-index: 100001; top: 20px;left:-500px;width:380px; text-align: right; padding-bottom: 5px;'><table width='98%' cellpadding=0 cellspacing=0 style='height:40px; text-align:right; float:right'><tr><td align='Center' valign='top' style='width:40px'><div class='msgImg msgImg" + type + "'></div></td><td style='padding-right:5px;padding-top:7px;padding-left:15px;'>" + message + "</td></tr></table>" + ((autoHide) ? "" : "<img class='msgImgClose' style='' onclick='hideMessage()' src='" + rootUrl("WebBaseStaticItems/Image/CloseNotif.png") + "' title='بستن'/>") + "</div>").appendTo('body').show().animate({ left: "20px" }, 700, 'easeInOutBack');
    }
    if (autoHide)
        setTimeout("hideMessage()", (delay == undefined || isNaN(parseInt(delay))) ? 3000 : delay);
}
function hideMessage() {
    $('.divMessageShow').animate({ left: "-500px" }, 700, 'easeInOutBack', function () { $(this).remove(); });
}
//----------------------------End ShowMessage--------------------------------//


//--------------------Create sring of elements's values-------------------//
function CreateValuesString(selector, valueAttr, seprator) {
    var resultStr = "";
    $(selector).each(function () {
        resultStr += $(this).attr(valueAttr) + seprator;
    });
    return resultStr;
}

//--------------------Create sring of elements's values-------------------//




//---------------SearchTopBar------------------//
function searchTopBarOver(arg) {
    $(arg).find('.searchTopBar_Right').attr('class', 'searchTopBar_RightH');
    $(arg).find('.searchTopBar_Center').attr('class', 'searchTopBar_CenterH');
    $(arg).find('.searchTopBar_Left').attr('class', 'searchTopBar_LeftH');
}
function searchTopBarOut(arg) {
    $(arg).find('.searchTopBar_RightH').attr('class', 'searchTopBar_Right');
    $(arg).find('.searchTopBar_CenterH').attr('class', 'searchTopBar_Center');
    $(arg).find('.searchTopBar_LeftH').attr('class', 'searchTopBar_Left');
}
function searchTopBarClick(arg) {
    $(arg).next().slideToggle();
    if ($(arg).find('.searchTopBarExpandImg').attr("close") == "1")
        $(arg).find('.searchTopBarExpandImg').attr('src', $(arg).find('.searchTopBarExpandImg').attr('src').toString().replace('Close', 'Open')).attr("close", "0");
    else
        $(arg).find('.searchTopBarExpandImg').attr('src', $(arg).find('.searchTopBarExpandImg').attr('src').toString().replace('Open', 'Close')).attr("close", "1");

}
//---------------SearchTopBar------------------//


//---------------GET SELECTED TEXT--------------//

function getSelectedText() {
    if (window.getSelection)
        return window.getSelection();
    else if (document.getSelection)
        return document.getSelection();
    else if (document.selection)
        return document.selection.createRange().text;
}
//---------------GET SELECTED TEXT--------------//


//------------------Add Handlers-----------------//

$(document).ready(function () {
    $("textarea[maxlength]").bind({
        keydown: function (evt) {
            if (getSelectedText().length > 0) return true;
            var keyCode = evt.keyCode;
            if (keyCode == 8 || keyCode == 9 || keyCode == 13 || keyCode == 37 || keyCode == 39 || keyCode == 17 || keyCode == 46)
                return true;
            if ($(this).val().length >= parseInt($(this).attr("maxlength"), 10)) {
                return false;
            }
        },
        paste: function (evt) {
            alert(evt.clipboardData.setData("text/plain", "aaa"));
            var temp = window.clipboardData.getData("Text");
            var maxLength = parseInt($(this).attr("maxlength"), 10);
            var currentLength = $(this).val().length;
            if (currentLength + window.clipboardData.getData("Text").length >= maxLength) {
                window.clipboardData.setData("Text", temp.substring(0, maxLength - currentLength));
            }
        }
    });
});


//-----------------Handle Press Enter--------------------//
function addEnterKeyPress(arg, arg1) {
    ///	<summary>
    ///		This method use for add enter keypress to a specified textbox
    ///	</summary>
    ///	<param name="arg" type="selector">
    ///		Jquery selector to select texboxes that you want to add enter keypress.
    ///	</param>
    ///	<param name="arg1" type="function">
    ///		 function To Do after enter press.
    ///	</param>    
    $(arg).each(function (i, elm) {
        $(elm).keypress(function (e) {
            if (window.event) {
                e = window.event;
            }
            if (e.keyCode == 13) {
                var targetType = e.originalTarget ? e.originalTarget.type.toLowerCase() : e.srcElement == undefined ? e.target.tagName.toLowerCase() : e.srcElement.tagName.toLowerCase();
                if (targetType != "textarea") {
                    try {
                        e.preventDefault();
                    } catch (e) { }
                    try {
                        e.stopPropagation();
                    }
                    catch (e)
                    { }
                    arg1(elm);
                }
            }
        });
    });
}
$(document).ready(function () {
    $('form input:text').each(function () {
        if ($(this).attr("def") != undefined && $(this).attr("def") != "") {
            $(this).val($(this).attr("def"));
        }
    }).focus(function () {
        if ($(this).attr("def") == this.value) {
            this.value = '';
        }
    }).blur(function () {
        if (this.value == '' && $(this).attr("def") != undefined && $(this).attr("def") != "") {
            this.value = $(this).attr("def");
        }
    });
});

function numericRialTextBox(arg) {
    ///	<summary>
    ///		This method use for numeric currency textbox
    ///	</summary>
    ///	<param name="arg" type="selector">
    ///		Jquery selector.
    ///	</param>
    arg.keypress(function (event) {
        return returnnumber(event)
    });
    arg.keyup(function () {
        returnRial(this);
    });
}
function numericTextBox(arg) {
    ///	<summary>
    ///		This method use for numeric currency textbox
    ///	</summary>
    ///	<param name="arg" type="selector">
    ///		Jquery selector.
    ///	</param>
    arg.keypress(function (event) {
        return returnnumber(event)
    });
}

//function openContractDialog(url) {
//    var $dialog = $('<div id="dialogCt"></div>')
//           .html('<iframe style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
//           .dialog({
//               autoOpen: false,
//               modal: true,
//               height: 600,
//               closeText: "بستن",
//               width: 1000,
//               title: "قرارداد"
//           });
//    $dialog.dialog('open');
//}

function TogglePanel(arg) {
    $(arg).parents('.searchPan_Theme').find('#divSearch').toggle(250, function () {
        if ($(this).parents('.searchPan_Theme').find('.Midd_titBox').hasClass('Midd_titBoxDwn')) {
            $(this).parents('.searchPan_Theme').find('.Midd_titBox').removeClass('Midd_titBoxDwn');
            $("#hdnSearchStat").val("1");

        } else {
            $(this).parents('.searchPan_Theme').find('.Midd_titBox').addClass('Midd_titBoxDwn');
            $("#hdnSearchStat").val("0");
        }
    });
}



function ClientValidate(vlGroup) {
    if (!Page_ClientValidate(vlGroup)) {
        showMessage('فيلدهاي ستاره دار حتما بايد تكميل شوند', 'Error', '3000', '', true);
        Page_BlockSubmit = false;
        return false;

    }
    else {
        return true;
    }
}