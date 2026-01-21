/* ============================================================
   📦 SCRIPT: MOVER TABLAS NO CLASIFICADAS A "07. OTHER TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Mueve todas las tablas sin grupo asignado al grupo "07. Other Tables".
   🔹 No sobrescribe tablas que ya pertenecen a grupos protegidos.
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoOtros = "07. Other Tables";

// Grupos que no deben tocarse
var gruposProtegidos = new HashSet<string>
{
    "01. Fact Tables",
    "02. Dimension Tables",
    "03. Measure Tables",
    "04. Disconnected Tables",
    "05. Field Parameters",
    "06. Mining Tables",
    "08. RLS"
};

int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoOtros))
{
    var temp = Model.AddTable("__placeholder_OtherTables");
    temp.TableGroup = grupoOtros;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Other Tables.";
    Output($"📁 Grupo '{grupoOtros}' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    string grupoActual = tabla.TableGroup ?? "";

    // Mueve solo si no tiene grupo o está vacío y no pertenece a grupos protegidos
    if (string.IsNullOrWhiteSpace(grupoActual) || !gruposProtegidos.Contains(grupoActual))
    {
        tabla.TableGroup = grupoOtros;
        movidas++;
        Output($"📦 {tabla.Name} → {grupoOtros}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoOtros}': {movidas}");
