// Obtener el modelo tabular
var model = Model;

// Recorrer todas las tablas y columnas numéricas
foreach (var table in model.Tables)
{
    // Filtrar columnas numéricas usando LINQ
    var numericColumns = table.Columns
        .Where(col => col.DataType == DataType.Double || col.DataType == DataType.Int64 || col.DataType == DataType.Decimal)
        .ToList();

    // Crear medidas SUM para cada columna numérica
    foreach (var column in numericColumns)
    {
        // Nombre de la medida
        string measureName = $"SUM {column.Name}";

        // Verificar si la medida ya existe
        bool measureExists = table.Measures.Any(m => m.Name == measureName);

        if (!measureExists)
        {
            // Definir la expresión DAX
            string daxExpression = $"Sum ({table.Name}[{column.Name}] )";

            // Crear la nueva medida
            var newMeasure = table.AddMeasure(
                measureName, // Nombre de la medida
                daxExpression, // Expresión DAX
                "Medidas" // Descripción
            );

            Console.WriteLine($"Medida creada: {measureName} -> {daxExpression}");
        }
        else
        {
            Console.WriteLine($"La medida '{measureName}' ya existe en la tabla '{table.Name}'.");
        }
    }
}

// Guardar cambios en el modelo
Console.WriteLine("Se han creado todas las medidas SUM para columnas numéricas.");
