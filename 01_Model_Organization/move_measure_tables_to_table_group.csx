/* ============================================================
   📦 SCRIPT: MOVER TABLAS CON MEDIDAS A "03. MEASURE TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Identifica tablas que contienen medidas en el modelo.
   🔹 Mueve dichas tablas al grupo "03. Measure Tables".
   🔹 Evita sobrescribir grupos protegidos (Fact, Dim, Parameters, RLS).
   🔹 Crea el grupo si no existe (usa placeholder temporal).
   ============================================================ */

string grupoMedidas = "03. Measure Tables";

// Grupos que no deben tocarse
var gruposProtegidos = new HashSet<string>
{
    "01. Fact Tables",
    "02. Dimension Tables",
    "05. Field Parameters",
    "08. RLS"
};

int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoMedidas))
{
    var temp = Model.AddTable("__placeholder_MeasureTables");
    temp.TableGroup = grupoMedidas;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Measure Tables.";
    Output("📁 Grupo '03. Measure Tables' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    if (tabla.Measures.Count > 0)
    {
        var grupoActual = tabla.TableGroup ?? "";

        // Solo mover si no está en un grupo protegido o si no tiene grupo
        if (string.IsNullOrWhiteSpace(grupoActual) || !gruposProtegidos.Contains(grupoActual))
        {
            tabla.TableGroup = grupoMedidas;
            movidas++;
            Output($"📦 {tabla.Name} → {grupoMedidas}");
        }
    }
}

Output($"\n✅ Total de tablas movidas al grupo '03. Measure Tables': {movidas}");
