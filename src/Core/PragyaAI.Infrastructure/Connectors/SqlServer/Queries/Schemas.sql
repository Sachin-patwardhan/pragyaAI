SELECT
    s.schema_id,
    s.name
FROM sys.schemas AS s
WHERE s.name NOT IN
(
    'sys',
    'INFORMATION_SCHEMA'
)
ORDER BY s.name;