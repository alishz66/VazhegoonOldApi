import $ from 'jquery'
import './Helper.css'
if (!window.zindex)
    window.zindex = 2000;
class TWindow {
    _options = {};
    _overLay = null;
    _box = null;
    constructor(opt) {
        this._options = $.extend({}, {}, opt || { width: "80%", height: "80%" });
    }
    open() {
        var self = this;
        this._overLay = $('<div>').addClass('overlay');
        this._overLay.css({ 'z-index': window.zindex++ });
        this._box = $('<div>').addClass('windowctl').css({ width: $(window).width() * 0.85, height: $(window).height() * 0.85 });
        var hed = $('<div>').addClass('window_hed');
        var cnt = $('<div>').addClass('window_cnt');
        var frame = $('<div>').addClass("window_frame");
        var btnClose = $('<div>').addClass('messageBox_closeBtn').html('×');
        cnt.append(frame);
        btnClose.click(function () {
            self.close();
        });
        hed.append(btnClose);
        this._box.append(hed, cnt);
        this._overLay.css({ 'z-index': window.zindex++ });
        $('body').append(this._overLay, this._box);
        this._box.css({ 'z-index': window.zindex++, 'margin-left': (this._box.width() / -2) + 'px', 'margin-top': (this._box.height()/-2) + 'px' });
        //this._box.draggable({ handle: hed });
        //frame.attr("src", this._options.url);
        //frame.append(ReactDOM.render(
        //    return (
        //        <Route path="/" component={() => <ExcuteProcessDetail />} />
        //        )
        //))
    }
    close() {
        if (this._overLay)
            this._overLay.remove();
        if (this._box)
            this._box.fadeOut(300, function () { this.remove(); });
    }
}
class THelper {
    blockUI(opt) {
        if ($('.block_overlay').length)
            return;
        var def = $.extend({}, opt || {});
        var overlay = $('<div>').addClass("block_overlay");
        var waitBox = $('<div>').addClass("block_waitbox");
        overlay.css('z-index', window.zindex++);
        waitBox.append('<div><div style="text-align:center;"><div class="dotpic1"></div><div class="dotpic2"></div><div class="dotpic1"></div></div>در حال انجام عملیات</div>');
        $('body').append(overlay, waitBox);
        waitBox.css({ 'z-index': window.zindex++, 'margin-left': (waitBox.outerWidth() / -2) + 'px', 'margin-top': (waitBox.outerHeight() / -3) + 'px' });
        //overlay.animate({ opacity: 0.2 }, 100);
        waitBox.animate({ opacity: 1 }, 200);

    }
    unblockUI() {
        $('.block_overlay,.block_waitbox').remove();
    }
    openWindow(opt) {
        var win = new TWindow(opt);
        win.open();
        return win;
    }
}
var Helper = new THelper();
export default Helper;