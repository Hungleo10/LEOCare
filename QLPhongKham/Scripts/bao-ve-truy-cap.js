(function () {
    "use strict";

    function xuLyTuChoi(sender, args) {
        var response = args.get_response();
        if (!args.get_error() || !response || !response.get_responseAvailable()) {
            return;
        }

        if (response.getResponseHeader("X-LEOCare-Access-Denied") !== "1" &&
            response.getResponseHeader("X-LEOCare-Admin-Denied") !== "1") {
            return;
        }

        var status = response.get_statusCode();
        if (status !== 401 && status !== 403 && status !== 503) {
            return;
        }

        args.set_errorHandled(true);
        if (status === 401) {
            var loginUrl = response.getResponseHeader("X-LEOCare-Login");
            if (loginUrl) {
                window.location.replace(loginUrl);
                return;
            }
        }

        window.alert(response.get_responseData());
    }

    function dangKy() {
        var ajax = window.Sys && window.Sys.WebForms;
        if (!ajax || !ajax.PageRequestManager) {
            return;
        }

        var manager = ajax.PageRequestManager.getInstance();
        if (!manager || manager.leoCareAccessHandlerRegistered) {
            return;
        }

        manager.add_endRequest(xuLyTuChoi);
        manager.leoCareAccessHandlerRegistered = true;
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", dangKy);
    } else {
        dangKy();
    }
})();
