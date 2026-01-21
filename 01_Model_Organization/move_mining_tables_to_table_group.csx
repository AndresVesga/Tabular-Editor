/* ============================================================
   📦 SCRIPT: MOVER TABLAS CON “MINERIA” O “CONCAT” A "06. MINING TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Detecta tablas cuyo nombre contenga "Mineria" o "Concat".
   🔹 Mueve dichas tablas al grupo "06. Mining Tables".
   🔹 No sobrescribe tablas que ya pertenecen a grupos protegidos.
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoMining = "06. Mining Tables";

// Grupos que no deben tocarse
var gruposProtegidos = new HashSet<string>
{
    "01. Fact Tables",
    "02. Dimension Tables",
    "03. Measure Tables",
    "04. Disconnected Tables",
    "05. Field Parameters",
    "07. Other Tables",
    "08. RLS"
};

int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoMining))
{
    var temp = Model.AddTable("__placeholder_MiningTables");
    temp.TableGroup = grupoMining;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Mining Tables.";
    Output($"📁 Grupo '{grupoMining}' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    // Ignorar si ya pertenece a un grupo protegido
    if (gruposProtegidos.Contains(tabla.TableGroup ?? ""))
        continue;

    string nombre = tabla.Name.ToLower();

    // Detectar si contiene "mineria" o "concat"
    if (nombre.Contains("mineria") || nombre.Contains("concat"))
    {
        tabla.TableGroup = grupoMining;
        movidas++;
        Output($"🧠 {tabla.Name} → {grupoMining}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoMining}': {movidas}");
