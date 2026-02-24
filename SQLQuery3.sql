IF EXISTS (SELECT * FROM sys.columns WHERE Name = 'JMBG' AND Object_ID = Object_ID('Vlasnici'))
BEGIN
    ALTER TABLE Vlasnici DROP COLUMN JMBG;
END
