/* ============================================================
   📦 SCRIPT: REEMPLAZAR TEXTO EN EXPRESIONES DAX
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Reemplaza una cadena de texto dentro de las expresiones DAX de las medidas seleccionadas.
   🔹 Útil para actualizar nombres de tablas, columnas o sistemas en bloque.
   🔹 Solo afecta las medidas actualmente seleccionadas en Tabular Editor.
   ============================================================ */

var FromString = "FE";            // Texto actual dentro de la expresión
var ToString = "Dif Sistemas";    // Texto nuevo

foreach (var m in Selected.Measures)
{
    m.Expression = m.Expression.Replace(FromString, ToString);
}

Output("\n✅ Reemplazo de texto completado en expresiones DAX seleccionadas.");
