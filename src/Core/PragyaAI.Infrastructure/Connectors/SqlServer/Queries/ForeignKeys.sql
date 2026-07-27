SELECT
    fk.name AS ForeignKeyName,

    ps.name AS ParentSchema,
    pt.name AS ParentTable,
    pc.name AS ParentColumn,

    rs.name AS ReferencedSchema,
    rt.name AS ReferencedTable,
    rc.name AS ReferencedColumn

FROM sys.foreign_keys fk

INNER JOIN sys.foreign_key_columns fkc
    ON fk.object_id = fkc.constraint_object_id

INNER JOIN sys.tables pt
    ON fkc.parent_object_id = pt.object_id

INNER JOIN sys.schemas ps
    ON pt.schema_id = ps.schema_id

INNER JOIN sys.columns pc
    ON pc.object_id = pt.object_id
   AND pc.column_id = fkc.parent_column_id

INNER JOIN sys.tables rt
    ON fkc.referenced_object_id = rt.object_id

INNER JOIN sys.schemas rs
    ON rt.schema_id = rs.schema_id

INNER JOIN sys.columns rc
    ON rc.object_id = rt.object_id
   AND rc.column_id = fkc.referenced_column_id

ORDER BY
    ParentSchema,
    ParentTable;