// KIWI - site.js

// Toggle the desktop sidebar or the mobile navigation drawer.
function toggleSidebar(event) {
    var sidebar = document.getElementById("sidebar");
    var overlay = document.getElementById("sidebarOverlay");
    var wrapper = document.querySelector(".app-wrapper");
    if (!sidebar || !wrapper) return;

    if (window.matchMedia("(max-width: 992px)").matches) {
        var shouldOpen = event && event.currentTarget === overlay
            ? false
            : !sidebar.classList.contains("open");
        sidebar.classList.toggle("open", shouldOpen);
        if (overlay) overlay.classList.toggle("show", shouldOpen);
        updateSidebarToggle(shouldOpen);
        return;
    }

    setSidebarCollapsed(!wrapper.classList.contains("sidebar-collapsed"));
}

function setSidebarHoverOpen(isOpen) {
    var wrapper = document.querySelector(".app-wrapper");
    if (!wrapper) return;

    wrapper.classList.toggle("sidebar-hover-open", isOpen);
    document.documentElement.classList.toggle("sidebar-hover-open", isOpen);
}

function setSidebarCollapsed(isCollapsed) {
    var wrapper = document.querySelector(".app-wrapper");
    if (!wrapper) return;

    wrapper.classList.toggle("sidebar-collapsed", isCollapsed);
    document.documentElement.classList.toggle("sidebar-collapsed", isCollapsed);
    setSidebarHoverOpen(false);
    window.localStorage.setItem("KIWI-sidebar-collapsed", isCollapsed ? "true" : "false");
    updateSidebarToggle(!isCollapsed);
}

function updateSidebarToggle(isExpanded) {
    var label = isExpanded ? "Hide sidebar" : "Show sidebar";
    [document.querySelector(".mobile-menu-btn"), document.getElementById("sidebarEdgeToggle")].forEach(function (toggle) {
        if (!toggle) return;
        toggle.setAttribute("aria-label", label);
        toggle.setAttribute("title", label);
        toggle.setAttribute("aria-expanded", isExpanded ? "true" : "false");
        var icon = toggle.querySelector("[data-lucide]");
        if (icon) icon.setAttribute("data-lucide", isExpanded ? "panel-left-close" : "panel-left-open");
    });
    var lucideApi = Reflect.get(window, "lucide");
    if (lucideApi) lucideApi.createIcons();
}

document.addEventListener("DOMContentLoaded", function () {

    var sidebar = document.getElementById("sidebar");
    var wrapper = document.querySelector(".app-wrapper");
    var sidebarButton = document.querySelector(".mobile-menu-btn");
    var isMobile = window.matchMedia("(max-width: 992px)").matches;
    var isCollapsed = !isMobile && window.localStorage.getItem("KIWI-sidebar-collapsed") === "true";
    if (wrapper && sidebar) {
        wrapper.classList.toggle("sidebar-collapsed", isCollapsed);
        document.documentElement.classList.toggle("sidebar-collapsed", isCollapsed);
        updateSidebarToggle(isMobile ? sidebar.classList.contains("open") : !isCollapsed);
    }

    var sidebarEdgeToggle = document.getElementById("sidebarEdgeToggle");
    document.querySelectorAll(".mobile-menu-btn, #sidebarEdgeToggle, #sidebarOverlay").forEach(function (control) {
        control.addEventListener("click", function (event) {
            event.preventDefault();
            event.stopPropagation();
            toggleSidebar(event);
        });
    });
    if (sidebarEdgeToggle && sidebar) {
        sidebarEdgeToggle.addEventListener("mouseenter", function () {
            if (!window.matchMedia("(max-width: 992px)").matches && wrapper && wrapper.classList.contains("sidebar-collapsed")) {
                setSidebarHoverOpen(true);
            }
        });
        sidebar.addEventListener("mouseleave", function () {
            if (wrapper && wrapper.classList.contains("sidebar-collapsed")) setSidebarHoverOpen(false);
        });
    }

    window.addEventListener("resize", function () {
        if (window.matchMedia("(max-width: 992px)").matches) {
            if (wrapper) wrapper.classList.remove("sidebar-collapsed");
            document.documentElement.classList.remove("sidebar-collapsed");
            setSidebarHoverOpen(false);
            updateSidebarToggle(!!(sidebar && sidebar.classList.contains("open")));
        } else {
            var collapsed = window.localStorage.getItem("KIWI-sidebar-collapsed") === "true";
            if (wrapper) wrapper.classList.toggle("sidebar-collapsed", collapsed);
            document.documentElement.classList.toggle("sidebar-collapsed", collapsed);
            updateSidebarToggle(!collapsed);
        }
    });

    var planLimitModal = document.getElementById("planLimitModal");
    if (planLimitModal) {
        var backdrop;
        function showPlanLimitModal() {
            planLimitModal.classList.add("show");
            planLimitModal.style.display = "block";
            planLimitModal.setAttribute("aria-modal", "true");
            planLimitModal.removeAttribute("aria-hidden");
            document.body.classList.add("modal-open");
            backdrop = document.createElement("div");
            backdrop.className = "modal-backdrop fade show";
            document.body.appendChild(backdrop);
        }
        function hidePlanLimitModal() {
            planLimitModal.classList.remove("show");
            planLimitModal.style.display = "none";
            planLimitModal.removeAttribute("aria-modal");
            planLimitModal.setAttribute("aria-hidden", "true");
            document.body.classList.remove("modal-open");
            if (backdrop) backdrop.remove();
        }
        document.querySelectorAll('[data-show-plan-limit="true"]').forEach(function (button) {
            button.addEventListener("click", showPlanLimitModal);
        });
        planLimitModal.querySelectorAll('[data-close-plan-limit="true"]').forEach(function (button) {
            button.addEventListener("click", hidePlanLimitModal);
        });
        if (planLimitModal.dataset.autoShow === "true") showPlanLimitModal();
    }

    // Animate numeric workspace metrics without changing the displayed billing data.
    document.querySelectorAll(".health-item strong").forEach(function (element) {
        var target = Number.parseInt(element.textContent, 10);
        if (Number.isNaN(target) || target <= 0) return;

        var start = performance.now();
        var duration = 650;
        function tick(now) {
            var progress = Math.min((now - start) / duration, 1);
            var eased = 1 - Math.pow(1 - progress, 3);
            element.textContent = Math.round(target * eased).toString();
            if (progress < 1) window.requestAnimationFrame(tick);
        }
        element.textContent = "0";
        window.requestAnimationFrame(tick);
    });

    // Close the mobile navigation with Escape and keep the overlay state in sync.
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") {
            var sidebar = document.getElementById("sidebar");
            if (sidebar && sidebar.classList.contains("open")) toggleSidebar();
        }
    });

    // Prevent the decorative search control from submitting or navigating anywhere.
    var search = document.querySelector(".topbar-search input");
    if (search) {
        search.addEventListener("keydown", function (e) {
            if (e.key === "Enter") e.preventDefault();
        });
    }

    // "coming soon" menu entries should not jump the page to the top
    document.querySelectorAll(".coming-soon").forEach(function (link) {
        link.addEventListener("click", function (e) {
            e.preventDefault();
        });
    });

    // close the mobile sidebar after choosing a real link
    document.querySelectorAll("#sidebar a[href]:not([href='#'])").forEach(function (link) {
        link.addEventListener("click", function () {
            var sidebar = document.getElementById("sidebar");
            if (sidebar && sidebar.classList.contains("open")) toggleSidebar();
        });
    });

    // scroll the active menu entry into view inside the sidebar
    var active = document.querySelector("#sidebar .submenu-link.active, #sidebar .menu-link.active");
    if (active && active.scrollIntoView) {
        active.scrollIntoView({ block: "nearest" });
    }

    document.querySelectorAll("[data-export-table]").forEach(function (button) {
        button.addEventListener("click", function () {
            var table = document.getElementById(button.dataset.exportTable);
            if (!table) return;

            var headerRow = table.tHead && table.tHead.rows.length ? table.tHead.rows[0] : null;
            if (!headerRow) return;
            var excludedColumns = new Set(Array.from(headerRow.cells)
                .map(function (cell, index) { return cell.hasAttribute("data-export-ignore") ? index : -1; })
                .filter(function (index) { return index >= 0; }));
            function rowValues(row) {
                var values = [];
                var columnIndex = 0;
                Array.from(row.cells).forEach(function (cell) {
                    var span = cell.colSpan || 1;
                    if (!excludedColumns.has(columnIndex)) {
                        values.push(cell.textContent.replace(/\s+/g, " ").trim());
                    }
                    for (var offset = 1; offset < span; offset++) {
                        if (!excludedColumns.has(columnIndex + offset)) values.push("");
                    }
                    columnIndex += span;
                });
                return values;
            }
            function csvValue(value) {
                if (/^[=+@]/.test(value) || (/^-/.test(value) && !/^-?\d+(?:\.\d+)?$/.test(value))) {
                    value = "'" + value;
                }
                return '"' + value.replace(/"/g, '""') + '"';
            }

            var dataRows = Array.from(table.tBodies).flatMap(function (body) {
                return Array.from(body.rows).filter(function (row) {
                    return !row.hasAttribute("data-export-ignore") &&
                        !(row.cells.length === 1 && row.cells[0].colSpan > 1);
                });
            });
            if (dataRows.length === 0) {
                window.alert("There is no report data to export.");
                return;
            }

            var rows = [rowValues(headerRow)];
            dataRows.forEach(function (row) { rows.push(rowValues(row)); });
            Array.from(table.tFoot ? table.tFoot.rows : []).forEach(function (row) {
                rows.push(rowValues(row));
            });
            var csv = "\uFEFF" + rows.map(function (row) {
                return row.map(csvValue).join(",");
            }).join("\r\n");
            var blob = new Blob([csv], { type: "text/csv;charset=utf-8;" });
            var link = document.createElement("a");
            var heading = document.querySelector(".page-content h2");
            var name = (heading ? heading.textContent : document.title)
                .replace(/\s+/g, " ").trim().toLowerCase()
                .replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "") || "report";
            var downloadUrl = URL.createObjectURL(blob);
            link.href = downloadUrl;
            link.download = name + ".csv";
            document.body.appendChild(link);
            link.click();
            link.remove();
            window.setTimeout(function () { URL.revokeObjectURL(downloadUrl); }, 1000);
        });
    });

    var themeForm = document.getElementById("themeSettingsForm");
    if (themeForm) {
        var themeStatus = document.getElementById("themeSaveStatus");
        var themeOptions = themeForm.querySelectorAll('input[name="modeType"]');
        var previousMode = document.documentElement.dataset.theme === "dark" ? "2" : "1";

        themeOptions.forEach(function (option) {
            option.addEventListener("change", async function () {
                var selectedMode = option.value;
                var token = themeForm.querySelector('input[name="__RequestVerificationToken"]').value;
                var formBody = new URLSearchParams({ modeType: selectedMode, __RequestVerificationToken: token });
                document.documentElement.dataset.theme = selectedMode === "2" ? "dark" : "light";
                themeStatus.textContent = "Saving your preference...";
                themeStatus.classList.remove("is-error");
                themeOptions.forEach(function (item) { item.disabled = true; });

                try {
                    var response = await fetch(themeForm.action, {
                        method: "POST",
                        credentials: "same-origin",
                        headers: { "RequestVerificationToken": token },
                        body: formBody
                    });
                    var result = await response.json();
                    if (!response.ok) throw new Error(result.message || "Unable to save your theme preference.");

                    previousMode = selectedMode;
                    themeStatus.textContent = "Theme preference saved.";
                } catch (error) {
                    document.documentElement.dataset.theme = previousMode === "2" ? "dark" : "light";
                    themeOptions.forEach(function (item) { item.checked = item.value === previousMode; });
                    themeStatus.textContent = error.message || "Unable to save your theme preference.";
                    themeStatus.classList.add("is-error");
                } finally {
                    themeOptions.forEach(function (item) { item.disabled = false; });
                }
            });
        });
    }
});
