# 🧠 MacrosTE3 – Colección de Scripts para Tabular Editor 3
**Autor:** Fabián Garzón  
**Versión:** 2.0  
**Fecha:** 2025-11-11  

Colección estructurada de scripts (.csx) diseñada para automatizar tareas de **modelado tabular en Power BI / Tabular Editor 3**, optimizando la **gobernanza**, **mantenimiento** y **documentación técnica** del modelo.

---

## 🗂️ Estructura general

### 🧭 01_Model_Organization  
Scripts que clasifican automáticamente las tablas del modelo según su rol lógico y crean una estructura ordenada de *Table Groups*.

| Script | Descripción |
|---------|--------------|
| `move_fact_tables_to_table_group.csx` | Detecta tablas en el lado MANY de relaciones y las agrupa como *Fact Tables*. |
| `move_dimension_tables_to_table_group.csx` | Detecta tablas en el lado ONE y las clasifica como *Dimension Tables*. |
| `move_measure_tables_to_table_group.csx` | Agrupa las tablas que contienen medidas. |
| `move_field_parameter_tables_to_table_group.csx` | Clasifica las tablas que contienen Field Parameters. |
| `move_mining_tables_to_table_group.csx` | Reubica tablas con nombres que contengan “Mineria” o “Concat”. |
| `move_disconnected_tables_to_table_group.csx` | Mueve tablas sin relaciones al grupo *Disconnected Tables*. |
| `move_unclassified_tables_to_table_group.csx` | Reagrupa las tablas que no encajan en ningún grupo previo. |
| `organize_model_tables_to_table_groups.csx` | Script maestro que combina toda la lógica anterior. |
| `Create Table Groups.csx` | Crea manualmente los grupos base (01–08) en el modelo. |

---

### ⚙️ 02_Measure_Automation  
Automatización de creación y manipulación de medidas DAX.

| Script | Descripción |
|---------|--------------|
| `create_sum_measures.csx` | Crea medidas SUM para columnas seleccionadas. |
| `create_concat_filter_measures.csx` | Genera medidas con concatenación dinámica de filtros. |
| `create_totalytd_measures.csx` | Crea medidas *SAMEPERIODLASTYEAR* (PY) para comparación anual. |
| `Create Sum Medidas Numeric Colums.csx` | Variante de suma masiva de columnas numéricas. |
| `rename_selected_measures_text.csx` | Reemplaza texto en nombres de medidas seleccionadas. |
| `replace_text_in_measure_expressions.csx` | Reemplaza texto dentro de expresiones DAX en medidas. |

---

### 🧩 03_Field_Parameters  
Scripts especializados en creación, detección y administración de *Field Parameters*.

| Script | Descripción |
|---------|--------------|
| `create_field_parameter_from_selection.csx` | Crea una tabla de parámetros a partir de columnas o medidas seleccionadas. |
| `find_measures_by_keyword.csx` | Filtra y selecciona medidas que contienen una palabra clave en su expresión DAX. |

---

### 🧹 04_Cleaning_and_Model_Optimization  
Limpieza de metadatos y ajustes automáticos del modelo.

| Script | Descripción |
|---------|--------------|
| `clean_columns_and_measures.csx` | Estandariza formatos, carpetas y descripciones de columnas/medidas. |
| `convert_decimal_to_double.csx` | Convierte columnas tipo *Decimal* a *Double* o viceversa. |
| `ChatGptConnection.csx` | Script auxiliar (opcional) para conexión o automatización extendida. |

---

### 📅 05_Calendar_and_Time  
Utilidades específicas para tablas calendario.

| Script | Descripción |
|---------|--------------|
| `sort_calendar_table_columns.csx` | Ordena automáticamente columnas de fecha, mes, semana y día con manejo de errores. |

---