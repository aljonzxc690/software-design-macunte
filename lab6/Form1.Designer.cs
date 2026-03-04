namespace lab6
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
            btnFetchBooks = new Button();
            listBoxBooks = new ListBox();
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            btnAddBook = new Button();
            label1 = new Label();
            label2 = new Label();
            btnUpdateBook = new Button();
            btnDelete = new Button();
            txtSearchBook = new TextBox();
            label3 = new Label();
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(75, 358);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(158, 47);
            btnFetchBooks.TabIndex = 0;
            btnFetchBooks.Text = "Fetch";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(209, 115);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(377, 214);
            listBoxBooks.TabIndex = 1;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(101, 66);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(158, 23);
            txtAuthorName.TabIndex = 2;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(318, 66);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(158, 23);
            txtBookTitle.TabIndex = 3;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(239, 358);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(158, 47);
            btnAddBook.TabIndex = 4;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(101, 48);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 5;
            label1.Text = "AuthorName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(320, 48);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 6;
            label2.Text = "BookTitle";
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(403, 358);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(158, 47);
            btnUpdateBook.TabIndex = 7;
            btnUpdateBook.Text = "Update";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(567, 358);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(158, 47);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearchBook
            // 
            txtSearchBook.Location = new Point(535, 66);
            txtSearchBook.Name = "txtSearchBook";
            txtSearchBook.Size = new Size(158, 23);
            txtSearchBook.TabIndex = 9;
            txtSearchBook.TextChanged += txtSearchBook_TextChanged_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(535, 48);
            label3.Name = "label3";
            label3.Size = new Size(110, 15);
            label3.TabIndex = 10;
            label3.Text = "Search by BookTitle";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(-2, 426);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(804, 23);
            progressBar1.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(progressBar1);
            Controls.Add(label3);
            Controls.Add(txtSearchBook);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdateBook);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAddBook);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Controls.Add(listBoxBooks);
            Controls.Add(btnFetchBooks);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFetchBooks;
        private ListBox listBoxBooks;
        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private Label label1;
        private Label label2;
        private Button btnUpdateBook;
        private Button btnDelete;
        private TextBox txtSearchBook;
        private Label label3;
        private ProgressBar progressBar1;
    }
}
