/* ============================================================
   📦 SCRIPT: MOVER TABLAS FIELD PARAMETERS A "05. FIELD PARAMETERS"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Detecta tablas que contienen la propiedad extendida "ParameterMetadata".
   🔹 Mueve dichas tablas al grupo "05. Field Parameters".
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoParametros = "05. Field Parameters";
int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoParametros))
{
    var temp = Model.AddTable("__placeholder_FieldParameters");
    temp.TableGroup = grupoParametros;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Field Parameters.";
    Output("📁 Grupo '05. Field Parameters' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas y detecta por Extended Property
foreach (var tabla in Model.Tables)
{
    bool esFieldParameter = tabla.Columns.Any(c =>
    {
        try
        {
            var val = c.GetExtendedProperty("ParameterMetadata");
            return !string.IsNullOrEmpty(val);
        }
        catch
        {
            return false;
        }
    });

    if (esFieldParameter)
    {
        tabla.TableGroup = grupoParametros;
        movidas++;
        Output($"📦 {tabla.Name} → {grupoParametros}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoParametros}': {movidas}");
