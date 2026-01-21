/* ============================================================
   📦 SCRIPT: CREAR MEDIDAS SUM AUTOMÁTICAS
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Crea una medida SUM por cada columna seleccionada.
   🔹 Asigna el mismo Display Folder y formato "0.00".
   🔹 Documenta la medida y oculta la columna base.
   ============================================================ */

foreach (var c in Selected.Columns)
{
    var newMeasure = c.Table.AddMeasure(
        "Sum of " + c.Name,
        "SUM(" + c.DaxObjectFullName + ")",
        c.DisplayFolder
    );

    newMeasure.FormatString = "0.00";
    newMeasure.Description = 
        "Suma de la columna " + c.DaxObjectFullName + " (creada automáticamente).";

    c.IsHidden = true;
}

Output("\n✅ Medidas SUM creadas y columnas ocultadas correctamente.");
