using Microsoft.AspNetCore.Identity;
using ShelfTrack.Models;

namespace ShelfTrack.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any())
            {
                return;
            }

            PasswordHasher<User> hasher = new PasswordHasher<User>();

            User janko = new User();
            janko.Username = "janko";
            janko.Email = "jankojovicicwork@gmail.com";
            janko.Role = "Admin";
            janko.PasswordHash = hasher.HashPassword(janko, "Janko123!");
            db.Users.Add(janko);

            List<Book> books = new List<Book>();
            books.Add(NewBook("Tao Te Ching", "Lao Tzu"));
            books.Add(NewBook("Dracula", "Bram Stoker"));
            books.Add(NewBook("Crime and Punishment", "Fyodor Dostoevsky"));
            books.Add(NewBook("The Alchemist", "Paulo Coelho"));
            books.Add(NewBook("The Eye of the World (The Wheel of Time, #1)", "Robert Jordan"));
            books.Add(NewBook("The Great Hunt (The Wheel of Time, #2)", "Robert Jordan"));
            books.Add(NewBook("The Dragon Reborn (The Wheel of Time, #3)", "Robert Jordan"));
            books.Add(NewBook("Ender's Game (Ender's Saga, #1)", "Orson Scott Card"));
            books.Add(NewBook("Hyperion (Hyperion Cantos, #1)", "Dan Simmons"));
            books.Add(NewBook("The Fall of Hyperion (Hyperion Cantos, #2)", "Dan Simmons"));
            books.Add(NewBook("Opening the Door of Your Heart", "Ajahn Brahm"));
            books.Add(NewBook("The Mist", "Stephen King"));
            books.Add(NewBook("'Salem's Lot", "Stephen King"));
            books.Add(NewBook("The Shining", "Stephen King"));
            books.Add(NewBook("Misery", "Stephen King"));
            books.Add(NewBook("The Stand", "Stephen King"));
            books.Add(NewBook("Leave the World Behind", "Rumaan Alam"));
            books.Add(NewBook("Quo Vadis", "Henryk Sienkiewicz"));
            books.Add(NewBook("Upgrade", "Blake Crouch"));
            books.Add(NewBook("Pines (Wayward Pines, #1)", "Blake Crouch"));
            books.Add(NewBook("Mort (Discworld, #4)", "Terry Pratchett"));
            books.Add(NewBook("Leviathan Wakes (The Expanse, #1)", "James S.A. Corey"));
            books.Add(NewBook("Storm Front (The Dresden Files, #1)", "Jim Butcher"));
            books.Add(NewBook("Fool Moon (The Dresden Files, #2)", "Jim Butcher"));
            books.Add(NewBook("Grave Peril (The Dresden Files, #3)", "Jim Butcher"));
            books.Add(NewBook("Summer Knight (The Dresden Files, #4)", "Jim Butcher"));
            books.Add(NewBook("The Way of Kings (The Stormlight Archive, #1)", "Brandon Sanderson"));
            books.Add(NewBook("Words of Radiance (The Stormlight Archive, #2)", "Brandon Sanderson"));
            books.Add(NewBook("The Lord of the Rings", "J.R.R. Tolkien"));
            books.Add(NewBook("The Hitchhiker's Guide to the Galaxy", "Douglas Adams"));
            books.Add(NewBook("The Ultimate Hitchhiker's Guide to the Galaxy", "Douglas Adams"));
            books.Add(NewBook("Legend (The Drenai Saga, #1)", "David Gemmell"));
            books.Add(NewBook("Witch's Reign (Desert Cursed, #1)", "Shannon Mayer"));
            books.Add(NewBook("Dragon's Ground (Desert Cursed, #2)", "Shannon Mayer"));
            books.Add(NewBook("Jinn's Dominion (Desert Cursed, #3)", "Shannon Mayer"));
            books.Add(NewBook("Dune", "Frank Herbert"));
            books.Add(NewBook("Siddhartha", "Hermann Hesse"));
            books.Add(NewBook("The Ocean at the End of the Lane", "Neil Gaiman"));
            books.Add(NewBook("The Old Man and the Sea", "Ernest Hemingway"));
            books.Add(NewBook("The Fault in Our Stars", "John Green"));
            db.Books.AddRange(books);
            db.SaveChanges();

            List<BookCopy> copies = new List<BookCopy>();
            for (int i = 0; i < books.Count; i++)
            {
                BookCopy copy = new BookCopy();
                copy.UserId = janko.Id;
                copy.BookId = books[i].Id;
                copy.IsRead = true;
                if (i < 20)
                {
                    copy.Location = "Dnevna soba, polica 1";
                }
                else
                {
                    copy.Location = "Radna soba, polica 2";
                }
                copies.Add(copy);
            }
            db.BookCopies.AddRange(copies);

            Borrower marko = new Borrower();
            marko.UserId = janko.Id;
            marko.FirstName = "Marko";
            marko.LastName = "Marković";
            marko.Phone = "0641234567";
            marko.Email = "marko@example.com";
            marko.Note = "Kolega sa posla";
            db.Borrowers.Add(marko);

            Borrower jelena = new Borrower();
            jelena.UserId = janko.Id;
            jelena.FirstName = "Jelena";
            jelena.LastName = "Jovanović";
            jelena.Email = "jelena@example.com";
            db.Borrowers.Add(jelena);
            db.SaveChanges();

            Loan active = new Loan();
            active.BookCopyId = copies[26].Id;
            active.BorrowerId = marko.Id;
            active.LentOn = DateTime.Today.AddDays(-10);
            active.DueDate = DateTime.Today.AddDays(20);
            copies[26].Status = CopyStatus.Lent;
            db.Loans.Add(active);

            Loan overdue = new Loan();
            overdue.BookCopyId = copies[1].Id;
            overdue.BorrowerId = jelena.Id;
            overdue.LentOn = DateTime.Today.AddDays(-45);
            overdue.DueDate = DateTime.Today.AddDays(-15);
            overdue.Note = "Obećala da vraća posle ispita";
            copies[1].Status = CopyStatus.Lent;
            db.Loans.Add(overdue);

            Loan returned = new Loan();
            returned.BookCopyId = copies[13].Id;
            returned.BorrowerId = marko.Id;
            returned.LentOn = DateTime.Today.AddDays(-90);
            returned.DueDate = DateTime.Today.AddDays(-60);
            returned.ReturnedOn = DateTime.Today.AddDays(-62);
            db.Loans.Add(returned);

            db.SaveChanges();
        }

        private static Book NewBook(string title, string author)
        {
            Book book = new Book();
            book.Title = title;
            book.Author = author;
            return book;
        }
    }
}
