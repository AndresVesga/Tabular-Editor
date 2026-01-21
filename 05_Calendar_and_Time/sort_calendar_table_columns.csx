/* ============================================================
   📅 SCRIPT: ORDENAR COLUMNAS DE TABLA CALENDARIO
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Permite seleccionar la tabla de calendario desde el modelo.
   🔹 Configura relaciones de ordenación (Sort By Column) entre
     columnas comunes de la tabla calendario.
   🔹 Si alguna columna no existe o falla, continúa el proceso.
   🔹 Al final genera un resumen con errores encontrados.
   ============================================================ */

//////////////////////////////////////////////////////////////
// 1️⃣ Selección de la tabla de calendario
//////////////////////////////////////////////////////////////

// Si el usuario seleccionó una tabla, la usa.
// Si no, se intenta detectar automáticamente una con nombre similar.
var tablaCalendario = Selected.Table ??
                      Model.Tables.FirstOrDefault(t => 
                          t.Name.ToLower().Contains("calendar") || 
                          t.Name.ToLower().Contains("fecha"));

if (tablaCalendario == null)
{
    Error("❌ No se seleccionó ninguna tabla ni se detectó una tabla de calendario automáticamente.");
    return;
}

Output($"📅 Tabla de calendario seleccionada: {tablaCalendario.Name}\n");

//////////////////////////////////////////////////////////////
// 2️⃣ Definición de pares de ordenación
//////////////////////////////////////////////////////////////

var relaciones = new (string Columna, string OrdenarPor)[]
{
    ("Año-MesNumero", "AñoMesNumero"),
    ("Año-NombreMesCorto", "AñoMesNumero"),
    ("Año-Semana", "Año-SemanaOrder"),
    ("MesCortoAño", "AñoMesNumero"),
    ("MesLargoAño", "AñoMesNumero"),
    ("MesNumero", "Month"),
    ("NombreDiaCorto", "Día de la semana"),
    ("NombreDiaLargo", "Día de la semana"),
    ("NombreMesCorto", "MesNumero"),
    ("NombreMesLargo", "Month"),
    ("Week", "Semana"),
    ("Año-Mes Comparable", "AñoMesNumero Comparable"),
    ("Año-SemanaIso Comparable", "AñoSemanaIso Comparable"),
    ("NombreMesCorto Comparable", "MesNumero Comparable"),
    ("MesNumero Comparable", "MesNumero Comparable_Order"),
    ("Semana Comparable", "Semana Comparable_Order")
};

//////////////////////////////////////////////////////////////
// 3️⃣ Aplicación de ordenaciones con manejo de errores
//////////////////////////////////////////////////////////////

int exitos = 0;
var errores = new List<string>();

foreach (var (columna, ordenarPor) in relaciones)
{
    try
    {
        var col = tablaCalendario.Columns[columna] as DataColumn;
        var colOrden = tablaCalendario.Columns[ordenarPor] as DataColumn;

        if (col == null)
        {
            errores.Add($"❌ Columna no encontrada: '{columna}'");
            continue;
        }
        if (colOrden == null)
        {
            errores.Add($"⚠️ Columna de orden no encontrada para '{columna}' → '{ordenarPor}'");
            continue;
        }

        col.SortByColumn = colOrden;
        exitos++;
        Output($"✔ {columna} ordenada por {ordenarPor}");
    }
    catch (Exception ex)
    {
        errores.Add($"⚠️ Error procesando '{columna}': {ex.Message}");
    }
}

//////////////////////////////////////////////////////////////
// 4️⃣ Resumen final
//////////////////////////////////////////////////////////////

Output("\n-----------------------------------------------------------");
Output("📊 RESULTADO FINAL DE ORDENACIÓN");
Output("-----------------------------------------------------------");
Output($"✅ Columnas ordenadas correctamente: {exitos}");
Output($"⚠️ Columnas con errores u omisiones: {errores.Count}");
if (errores.Count > 0)
{
    Output("\n🔎 Detalle de errores:");
    foreach (var e in errores) Output($"   - {e}");
}
Output("-----------------------------------------------------------\n");

