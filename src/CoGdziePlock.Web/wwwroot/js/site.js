// CoGdziePłock – skrypty interfejsu.
// Każda funkcja działa jako „ulepszenie progresywne”: bez JavaScriptu strona pozostaje w pełni użyteczna.
(function () {
    "use strict";

    var root = document.documentElement;

    function store(key, value) {
        try {
            if (value === null) localStorage.removeItem(key); else localStorage.setItem(key, value);
        } catch (e) { /* brak dostępu do localStorage – ustawienie działa do przeładowania strony */ }
    }

    // --- Rozmiar tekstu: A− / A / A+ -------------------------------------------------
    var fontSteps = [-1, 0, 1, 2, 3];
    document.querySelectorAll("[data-font-step]").forEach(function (button) {
        button.addEventListener("click", function () {
            var step = parseInt(button.getAttribute("data-font-step"), 10);
            var current = parseInt(root.getAttribute("data-font") || "0", 10);
            var next = step === 0 ? 0 : current + step;
            next = Math.max(fontSteps[0], Math.min(fontSteps[fontSteps.length - 1], next));
            if (next === 0) { root.removeAttribute("data-font"); store("cgp-font", null); }
            else { root.setAttribute("data-font", String(next)); store("cgp-font", String(next)); }
        });
    });

    // --- Powiązanie komunikatów błędów z polami (czytnik ekranu odczyta błąd) ---------
    document.querySelectorAll("[data-valmsg-for]").forEach(function (span) {
        var field = document.getElementById(span.getAttribute("data-valmsg-for"));
        if (!field) return;
        span.id = field.id + "-error";
        var ids = field.getAttribute("aria-describedby");
        field.setAttribute("aria-describedby", ids ? ids + " " + span.id : span.id);
    });

    // --- Wysoki kontrast ---------------------------------------------------------------
    var contrast = document.getElementById("contrast-toggle");
    if (contrast) {
        contrast.setAttribute("aria-pressed", root.classList.contains("hc") ? "true" : "false");
        contrast.addEventListener("click", function () {
            var on = root.classList.toggle("hc");
            contrast.setAttribute("aria-pressed", on ? "true" : "false");
            store("cgp-contrast", on ? "1" : null);
        });
    }

    // --- Karuzela wyróżnionych wydarzeń (przewijanie tylko na żądanie użytkownika) ---
    document.querySelectorAll("[data-carousel]").forEach(function (carousel) {
        var track = carousel.querySelector(".featured-track");
        var scrollByItem = function (direction) {
            var item = track.querySelector(".featured-item");
            var distance = item ? item.getBoundingClientRect().width + 20 : track.clientWidth;
            track.scrollBy({ left: direction * distance, behavior: "smooth" });
        };
        carousel.querySelector("[data-carousel-prev]").addEventListener("click", function () { scrollByItem(-1); });
        carousel.querySelector("[data-carousel-next]").addEventListener("click", function () { scrollByItem(1); });
        track.addEventListener("keydown", function (e) {
            if (e.key === "ArrowRight") { e.preventDefault(); scrollByItem(1); }
            if (e.key === "ArrowLeft") { e.preventDefault(); scrollByItem(-1); }
        });
    });

    // --- Potwierdzenie operacji nieodwracalnych (usuwanie, blokada konta) ---------------
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            if (!window.confirm(form.getAttribute("data-confirm"))) e.preventDefault();
        });
    });

    // --- Komunikat o cookies --------------------------------------------------------------
    var notice = document.getElementById("cookie-notice");
    if (notice) {
        var dismissed = false;
        try { dismissed = localStorage.getItem("cgp-cookies") === "1"; } catch (e) { dismissed = false; }
        if (!dismissed) notice.hidden = false;
        document.getElementById("cookie-accept").addEventListener("click", function () {
            notice.hidden = true;
            store("cgp-cookies", "1");
        });
    }

    // --- Udostępnianie linku do wydarzenia --------------------------------------------------
    document.querySelectorAll("[data-share-url]").forEach(function (button) {
        button.addEventListener("click", function () {
            var url = button.getAttribute("data-share-url");
            var title = button.getAttribute("data-share-title");
            var status = button.parentElement.querySelector(".share-status");
            if (navigator.share) {
                navigator.share({ title: title, url: url }).catch(function () { /* anulowano */ });
            } else if (navigator.clipboard) {
                navigator.clipboard.writeText(url).then(function () {
                    if (status) status.textContent = "Skopiowano link do schowka.";
                });
            } else if (status) {
                status.textContent = url;
            }
        });
    });

    // --- Formularz wydarzenia: pole ceny tylko dla wydarzeń płatnych ------------------------
    var priceGroup = document.getElementById("price-group");
    var ticketInputs = document.querySelectorAll("[data-ticket-type]");
    function updatePrice() {
        if (!priceGroup) return;
        var checked = document.querySelector("[data-ticket-type]:checked");
        var paid = checked && checked.value === "Paid";
        priceGroup.hidden = !paid;
        var input = priceGroup.querySelector("input");
        if (input) {
            input.required = !!paid;
            // komunikat po polsku zamiast domyślnego „This field is required.”
            input.setAttribute("data-msg-required", "Dla wydarzenia płatnego podaj cenę biletu.");
            if (!paid) input.value = "";
        }
    }
    ticketInputs.forEach(function (input) { input.addEventListener("change", updatePrice); });
    updatePrice();

    // --- Podgląd wybranego plakatu ---------------------------------------------------------
    var posterInput = document.querySelector("[data-poster-input]");
    var preview = document.getElementById("poster-preview");
    if (posterInput && preview) {
        posterInput.addEventListener("change", function () {
            var file = posterInput.files && posterInput.files[0];
            if (!file || !/^image\/(jpeg|png|webp)$/.test(file.type)) return;
            var reader = new FileReader();
            reader.onload = function () { preview.src = reader.result; preview.hidden = false; };
            reader.readAsDataURL(file);
        });
    }

})();
