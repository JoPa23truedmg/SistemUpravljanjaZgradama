-- Dodavanje kolone Email u tabelu Vlasnici
ALTER TABLE [dbo].[Vlasnici] 
ADD [Email] NVARCHAR (MAX) NULL;
GO

-- Ako se greška odnosi na tabelu Korisnici (proveri u Error poruci), uradi i ovo:
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Korisnici]') AND name = N'Email')
BEGIN
    ALTER TABLE [dbo].[Korisnici] ADD [Email] NVARCHAR (MAX) NULL;
END
GO