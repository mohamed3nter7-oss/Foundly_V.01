// Foundly — page interactivity (vanilla JavaScript).
// Form validation itself comes from jQuery unobtrusive validation (_ValidationScriptsPartial),
// driven by the DataAnnotations on the view models.

document.addEventListener("DOMContentLoaded", () => {
    setupPasswordReveal();
    setupToast();
    setupAutoSubmitFilters();
    setupDeleteItem();
    setupToggleStatus();
    setupItemForm();
});

// ---------------------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------------------

// The anti-forgery token rendered by @Html.AntiForgeryToken() in the layout.
// ASP.NET reads it from the "RequestVerificationToken" header.
function antiForgeryToken() {
    const input = document.querySelector("input[name=__RequestVerificationToken]");
    return input ? input.value : "";
}

// POST to an admin action and return its JSON answer ({ ok, message, ... }).
async function postJson(url) {
    const response = await fetch(url, {
        method: "POST",
        headers: { "RequestVerificationToken": antiForgeryToken() }
    });
    let data = {};
    try { data = await response.json(); } catch { /* not JSON */ }
    if (!response.ok || !data.ok) {
        throw new Error(data.message || "Something went wrong. Reload the page and try again.");
    }
    return data;
}

// Dark message at the bottom right (Views/Shared/_AdminLayout.cshtml).
let toastTimer;
function showToast(message) {
    const toast = document.getElementById("toast");
    if (!toast) return;
    document.getElementById("toast-text").textContent = message;
    toast.hidden = false;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => { toast.hidden = true; }, 4000);
}

// A toast rendered by the server (after Create / Edit) hides itself after a few seconds.
function setupToast() {
    const toast = document.getElementById("toast");
    if (toast && !toast.hidden) toastTimer = setTimeout(() => { toast.hidden = true; }, 4000);
}

// ---------------------------------------------------------------------------
// Password fields: eye button (Login, Register)
// ---------------------------------------------------------------------------

// Shows/hides every password field in the same form,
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

// ---------------------------------------------------------------------------
// Manage Items: filters submit by themselves
// ---------------------------------------------------------------------------

function setupAutoSubmitFilters() {
    document.querySelectorAll("form[data-autosubmit]").forEach((form) => {
        form.querySelectorAll("select").forEach((select) => {
            select.addEventListener("change", () => form.submit());
        });
    });
}

// ---------------------------------------------------------------------------
// Manage Items: delete without reloading the page
// ---------------------------------------------------------------------------

function setupDeleteItem() {
    const dialog = document.getElementById("delete-dialog");
    if (!dialog) return;

    let row = null; // the table row being deleted
    const confirmButton = dialog.querySelector("[data-dialog-confirm]");

    const open = (tr) => {
        row = tr;
        dialog.querySelector("[data-dialog-img]").src = tr.dataset.img;
        dialog.querySelector("[data-dialog-name]").textContent = tr.dataset.name;
        dialog.querySelector("[data-dialog-ref]").textContent = tr.dataset.ref;
        dialog.hidden = false;
        dialog.querySelector("[data-dialog-cancel]").focus();
    };
    const close = () => {
        dialog.hidden = true;
        confirmButton.disabled = false;
        row = null;
    };

    document.querySelectorAll("[data-delete]").forEach((button) => {
        button.addEventListener("click", () => open(button.closest("tr")));
    });

    dialog.querySelector("[data-dialog-cancel]").addEventListener("click", close);
    dialog.addEventListener("click", (e) => { if (e.target === dialog) close(); }); // click outside the box
    document.addEventListener("keydown", (e) => { if (e.key === "Escape" && !dialog.hidden) close(); });

    confirmButton.addEventListener("click", async () => {
        if (!row) return;
        const tr = row;
        confirmButton.disabled = true;
        try {
            const result = await postJson(`/Admin/Delete/${tr.dataset.id}`);
            close();
            // Fade the row out, then remove it and update the counters
            tr.classList.add("is-removing");
            setTimeout(() => {
                tr.remove();
                updateItemCounts(-1);
            }, 250);
            showToast(result.message);
        } catch (error) {
            close();
            showToast(error.message);
        }
    });
}

function updateItemCounts(change) {
    const shown = document.querySelector("[data-shown-count]");
    const total = document.querySelector("[data-total-count]");
    if (shown) shown.textContent = Math.max(0, Number(shown.textContent) + change);
    if (total) total.textContent = Math.max(0, Number(total.textContent) + change);
    const empty = document.querySelector("[data-empty-row]");
    if (empty) empty.hidden = document.querySelectorAll("[data-item-row]").length > 0;
}

// ---------------------------------------------------------------------------
// Manage Items: click a status badge to switch Available <-> Claimed
// ---------------------------------------------------------------------------

function setupToggleStatus() {
    document.querySelectorAll("[data-toggle-status]").forEach((badge) => {
        badge.addEventListener("click", async () => {
            const tr = badge.closest("tr");
            badge.disabled = true;
            try {
                const result = await postJson(`/Admin/ToggleStatus/${tr.dataset.id}`);
                const claimed = result.status === "Claimed";
                badge.textContent = result.status;
                badge.classList.toggle("fd-badge--claimed", claimed);
                badge.classList.toggle("fd-badge--available", !claimed);
                showToast(result.message);
            } catch (error) {
                showToast(error.message);
            } finally {
                badge.disabled = false;
            }
        });
    });
}

// ---------------------------------------------------------------------------
// Add / Edit item form
// ---------------------------------------------------------------------------

const MAX_PHOTO_BYTES = 5 * 1024 * 1024;
const PHOTO_TYPES = ["image/jpeg", "image/png", "image/webp"];

function setupItemForm() {
    const form = document.querySelector("[data-item-form]");
    if (!form) return;

    const input = form.querySelector("[data-photo-input]");
    const drop = form.querySelector("[data-photo-drop]");
    const preview = form.querySelector("[data-photo-preview]");
    const img = form.querySelector("[data-photo-img]");
    const removeFlag = form.querySelector("[data-remove-photo]");
    const photoError = form.querySelector("[data-photo-error]");

    const setPhotoError = (message) => {
        photoError.textContent = message;
        photoError.classList.toggle("field-validation-error", !!message);
        photoError.classList.toggle("field-validation-valid", !message);
    };

    // Show the chosen file before uploading (checks type and size first)
    const usePhoto = (file) => {
        if (!file) return;
        if (!PHOTO_TYPES.includes(file.type)) {
            input.value = "";
            return setPhotoError("Upload a JPG, PNG or WebP image.");
        }
        if (file.size > MAX_PHOTO_BYTES) {
            input.value = "";
            return setPhotoError("The photo is larger than 5 MB.");
        }
        setPhotoError("");
        img.src = URL.createObjectURL(file);
        preview.hidden = false;
        drop.hidden = true;
        removeFlag.value = "false";
    };

    input.addEventListener("change", () => usePhoto(input.files[0]));

    // Drag and drop onto the upload box
    ["dragenter", "dragover"].forEach((type) => drop.addEventListener(type, (e) => {
        e.preventDefault();
        drop.classList.add("fd-upload--drag");
    }));
    ["dragleave", "drop"].forEach((type) => drop.addEventListener(type, () => drop.classList.remove("fd-upload--drag")));
    drop.addEventListener("drop", (e) => {
        e.preventDefault();
        const file = e.dataTransfer.files[0];
        if (!file) return;
        const transfer = new DataTransfer();
        transfer.items.add(file);
        input.files = transfer.files; // so the file is posted with the form
        usePhoto(file);
    });

    // "Remove photo": clears the chosen file, and on Edit marks the saved photo for removal
    form.querySelector("[data-photo-remove]").addEventListener("click", () => {
        input.value = "";
        img.src = "";
        preview.hidden = true;
        drop.hidden = false;
        removeFlag.value = "true";
    });

    // "Fill from a saved office": copies the office's details into the fields
    const officeSelect = form.querySelector("[data-office-select]");
    officeSelect.addEventListener("change", () => {
        const option = officeSelect.selectedOptions[0];
        if (!option.value) return;
        form.querySelector("#OfficeName").value = option.value;
        form.querySelector("#ContactPhone").value = option.dataset.phone;
        form.querySelector("#RetrievalAddress").value = option.dataset.address;
        form.querySelector("#OfficeHours").value = option.dataset.hours;
        // Re-check the filled fields so old error messages disappear
        if (window.jQuery && $(form).validate) {
            ["#OfficeName", "#ContactPhone", "#RetrievalAddress", "#OfficeHours"].forEach((id) => $(id).valid());
        }
    });

    // At least one contact method (the server checks this too)
    const methods = form.querySelectorAll("[data-contact-methods] input[type=checkbox]");
    const methodsError = form.querySelector("[data-methods-error]");
    const checkMethods = () => {
        const ok = [...methods].some((m) => m.checked);
        methodsError.textContent = ok ? "" : "Choose at least one contact method.";
        methodsError.classList.toggle("field-validation-error", !ok);
        methodsError.classList.toggle("field-validation-valid", ok);
        return ok;
    };
    methods.forEach((m) => m.addEventListener("change", checkMethods));
    form.addEventListener("submit", (e) => {
        if (!checkMethods()) e.preventDefault();
    });
}
