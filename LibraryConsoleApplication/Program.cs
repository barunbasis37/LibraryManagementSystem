using System;

namespace LibraryConsoleApplication
{
    // 1. Base Class
    class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, int itemId, bool isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        // Virtual method
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Item ID     : {ItemId}");
            Console.WriteLine($"Title       : {Title}");
            Console.WriteLine($"Available   : {IsAvailable}");
        }
    }

    // 2. Derived Class - Book
    class Book : LibraryItem
    {
        public string Author { get; set; }

        public Book(string title, int itemId, bool isAvailable, string author)
            : base(title, itemId, isAvailable)
        {
            Author = author;
        }

        // Override method
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author      : {Author}");
            Console.WriteLine("------------------------------");
        }
    }

    // 2. Derived Class - Magazine
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public Magazine(string title, int itemId, bool isAvailable, int issueNumber)
            : base(title, itemId, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        // Override method
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Issue No.   : {IssueNumber}");
            Console.WriteLine("------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 3. Create objects
            Book book1 = new Book("Clean Code", 101, true, "Robert C. Martin");
            Book book2 = new Book("C# in Depth", 102, true, "Jon Skeet");
            Magazine magazine1 = new Magazine("Tech Monthly", 201, true, 45);

            // Display all items
            Console.WriteLine("Library Items Information:\n");

            book1.DisplayInfo();
            book2.DisplayInfo();
            magazine1.DisplayInfo();

            // Demonstrate borrowing an item
            Console.WriteLine("Borrowing 'Clean Code'...\n");
            book1.IsAvailable = false;

            // Display updated status
            book1.DisplayInfo();

            Console.ReadLine();
        }
    }
}

