using LibrarySystem.Data;
using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Library System (EF Core Code-First) ===\n");

            using var db = new AppDbContext();

            // Create the database
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            Console.WriteLine("Database created successfully.\n");

            SeedData(db);
            ShowData(db);
        }

        static void SeedData(AppDbContext db)
        {
            // Authors
            var author1 = new Author { Name = "Youssef Ziedan", BirthDate = new DateTime(1956, 6, 30) };
            var author2 = new Author { Name = "Naguib Mahfouz", BirthDate = new DateTime(1911, 12, 11) };
            db.Authors.AddRange(author1, author2);
            db.SaveChanges();

            // Books (each belongs to an author -> Many-to-One)
            var book1 = new Book { Title = "Azazeel", ISBN = "978-977-09-1234-5", Author = author1 };
            var book2 = new Book { Title = "The Harafish", ISBN = "978-977-09-5678-2", Author = author2 };
            db.Books.AddRange(book1, book2);
            db.SaveChanges();

            // Borrowers
            var borrower1 = new Borrower { Name = "Sara Hassan", MembershipDate = new DateTime(2025, 1, 15) };
            var borrower2 = new Borrower { Name = "Omar Khaled", MembershipDate = new DateTime(2025, 3, 20) };
            db.Borrowers.AddRange(borrower1, borrower2);
            db.SaveChanges();

            // Loans: books borrowed by borrowers -> Many-to-Many (Book <-> Borrower)
            var loan1 = new Loan
            {
                Book = book1,
                Borrower = borrower1,
                LoanDate = new DateTime(2026, 11, 1),
                ReturnDate = new DateTime(2026, 11, 20)
            };
            var loan2 = new Loan
            {
                Book = book2,
                Borrower = borrower1,
                LoanDate = new DateTime(2026, 11, 10),
                ReturnDate = null // still borrowed
            };
            db.Loans.AddRange(loan1, loan2);
            db.SaveChanges();

            Console.WriteLine("Seed data inserted.\n");
        }

        static void ShowData(AppDbContext db)
        {
            Console.WriteLine("--- Authors and their Books (One-to-Many) ---");
            var authors = db.Authors.Include(a => a.Books).ToList();
            foreach (var author in authors)
            {
                Console.WriteLine($"Author [{author.Id}] {author.Name}, BirthDate: {author.BirthDate:d}");
                foreach (var book in author.Books)
                    Console.WriteLine($"   - Book [{book.Id}] {book.Title}, ISBN: {book.ISBN}");
            }

            Console.WriteLine("\n--- Borrowers and their Loans (Many-to-Many through Loan) ---");
            var borrowers = db.Borrowers
                .Include(b => b.Loans)
                .ThenInclude(l => l.Book)
                .ToList();

            foreach (var borrower in borrowers)
            {
                Console.WriteLine($"Borrower [{borrower.Id}] {borrower.Name}, Member since: {borrower.MembershipDate:d}");
                if (borrower.Loans.Count == 0)
                {
                    Console.WriteLine("   - No loans.");
                    continue;
                }
                foreach (var loan in borrower.Loans)
                {
                    string status = loan.ReturnDate.HasValue
                        ? $"Returned: {loan.ReturnDate:d}"
                        : "Not returned yet";
                    Console.WriteLine($"   - {loan.Book.Title} | LoanDate: {loan.LoanDate:d} | {status}");
                }
            }
        }
    }
}
