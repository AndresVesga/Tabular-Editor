/* ============================================================
   📦 SCRIPT: MOVER TABLAS SIN RELACIONES A "04. DISCONNECTED TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Detecta tablas que no participan en ninguna relación.
   🔹 Mueve dichas tablas al grupo "04. Disconnected Tables".
   🔹 No sobrescribe tablas que ya pertenecen a grupos protegidos.
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoDesconectadas = "04. Disconnected Tables";

// Grupos que no deben tocarse
var gruposProtegidos = new HashSet<string>
{
    "01. Fact Tables",
    "02. Dimension Tables",
    "03. Measure Tables",
    "05. Field Parameters",
    "06. Mining Tables",
    "07. Other Tables",
    "08. RLS"
};

int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoDesconectadas))
{
    var temp = Model.AddTable("__placeholder_DisconnectedTables");
    temp.TableGroup = grupoDesconectadas;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Disconnected Tables.";
    Output($"📁 Grupo '{grupoDesconectadas}' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    // Ignorar si ya pertenece a un grupo protegido
    if (gruposProtegidos.Contains(tabla.TableGroup ?? ""))
        continue;

    // Verifica si la tabla participa en alguna relación
    bool participa = Model.Relationships.Any(r =>
        r.FromTable == tabla || r.ToTable == tabla);

    // Si no participa en ninguna relación → mover al grupo
    if (!participa)
    {
        tabla.TableGroup = grupoDesconectadas;
        movidas++;
        Output($"🔌 {tabla.Name} → {grupoDesconectadas}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoDesconectadas}': {movidas}");
