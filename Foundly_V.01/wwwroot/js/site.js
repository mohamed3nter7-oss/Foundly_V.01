// Foundly — page interactivity (vanilla JavaScript).
// Form validation itself comes from jQuery unobtrusive validation (_ValidationScriptsPartial),
// driven by the DataAnnotations on the view models.

document.addEventListener("DOMContentLoaded", () => {
    setupPasswordReveal();
});

// Eye button on password fields: shows/hides every password field in the same form,
// so "Password" and "Confirm password" switch together.
function setupPasswordReveal() {
    document.querySelectorAll("[data-reveal]").forEach((button) => {
        button.addEventListener("click", () => {
            const form = button.closest("form");
            const show = button.getAttribute("aria-pressed") !== "true";

            form.querySelectorAll("input.fd-input[type=password], input.fd-input[data-was-password]").forEach((input) => {
                input.dataset.wasPassword = "1";
                input.type = show ? "text" : "password";
            });

            form.querySelectorAll("[data-reveal]").forEach((b) => {
                b.setAttribute("aria-pressed", String(show));
                b.setAttribute("aria-label", show ? "Hide password" : "Show password");
                b.querySelector(".reveal-show").hidden = show;
                b.querySelector(".reveal-hide").hidden = !show;
            });
        });
    });
}
