/* ============================================================
   📦 SCRIPT: MOVER TABLAS DE DIMENSIONES A "02. DIMENSION TABLES"
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Detecta tablas que están en el lado ONE de una relación.
   🔹 Mueve dichas tablas al grupo "02. Dimension Tables".
   🔹 Crea el grupo automáticamente si no existe (usa placeholder temporal).
   ============================================================ */

string grupoDimension = "02. Dimension Tables";
int movidas = 0;

// Crear grupo si no existe
if (!Model.Tables.Any(t => t.TableGroup == grupoDimension))
{
    var temp = Model.AddTable("__placeholder_DimTables");
    temp.TableGroup = grupoDimension;
    temp.IsHidden = true;
    temp.Description = "Placeholder temporal para mantener visible el grupo Dimension Tables.";
    Output("📁 Grupo '02. Dimension Tables' creado (placeholder agregado temporalmente).");
}

// Recorre todas las tablas del modelo
foreach (var tabla in Model.Tables)
{
    // Busca si la tabla está en el lado ONE de alguna relación
    bool esDimension = Model.Relationships
        .Any(r => r.ToTable == tabla && r.ToCardinality == RelationshipEndCardinality.One);

    if (esDimension)
    {
        tabla.TableGroup = grupoDimension;
        movidas++;
        Output($"📦 {tabla.Name} → {grupoDimension}");
    }
}

Output($"\n✅ Total de tablas movidas al grupo '{grupoDimension}': {movidas}");
