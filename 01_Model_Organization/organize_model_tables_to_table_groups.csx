/* ============================================================
   📦  SCRIPT MAESTRO: ORGANIZACIÓN INTELIGENTE DEL MODELO TABULAR
   ------------------------------------------------------------
   Autor:  Fabián Garzón (Si, si... lo optimicé con CHATGPT, lo sé.)
   Versión: 2.0 (Power BI compatible)
   Fecha: 2025-11-11

   DESCRIPCIÓN:
   Clasifica automáticamente las tablas del modelo según su rol lógico:
   - Hechos, Dimensiones, Medidas, Parámetros, Minería, Desconectadas, etc.
   - No sobrescribe grupos existentes.
   - No requiere AddTable(); usa asignación directa de TableGroup.
   ============================================================ */

//////////////////////////////////////////////////////////////
// 🧩 1. DEFINICIÓN DE GRUPOS BASE
//////////////////////////////////////////////////////////////

var grupos = new Dictionary<string, string>
{
    { "Fact",          "01. Fact Tables" },
    { "Dimension",     "02. Dimension Tables" },
    { "Measures",      "03. Measure Tables" },
    { "Disconnected",  "04. Disconnected Tables" },
    { "Parameters",    "05. Field Parameters" },
    { "Mining",        "06. Mining Tables" },
    { "Other",         "07. Other Tables" },
    { "RLS",           "08. RLS" }
};

// Grupos protegidos → no se sobrescriben si ya están asignados
var gruposProtegidos = new HashSet<string>(grupos.Values);

//////////////////////////////////////////////////////////////
// 🏗️ 2. INFORME INICIAL
//////////////////////////////////////////////////////////////

Output("-----------------------------------------------------------");
Output("🔧 INICIO DEL PROCESO DE ORGANIZACIÓN DEL MODELO");
Output("-----------------------------------------------------------\n");
Output("📘 Los grupos definidos son:");
foreach (var g in grupos.Values) Output($"   • {g}");
Output("\nℹ️ Los grupos se crearán automáticamente al asignar tablas.\n");

int movidas = 0;

//////////////////////////////////////////////////////////////
// 📊 3. CLASIFICACIÓN AUTOMÁTICA
//////////////////////////////////////////////////////////////

// ----------------------------------------------------------
// 3.1 FACT TABLES → lado MANY en relaciones
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    bool esFact = Model.Relationships.Any(r =>
        r.FromTable == tabla && r.FromCardinality == RelationshipEndCardinality.Many);

    if (esFact && !gruposProtegidos.Contains(tabla.TableGroup ?? ""))
    {
        tabla.TableGroup = grupos["Fact"];
        movidas++;
        Output($"📦 {tabla.Name} → {grupos["Fact"]}");
    }
}

// ----------------------------------------------------------
// 3.2 DIMENSION TABLES → lado ONE en relaciones
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    bool esDim = Model.Relationships.Any(r =>
        r.ToTable == tabla && r.ToCardinality == RelationshipEndCardinality.One);

    if (esDim && !gruposProtegidos.Contains(tabla.TableGroup ?? ""))
    {
        tabla.TableGroup = grupos["Dimension"];
        movidas++;
        Output($"📦 {tabla.Name} → {grupos["Dimension"]}");
    }
}

// ----------------------------------------------------------
// 3.3 FIELD PARAMETERS → columnas con "ParameterMetadata"
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    bool esParam = tabla.Columns.Any(c =>
    {
        try { return !string.IsNullOrEmpty(c.GetExtendedProperty("ParameterMetadata")); }
        catch { return false; }
    });

    if (esParam && !gruposProtegidos.Contains(tabla.TableGroup ?? ""))
    {
        tabla.TableGroup = grupos["Parameters"];
        movidas++;
        Output($"🎛️ {tabla.Name} → {grupos["Parameters"]}");
    }
}

// ----------------------------------------------------------
// 3.4 MEASURE TABLES → tablas que contienen medidas
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    if (tabla.Measures.Count > 0 && !gruposProtegidos.Contains(tabla.TableGroup ?? ""))
    {
        tabla.TableGroup = grupos["Measures"];
        movidas++;
        Output($"🧮 {tabla.Name} → {grupos["Measures"]}");
    }
}

// ----------------------------------------------------------
// 3.5 MINING TABLES → nombre contiene “Mineria” o “Concat”
// ----------------------------------------------------------
// 🔁 EXCEPCIÓN: incluso si ya tiene TableGroup, se reubica aquí.

foreach (var tabla in Model.Tables)
{
    string nombre = tabla.Name.ToLower();

    // Detecta palabras clave sin importar grupo actual
    if (nombre.Contains("mineria") || nombre.Contains("concat"))
    {
        tabla.TableGroup = grupos["Mining"];
        movidas++;
        Output($"🧠 {tabla.Name} → {grupos["Mining"]} (prioridad por nombre)");
    }
}
// ----------------------------------------------------------
// 3.6 DISCONNECTED TABLES → sin relaciones
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    bool participa = Model.Relationships.Any(r =>
        r.FromTable == tabla || r.ToTable == tabla);

    if (!participa && !gruposProtegidos.Contains(tabla.TableGroup ?? ""))
    {
        tabla.TableGroup = grupos["Disconnected"];
        movidas++;
        Output($"🔌 {tabla.Name} → {grupos["Disconnected"]}");
    }
}

// ----------------------------------------------------------
// 3.7 OTHER TABLES → todo lo que no encaja en los anteriores
// ----------------------------------------------------------
foreach (var tabla in Model.Tables)
{
    string grupoActual = tabla.TableGroup ?? "";

    if (string.IsNullOrWhiteSpace(grupoActual) ||
        !gruposProtegidos.Contains(grupoActual))
    {
        tabla.TableGroup = grupos["Other"];
        movidas++;
        Output($"📦 {tabla.Name} → {grupos["Other"]}");
    }
}

//////////////////////////////////////////////////////////////
// ✅ 4. RESUMEN FINAL
//////////////////////////////////////////////////////////////

Output("\n-----------------------------------------------------------");
Output("🎯 CLASIFICACIÓN AUTOMÁTICA COMPLETADA");
Output("-----------------------------------------------------------");
Output($"📊 Total de tablas reasignadas: {movidas}");
Output($"🧭 Grupos activos en el modelo:");
Output(string.Join(" | ", grupos.Values));
Output("-----------------------------------------------------------\n");
