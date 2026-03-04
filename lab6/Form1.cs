using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab6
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

        // Asynchronous method to fetch books from the database
        public async Task<List<string>> GetBooksAsync(string searchTerm = "", IProgress<int> progress = null)
        {
            // Report 10% progress
            progress?.Report(10);

            using (var context = new BookstoreContext())
            {
                // Start building the query
                var query = context.Books.Include(b => b.Author).AsQueryable();

                if (progress != null)
                {
                    await Task.Delay(300); // Simulate a network delay so you can see the bar move
                    progress.Report(40);   // Report 40% progress
                }

                // If the user typed something, filter the query
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(b => b.Title.Contains(searchTerm));
                }

                if (progress != null)
                {
                    await Task.Delay(300); // Simulate heavy processing
                    progress.Report(70);   // Report 70% progress
                }

                // Execute the query and format the strings
                var books = await query
                    .Select(b => $"{b.Title} by {b.Author.Name}")
                    .ToListAsync();

                if (progress != null)
                {
                    await Task.Delay(300); // Simulate finalization
                    progress.Report(100);  // Report 100% progress
                }

                return books;
            }
        }

        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            // 1. Reset the progress bar to 0 before we start
            progressBar1.Value = 0;

            // 2. Create the Progress handler. 
            // This safely tells the UI thread to update the progress bar's value.
            var progressIndicator = new Progress<int>(percent =>
            {
                progressBar1.Value = percent;
            });

            // 3. Disable the button so the user can't spam clicks while it's loading
            btnFetchBooks.Enabled = false;

            // 4. Fetch the books asynchronously, passing our progressIndicator
            var books = await GetBooksAsync("", progressIndicator);

            // 5. Display the books in the ListBox
            listBoxBooks.DataSource = books;

            // 6. Re-enable the button once the task is complete
            btnFetchBooks.Enabled = true;
        }

        public async Task SaveBookAsync(string bookTitle, string authorName, IProgress<int> progress = null)
        {
            progress?.Report(20); // Report 20%

            using (var context = new BookstoreContext())
            {
                if (progress != null) await Task.Delay(300); // Simulate work

                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };
                context.Authors.Add(author);
                context.Books.Add(book);

                progress?.Report(60); // Report 60%
                if (progress != null) await Task.Delay(300); // Simulate work

                await context.SaveChangesAsync();

                progress?.Report(100); // Report 100%
            }
        }

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            var progressIndicator = new Progress<int>(percent => progressBar1.Value = percent);
            btnAddBook.Enabled = false; // Disable button to prevent spam clicks

            var authorName = txtAuthorName.Text;
            var bookTitle = txtBookTitle.Text;

            // Pass the progress indicator to the method
            await SaveBookAsync(bookTitle, authorName, progressIndicator);

            MessageBox.Show("Book and Author successfully saved!");
            listBoxBooks.DataSource = await GetBooksAsync(); // Refresh list silently

            btnAddBook.Enabled = true; // Re-enable button
        }

        // UPDATED: Now takes the original title to search, plus the new data to save
        public async Task UpdateBookAsync(string originalTitle, string newTitle, string newAuthorName, IProgress<int> progress = null)
        {
            progress?.Report(20);

            using (var context = new BookstoreContext())
            {
                if (progress != null) await Task.Delay(300);

                var bookToUpdate = await context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Title == originalTitle);

                progress?.Report(50);

                if (bookToUpdate != null)
                {
                    if (progress != null) await Task.Delay(300);

                    bookToUpdate.Title = newTitle;
                    bookToUpdate.Author.Name = newAuthorName;
                    await context.SaveChangesAsync();

                    progress?.Report(100);
                }
                else
                {
                    progress?.Report(0); // Reset if failed
                    MessageBox.Show("Could not find a book with that title in the database.");
                }
            }
        }

        // UPDATED: Now grabs the highlighted item from the ListBox first
        private async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedItem == null)
            {
                MessageBox.Show("Please select a book from the list to update.");
                return;
            }

            string selectedItem = listBoxBooks.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { " by " }, StringSplitOptions.None);
            string originalTitle = parts[0];

            var newTitle = txtBookTitle.Text;
            var newAuthorName = txtAuthorName.Text;

            var confirmResult = MessageBox.Show(
                $"Are you sure you want to update '{originalTitle}'?\n\nNew Title: {newTitle}\nNew Author: {newAuthorName}",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                progressBar1.Value = 0;
                var progressIndicator = new Progress<int>(percent => progressBar1.Value = percent);
                btnUpdateBook.Enabled = false;

                // Pass the progress indicator
                await UpdateBookAsync(originalTitle, newTitle, newAuthorName, progressIndicator);

                MessageBox.Show("Book and Author successfully updated!");
                listBoxBooks.DataSource = await GetBooksAsync(); // Refresh list silently

                btnUpdateBook.Enabled = true;
            }
        }
        public async Task DeleteBookAsync(string titleToDelete, IProgress<int> progress = null)
        {
            progress?.Report(20);

            using (var context = new BookstoreContext())
            {
                if (progress != null) await Task.Delay(300);

                var bookToDelete = await context.Books
                    .FirstOrDefaultAsync(b => b.Title == titleToDelete);

                progress?.Report(50);

                if (bookToDelete != null)
                {
                    if (progress != null) await Task.Delay(300);

                    context.Books.Remove(bookToDelete);
                    await context.SaveChangesAsync();

                    progress?.Report(100);
                }
                else
                {
                    progress?.Report(0); // Reset if failed
                    MessageBox.Show("Could not find the book in the database.");
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedItem == null)
            {
                MessageBox.Show("Please select a book from the list to delete.");
                return;
            }

            string selectedItem = listBoxBooks.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { " by " }, StringSplitOptions.None);
            string titleToDelete = parts[0];

            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete '{titleToDelete}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                progressBar1.Value = 0;
                var progressIndicator = new Progress<int>(percent => progressBar1.Value = percent);
                btnDelete.Enabled = false;

                // Pass the progress indicator
                await DeleteBookAsync(titleToDelete, progressIndicator);

                MessageBox.Show("Book successfully deleted!");
                listBoxBooks.DataSource = await GetBooksAsync(); // Refresh list silently

                btnDelete.Enabled = true;
            }
        }


        private async void txtSearchBook_TextChanged_1(object sender, EventArgs e)
        {
            // Grab whatever is currently typed in the search box
            string currentSearchTerm = txtSearchBook.Text;

            // Fetch the filtered list from the database
            var filteredBooks = await GetBooksAsync(currentSearchTerm);

            // Update the ListBox with the new results
            listBoxBooks.DataSource = filteredBooks;
        }
    }
}