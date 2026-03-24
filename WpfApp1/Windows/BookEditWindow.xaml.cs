using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Windows
{
    public partial class BookEditWindow : Window
    {
        private ApplicationContext _context;
        private Book? _book;
        private bool _isEdit;

        public BookEditWindow(ApplicationContext context, int? bookId = null)
        {
            InitializeComponent();
            _context = context;

            LoadAuthorsAndGenres();

            if (bookId.HasValue && bookId.Value > 0)
            {
                _isEdit = true;
                _book = _context.Books
                    .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                    .Include(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
                    .FirstOrDefault(b => b.Id == bookId.Value);

                if (_book != null)
                {
                    LoadBookData();
                }
            }
        }

        private void LoadAuthorsAndGenres()
        {
            lbAuthors.ItemsSource = _context.Authors.ToList();
            lbGenres.ItemsSource = _context.Genres.ToList();
        }

        private void LoadBookData()
        {
            Title = "Редактирование книги";
            txtTitle.Text = _book!.Title;

            // Выбираем авторов книги
            var bookAuthorIds = _book.BookAuthors.Select(ba => ba.AuthorId).ToHashSet();
            foreach (var item in lbAuthors.Items)
            {
                var author = (Author)item;
                if (bookAuthorIds.Contains(author.Id))
                {
                    lbAuthors.SelectedItems.Add(author);
                }
            }

            // Выбираем жанры книги
            var bookGenreIds = _book.BookGenres.Select(bg => bg.GenreId).ToHashSet();
            foreach (var item in lbGenres.Items)
            {
                var genre = (Genre)item;
                if (bookGenreIds.Contains(genre.Id))
                {
                    lbGenres.SelectedItems.Add(genre);
                }
            }

            txtPublishYear.Text = _book.PublishYear?.ToString();
            txtISBN.Text = _book.ISBN;
            txtQuantity.Text = _book.QuantityInStock.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация 1: Название не пустое
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 2: Выбран хотя бы один автор
            if (lbAuthors.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 3: Выбран хотя бы один жанр
            if (lbGenres.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один жанр", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 4: Количество не может быть отрицательным
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (целое число >= 0)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 5: Год издания — число и не в будущем
            int? publishYear = null;
            if (!string.IsNullOrWhiteSpace(txtPublishYear.Text))
            {
                if (!int.TryParse(txtPublishYear.Text, out int year))
                {
                    MessageBox.Show("Год издания должен быть числом", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (year < 0)
                {
                    MessageBox.Show("Год издания не может быть отрицательным", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (year > DateTime.Now.Year)
                {
                    MessageBox.Show($"Год издания не может быть в будущем (максимум {DateTime.Now.Year})", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                publishYear = year;
            }

            // Валидация 6: ISBN — только цифры (если заполнен)
            string isbn = string.IsNullOrWhiteSpace(txtISBN.Text) ? null : txtISBN.Text.Trim();
            if (!string.IsNullOrEmpty(isbn))
            {
                if (!Regex.IsMatch(isbn, @"^\d+$"))
                {
                    MessageBox.Show("ISBN может содержать только цифры", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Валидация 7: ISBN уникальность
                int? currentBookId = _book?.Id;
                var existingBook = _context.Books.FirstOrDefault(b => b.ISBN == isbn);

                if (existingBook != null)
                {
                    if (!(_isEdit && currentBookId.HasValue && existingBook.Id == currentBookId.Value))
                    {
                        MessageBox.Show("Книга с таким ISBN уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
            }

            // Получаем выбранных авторов и жанры
            var selectedAuthors = lbAuthors.SelectedItems.Cast<Author>().ToList();
            var selectedGenres = lbGenres.SelectedItems.Cast<Genre>().ToList();

            if (_isEdit && _book != null)
            {
                // Обновление существующей книги
                _book.Title = txtTitle.Text.Trim();
                _book.PublishYear = publishYear;
                _book.ISBN = isbn;
                _book.QuantityInStock = quantity;

                // Обновляем связи с авторами
                _context.BookAuthors.RemoveRange(_book.BookAuthors);
                foreach (var author in selectedAuthors)
                {
                    _context.BookAuthors.Add(new BookAuthor { BookId = _book.Id, AuthorId = author.Id });
                }

                // Обновляем связи с жанрами
                _context.BookGenres.RemoveRange(_book.BookGenres);
                foreach (var genre in selectedGenres)
                {
                    _context.BookGenres.Add(new BookGenre { BookId = _book.Id, GenreId = genre.Id });
                }
            }
            else
            {
                // Создание новой книги
                var book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    PublishYear = publishYear,
                    ISBN = isbn,
                    QuantityInStock = quantity
                };

                _context.Books.Add(book);
                _context.SaveChanges(); // Сохраняем, чтобы получить Id книги

                // Добавляем связи с авторами
                foreach (var author in selectedAuthors)
                {
                    _context.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = author.Id });
                }

                // Добавляем связи с жанрами
                foreach (var genre in selectedGenres)
                {
                    _context.BookGenres.Add(new BookGenre { BookId = book.Id, GenreId = genre.Id });
                }
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}