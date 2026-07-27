SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    c.name AS ColumnName
FROM sys.key_constraints pk
INNER JOIN sys.tables t
    ON pk.parent_object_id = t.object_id
INNER JOIN sys.schemas s
    ON t.schema_id = s.schema_id
INNER JOIN sys.index_columns ic
    ON ic.object_id = t.object_id
   AND ic.index_id = pk.unique_index_id
INNER JOIN sys.columns c
    ON c.object_id = t.object_id
   AND c.column_id = ic.column_id
WHERE pk.type = 'PK'
ORDER BY
    s.name,
    t.name,
    ic.key_ordinal;