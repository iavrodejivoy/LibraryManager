using Npgsql;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace LibraryManager
{
    public partial class MainWindow : Window
    {
        private string _connectionString = "Host=localhost;Port=5433;Database=LibraryDB;Username=postgres;Password=jKj3cJHZ";
        private ObservableCollection<Books> _allBooks;
        private ICollectionView _booksView;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();

                    _allBooks = new ObservableCollection<Books>();
                    string query = @"SELECT b.""Name"", b.""Author"", b.""Year"", b.""Genre"", b.""Status"" FROM public.""Books"" b ORDER BY ""BookID"" ASC ";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _allBooks.Add( new Books
                            {
                                Name = reader.GetString(0),
                                Author = reader.GetString(1),
                                Year = reader.GetInt32(2),
                                Genre = reader.GetString(3),
                                Status = reader.GetString(4)
                            });
                        }
                    }

                    _booksView = CollectionViewSource.GetDefaultView(_allBooks);
                    DGBooks.ItemsSource = _booksView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        private void TBsearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                _booksView.Filter = item =>
                {
                    if (string.IsNullOrWhiteSpace(TBsearch.Text)) return true;

                    var book = item as Books;

                    if (book == null) return false;

                    string searchText = TBsearch.Text.ToLower();

                    return (book.Name.ToLower().Contains(searchText)) || (book.Author.ToLower().Contains(searchText));
                };

                _booksView.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        private void DGBooks_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PEdit newWindow = new PEdit(DGBooks.SelectedIndex + 1);
            newWindow.Show();
        }

        private void Badd_Click(object sender, RoutedEventArgs e)
        {
            PEdit newWindow = new PEdit(0);
            newWindow.Show();
        }
    }
}
