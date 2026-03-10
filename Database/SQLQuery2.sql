Select * From Users;
Select * From Tasks;
Select * From Attachments;

DELETE FROM Users;
DELETE FROM Tasks;
DELETE FROM Attachments;
DBCC CHECKIDENT ('Users', RESEED, 0);
DBCC CHECKIDENT ('Tasks', RESEED, 0);
DBCC CHECKIDENT ('Attachments', RESEED, 0);



SELECT 
    t.name AS TableName,
    c.name AS ConstraintName,
    CASE 
        WHEN c.type = 'PK' THEN 'PRIMARY KEY'
        WHEN c.type = 'F'  THEN 'FOREIGN KEY'
        WHEN c.type = 'UQ' THEN 'UNIQUE'
        WHEN c.type = 'C'  THEN 'CHECK'
        WHEN c.type = 'D'  THEN 'DEFAULT'
        ELSE c.type_desc
    END AS ConstraintType,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fkc.referenced_object_id) AS ReferencedTable,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ReferencedColumn,
    dc.definition AS Definition,
    c.create_date AS CreatedAt
FROM 
    sys.objects AS c
LEFT JOIN 
    sys.tables AS t ON c.parent_object_id = t.object_id
LEFT JOIN 
    sys.foreign_key_columns AS fkc ON c.object_id = fkc.constraint_object_id
LEFT JOIN 
    sys.default_constraints AS dc ON c.object_id = dc.object_id
WHERE 
    c.type IN ('PK','F','UQ','C','D')

UNION ALL

-- 🔹 NOT NULL constraints (treated as separate entries)
SELECT 
    t.name AS TableName,
    'NN_' + t.name + '_' + c.name AS ConstraintName,
    'NOT NULL' AS ConstraintType,
    c.name AS ColumnName,
    NULL AS ReferencedTable,
    NULL AS ReferencedColumn,
    NULL AS Definition,
    t.create_date AS CreatedAt
FROM 
    sys.columns AS c
INNER JOIN 
    sys.tables AS t ON c.object_id = t.object_id
WHERE 
    c.is_nullable = 0 
ORDER BY 
    CreatedAt;


