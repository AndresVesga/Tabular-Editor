/* ============================================================
   📦 SCRIPT: CREAR MEDIDAS TOTALYTD PARA MEDIDAS SELECCIONADAS
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Crea una medida TOTALYTD para cada medida seleccionada.
   🔹 Usa la función SAMEPERIODLASTYEAR con la tabla calendario.
   🔹 Asigna la misma carpeta de visualización (Display Folder).
   ============================================================ */

foreach (var m in Selected.Measures)
{
    m.Table.AddMeasure(
        m.Name + " PY", // Nombre de la nueva medida
        "CALCULATE( " + m.DaxObjectName + ", SAMEPERIODLASTYEAR('T_Calendar'[Date]) )",
        m.DisplayFolder
    );
}

Output("\n✅ Medidas TOTALYTD creadas correctamente para las medidas seleccionadas.");
