// Script: Crear estructura base de Table Groups estándar

// Lista de grupos deseados
var gruposDeseados = new List<string> {
    "01. Fact Tables",
    "02. Dimension Tables",
    "03. Measure Tables",
    "04. Disconnected Tables",
    "05. Field Parameters",
    "06. Mining Tables",
    "07. Other Tables",
    "08. RLS"
};

int creados = 0;

foreach (var g in gruposDeseados)
{
    // Verifica si ya hay alguna tabla asignada a ese grupo
    bool existe = Model.Tables.Any(t => t.TableGroup == g);

    if (!existe)
    {
        // Crea una tabla vacía (placeholder) para que el grupo aparezca en Tabular Editor
        var nuevaTabla = Model.AddTable($"__placeholder_{g.Replace(".", "").Replace(" ", "_")}");
        nuevaTabla.TableGroup = g;

        // Marcarla como temporal (opcional)
        nuevaTabla.Description = "Placeholder temporal para mantener estructura del grupo.";
        nuevaTabla.IsHidden = true;

        creados++;
        Output($"📁 Creado grupo: {g}");
    }
}

// Resumen
Output($"\n✅ Grupos verificados/creados: {gruposDeseados.Count}");
Output($"🆕 Nuevas tablas placeholder creadas: {creados}");
