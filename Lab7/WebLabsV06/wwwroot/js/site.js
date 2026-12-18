(() => {
    const button = document.getElementById("userMenuButton");
    const menu = document.getElementById("userMenu");

    if (!button || !menu) return;

    const closeMenu = () => {
        menu.hidden = true;
        button.setAttribute("aria-expanded", "false");
    };

    button.addEventListener("click", () => {
        const isExpanded = button.getAttribute("aria-expanded") === "true";
        menu.hidden = isExpanded;
        button.setAttribute("aria-expanded", String(!isExpanded));
    });

    document.addEventListener("click", (event) => {
        if (!button.contains(event.target) && !menu.contains(event.target)) {
            closeMenu();
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            closeMenu();
            button.focus();
        }
    });
})();
