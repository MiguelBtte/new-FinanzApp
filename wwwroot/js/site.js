// Funciones compartidas por todas las páginas.

// Colores para los gráficos.
const chartColors = [
    "#0071e3", "#16834a", "#d14b4b", "#f5a623", "#8e44ad",
    "#00a3a3", "#e67e22", "#5d6d7e", "#c0392b", "#27ae60"
];

// Formatea un número como pesos colombianos: 1500000 -> "$ 1.500.000".
function formatMoney(value) {
    return "$ " + Number(value).toLocaleString("es-CO", { maximumFractionDigits: 0 });
}

// En el formulario de movimientos, muestra solo las categorías
// del tipo elegido (Ingreso o Gasto).
document.addEventListener("DOMContentLoaded", () => {
    const typeSelect = document.getElementById("transactionType");
    const categorySelect = document.getElementById("transactionCategory");

    if (!typeSelect || !categorySelect) {
        return;
    }

    function filterCategories() {
        const type = typeSelect.value;

        for (const option of categorySelect.options) {
            // La primera opción ("Selecciona...") no tiene tipo.
            if (!option.dataset.type) {
                continue;
            }

            const matches = option.dataset.type === type;
            option.hidden = !matches;
            option.disabled = !matches;

            // Si la categoría elegida ya no corresponde, se limpia.
            if (!matches && option.selected) {
                categorySelect.value = "";
            }
        }
    }

    typeSelect.addEventListener("change", filterCategories);
    filterCategories();
});
