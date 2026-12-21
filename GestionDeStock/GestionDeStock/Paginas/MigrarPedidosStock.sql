IF COL_LENGTH(N'dbo.IngresosMercaderia', N'TokenPedido') IS NULL
    ALTER TABLE dbo.IngresosMercaderia ADD TokenPedido uniqueidentifier NULL;
IF COL_LENGTH(N'dbo.IngresosMercaderia', N'RevisionPedido') IS NULL
    ALTER TABLE dbo.IngresosMercaderia ADD RevisionPedido int NOT NULL CONSTRAINT DF_Ingresos_RevisionPedido DEFAULT (0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IngresosMercaderia') AND name=N'UX_Ingresos_TokenPedido')
    CREATE UNIQUE INDEX UX_Ingresos_TokenPedido ON dbo.IngresosMercaderia(TokenPedido) WHERE TokenPedido IS NOT NULL;
GO
