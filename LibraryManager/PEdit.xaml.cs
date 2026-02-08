using Npgsql;
using System;
using System.Windows;

namespace LibraryManager
{
    public partial class PEdit : Window
    {
        private string _connectionString = "Host=localhost;Port=5433;Database=LibraryDB;Username=postgres;Password=jKj3cJHZ";
        private int _bookID;

        public PEdit(int bID)
        {
            InitializeComponent();
            _bookID = bID;

            if (bID != 0) LoadData(bID);
            else Dbutton.IsEnabled = false;
        }

        private void LoadData(int bookID)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = @"SELECT b.""Name"", b.""Author"", b.""Year"", b.""Genre"", b.""Status"" 
                                    FROM public.""Books"" b WHERE b.""BookID"" = @bookID";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bookID", bookID);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                TBname.Text = reader.GetString(0);
                                TBauthor.Text = reader.GetString(1);
                                TByear.Text = reader.GetInt32(2).ToString();
                                TBgenre.Text = reader.GetString(3);
                                TBstatus.Text = reader.GetString(4);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        private void Sbutton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBname.Text) ||
                string.IsNullOrWhiteSpace(TBauthor.Text) ||
                string.IsNullOrWhiteSpace(TByear.Text) ||
                string.IsNullOrWhiteSpace(TBgenre.Text) ||
                string.IsNullOrWhiteSpace(TBstatus.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены");
                return;
            }

            if (!int.TryParse(TByear.Text, out int year))
            {
                MessageBox.Show("Год издания должен быть числом");
                return;
            }

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();

                    if (_bookID > 0)
                    {
                        string updateQuery = @"UPDATE public.""Books"" 
                                               SET ""Name"" = @name, ""Author"" = @author, 
                                                   ""Year"" = @year, ""Genre"" = @genre, 
                                                   ""Status"" = @status 
                                               WHERE ""BookID"" = @bookID";

                        using (NpgsqlCommand cmd = new NpgsqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", TBname.Text);
                            cmd.Parameters.AddWithValue("@author", TBauthor.Text);
                            cmd.Parameters.AddWithValue("@year", year);
                            cmd.Parameters.AddWithValue("@genre", TBgenre.Text);
                            cmd.Parameters.AddWithValue("@status", TBstatus.Text);
                            cmd.Parameters.AddWithValue("@bookID", _bookID);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Книга обновлена");
                                this.Close();
                            }
                        }
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO public.""Books"" 
                                               (""Name"", ""Author"", ""Year"", ""Genre"", ""Status"") 
                                               VALUES (@name, @author, @year, @genre, @status) 
                                               RETURNING ""BookID""";

                        using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", TBname.Text);
                            cmd.Parameters.AddWithValue("@author", TBauthor.Text);
                            cmd.Parameters.AddWithValue("@year", year);
                            cmd.Parameters.AddWithValue("@genre", TBgenre.Text);
                            cmd.Parameters.AddWithValue("@status", TBstatus.Text);

                            var newBookID = cmd.ExecuteScalar();
                            if (newBookID != null)
                            {
                                MessageBox.Show($"Книга добавлена");
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        private void Dbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();

                    string deleteQuery = @"DELETE FROM public.""Books"" WHERE ""BookID"" = @bookID";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@bookID", _bookID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0) this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void Cbutton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}