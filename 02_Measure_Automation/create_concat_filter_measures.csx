/* ============================================================
   📦 SCRIPT: CREAR MEDIDAS CONCATENADAS POR FILTRO
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Crea una medida por cada columna seleccionada.
   🔹 Muestra los valores concatenados si la columna está filtrada.
   🔹 Si no hay filtro, devuelve "Todos los <NombreColumna>".
   ============================================================ */

// Bucle a través de las columnas seleccionadas
foreach (var c in Selected.Columns)
{
    var newMeasure = c.Table.AddMeasure(
        "FtValues" + c.Name,  // Nombre de la medida
        "IF ( ISFILTERED (" + c.DaxObjectFullName + "), " +
        "CONCATENATE (\"" + c.Name + ": \", " +
        "CONCATENATEX ( VALUES (" + c.DaxObjectFullName + "), " +
        c.DaxObjectFullName + ", \", \") ), " +
        "\"Todos los " + c.Name + "\")",  // Expresión DAX
        c.DisplayFolder                   // Carpeta de visualización
    );

    // Documentación y propiedades
    newMeasure.Description = "Concatena los valores de " + c.DaxObjectFullName + " si están filtrados.";
    newMeasure.DisplayFolder = "_Model";
    newMeasure.Expression = FormatDax(newMeasure.Expression);

    // No se oculta la columna base (puedes cambiar a true si prefieres)
    c.IsHidden = false;
}

Output("\n✅ Medidas concatenadas creadas correctamente para las columnas seleccionadas.");
