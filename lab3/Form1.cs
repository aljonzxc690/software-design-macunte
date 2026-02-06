
namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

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
            public string Subject { get; set; }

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

     
        public void DisplayBooks(Book[] books)
        {
           
            listBox1.Items.Clear();

            foreach (Book b in books)
            {
                
                listBox1.Items.Add(b.GetInfo());
            }
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            Book myBook = new Book
            {
                Title = "One Piece",
                Author = "Oda"
            };

            Magazine myMag = new Magazine
            {
                Title = "Magasin",
                Author = "Eraserheads",
                IssueNumber = 45
            };

            Ebook myEbook = new Ebook
            {
                Title = "Learn C#",
                Author = "Microsoft",
                FileSizeMB = 12.5
            };

            Textbook myTextbook = new Textbook
            {
                Title = "Physics for Engineer",
                Author = "blah blah",
                Subject = "Physics"
            };

            
            Audiobook myAudioBook = new Audiobook
            {
                Title = "Jollibee ASMR",
                Author = "Nick Avocado",
                Narrator = "Avocado Nick",
                Duration = 19.0
            };


            Book[] library = { myBook, myMag, myEbook, myAudioBook, myTextbook };

            
            DisplayBooks(library);
        }
    }
}