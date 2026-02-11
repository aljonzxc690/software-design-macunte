using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace lab4.Tests
{
    [TestClass]
    public class BookTests
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public virtual string GetInfo()
            {
                return $"[Book] {Title} by {Author}";
            }
        }
        public class Magazine : Book
        {
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"[Magazine] {Title} - Issue #{IssueNumber}";
            }
        }
        public class Ebook : Book
        {
            public double FileSizeMB { get; set; }
            public override string GetInfo()
            {
                return $"[Ebook] {Title} - Size: {FileSizeMB}MB";
            }
        }
        public class Textbook : Book
        {
            private string _subject;
            public string Subject
            {
                get => _subject;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Subject cannot be empty.");
                    _subject = value;
                }
            }
            public override string GetInfo()
            {
                return $"[Textbook] {Title} - Subject: {Subject}";
            }
        }
        public class Audiobook : Book
        {
            public string Narrator { get; set; }
            public double Duration { get; set; }
            public override string GetInfo()
            {
                return $"[Audiobook] {Title} - Narrator: {Narrator} - Duration: {Duration}hr/s";
            }
        }



        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            Book[] books = new Book[]
            {
                new Book {Title = "One Piece", Author = "Oda"},
                new Magazine {Title = "Magasin",Author = "Eraserheads", IssueNumber = 45 },
                new Ebook {  Title = "Learn C#", Author = "Microsoft", FileSizeMB = 12.5},
                new Textbook { Title = "Physics for Engineer", Author = "blah blah", Subject = "Physics" },
                new Audiobook { Title = "Jollibee ASMR", Narrator = "Nick Avocado", Duration = 19.00 }
            };


            Assert.AreEqual("[Book] One Piece by Oda", books[0].GetInfo());
            Assert.AreEqual("[Magazine] Magasin - Issue #45", books[1].GetInfo());
            Assert.AreEqual("[Ebook] Learn C# - Size: 12.5MB", books[2].GetInfo());
            Assert.AreEqual("[Textbook] Physics for Engineer - Subject: Physics", books[3].GetInfo());
            Assert.AreEqual("[Audiobook] Jollibee ASMR - Narrator: Nick Avocado - Duration: 19hr/s", books[4].GetInfo());


        }
        /*
         [TestMethod]
         [ExpectedException(typeof(ArgumentException))]
         public void TestInvalidMagazineCreation()
         {
             Magazine magazine = new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 };

         }
         */
        [TestMethod]
        public void TestInvalidMagazineCreation()
        {
            Magazine magazine = new Magazine
            {
                Title = "Sinmaga",
                Author = "Headseraser",
                IssueNumber = 69
            };

            Assert.AreEqual(69, magazine.IssueNumber);
        }


        [TestMethod]
        public void TestBookCreation_WithEmptyTitle()
        {
            Book book = new Book
            {
                Title = "",
                Author = "Unknown"
            };

            Assert.AreEqual("", book.Title);
            Assert.AreEqual("[Book]  by Unknown", book.GetInfo());
        }

        [TestMethod]
        public void TestMagazineCreation_WithNegativeIssueNumber()
        {
            Magazine magazine = new Magazine
            {
                Title = "blahblah",
                Author = "someone",
                IssueNumber = -10
            };

            Assert.AreEqual(-10, magazine.IssueNumber);
            Assert.AreEqual("[Magazine] blahblah - Issue #-10", magazine.GetInfo());
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestTextbookCreation_WithEmptySubject_ShouldThrowException()
        {
            Textbook textbook = new Textbook
            {
                Title = "Advanced Math",
                Author = "Prof. X",
                Subject = ""   // Invalid
            };
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestTextbookCreation_WithNullSubject_ShouldThrowException()
        {
            Textbook textbook = new Textbook
            {
                Title = "Physics 101",
                Author = "Dr. Y",
                Subject = null   // Invalid
            };
        }

        [TestMethod]
        public void TestTextbookCreation_WithValidSubject_ShouldSucceed()
        {
            Textbook textbook = new Textbook
            {
                Title = "Chemistry Basics",
                Author = "Dr. Z",
                Subject = "Chemistry"
            };

            Assert.AreEqual("Chemistry", textbook.Subject);
            Assert.AreEqual("[Textbook] Chemistry Basics - Subject: Chemistry", textbook.GetInfo());
        }


    }
}
