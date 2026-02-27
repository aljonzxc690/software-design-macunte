using System.Data.Entity;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Author
        {
            public int AuthorID { get; set; }
            public string Name { get; set; }
            public virtual ICollection<Book> Books { get; set; }

        }

        public class Book
        {
            public int AuthorID { get; set; }
            public string Title { get; set; }
            public int BookID { get; set; }
            public virtual Author Author { get; set; }

        }



        public void AddAuthorWithBook(string authorName, string bookTitle)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();

            }
        }

        public List<string> GetBooksWithAuthors()
        {
            using (var context = new BookstoreContext())
            {
                var bookswithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.Title} by {b.Author.Name} , Book ID : {b.BookID}")
                    .ToList();

                return bookswithAuthors;
            }
        }

        public List<string> GetFilteredBooks(string authorName)
        {
            using (var context = new BookstoreContext())
            {
                var query = context.Books.Include(b => b.Author).AsQueryable();

                if (!string.IsNullOrWhiteSpace(authorName))
                {
                    query = query.Where(b => b.Author.Name.Contains(authorName));
                }

                return query.Select(b => $"{b.Title} by {b.Author.Name}, Book ID: {b.BookID}")
                            .ToList();
            }
        }

        public void DeleteBook(int bookId)
        {
            using (var context = new BookstoreContext())
            {

                var bookToDelete = context.Books.Find(bookId);

                if (bookToDelete != null)
                {
                    context.Books.Remove(bookToDelete);
                    context.SaveChanges();
                }
            }
        }

        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books.Include(b => b.Author).FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    book.Title = newTitle;

                    if (book.Author != null)
                    {
                        book.Author.Name = newAuthorName;
                    }
                    else
                    {
                        book.Author = new Author { Name = newAuthorName };
                    }
                    context.SaveChanges();
                }
            }
        }



        private void btnAddBook_Click(object sender, EventArgs e)
        {

            AddAuthorWithBook(txtAuthorName.Text, txtBookTitle.Text);
            MessageBox.Show("Book and Author added successfully!");
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();
            listBoxBooks.DataSource = books;
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            try
            {
                int bookId = int.Parse(txtBookID.Text);
                DeleteBook(bookId);
                MessageBox.Show("Book and Author deleted sucessfully!");
            }catch (Exception ex)
            {
                MessageBox.Show("BookID must not contain any letters.");
            }
           
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);
            UpdateBookAndAuthor(bookId, txtBookTitle.Text, txtAuthorName.Text);
            MessageBox.Show("Book and Author updated sucessfully!");
            btnShowBooks_Click(sender, e);

        }

        private void srchAuthor_TextChanged(object sender, EventArgs e)
        {

            string searchTerm = srchAuthor.Text;
            var filteredResults = GetFilteredBooks(searchTerm);
            listBoxBooks.DataSource = null;
            listBoxBooks.DataSource = filteredResults;
        }
    }
}
