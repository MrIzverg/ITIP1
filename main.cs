using System;
using System.Collections.Generic;

namespace PracticalWork1_Variant11
{
    // Интерфейс: возможность выдачи
    public interface IBorrowable
    {
        bool IsAvailable { get; }
        void Borrow(string borrower);
        void Return();
    }

    // Абстрактный базовый класс
    public abstract class LibraryItem : IBorrowable
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; protected set; } = true;
        public string Borrower { get; protected set; }

        protected LibraryItem(string title, int year)
        {
            Title = title;
            Year = year;
        }

        // Абстрактный метод — каждый тип объекта выводит свою информацию
        public abstract void DisplayInfo();

        // Реализация интерфейса
        public void Borrow(string borrower)
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Borrower = borrower;
                Console.WriteLine($"«{Title}» выдана(н) пользователю: {borrower}");
            }
            else
            {
                Console.WriteLine($"«{Title}» уже выдана(н) пользователю: {Borrower}");
            }
        }

        public void Return()
        {
            if (!IsAvailable)
            {
                Console.WriteLine($"«{Title}» возвращена(н) от пользователя: {Borrower}");
                IsAvailable = true;
                Borrower = null;
            }
            else
            {
                Console.WriteLine($"«{Title}» уже находится в библиотеке");
            }
        }

        public override string ToString()
        {
            return $"{GetType().Name}: «{Title}», {Year} г.";
        }
    }

    // Производный класс: Книга
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public int Pages { get; set; }

        public Book(string title, int year, string author, int pages)
            : base(title, year)
        {
            Author = author;
            Pages = pages;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Книга] «{Title}», автор: {Author}, {Year} г., {Pages} стр., " +
                              $"статус: {(IsAvailable ? "в наличии" : $"выдана ({Borrower})")}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, автор: {Author}, {Pages} стр.";
        }

        public override bool Equals(object obj)
        {
            if (obj is Book other)
                return Title == other.Title && Author == other.Author && Year == other.Year;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Title, Author, Year);
        }
    }

    // Производный класс: Журнал
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Publisher { get; set; }

        public Magazine(string title, int year, int issueNumber, string publisher)
            : base(title, year)
        {
            IssueNumber = issueNumber;
            Publisher = publisher;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Журнал] «{Title}», выпуск №{IssueNumber}, {Year} г., " +
                              $"издательство: {Publisher}, " +
                              $"статус: {(IsAvailable ? "в наличии" : $"выдан ({Borrower})")}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, выпуск №{IssueNumber}, {Publisher}";
        }
    }

    // Производный класс: DVD-диск
    public class DVD : LibraryItem
    {
        public int DurationMinutes { get; set; }
        public string Director { get; set; }

        public DVD(string title, int year, int durationMinutes, string director)
            : base(title, year)
        {
            DurationMinutes = durationMinutes;
            Director = director;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[DVD] «{Title}», режиссёр: {Director}, {Year} г., " +
                              $"{DurationMinutes} мин., " +
                              $"статус: {(IsAvailable ? "в наличии" : $"выдан ({Borrower})")}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, режиссёр: {Director}, {DurationMinutes} мин.";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Создаём каталог библиотеки (полиморфизм)
            List<LibraryItem> catalog = new List<LibraryItem>
            {
                new Book("Война и мир", 1869, "Л.Н. Толстой", 1225),
                new Book("Преступление и наказание", 1866, "Ф.М. Достоевский", 671),
                new Magazine("Наука и жизнь", 2024, 3, "Наука"),
                new DVD("Матрица", 1999, 136, "Вачовски")
            };

            Console.WriteLine("=== Каталог библиотеки ===\n");
            foreach (var item in catalog)
            {
                item.DisplayInfo();
            }

            Console.WriteLine("\n=== Демонстрация выдачи/возврата ===\n");
            var book = catalog[0];
            book.Borrow("Иванов И.И.");
            book.Borrow("Петров П.П.");  // уже выдана
            book.Return();
            book.Return();               // уже в библиотеке

            Console.WriteLine("\n=== ToString() ===\n");
            foreach (var item in catalog)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n=== Equals() ===\n");
            var book1 = new Book("Война и мир", 1869, "Л.Н. Толстой", 1225);
            var book2 = new Book("Война и мир", 1869, "Л.Н. Толстой", 1225);
            var book3 = new Book("Анна Каренина", 1877, "Л.Н. Толстой", 864);

            Console.WriteLine($"book1.Equals(book2) = {book1.Equals(book2)}");  // True
            Console.WriteLine($"book1.Equals(book3) = {book1.Equals(book3)}");  // False

            Console.WriteLine("\n=== Хеш-коды ===\n");
            Console.WriteLine($"book1: {book1.GetHashCode()}");
            Console.WriteLine($"book2: {book2.GetHashCode()}");
            Console.WriteLine($"book3: {book3.GetHashCode()}");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}