// Ładowany w <head>, zanim strona się narysuje – przywraca zapisane ustawienia dostępności
// (rozmiar tekstu, wysoki kontrast) bez „mignięcia” domyślnego wyglądu.
(function () {
    try {
        var font = localStorage.getItem("cgp-font");
        if (font) document.documentElement.setAttribute("data-font", font);
        if (localStorage.getItem("cgp-contrast") === "1") document.documentElement.classList.add("hc");
    } catch (e) { /* localStorage niedostępny (tryb prywatny) – ustawienia domyślne */ }
})();
