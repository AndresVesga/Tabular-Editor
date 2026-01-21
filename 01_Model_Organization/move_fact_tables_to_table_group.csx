/* ============================================================
   📦 SCRIPT: MOVER TABLAS DE HECHOS A "01. FACT TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Detecta tablas ubicadas en el lado MANY de una relación.
   🔹 Mueve dichas tablas al grupo "01. Fact Tables".
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoFact = "01. Fact Tables";
int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoFact))
{
    var temp = Model.AddTable("__placeholder_FactTables");
    temp.TableGroup = grupoFact;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Fact Tables.";
    Output("📁 Grupo '01. Fact Tables' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    // Busca si la tabla está en el lado MANY de alguna relación
    bool esFact = Model.Relationships
        .Any(r => r.FromTable == tabla && r.FromCardinality == RelationshipEndCardinality.Many);

    if (esFact)
    {
        tabla.TableGroup = grupoFact;
        movidas++;
        Output($"📦 {tabla.Name} → {grupoFact}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoFact}': {movidas}");
