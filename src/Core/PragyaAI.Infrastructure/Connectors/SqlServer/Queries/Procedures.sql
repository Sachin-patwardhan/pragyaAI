SELECT
    s.name AS SchemaName,
    p.name AS ProcedureName,
    p.object_id
FROM sys.procedures p
INNER JOIN sys.schemas s
    ON p.schema_id = s.schema_id
ORDER BY
    s.name,
    p.name;