🏢 Sistem za Upravljanje Zgradama (Zgrada360)
Ovaj projekat predstavlja veb aplikaciju za digitalno upravljanje stambenim jedinicama, stanarima i evidencijom vlasnika. Razvijen je kao deo predispitnih obaveza na smeru Informacione tehnologije.

🚀 Implementirani Funkcionalni Zahtevi
Aplikacija ispunjava sledeće ključne zahteve:

Prijava (Login): Korisnici se prijavljuju koristeći JWT autentifikaciju uz validaciju podataka (Prioritet: Visok).

Registracija: Kreiranje naloga uz validaciju email-a i lozinke (Prioritet: Visok).

CRUD operacije: Kreiranje, čitanje, izmena i brisanje podataka za entitete u bazi (Prioritet: Visok).

Validacija podataka: Implementirana provera unosa (regex i poslovna pravila).

🧪 Testiranje (Unit Tests)
Implementirani su obavezni jedinični testovi za poslovnu logiku koji obuhvataju ključne funkcionalnosti, posebno validaciju i obradu podataka:

Obrada podataka: Testiranje logike iseljenja stanara i ažuriranja statusa stana.

Validacija: Provera formata emaila i ispravnosti unosa površine nekretnine.

Autentifikacija: Validacija strukture generisanog JWT tokena.

Svi testovi su uspešno izvršeni u okruženju xUnit sa 100% prolaznošću.

🛠️ Tehnologije
Backend: .NET Core Web API + Entity Framework Core.

Frontend: Blazor WebAssembly.

Baza: SQL Server (lokalna instanca MSSQLLocalDB).

Testiranje: xUnit Framework.
