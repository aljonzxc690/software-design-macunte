namespace lab5
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            btnAddBook = new Button();
            listBoxBooks = new ListBox();
            label1 = new Label();
            label2 = new Label();
            btnShowBooks = new Button();
            txtBookID = new TextBox();
            label3 = new Label();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            srchAuthor = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(60, 134);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(100, 23);
            txtAuthorName.TabIndex = 0;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(60, 223);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(100, 23);
            txtBookTitle.TabIndex = 1;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(60, 309);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(100, 23);
            btnAddBook.TabIndex = 2;
            btnAddBook.Text = "Add book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(398, 96);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(354, 274);
            listBoxBooks.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 116);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 4;
            label1.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 205);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 5;
            label2.Text = "Book Title";
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(225, 309);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(100, 23);
            btnShowBooks.TabIndex = 6;
            btnShowBooks.Text = "Show book";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(225, 134);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(100, 23);
            txtBookID.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(225, 116);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 8;
            label3.Text = "Book ID";
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(60, 347);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(100, 23);
            btnDeleteBook.TabIndex = 9;
            btnDeleteBook.Text = "Delete Book ID";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(225, 347);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(100, 23);
            btnUpdateBook.TabIndex = 10;
            btnUpdateBook.Text = "Update Book ID";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // srchAuthor
            // 
            srchAuthor.Location = new Point(398, 55);
            srchAuthor.Name = "srchAuthor";
            srchAuthor.Size = new Size(354, 23);
            srchAuthor.TabIndex = 11;
            srchAuthor.TextChanged += srchAuthor_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(398, 37);
            label4.Name = "label4";
            label4.Size = new Size(102, 15);
            label4.TabIndex = 12;
            label4.Text = "Author Searchbox";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(srchAuthor);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnDeleteBook);
            Controls.Add(label3);
            Controls.Add(txtBookID);
            Controls.Add(btnShowBooks);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listBoxBooks);
            Controls.Add(btnAddBook);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private Label label1;
        private Label label2;
        private Button btnShowBooks;
        private TextBox txtBookID;
        private Label label3;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private TextBox srchAuthor;
        private Label label4;
    }
}
