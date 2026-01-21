var calculatedTable1 = Model.AddCalculatedTable("dim_same_store_sales");
Model.Tables["dim_same_store_sales"].Partitions["dim_same_store_sales"].Expression = "// Obtiene el rango completo de fechas disponibles en el calendario\nVAR _FechaMinima = CALCULATE( MIN( T_Calendar[Date] ) )\nVAR _FechaMaxima = CALCULATE( MAX( T_Calendar[Date] ) )\n\n// =================================================================================================\n// Construcción base: CROSSJOIN de todas las fechas y todas las tiendas.\n// Esto garantiza que se evalúan TODAS las combinaciones Fecha × Tienda,\n// incluso si no hay ventas en algún lado (requisito llave para SSS).\n// Para cada combinación se calcula: FechaComparable, VentaActual y Venta Previous Year.\n// =================================================================================================\nVAR __T1 =\n    CALCULATETABLE (\n        ADDCOLUMNS (\n            CROSSJOIN (\n                VALUES ( T_Calendar[Date] ),\n                VALUES ( T_StoreForEachDistrict[ID_IDFRONT] )\n            ),\n            // Fecha equivalente del año anterior según el calendario\n            \"@FechaComparable\", CALCULATE ( CALCULATE ( MIN ( T_Calendar[Fecha Comparable] ) ) ),\n\n            // Ventas del año actual para esa fecha y tienda\n            \"@VentaActual\", CALCULATE ( [CurrentYearSales] ),\n\n            // Ventas del año anterior para la fecha comparable y tienda\n            \"@VentaPY\", CALCULATE ( [PreviousYearSales] )\n        ),\n        T_Calendar[Date] >= _FechaMinima &&\n        T_Calendar[Date] <= _FechaMaxima\n    )\n\n// =================================================================================================\n// Enriquecimiento de la tabla base:\n// - Marca si la tienda es Same Store o No Comparable para esa fecha.\n// - Genera claves únicas para el año actual y el año anterior.\n// - Obtiene el Año Comparable para identificar el año SSS.\n// Se filtran combinaciones inválidas (sin FechaComparable).\n// =================================================================================================\nVAR __T2 =\n    FILTER (\n        ADDCOLUMNS (\n            __T1,\n            // Clasificación Same Store vs No Comparable (ventas > 0 en ambos años)\n            \"SSS Actual\",  IF ( [@VentaActual] > 0 && [@VentaPY] > 0, \"Same Store\", \"No Comparable\" ),\n            // llave para el año actual: FechaActual ; Tienda\n            \"KeySSSActual\",  INT ( [Date] ) & \";\" & [ID_IDFRONT],\n            // llave para el año anterior: FechaComparable ; Tienda\n            \"KeySSSAnterior\",  INT ( [@FechaComparable] ) & \";\" & [ID_IDFRONT],\n            // Año Comparable usado como referencia del SSS\n            \"@AñoSSS\",  CALCULATE ( MAX ( T_Calendar[Año Comparable] ) )\n        ),\n        // Filtra filas inválidas (sin fecha comparable)\n        [KeySSSAnterior] <> \";\" &&\n        [@FechaComparable] <> BLANK()\n    )\n\n// =================================================================================================\n// Agrupa claves para el año anterior y actual,\n// manteniendo solo información relevante para identificar pares Same Store.\n// =================================================================================================\nVAR __KeyAnterior =\n    SUMMARIZE ( __T2, [KeySSSAnterior], [SSS Actual], [@AñoSSS] )\n\nVAR __KeyActual =\n    SUMMARIZE ( __T2, [KeySSSActual], [SSS Actual], [@AñoSSS] )\n\n// =================================================================================================\n// Devuelve únicamente tiendas marcadas como Same Store,\n// junto con su año SSS y la llave única construida.\n// =================================================================================================\nRETURN\n    SELECTCOLUMNS (\n        FILTER (\n            UNION ( __KeyAnterior, __KeyActual ),\n            [SSS Actual] = \"Same Store\"\n        ),\n        \"AñoSSS\", [@AñoSSS] & \" \" & [SSS Actual],\n        \"KeySSS\", [KeySSSAnterior]\n    )";
Model.Tables["T_MeasuresFilters"].Measures["FtSameStore"].Expression = "IF(\n    ISFILTERED( dim_same_store_sales[AñoSSS] ),\n    CONCATENATE(\n        \"Cifra: \",\n        CONCATENATEX(\n            VALUES( dim_same_store_sales[AñoSSS] ),\n            dim_same_store_sales[AñoSSS],\n            \", \"\n        )\n    ),\n    \"No comparable\"\n)";


// Tabla dimensión
var dim  = Model.Tables["dim_same_store_sales"];
var colDim = dim.Columns["KeySSS"];

// Tablas donde crear relaciones (CAMBIA ESTAS)
var facts = new []
{
    new { Table = "T_ForSalesAnalysis",                Column = "KeySSS" },
    new { Table = "T_SalesCompositionAnalysis",        Column = "KeySSS" },
    new { Table = "T_Budget",                           Column = "KeySSS" }
};

foreach (var f in facts)
{
    if (!Model.Tables.Contains(f.Table))
    {
        // No existe → saltar
        continue;
    }

    var factTable = Model.Tables[f.Table];

    if (!factTable.Columns.Contains(f.Column))
    {
        // Si la columna no está → saltar
        continue;
    }

    var colFact = factTable.Columns[f.Column];

    // Borrar previas
    foreach (var r in Model.Relationships.ToList())
    {
        var rel = r as SingleColumnRelationship;
        if (rel == null) continue;

        if ((rel.FromColumn == colDim && rel.ToColumn == colFact) ||
            (rel.FromColumn == colFact && rel.ToColumn == colDim))
        {
            rel.Delete();
        }
    }

    // Crear relación
    var newRel = Model.AddRelationship();
    newRel.Name = $"Rel_{f.Table}_{f.Column}_AñoSSS";

    newRel.FromColumn = colFact;  
    newRel.ToColumn   = colDim;

    newRel.FromCardinality = RelationshipEndCardinality.Many;
    newRel.ToCardinality   = RelationshipEndCardinality.Many;

    newRel.CrossFilteringBehavior    = CrossFilteringBehavior.OneDirection;
    newRel.SecurityFilteringBehavior = SecurityFilteringBehavior.OneDirection;

    newRel.IsActive = true;
}
