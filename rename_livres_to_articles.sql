/*
  rename_livres_to_articles.sql

  Usage:
  - Sauvegardez la base avant d'exécuter (voir instructions ci-dessous).
  - Exécutez ce script dans SSMS ou via sqlcmd pour renommer la table
    dbo.Livres -> dbo.Articles et les colonnes LivreId -> ArticleId.

  IMPORTANT: testez d'abord sur une copie de la base.
*/

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM sys.tables WHERE object_id = OBJECT_ID(N'dbo.Livres'))
    BEGIN
        PRINT 'Renaming table dbo.Livres -> dbo.Articles';
        EXEC sp_rename 'dbo.Livres', 'Articles';
    END
    ELSE
        PRINT 'Table dbo.Livres not found; skipping table rename.';

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Favoris') AND name = 'LivreId')
    BEGIN
        PRINT 'Renaming column Favoris.LivreId -> ArticleId';
        EXEC sp_rename 'dbo.Favoris.LivreId', 'ArticleId', 'COLUMN';
    END
    ELSE
        PRINT 'Favoris.LivreId not found; skipping.';

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Telechargements') AND name = 'LivreId')
    BEGIN
        PRINT 'Renaming column Telechargements.LivreId -> ArticleId';
        EXEC sp_rename 'dbo.Telechargements.LivreId', 'ArticleId', 'COLUMN';
    END
    ELSE
        PRINT 'Telechargements.LivreId not found; skipping.';

    -- Try to rename indexes that include 'LivreId' in their name (best-effort)
    DECLARE @oldIx sysname, @newIx sysname;
    SELECT TOP(1) @oldIx = name FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Favoris') AND name LIKE '%LivreId%';
    IF @oldIx IS NOT NULL
    BEGIN
        SET @newIx = REPLACE(@oldIx, 'LivreId', 'ArticleId');
        PRINT CONCAT('Renaming index ', @oldIx, ' -> ', @newIx);
        DECLARE @objName sysname = N'dbo.Favoris.' + @oldIx;
        EXEC sp_rename @objName, @newIx, 'INDEX';
    END

    SELECT TOP(1) @oldIx = name FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Telechargements') AND name LIKE '%LivreId%';
    IF @oldIx IS NOT NULL
    BEGIN
        SET @newIx = REPLACE(@oldIx, 'LivreId', 'ArticleId');
        PRINT CONCAT('Renaming index ', @oldIx, ' -> ', @newIx);
        DECLARE @objName2 sysname = N'dbo.Telechargements.' + @oldIx;
        EXEC sp_rename @objName2, @newIx, 'INDEX';
    END

    COMMIT TRANSACTION;
    PRINT 'Renaming completed successfully.';
END TRY
BEGIN CATCH
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    ROLLBACK TRANSACTION;
    THROW;
END CATCH

