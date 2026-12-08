(function () {
    "use strict";

    /** @type {any} */
    var chartLuotKham = null;

    /** @type {any} */
    var chartTrangThai = null;

    /** @type {any} */
    var chartLibrary = Reflect.get(window, "Chart");

    /** @type {any} */
    var ajaxLibrary = Reflect.get(window, "Sys");

    // Hủy biểu đồ cũ
    function huyBieuDo() {
        if (chartLuotKham !== null) {
            chartLuotKham.destroy();
            chartLuotKham = null;
        }

        if (chartTrangThai !== null) {
            chartTrangThai.destroy();
            chartTrangThai = null;
        }
    }

    /**
     * Lấy màu theo trạng thái lịch hẹn
     * @param {string} trangThai
     * @returns {string}
     */
    function layMauTrangThai(trangThai) {
        switch (trangThai) {
            case "Đã hoàn thành":
                return "#10b981";

            case "Đã xác nhận":
                return "#3b82f6";

            case "Chờ xác nhận":
                return "#f59e0b";

            case "Đã hủy":
                return "#ef4444";

            default:
                return "#94a3b8";
        }
    }

    // Vẽ biểu đồ
    function veBieuDo() {
        huyBieuDo();

        var hiddenField =
            document.getElementById("hfDashboardData");

        var canvasLuotKham =
            document.getElementById("dbVisits");

        var canvasTrangThai =
            document.getElementById("dbStatus");

        var warning =
            document.getElementById("dbChartWarning");

        if (!(hiddenField instanceof HTMLInputElement)) {
            return;
        }

        if (!hiddenField.value) {
            return;
        }

        chartLibrary = Reflect.get(window, "Chart");

        if (typeof chartLibrary !== "function") {
            if (warning) {
                warning.textContent =
                    "Không tải được thư viện biểu đồ.";
            }

            return;
        }

        if (warning) {
            warning.textContent = "";
        }

        try {
            /**
             * @type {{
             * VisitLabels: string[],
             * VisitValues: number[],
             * StatusLabels: string[],
             * StatusValues: number[]
             * }}
             */
            var data = JSON.parse(hiddenField.value);

            // BIỂU ĐỒ LƯỢT KHÁM
            if (canvasLuotKham instanceof HTMLCanvasElement) {
                chartLuotKham = new chartLibrary(
                    canvasLuotKham,
                    {
                        type: "bar",

                        data: {
                            labels: data.VisitLabels,

                            datasets: [{
                                label: "Lượt khám",
                                data: data.VisitValues,
                                backgroundColor: "#178f87",
                                borderRadius: 6,
                                maxBarThickness: 38
                            }]
                        },

                        options: {
                            responsive: true,
                            maintainAspectRatio: false,

                            plugins: {
                                legend: {
                                    display: false
                                }
                            },

                            scales: {
                                y: {
                                    beginAtZero: true,

                                    ticks: {
                                        precision: 0
                                    }
                                },

                                x: {
                                    grid: {
                                        display: false
                                    }
                                }
                            }
                        }
                    }
                );
            }

            // BIỂU ĐỒ TRẠNG THÁI
            if (canvasTrangThai instanceof HTMLCanvasElement) {

                var tongLichHen = data.StatusValues.reduce(
                    function (a, b) {
                        return a + b;
                    },
                    0
                );

                var coDuLieu = tongLichHen > 0;

                chartTrangThai = new chartLibrary(
                    canvasTrangThai,
                    {
                        type: "doughnut",

                        data: {
                            labels: coDuLieu
                                ? data.StatusLabels
                                : ["Chưa có lịch hẹn"],

                            datasets: [{
                                data: coDuLieu
                                    ? data.StatusValues
                                    : [1],

                                backgroundColor: coDuLieu
                                    ? data.StatusLabels.map(
                                        layMauTrangThai
                                    )
                                    : ["#e2e8f0"],

                                borderWidth: 3,
                                borderColor: "#ffffff",
                                hoverOffset: 5
                            }]
                        },

                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            cutout: "68%",

                            plugins: {
                                legend: {
                                    position: "bottom",

                                    labels: {
                                        usePointStyle: true,
                                        padding: 15,

                                        font: {
                                            size: 12
                                        }
                                    }
                                },

                                tooltip: {
                                    enabled: coDuLieu
                                }
                            }
                        }
                    }
                );
            }

        } catch (error) {
            console.error("Lỗi Dashboard:", error);

            if (warning) {
                warning.textContent =
                    "Không thể hiển thị dữ liệu biểu đồ.";
            }
        }
    }

    // Khởi tạo Dashboard
    function khoiTao() {
        veBieuDo();

        ajaxLibrary = Reflect.get(window, "Sys");

        // Vẽ lại biểu đồ sau khi UpdatePanel cập nhật
        if (ajaxLibrary &&
            ajaxLibrary.WebForms &&
            ajaxLibrary.WebForms.PageRequestManager) {

            var manager =
                ajaxLibrary.WebForms
                    .PageRequestManager.getInstance();

            manager.add_endRequest(veBieuDo);
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            khoiTao
        );
    } else {
        khoiTao();
    }

})();