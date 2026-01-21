/* ============================================================
   📦 SCRIPT: LIMPIAR Y ESTANDARIZAR COLUMNAS Y MEDIDAS
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Formatea columnas de fecha con formato estándar "dd/mm/yyyy".
   🔹 Desactiva agregación automática en columnas numéricas.
   🔹 Mueve todas las columnas a la carpeta "_columns".
   🔹 Aplica formato "#,0" a medidas sin formato.
   🔹 Copia la expresión DAX a la descripción si está vacía.
   🔹 Mueve medidas sin carpeta a "__KPI".
   ============================================================ */

var sb = new System.Text.StringBuilder();
string newline = Environment.NewLine;

// 🔸 Formato estándar para columnas de fecha
foreach (var c in Model.AllColumns.Where(a => a.DataType == DataType.DateTime))
{
    if (c.FormatString == "Short Date" || c.FormatString == "dd/mm/yyyy" || c.FormatString == "yyyy-mm-dd")
    {
        c.FormatString = "dd/mm/yyyy";
    }
}

// 🔸 Desactivar agregación automática en columnas numéricas
foreach (var c in Model.AllColumns.Where(a =>
    a.DataType == DataType.Int64 ||
    a.DataType == DataType.Decimal ||
    a.DataType == DataType.Double))
{
    c.SummarizeBy = AggregateFunction.None;
}

// 🔸 Mover todas las columnas a una carpeta unificada
foreach (var c in Model.AllColumns)
{
    c.DisplayFolder = "_columns";
}

// 🔸 Ajustes generales de medidas
foreach (var m in Model.AllMeasures)
{
    if (string.IsNullOrEmpty(m.FormatString))
        m.FormatString = "#,0";

    if (string.IsNullOrEmpty(m.Description))
        m.Description = m.Expression;

    if (string.IsNullOrEmpty(m.DisplayFolder))
        m.DisplayFolder = "__KPI";
}

Output("\n✅ Limpieza y estandarización completadas: columnas y medidas actualizadas correctamente.");
