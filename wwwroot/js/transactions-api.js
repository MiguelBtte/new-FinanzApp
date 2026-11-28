// Consumo de la API REST desde la página de Movimientos.
// - Registro rápido: GET /api/categories y POST /api/transactions.
// - Eliminar sin recargar: DELETE /api/transactions/{id}.

document.addEventListener("DOMContentLoaded", () => {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const messageBox = document.getElementById("apiMessage");

    // Muestra un mensaje de éxito o error arriba de la lista.
    function showMessage(text, type) {
        messageBox.textContent = text;
        messageBox.className = "alert alert-" + type;
        messageBox.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }

    // Envoltorio de fetch con manejo de errores.
    // Devuelve el JSON de la respuesta (o null si no hay cuerpo).
    // Si algo falla, lanza un Error con un mensaje para el usuario.
    async function apiFetch(url, options = {}) {
        const headers = { "Accept": "application/json", ...options.headers };

        if (options.body) {
            headers["Content-Type"] = "application/json";
        }

        // El servidor exige el token en POST, PUT y DELETE.
        if (tokenInput) {
            headers["RequestVerificationToken"] = tokenInput.value;
        }

        let response;
        try {
            response = await fetch(url, { ...options, headers, credentials: "same-origin" });
        } catch {
            throw new Error("No hay conexión con el servidor. Revisa tu red e intenta de nuevo.");
        }

        if (response.ok) {
            return response.status === 204 ? null : response.json();
        }

        // Errores conocidos.
        if (response.status === 401) {
            window.location.href = "/Account/Login?returnUrl=" + encodeURIComponent(window.location.pathname);
            throw new Error("Tu sesión expiró. Inicia sesión de nuevo.");
        }
        if (response.status === 403) {
            throw new Error("No tienes permiso para hacer esta operación.");
        }
        if (response.status === 404) {
            throw new Error("El movimiento no existe o no te pertenece.");
        }
        if (response.status === 400) {
            throw new Error(await readValidationErrors(response));
        }

        throw new Error("Ocurrió un error en el servidor (" + response.status + "). Intenta más tarde.");
    }

    // Convierte la respuesta 400 de la API en un texto legible.
    // Puede venir como { message } o como ValidationProblemDetails { errors }.
    async function readValidationErrors(response) {
        try {
            const data = await response.json();
            if (data.message) {
                return data.message;
            }
            if (data.errors) {
                return Object.values(data.errors).flat().join(" ");
            }
        } catch {
            // Respuesta sin JSON (por ejemplo, token antifalsificación inválido).
        }
        return "Los datos enviados no son válidos.";
    }

    // ---------- Registro rápido ----------

    const toggle = document.getElementById("quickAddToggle");
    const form = document.getElementById("quickAddForm");
    const typeSelect = document.getElementById("qaType");
    const categorySelect = document.getElementById("qaCategory");

    async function loadCategories() {
        categorySelect.innerHTML = '<option value="">Cargando...</option>';
        try {
            const categories = await apiFetch("/api/categories?type=" + typeSelect.value);
            categorySelect.innerHTML = '<option value="">Selecciona...</option>';

            if (categories.length === 0) {
                categorySelect.innerHTML = '<option value="">No hay categorías activas</option>';
            }

            for (const category of categories) {
                const option = document.createElement("option");
                option.value = category.id;
                option.textContent = category.name;
                categorySelect.appendChild(option);
            }
        } catch (error) {
            categorySelect.innerHTML = '<option value="">Error al cargar</option>';
            showMessage(error.message, "danger");
        }
    }

    toggle.addEventListener("click", () => {
        const hidden = form.classList.toggle("d-none");
        if (!hidden) {
            loadCategories();
        }
    });

    typeSelect.addEventListener("change", loadCategories);

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        // Validación en el navegador; el servidor vuelve a validar.
        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        const body = {
            type: typeSelect.value,
            amount: Number(form.amount.value),
            categoryId: Number(categorySelect.value),
            date: form.date.value,
            description: form.description.value
        };

        const button = form.querySelector("button[type=submit]");
        button.disabled = true;

        try {
            await apiFetch("/api/transactions", { method: "POST", body: JSON.stringify(body) });
            // Se recarga para ver el nuevo movimiento con los filtros actuales.
            window.location.reload();
        } catch (error) {
            showMessage(error.message, "danger");
            button.disabled = false;
        }
    });

    // ---------- Eliminar sin recargar ----------

    for (const deleteForm of document.querySelectorAll(".js-api-delete")) {
        deleteForm.addEventListener("submit", async (event) => {
            event.preventDefault();

            if (!confirm("¿Eliminar este movimiento?")) {
                return;
            }

            const id = deleteForm.dataset.id;
            try {
                await apiFetch("/api/transactions/" + id, { method: "DELETE" });
                removeRow(id);
                showMessage("Movimiento eliminado.", "success");
            } catch (error) {
                showMessage(error.message, "danger");
            }
        });
    }

    // Quita la fila y recalcula los totales que se muestran.
    function removeRow(id) {
        document.querySelector('tr[data-id="' + id + '"]')?.remove();

        const rows = document.querySelectorAll("tr[data-id]");
        if (rows.length === 0) {
            // Sin filas: recargar para mostrar el aviso de lista vacía.
            window.location.reload();
            return;
        }

        let income = 0;
        let expenses = 0;
        for (const row of rows) {
            const amount = Number(row.dataset.amount);
            if (row.dataset.type === "Income") {
                income += amount;
            } else {
                expenses += amount;
            }
        }

        document.getElementById("totalCount").textContent = rows.length;
        document.getElementById("totalIncome").textContent = formatMoney(income);
        document.getElementById("totalExpenses").textContent = formatMoney(expenses);
        document.getElementById("totalBalance").textContent = formatMoney(income - expenses);
    }
});
