// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

const sidebar = document.querySelector("#sidebar");
const sidebarToggle = document.querySelector(".sidebar-toggle");
const sidebarOverlay = document.querySelector(".sidebar-overlay");
const sidebarClose = document.querySelector(".sidebar-close");

function closeSidebar() {
    sidebar?.classList.remove("show");
    sidebarOverlay?.classList.remove("show");
    sidebarToggle?.classList.remove("is-hidden");
    sidebarToggle?.setAttribute("aria-expanded", "false");
}

sidebarToggle?.addEventListener("click", () => {
    const isOpen = sidebar?.classList.toggle("show") ?? false;
    sidebarOverlay?.classList.toggle("show", isOpen);
    sidebarToggle.classList.toggle("is-hidden", isOpen);
    sidebarToggle.setAttribute("aria-expanded", isOpen.toString());
});

sidebarOverlay?.addEventListener("click", closeSidebar);
sidebarClose?.addEventListener("click", closeSidebar);

sidebar?.querySelectorAll("a").forEach(link => {
    link.addEventListener("click", closeSidebar);
});

document.addEventListener("keydown", event => {
    if (event.key === "Escape") {
        closeSidebar();
    }
});
