/* ============================================================
   📦 SCRIPT: CONVERTIR COLUMNAS DECIMAL → DOUBLE
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Recorre todas las tablas del modelo.
   🔹 Cambia las columnas de tipo Decimal a Double.
   🔹 Muestra en consola cada conversión realizada.
   ============================================================ */

int contador = 0;

foreach (var tabla in Model.Tables)
{
    foreach (var col in tabla.Columns)
    {
        if (col.DataType == DataType.Decimal)
        {
            col.DataType = DataType.Double;
            contador++;
            Output($"✔ Cambiado: {tabla.Name}[{col.Name}] de Decimal → Double");
        }
    }
}

Output($"\n🔁 Total de columnas modificadas: {contador}");
