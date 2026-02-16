import $ from jQuery;

export const addEnterKeyPress = (arg, arg1) => {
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