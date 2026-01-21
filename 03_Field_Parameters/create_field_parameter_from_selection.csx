/* ============================================================
   📦 SCRIPT: CREAR FIELD PARAMETER DESDE SELECCIÓN
   Autor: Fabián Garzón
   Fecha: 2025-11-11
   ------------------------------------------------------------
   🔹 Genera una tabla de Field Parameters con las columnas o medidas seleccionadas.
   🔹 Configura metadatos, orden y agrupación para uso en Power BI.
   🔹 Requiere habilitar "unsupported features" en Tabular Editor.
   ============================================================ */

var name = "P_Stores"; // Nombre de la tabla de parámetros

// Validación: debe haber columnas o medidas seleccionadas
if(Selected.Columns.Count == 0 && Selected.Measures.Count == 0) 
    throw new Exception("No columns or measures selected!");

// Construye el DAX para la tabla calculada
var objects = Selected.Columns.Any() 
    ? Selected.Columns.Cast<ITabularTableObject>() 
    : Selected.Measures;

var dax = "{\n    " + string.Join(",\n    ", 
    objects.Select((c,i) => 
        string.Format("(\"{0}\", NAMEOF('{1}'[{0}]), {2})", c.Name, c.Table.Name, i))) + "\n}";

// Crea la tabla calculada
var table = Model.AddCalculatedTable(name, dax);

// Compatibilidad con TE2 y TE3: agrega o renombra columnas según versión
var te2 = table.Columns.Count == 0;
var nameColumn  = te2 ? table.AddCalculatedTableColumn(name, "[Value1]")   : table.Columns["Value1"] as CalculatedTableColumn;
var fieldColumn = te2 ? table.AddCalculatedTableColumn(name + " Fields", "[Value2]") : table.Columns["Value2"] as CalculatedTableColumn;
var orderColumn = te2 ? table.AddCalculatedTableColumn(name + " Order",  "[Value3]") : table.Columns["Value3"] as CalculatedTableColumn;

if(!te2)
{
    nameColumn.IsNameInferred  = false; nameColumn.Name  = name;
    fieldColumn.IsNameInferred = false; fieldColumn.Name = name + " Fields";
    orderColumn.IsNameInferred = false; orderColumn.Name = name + " Order";
}

// Configura propiedades para que funcione como Field Parameter
nameColumn.SortByColumn = orderColumn;
nameColumn.GroupByColumns.Add(fieldColumn);
fieldColumn.SortByColumn = orderColumn;
fieldColumn.SetExtendedProperty("ParameterMetadata", "{\"version\":3,\"kind\":2}", ExtendedPropertyType.Json);
fieldColumn.IsHidden = true;
orderColumn.IsHidden = true;

Output($"✅ Tabla de Field Parameters '{name}' creada correctamente.");
