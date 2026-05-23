USE Bibliotheksverwaltung;
-- Falls der User schon existiert, wird er hier neu gemappt
ALTER USER [cbm\it072521] WITH LOGIN = [cbm\it072521];

USE Bibliotheksverwaltung;
-- Falls der User noch nicht in der DB existiert:
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'cbm\it072521')
BEGIN
    CREATE USER [cbm\it072521] FOR LOGIN [cbm\it072521];
END

-- Rolle zuweisen
ALTER ROLE db_owner ADD MEMBER [cbm\it072521];
