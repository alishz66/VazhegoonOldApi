import './Messagebox.css'
import $ from 'jquery'
if (!window.zindex)
    window.zindex = 2000;
class TMessageBox {
    show(type, message,buttons) {
        var self = this;
        var overLay = $('<div>').addClass('overlay');
        overLay.css({ 'z-index': window.zindex++ });
        var btns = [];
        var box = $('<div>').addClass('messageBox');
        var hed = $('<div>').addClass('messageBox_hed');
        var cnt = $('<div>').addClass('messageBox_cnt');
        var btnClose = $('<div>').addClass('messageBox_closeBtn').html('×');
        var btnbar = $('<div>').addClass('messageBox_btnbar');
        var messagecnt = $('<div>').addClass('messageBox_messagecnt');
        var messageIcon = $('<div>').addClass('messageBox_icon');
        cnt.append(messageIcon,messagecnt.html(message));
        btnClose.click(function () {
            self.close();
        });
        hed.append(btnClose);
        box.append(hed, cnt, btnbar);
        $('body').append(overLay, box);
        if (buttons == null) {
            btns.push({ text: "تایید", click: function () { self.close(); } });
        }
        if (type === 4) {
            messageIcon.addClass("messageBox_icon_info");
            box.addClass('messageBox_info');
        }
        if (type === 3) {
            messageIcon.addClass("messageBox_icon_warning");
            box.addClass('messageBox_warning');
        }
        else if (type === 2) {
            messageIcon.addClass("messageBox_icon_error");
            box.addClass('messageBox_error');
        }
        else {
            messageIcon.addClass("messageBox_icon_ok");
            box.addClass('messageBox_ok');
        }

        for (var i = 0; i < btns.length; i++) {
            var btn = btns[i];
            btnbar.append($('<button>').addClass('btn btn-default btn-sm').html(btn.text).click(function () {
                btn.click();
            }));
        }
        box.css({
            'margin-top': (box.outerHeight()/-2) + 'px',
            'margin-left': (box.outerWidth() / -2) + 'px',
            'z-index': window.zindex++
        });
    }
    close(){
        $('.overlay').remove();
        $('.messageBox').fadeOut(300, function () { this.remove();});
    }
    showError(message) {
        this.show(2, message);
    }
    showSuccess(message) {
        this.show(1, message);
    }
}
var MessageBox = new TMessageBox(); 
export default MessageBox;