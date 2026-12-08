(function () {
    "use strict";

    var root = document.getElementById("leoAiFloat");
    if (!root || root.getAttribute("data-leo-ai-ready") === "1") {
        return;
    }

    var panel = document.getElementById("leoAiPanel");
    var launcher = document.getElementById("leoAiLauncher");
    var launcherIcon = document.getElementById("leoAiLauncherIcon");
    var closeBtn = document.getElementById("leoAiClose");
    var newBtn = document.getElementById("leoAiNew");
    var messagesEl = document.getElementById("leoAiMessages");
    var inputEl = document.getElementById("leoAiInput");
    var sendBtn = document.getElementById("leoAiSend");
    var consentGate = document.getElementById("leoAiConsentGate");
    var consentBtn = document.getElementById("leoAiConsentBtn");

    if (!panel || !launcher || !launcherIcon || !closeBtn || !newBtn ||
        !messagesEl || !inputEl || !sendBtn || !consentGate || !consentBtn) {
        return;
    }

    root.setAttribute("data-leo-ai-ready", "1");

    var STORAGE_KEY = "leocare.ai.chat.v1";
    var TTL_MS = 30 * 60 * 1000;
    var MAX_MESSAGES = 40;
    var MAX_CHARS = 12000;
    var MAX_INPUT = 1000;
    var STREAM_TIMEOUT = 45000;
    var hoTroStream = !!(window.fetch && window.AbortController &&
        window.ReadableStream && window.TextDecoder);

    var LOI_CHAO =
        "Xin chào! Mình là LEOCare AI. Bạn có thể hỏi về phòng khám, " +
        "bác sĩ, chuyên khoa, dịch vụ, lịch làm việc, tin tức " +
        "hoặc cách đặt lịch khám. " +
        "Vui lòng không nhập thông tin cá nhân hoặc hồ sơ bệnh án.";

    var streamUrl = root.getAttribute("data-stream-url") || "";
    var sessionId = root.getAttribute("data-session-id") || "";
    var consentText = consentGate.querySelector("p");
    if (consentText) {
        consentText.textContent = "Tin nhắn hiện tại và vài lượt gần nhất đã lọc có thể được gửi đến Google Gemini. " +
            "LEOCare giữ ngữ cảnh ngắn hạn để bạn không phải nhắc lại. Không nhập thông tin cá nhân, mật khẩu, OTP hoặc bệnh án.";
    }
    var buocMo = false;
    var state = null;
    var activeRequest = null;
    var requestSerial = 0;
    var conversationSerial = 0;
    var ttlTimer = null;
    var saveTimer = null;
    var streaming = false;
    var goChuTimer = null;
    var goChuState = null;

    try {
        buocMo = new URLSearchParams(window.location.search).get("ai") === "open";
    } catch (e) {
        buocMo = false;
    }

    if (!sessionId) {
        sessionId = taoId();
    }

    function taoId() {
        try {
            if (window.crypto && window.crypto.getRandomValues) {
                var a = new Uint32Array(2);
                window.crypto.getRandomValues(a);
                return a[0].toString(36) + a[1].toString(36);
            }
        } catch (e) {
        }

        return String(Date.now()) + Math.random().toString(36).slice(2);
    }

    function now() {
        return Date.now();
    }

    function taoMaHoiThoai() {
        var bytes = new Uint8Array(16);
        window.crypto.getRandomValues(bytes);
        return Array.prototype.map.call(bytes, function (b) {
            return ("0" + b.toString(16)).slice(-2);
        }).join("");
    }

    function taoTinNhan(role, text, status) {
        return {
            id: taoId(),
            role: role === "user" ? "user" : "assistant",
            text: typeof text === "string" ? text : "",
            ts: now(),
            status: status || "done",
            pinned: false
        };
    }

    function taoTrangThaiMacDinh(isOpen) {
        var greeting = taoTinNhan("assistant", LOI_CHAO, "done");
        greeting.pinned = true;

        return {
            version: 3,
            sessionId: sessionId,
            updatedAt: now(),
            isOpen: !!isOpen,
            consent: false,
            conversationId: taoMaHoiThoai(),
            resetConversation: "",
            messages: [greeting]
        };
    }

    function laTrangTuVanAI() {
        var path = (window.location.pathname || "").toLowerCase();
        return /\/client\/tuvanai(?:\.aspx)?\/?$/.test(path);
    }

    function xoaLuu() {
        try {
            sessionStorage.removeItem(STORAGE_KEY);
        } catch (e) {
        }
    }

    function docTrangThai() {
        var raw = null;

        try {
            raw = sessionStorage.getItem(STORAGE_KEY);
        } catch (e) {
            raw = null;
        }

        if (!raw) {
            return taoTrangThaiMacDinh(laTrangTuVanAI() || buocMo);
        }

        try {
            var s = JSON.parse(raw);

            if (!s || s.version !== 3 || s.sessionId !== sessionId ||
                !s.updatedAt || now() - s.updatedAt > TTL_MS ||
                !/^[0-9a-f]{32}$/.test(s.conversationId || "")) {
                xoaLuu();
                return taoTrangThaiMacDinh(laTrangTuVanAI() || buocMo);
            }

            var trangThai = taoTrangThaiMacDinh(s.isOpen === true || buocMo);
            trangThai.updatedAt = s.updatedAt;
            trangThai.consent = s.consent === true;
            trangThai.conversationId = s.conversationId;
            trangThai.resetConversation = /^[0-9a-f]{32}$/.test(s.resetConversation || "")
                ? s.resetConversation : "";
            return trangThai;
        } catch (e) {
            xoaLuu();
            return taoTrangThaiMacDinh(laTrangTuVanAI() || buocMo);
        }
    }

    function luuTrangThai() {
        if (!state) {
            return;
        }

        state.updatedAt = now();

        try {
            // Nội dung hiển thị chỉ ở bộ nhớ của trang; không lưu transcript thô vào trình duyệt.
            sessionStorage.setItem(STORAGE_KEY, JSON.stringify({
                version: state.version,
                sessionId: state.sessionId,
                updatedAt: state.updatedAt,
                isOpen: state.isOpen,
                consent: state.consent,
                conversationId: state.conversationId,
                resetConversation: state.resetConversation
            }));
        } catch (e) {
        }

        lenLichHetHan();
    }

    function luuSom() {
        if (saveTimer) {
            window.clearTimeout(saveTimer);
        }

        saveTimer = window.setTimeout(function () {
            saveTimer = null;
            luuTrangThai();
        }, 300);
    }

    function lenLichHetHan() {
        if (ttlTimer) {
            window.clearTimeout(ttlTimer);
            ttlTimer = null;
        }

        if (!state) {
            return;
        }

        var conLai = TTL_MS - (now() - state.updatedAt);

        if (conLai <= 0) {
            hetHan();
            return;
        }

        ttlTimer = window.setTimeout(hetHan, conLai);
    }

    function chamHoatDong() {
        if (!state) {
            return;
        }

        state.updatedAt = now();
        lenLichHetHan();
        luuSom();
    }

    function hetHan() {
        conversationSerial++;
        huyRequest();

        state = taoTrangThaiMacDinh(state ? state.isOpen : false);
        state.consent = false;

        apDungConsent();
        veLaiTatCa();
        capNhatNutGui();
        luuTrangThai();
    }

    function trimTrangThai() {
        if (!state) {
            return;
        }

        var total = 0;
        state.messages.forEach(function (m) {
            total += (m.text || "").length;
        });

        while ((state.messages.length > MAX_MESSAGES || total > MAX_CHARS) &&
            state.messages.length > 1) {
            var index = state.messages[0] && state.messages[0].pinned ? 1 : 0;

            if (index >= state.messages.length) {
                break;
            }

            total -= (state.messages[index].text || "").length;
            state.messages.splice(index, 1);
        }
    }

    function dinhDangGio(ts) {
        try {
            return new Date(ts || now()).toLocaleTimeString("vi-VN", {
                hour: "2-digit",
                minute: "2-digit"
            });
        } catch (e) {
            return "";
        }
    }

    function saoChepTinNhan(noiDung, nut) {
        var text = noiDung || "";

        if (!text.trim()) {
            return;
        }

        function baoThanhCong() {
            var icon = nut.querySelector("i");
            if (!icon) {
                return;
            }

            icon.className = "fa-solid fa-check";
            nut.classList.add("is-copied");

            window.setTimeout(function () {
                icon.className = "fa-regular fa-copy";
                nut.classList.remove("is-copied");
            }, 1200);
        }

        function saoChepBangLenh() {
            var vung = document.createElement("textarea");
            vung.value = text;
            vung.setAttribute("readonly", "");
            vung.style.position = "fixed";
            vung.style.opacity = "0";
            document.body.appendChild(vung);
            vung.select();

            try {
                if (document.execCommand("copy")) {
                    baoThanhCong();
                }
            } catch (e) {
            }

            document.body.removeChild(vung);
        }

        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(text)
                .then(baoThanhCong)
                .catch(saoChepBangLenh);
        } else {
            saoChepBangLenh();
        }
    }

    function taoBongBong(m) {
        var wrapper = document.createElement("div");
        wrapper.className = "leo-ai-float-msg " +
            (m.role === "user" ? "is-user" : "is-bot");
        wrapper.setAttribute("data-message-id", m.id);

        if (m.role === "assistant") {
            var avatar = document.createElement("span");
            avatar.className = "leo-ai-float-msg-avatar";

            var avatarIcon = document.createElement("i");
            avatarIcon.className = "fa-solid fa-robot";
            avatar.appendChild(avatarIcon);
            wrapper.appendChild(avatar);
        }

        var content = document.createElement("div");
        content.className = "leo-ai-float-msg-content";

        var bubble = document.createElement("div");
        bubble.className = "leo-ai-float-bubble";

        var text = document.createElement("span");
        text.className = "leo-ai-float-text";
        text.textContent = m.text || "";

        bubble.appendChild(text);
        veLienKet(bubble, m);
        capNhatTrangThaiBongBong(bubble, m);
        content.appendChild(bubble);

        var meta = document.createElement("div");
        meta.className = "leo-ai-float-meta";

        var time = document.createElement("span");
        time.className = "leo-ai-float-time";
        time.textContent = dinhDangGio(m.ts);
        meta.appendChild(time);

        var copy = document.createElement("button");
        copy.type = "button";
        copy.className = "leo-ai-float-copy";
        copy.title = "Sao chép tin nhắn";
        copy.setAttribute("aria-label", "Sao chép tin nhắn");

        var copyIcon = document.createElement("i");
        copyIcon.className = "fa-regular fa-copy";
        copy.appendChild(copyIcon);
        copy.addEventListener("click", function () {
            saoChepTinNhan(m.text, copy);
        });
        meta.appendChild(copy);

        content.appendChild(meta);
        wrapper.appendChild(content);

        return wrapper;
    }

    function capNhatTrangThaiBongBong(bubble, m) {
        var cu = bubble.querySelectorAll(".leo-ai-float-note, .leo-ai-float-typing");
        for (var i = 0; i < cu.length; i++) {
            cu[i].parentNode.removeChild(cu[i]);
        }

        if (m.status === "streaming") {
            var typing = document.createElement("span");
            typing.className = "leo-ai-float-typing";

            for (var j = 0; j < 3; j++) {
                typing.appendChild(document.createElement("span"));
            }

            bubble.appendChild(typing);
        } else if (m.status === "incomplete") {
            var note = document.createElement("span");
            note.className = "leo-ai-float-note";
            note.textContent = "Phản hồi chưa hoàn tất. Bạn có thể hỏi lại.";
            bubble.appendChild(note);
        }
    }

    function veLaiTatCa() {
        dungGoChu(false);
        messagesEl.textContent = "";

        if (!state) {
            return;
        }

        state.messages.forEach(function (m) {
            messagesEl.appendChild(taoBongBong(m));
        });

        cuonXuongCuoi(true);
    }

    function capNhatNoiDungTinNhan(m) {
        var wrapper = messagesEl.querySelector(
            '[data-message-id="' + m.id + '"]');

        if (!wrapper) {
            veLaiTatCa();
            return;
        }

        var text = wrapper.querySelector(".leo-ai-float-text");
        if (text) {
            text.textContent = m.text || "";
        }

        cuonXuongCuoi(false);
    }

    function capNhatTrangThaiTinNhan(m) {
        var wrapper = messagesEl.querySelector(
            '[data-message-id="' + m.id + '"]');

        if (!wrapper) {
            veLaiTatCa();
            return;
        }

        var text = wrapper.querySelector(".leo-ai-float-text");
        if (text && !(goChuState && goChuState.messageId === m.id)) {
            text.textContent = m.text || "";
        }

        var bubble = wrapper.querySelector(".leo-ai-float-bubble");
        if (bubble) {
            capNhatTrangThaiBongBong(bubble, m);
        }

        cuonXuongCuoi(false);
    }

    function cuonXuongCuoi(force) {
        var conCach = messagesEl.scrollHeight -
            messagesEl.scrollTop -
            messagesEl.clientHeight;

        if (force || conCach < 90) {
            messagesEl.scrollTop = messagesEl.scrollHeight;
        }
    }

    function layTextEl(m) {
        var wrapper = messagesEl.querySelector(
            '[data-message-id="' + m.id + '"]');
        return wrapper ? wrapper.querySelector(".leo-ai-float-text") : null;
    }

    function hienThiDayDuTinNhan(m) {
        var text = layTextEl(m);
        if (text) {
            text.textContent = m.text || "";
        }
        cuonXuongCuoi(false);
    }

    function dungGoChu(hoanTat) {
        if (goChuTimer) {
            window.clearInterval(goChuTimer);
            goChuTimer = null;
        }

        if (hoanTat && goChuState && goChuState.el) {
            goChuState.el.textContent = goChuState.text || "";
        }

        goChuState = null;
    }

    function batDauGoChu(m) {
        var text = layTextEl(m);

        if (!text) {
            return;
        }

        if (goChuState && goChuState.messageId !== m.id) {
            dungGoChu(true);
        }

        if (goChuState && goChuState.messageId === m.id) {
            goChuState.text = m.text || "";
            return;
        }

        var words = (m.text || "").match(/\S+\s*/g) || [];
        if (words.length === 0) {
            return;
        }

        goChuState = {
            messageId: m.id,
            el: text,
            text: m.text || "",
            words: words,
            index: 0
        };

        text.textContent = "";

        goChuTimer = window.setInterval(function () {
            if (!goChuState) {
                dungGoChu(false);
                return;
            }

            var wordsMoi = (goChuState.text || "").match(/\S+\s*/g) || [];
            if (wordsMoi.length > goChuState.words.length) {
                goChuState.words = wordsMoi;
            }

            var soTu = Math.max(1,
                Math.ceil(goChuState.words.length / 35));

            goChuState.index = Math.min(
                goChuState.words.length,
                goChuState.index + soTu);

            goChuState.el.textContent =
                goChuState.words.slice(0, goChuState.index).join("");

            cuonXuongCuoi(false);

            if (goChuState.index >= goChuState.words.length) {
                goChuState.el.textContent = goChuState.text || "";
                dungGoChu(false);
            }
        }, 28);
    }

    function apDungConsent() {
        if (!state) {
            return;
        }

        if (state.consent) {
            panel.classList.add("is-consented");
        } else {
            panel.classList.remove("is-consented");
        }
    }

    function capNhatNutGui() {
        var text = inputEl.value.trim();
        var hopLe = !!state && !!state.consent && !!streamUrl && hoTroStream &&
            !streaming && text.length > 0 && text.length <= MAX_INPUT;

        sendBtn.disabled = !hopLe;
    }

    function tuDongGianInput() {
        inputEl.style.height = "auto";
        inputEl.style.height = Math.min(inputEl.scrollHeight, 110) + "px";
    }

    function moPanel(focus, luu) {
        if (!state) {
            state = taoTrangThaiMacDinh(true);
        }

        state.isOpen = true;
        panel.classList.add("is-open");
        panel.setAttribute("aria-hidden", "false");
        launcher.classList.add("is-open");
        launcher.setAttribute("aria-expanded", "true");
        launcher.setAttribute("aria-label", "Đóng trợ lý LEOCare AI");
        launcherIcon.className = "fa-solid fa-xmark";

        if (luu !== false) {
            luuTrangThai();
        }

        capNhatBanPhimAo();
        cuonXuongCuoi(true);

        if (focus) {
            window.setTimeout(function () {
                try {
                    if (state && state.consent) {
                        inputEl.focus();
                    } else {
                        consentBtn.focus();
                    }
                } catch (e) {
                }
            }, 40);
        }
    }

    function dongPanel(luu) {
        if (state) {
            state.isOpen = false;
        }

        panel.classList.remove("is-open");
        panel.setAttribute("aria-hidden", "true");
        panel.style.bottom = "";
        panel.style.height = "";
        panel.style.maxHeight = "";
        launcher.classList.remove("is-open");
        launcher.setAttribute("aria-expanded", "false");
        launcher.setAttribute("aria-label", "Mở trợ lý LEOCare AI");
        launcherIcon.className = "fa-solid fa-robot";

        if (luu !== false) {
            luuTrangThai();
        }

        if (panel.contains(document.activeElement)) {
            try {
                launcher.focus();
            } catch (e) {
            }
        }
    }

    function huyRequest() {
        if (activeRequest && activeRequest.controller) {
            try {
                activeRequest.controller.abort();
            } catch (e) {
            }
        }

        activeRequest = null;
        streaming = false;
        dungGoChu(true);
        capNhatNutGui();
    }

    function laRequestHienTai(requestId, conversationId) {
        return !!activeRequest &&
            activeRequest.id === requestId &&
            activeRequest.conversationId === conversationId &&
            conversationSerial === conversationId;
    }

    function timTinNhan(id) {
        if (!state) {
            return null;
        }

        for (var i = 0; i < state.messages.length; i++) {
            if (state.messages[i].id === id) {
                return state.messages[i];
            }
        }

        return null;
    }

    function chuanHoaLienKet(items) {
        if (!Array.isArray(items)) {
            return [];
        }

        var goc;
        try {
            goc = new URL("../", new URL(streamUrl, window.location.href));
        } catch (e) {
            return [];
        }
        return items.slice(0, 3).filter(function (item) {
            if (!item || typeof item.label !== "string" || !item.label ||
                item.label.length > 80 || typeof item.href !== "string" ||
                !/^\/(?!\/)[^\\?#\s]*\.aspx$/i.test(item.href)) {
                return false;
            }
            try {
                var url = new URL(item.href, window.location.origin);
                if (url.origin !== window.location.origin || url.pathname.indexOf(goc.pathname) !== 0 ||
                    url.search || url.hash) {
                    return false;
                }
                var route = url.pathname.slice(goc.pathname.length);
                return /^(?:Login|QuenMatKhau|Client\/(?:TrangChuBenhNhan|GioiThieu|DangKyBenhNhan|DatLichKham|LichHenCuaToi|HoSoCaNhan|DanhSachBacSi|ChuyenKhoa|DichVuYTe|TinTuc|LienHe))\.aspx$/.test(route);
            } catch (e) {
                return false;
            }
        });
    }

    function veLienKet(bubble, m) {
        if (m.status !== "done" || !m.links || !m.links.length || bubble.querySelector(".leo-ai-float-links")) {
            return;
        }

        var danhSach = document.createElement("div");
        danhSach.className = "leo-ai-float-links";
        m.links.forEach(function (item, index) {
            if (index) {
                danhSach.appendChild(document.createTextNode(" · "));
            }
            var link = document.createElement("a");
            link.href = item.href;
            link.textContent = item.label;
            var muiTen = document.createElement("span");
            muiTen.className = "leo-ai-float-link-arrow";
            muiTen.setAttribute("aria-hidden", "true");
            muiTen.textContent = "\u2197";
            link.appendChild(muiTen);
            danhSach.appendChild(link);
        });
        bubble.appendChild(danhSach);
    }

    function xuLySuKienSSE(block, botMsg, luot) {
        var lines = block.split(/\r?\n/);
        var eventName = "message";
        var dataLines = [];

        lines.forEach(function (line) {
            if (line.indexOf("event:") === 0) {
                eventName = line.substring(6).trim();
            } else if (line.indexOf("data:") === 0) {
                dataLines.push(line.substring(5).trimStart());
            }
        });

        if (dataLines.length === 0) {
            return false;
        }

        var data = JSON.parse(dataLines.join("\n"));

        if (eventName === "done") {
            if (!botMsg.text.trim()) {
                throw new Error("Không nhận được câu trả lời AI hoàn chỉnh.");
            }
            if (!data || data.conversationId !== luot.conversationId) {
                throw new Error("Phiên trò chuyện không khớp. Bạn hãy tải lại trang.");
            }
            state.resetConversation = "";
            botMsg.status = "done";
            botMsg.links = luot.links;
            capNhatTrangThaiTinNhan(botMsg);
            var wrapper = messagesEl.querySelector('[data-message-id="' + botMsg.id + '"]');
            var bubble = wrapper && wrapper.querySelector(".leo-ai-float-bubble");
            if (bubble) {
                veLienKet(bubble, botMsg);
            }
            luuTrangThai();
            return true;
        }

        if (eventName === "error") {
            throw new Error(data.message || "Dịch vụ AI đang bận.");
        }

        if (data && data.text) {
            botMsg.text += data.text;
            luot.links = chuanHoaLienKet(data.links);

            if (data.emergency === true) {
                dungGoChu(true);
                capNhatTrangThaiTinNhan(botMsg);
                hienThiDayDuTinNhan(botMsg);
            } else {
                batDauGoChu(botMsg);
            }

            luuSom();
        }

        return false;
    }

    async function batDauStream(tinNhan, botMsg) {
        var maHoiThoai = state.conversationId;
        var requestId = ++requestSerial;
        var conversationId = conversationSerial;
        var controller = new AbortController();
        var deadline = window.setTimeout(function () {
            try {
                controller.abort();
            } catch (e) {
            }
        }, STREAM_TIMEOUT);

        activeRequest = {
            id: requestId,
            conversationId: conversationId,
            assistantId: botMsg.id,
            controller: controller
        };

        try {
            var body = new URLSearchParams();
            body.append("tinNhan", tinNhan);
            body.append("chatVersion", "3");
            body.append("widgetSession", sessionId);
            body.append("conversationId", maHoiThoai);
            body.append("resetConversation", state.resetConversation);
            body.append("dongY", state && state.consent ? "1" : "0");

            var response = await fetch(streamUrl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded;charset=UTF-8"
                },
                body: body.toString(),
                credentials: "same-origin",
                signal: controller.signal
            });

            if (!laRequestHienTai(requestId, conversationId)) {
                return;
            }

            if (!response.ok) {
                var loi = await response.json().catch(function () { return null; });
                throw new Error(loi && typeof loi.message === "string"
                    ? loi.message
                    : "Dịch vụ AI tạm thời không khả dụng.");
            }

            if (!response.body) {
                throw new Error("Trình duyệt không hỗ trợ đọc phản hồi streaming.");
            }

            var reader = response.body.getReader();
            var decoder = new TextDecoder("utf-8");
            var buffer = "";
            var daXong = false;
            var luot = { conversationId: maHoiThoai, links: [] };

            while (true) {
                var result = await reader.read();
                if (!laRequestHienTai(requestId, conversationId)) {
                    return;
                }

                if (result.done) {
                    break;
                }

                buffer += decoder.decode(result.value, { stream: true });
                // Chuẩn hóa sau khi ghép chunk, giữ CR cuối để ghép đúng CRLF.
                buffer = buffer.replace(/\r\n|\r(?!$)/g, "\n");

                var index;

                while ((index = buffer.indexOf("\n\n")) !== -1) {
                    var block = buffer.substring(0, index);
                    buffer = buffer.substring(index + 2);

                    if (block.trim()) {
                        daXong = xuLySuKienSSE(block, botMsg, luot) || daXong;
                    }

                    if (daXong) {
                        break;
                    }
                }

                if (daXong) {
                    reader.cancel().catch(function () { });
                    break;
                }
            }

            if (!laRequestHienTai(requestId, conversationId)) {
                return;
            }

            if (!daXong && botMsg.status !== "done") {
                throw new Error("Kết nối kết thúc trước khi AI hoàn thành.");
            }
        } catch (error) {
            if (!laRequestHienTai(requestId, conversationId)) {
                return;
            }

            if (botMsg.text.trim()) {
                botMsg.status = "incomplete";
            } else {
                botMsg.status = "error";
                botMsg.text = error.name === "AbortError"
                    ? "Yêu cầu AI đã hết thời gian. Vui lòng thử lại."
                    : (error.message || "Không thể nhận phản hồi AI lúc này. Vui lòng thử lại.");
            }

            capNhatTrangThaiTinNhan(botMsg);
        } finally {
            window.clearTimeout(deadline);

            if (laRequestHienTai(requestId, conversationId)) {
                streaming = false;
                activeRequest = null;

                if (botMsg.status === "streaming") {
                    if (botMsg.text.trim()) {
                        botMsg.status = "incomplete";
                    } else {
                        botMsg.status = "error";
                        botMsg.text = "Không thể nhận phản hồi AI lúc này. Vui lòng thử lại.";
                    }
                }

                capNhatTrangThaiTinNhan(botMsg);
                capNhatNutGui();
                luuTrangThai();
            }
        }
    }

    function guiTinNhan() {
        if (!state || streaming || !state.consent || !streamUrl || !hoTroStream) {
            return;
        }

        var tinNhan = inputEl.value.trim();

        if (!tinNhan || tinNhan.length > MAX_INPUT) {
            return;
        }

        dungGoChu(true);

        var tinNguoiDung = taoTinNhan("user", tinNhan, "done");
        var tinTraLoi = taoTinNhan("assistant", "", "streaming");

        state.messages.push(tinNguoiDung, tinTraLoi);
        trimTrangThai();

        inputEl.value = "";
        tuDongGianInput();
        streaming = true;
        capNhatNutGui();
        veLaiTatCa();
        cuonXuongCuoi(true);
        luuTrangThai();

        batDauStream(tinNhan, tinTraLoi);
    }

    function cuocTroChuyenMoi() {
        var daDongY = !!(state && state.consent);
        var maCu = state && (state.resetConversation || state.conversationId);

        conversationSerial++;
        huyRequest();

        state = taoTrangThaiMacDinh(true);
        state.consent = daDongY;
        state.resetConversation = maCu || "";

        apDungConsent();
        veLaiTatCa();
        capNhatNutGui();
        luuTrangThai();
        moPanel(true, false);
    }

    function xoaTatCa() {
        conversationSerial++;
        huyRequest();

        xoaLuu();
        state = taoTrangThaiMacDinh(false);

        apDungConsent();
        veLaiTatCa();
        capNhatNutGui();
        dongPanel(false);
        xoaLuu();
    }

    function xuLyRoiTrang(ev) {
        if (ev && ev.persisted) {
            return;
        }

        if (activeRequest) {
            var m = timTinNhan(activeRequest.assistantId);
            if (m && m.status === "streaming") {
                m.status = "interrupted";
            }
        }

        if (saveTimer) {
            window.clearTimeout(saveTimer);
            saveTimer = null;
        }

        luuTrangThai();
    }

    function xuLyQuayLai() {
        if (!state) {
            return;
        }

        if (now() - state.updatedAt > TTL_MS) {
            hetHan();
        } else {
            lenLichHetHan();
        }
    }

    function capNhatBanPhimAo() {
        if (!state || !state.isOpen || window.innerWidth > 600) {
            panel.style.bottom = "";
            panel.style.height = "";
            panel.style.maxHeight = "";
            return;
        }

        if (!window.visualViewport) {
            return;
        }

        var keyboard = Math.max(0,
            window.innerHeight - window.visualViewport.height -
            window.visualViewport.offsetTop);

        if (keyboard > 80) {
            panel.style.bottom = (keyboard + 10) + "px";
            panel.style.height = Math.max(280,
                window.visualViewport.height - 20) + "px";
            panel.style.maxHeight = "none";
        } else {
            panel.style.bottom = "";
            panel.style.height = "";
            panel.style.maxHeight = "";
        }
    }

    state = docTrangThai();
    trimTrangThai();
    apDungConsent();
    veLaiTatCa();
    capNhatNutGui();
    tuDongGianInput();

    if (state.isOpen) {
        moPanel(false, false);
        luuTrangThai();
    } else {
        dongPanel(false);
    }

    lenLichHetHan();

    if (buocMo) {
        try {
            window.history.replaceState(null, "",
                window.location.pathname + window.location.hash);
        } catch (e) {
        }
    }

    launcher.addEventListener("click", function () {
        if (state && state.isOpen) {
            dongPanel(true);
        } else {
            moPanel(true, true);
        }
    });

    closeBtn.addEventListener("click", function () {
        dongPanel(true);
    });

    newBtn.addEventListener("click", function () {
        cuocTroChuyenMoi();
    });

    consentBtn.addEventListener("click", function () {
        if (!state) {
            state = taoTrangThaiMacDinh(true);
        }

        state.consent = true;
        state.updatedAt = now();
        apDungConsent();
        luuTrangThai();
        capNhatNutGui();

        window.setTimeout(function () {
            try {
                inputEl.focus();
            } catch (e) {
            }
        }, 40);
    });

    sendBtn.addEventListener("click", function () {
        guiTinNhan();
    });

    inputEl.addEventListener("input", function () {
        tuDongGianInput();
        chamHoatDong();
        capNhatNutGui();
    });

    inputEl.addEventListener("keydown", function (event) {
        if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
            event.preventDefault();
            guiTinNhan();
        }
    });

    inputEl.addEventListener("focus", function () {
        window.setTimeout(capNhatBanPhimAo, 250);
    });

    inputEl.addEventListener("blur", function () {
        window.setTimeout(capNhatBanPhimAo, 250);
    });

    window.addEventListener("resize", capNhatBanPhimAo);

    if (window.visualViewport) {
        window.visualViewport.addEventListener("resize", capNhatBanPhimAo);
        window.visualViewport.addEventListener("scroll", capNhatBanPhimAo);
    }

    document.addEventListener("click", function (event) {
        var node = event.target;

        while (node && node !== document) {
            if (node.getAttribute &&
                node.getAttribute("data-leo-ai-open") === "true") {
                event.preventDefault();
                moPanel(true, true);
                return;
            }

            node = node.parentNode;
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && state && state.isOpen) {
            dongPanel(true);
        }
    });

    window.addEventListener("pagehide", xuLyRoiTrang);
    window.addEventListener("beforeunload", xuLyRoiTrang);
    document.addEventListener("visibilitychange", function () {
        if (!document.hidden) {
            xuLyQuayLai();
        }
    });

    window.LEOCareAI = {
        open: function () {
            moPanel(true, true);
        },
        close: function () {
            dongPanel(true);
        },
        clear: xoaTatCa,
        reset: cuocTroChuyenMoi
    };
})();
