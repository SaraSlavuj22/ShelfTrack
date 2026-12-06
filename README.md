# ShelfTrack

Veb aplikacija za vođenje kućne biblioteke i evidenciju pozajmljenih knjiga.
ASP.NET Core MVC (.NET 9), Entity Framework Core + SQLite, Bootstrap 5.3.

## Pokretanje

```
cd ShelfTrack
dotnet run
```

Aplikacija je na http://localhost:5080. Baza `shelftrack.db` se pravi sama pri prvom pokretanju, sa demo podacima.

| Nalog | Email | Lozinka |
|---|---|---|
| janko (Admin) | jankojovicicwork@gmail.com | Janko123! |

## Funkcionalnosti

- Registracija, prijava, odjava i promena lozinke (lozinke se čuvaju kao heš)
- Moja kolekcija: dodavanje iz kataloga ili ručno, izmena, pretraga i filter po statusu
- Pozajmljivači: dodavanje, izmena i brisanje (ne može ako ima aktivnu pozajmicu)
- Pozajmljivanje knjige sa rokom i vraćanje
- Kontrolna tabla: brojači, aktivne pozajmice (zakasnele prve), dugme Podseti, najčešći pozajmljivač
- Istorija pozajmica po knjizi i po pozajmljivaču
- Administracija (samo Admin): katalog knjiga i brisanje korisnika

## Struktura

```
ShelfTrack/            veb aplikacija
  Controllers/         Auth, Collection, Borrowers, Loans, Dashboard, Admin, Home
  Models/              User, Book, BookCopy, Borrower, Loan, Enums, DashboardViewModel
  Services/            Helpers
  Data/                AppDbContext, DbSeeder, migracije
  Views/               Razor stranice
```
