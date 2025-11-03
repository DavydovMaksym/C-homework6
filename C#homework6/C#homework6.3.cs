namespace C_homework6_1
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public static bool operator ==(Book b1, Book b2)
        {
            if (ReferenceEquals(b1, b2))
            {
                return true;
            }
            if (b1 is null || b2 is null)
            {
                return false;
            }
            return b1.Title == b2.Title && b1.Author == b2.Author;
        }

        public static bool operator !=(Book b1, Book b2)
        {
            return !(b1 == b2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Book other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Title.GetHashCode() ^ Author.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Title} — {Author}";
        }
    }

    public class BookList
    {
        private Book[] books = new Book[0];

        public int Count => books.Length;

        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= books.Length)
                {
                    throw new IndexOutOfRangeException("Invalid index!");
                }
                return books[index];
            }
            set
            {
                if (index < 0 || index >= books.Length)
                {
                    throw new IndexOutOfRangeException("Invalid index!");
                }
                books[index] = value;
            }
        }

        public static BookList operator +(BookList list, Book book)
        {
            if (!list.Contains(book))
            {
                Book[] newArray = new Book[list.books.Length + 1];
                for (int i = 0; i < list.books.Length; i++)
                {
                    newArray[i] = list.books[i];
                }

                newArray[newArray.Length - 1] = book;
                list.books = newArray;

                Console.WriteLine($"Book \"{book.Title}\" added to the list.");
            }
            else
            {
                Console.WriteLine($"Book \"{book.Title}\" is already in the list.");
            }
            return list;
        }

        public static BookList operator -(BookList list, Book book)
        {
            int index = list.FindIndex(book);
            if (index != -1)
            {
                Book[] newArray = new Book[list.books.Length - 1];
                int j = 0;
                for (int i = 0; i < list.books.Length; i++)
                {
                    if (i != index)
                    {
                        newArray[j++] = list.books[i];
                    }
                }
                list.books = newArray;
                Console.WriteLine($"Book \"{book.Title}\" removed from the list.");
            }
            else
            {
                Console.WriteLine($"Book \"{book.Title}\" not found in the list.");
            }
            return list;
        }

        public bool Contains(Book book)
        {
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == book)
                {
                    return true;
                }
            }
            return false;
        }

        private int FindIndex(Book book)
        {
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == book)
                {
                    return i;
                }
            }
            return -1;
        }

        public void ShowAll()
        {
            if (books.Length == 0)
            {
                Console.WriteLine("The list is empty.");
                return;
            }

            Console.WriteLine("\nBooks to read:");
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BookList myList = new BookList();

            Book b1 = new Book("The Master and Margarita", "Mikhail Bulgakov");
            Book b2 = new Book("Fahrenheit 451", "Ray Bradbury");
            Book b3 = new Book("Crime and Punishment", "Fyodor Dostoevsky");

            myList += b1;
            myList += b2;
            myList += b3;
            myList += b1;

            myList.ShowAll();

            Console.WriteLine($"\nIs \"{b2.Title}\" in the list? {myList.Contains(b2)}");

            myList -= b2;
            myList.ShowAll();

            Console.WriteLine($"\nBook at index 0: {myList[0]}");

            myList[0] = new Book("1984", "George Orwell");
            myList.ShowAll();

            Console.ReadKey();
        }
    }
}
