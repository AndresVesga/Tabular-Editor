/* ============================================================
   📦 SCRIPT: RENOMBRAR TEXTO EN MEDIDAS SELECCIONADAS
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Reemplaza una cadena de texto específica en los nombres de medidas seleccionadas.
   🔹 Permite cambios masivos rápidos (por ejemplo, nombres de sistemas o etiquetas).
   🔹 Afecta solo las medidas actualmente seleccionadas en Tabular Editor.
   ============================================================ */

var oldString = " Ambos";       // Texto actual a reemplazar
var newString = " Dif Sistemas"; // Nuevo texto

foreach (var m in Selected.Measures)
{
    m.Name = m.Name.Replace(oldString, newString);
}

Output("\n✅ Reemplazo de texto completado en las medidas seleccionadas.");
