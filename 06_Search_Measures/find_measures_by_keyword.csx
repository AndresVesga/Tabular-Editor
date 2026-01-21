/* ============================================================
   📦 SCRIPT: BUSCAR MEDIDAS POR PALABRA CLAVE
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Busca una palabra dentro de las expresiones DAX de las medidas.
   🔹 Selecciona automáticamente las coincidencias en el modelo.
   🔹 Muestra la cantidad de resultados encontrados.
   ============================================================ */

// Define la palabra a buscar dentro de las expresiones DAX
string palabraClave = "BONO"; // Cambiar según necesidad

// Filtra las medidas que contienen la palabra clave
var medidasFiltradas = Model.AllMeasures
    .Where(m => m.Expression.Contains(palabraClave, StringComparison.OrdinalIgnoreCase))
    .ToList();

// Si hay resultados, seleccionarlas en Tabular Editor
if (medidasFiltradas.Any())
{
    Info($"Se encontraron {medidasFiltradas.Count} medidas con '{palabraClave}' en la expresión DAX.");
    SelectObjects(medidasFiltradas); // Selecciona las medidas en el UI
}
else
{
    Info($"No se encontraron medidas con la palabra '{palabraClave}' en la expresión DAX.");
}
