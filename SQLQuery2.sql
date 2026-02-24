-- Prvo dodajemo kolonu
ALTER TABLE [dbo].[Stanovi] ADD [IdVlasnika] INT NULL;
GO

-- Zatim dodajemo vezu sa tabelom Vlasnici
ALTER TABLE [dbo].[Stanovi]  
WITH CHECK ADD CONSTRAINT [FK_Stanovi_Vlasnici_IdVlasnika] FOREIGN KEY([IdVlasnika])
REFERENCES [dbo].[Vlasnici] ([IdVlasnika]);
GO