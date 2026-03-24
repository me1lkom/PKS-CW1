using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class AuthorEditWindow : Window
    {
        private ApplicationContext _context;
        private Author? _author;

        public AuthorEditWindow(ApplicationContext context, int? authorId = null)
        {
            InitializeComponent();
            _context = context;

            if (authorId.HasValue && authorId.Value > 0)
            {
                _author = _context.Authors.Find(authorId.Value);
                if (_author != null)
                {
                    Title = "Редактирование автора";
                    txtFirstName.Text = _author.FirstName;
                    txtLastName.Text = _author.LastName;
                    if (_author.BirthDate.HasValue)
                        dpBirthDate.SelectedDate = _author.BirthDate.Value;
                    txtCountry.Text = _author.Country;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация 1: Имя не пустое
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 2: Фамилия не пустая
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация 3: Дата рождения не может быть в будущем
            DateTime? birthDate = dpBirthDate.SelectedDate;
            if (birthDate.HasValue && birthDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем данные для проверки
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string country = string.IsNullOrWhiteSpace(txtCountry.Text) ? null : txtCountry.Text.Trim();
            int? currentAuthorId = _author?.Id;

            // Валидация 4: Проверка на дубликат автора
            // Сначала ищем автора с такими же данными
            var existingAuthor = _context.Authors.FirstOrDefault(a =>
                a.FirstName == firstName &&
                a.LastName == lastName &&
                a.Country == country &&
                a.BirthDate == birthDate);

            // Если нашли такого автора
            if (existingAuthor != null)
            {
                // Если это редактирование и найденный автор - это тот же самый, то ок
                if (currentAuthorId.HasValue && existingAuthor.Id == currentAuthorId.Value)
                {
                    // Это тот же автор, ничего не делаем
                }
                else
                {
                    // Это другой автор с такими же данными - ошибка
                    MessageBox.Show("Автор с такими данными (имя, фамилия, страна, дата рождения) уже существует",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // Сохранение
            if (_author != null)
            {
                // Редактирование
                _author.FirstName = firstName;
                _author.LastName = lastName;
                _author.BirthDate = birthDate;
                _author.Country = country;
            }
            else
            {
                // Добавление нового
                _author = new Author
                {
                    FirstName = firstName,
                    LastName = lastName,
                    BirthDate = birthDate,
                    Country = country
                };
                _context.Authors.Add(_author);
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