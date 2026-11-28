using task3.Models;

namespace task3.Services
{
    public class LibraryData
    {
        public List<Book> Books { get; set; } = new()
        {
            new Book { BookId = 1, BookTitle = "Clean Code", AuthorName = "Robert C. Martin", ISBN = "978-0132350884", Category = "Computer Science", PublicationYear = 2008, TotalCopies = 10, AvailableCopies = 7 },
            new Book { BookId = 2, BookTitle = "Introduction to Algorithms", AuthorName = "Thomas H. Cormen", ISBN = "978-0262046305", Category = "Computer Science", PublicationYear = 2022, TotalCopies = 8, AvailableCopies = 5 },
            new Book { BookId = 3, BookTitle = "Engineering Mechanics", AuthorName = "J. L. Meriam", ISBN = "978-1119390985", Category = "Engineering", PublicationYear = 2018, TotalCopies = 12, AvailableCopies = 12 },
            new Book { BookId = 4, BookTitle = "Principles of Economics", AuthorName = "N. Gregory Mankiw", ISBN = "978-0357038314", Category = "Economics", PublicationYear = 2020, TotalCopies = 15, AvailableCopies = 9 },
            new Book { BookId = 5, BookTitle = "Linear Algebra", AuthorName = "David C. Lay", ISBN = "978-0135851258", Category = "Mathematics", PublicationYear = 2021, TotalCopies = 6, AvailableCopies = 0 }
        };

        public List<LibraryMember> Members { get; set; } = new()
        {
            new LibraryMember { MemberId = 101, StudentName = "Ali Raza", RegistrationNumber = "2023-CS-01", Department = "Computer Science", EmailAddress = "ali@uni.edu" },
            new LibraryMember { MemberId = 102, StudentName = "Sara Khan", RegistrationNumber = "2023-EE-14", Department = "Electrical Engineering", EmailAddress = "sara@uni.edu" },
            new LibraryMember { MemberId = 103, StudentName = "Usman Tariq", RegistrationNumber = "2024-BA-09", Department = "Business", EmailAddress = "usman@uni.edu" }
        };
    }
}