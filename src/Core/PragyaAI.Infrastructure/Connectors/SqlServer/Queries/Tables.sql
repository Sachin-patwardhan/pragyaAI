SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    t.object_id AS ObjectId
FROM sys.tables AS t
INNER JOIN sys.schemas AS s
    ON s.schema_id = t.schema_id
WHERE t.is_ms_shipped = 0
ORDER BY
    s.name,
    t.name;