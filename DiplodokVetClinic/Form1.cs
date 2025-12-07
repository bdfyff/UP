using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace DiplodokVetClinic
{
    public partial class Form1 : Form
    {
        // Строка подключения к базе данных MS Access.
        // База лежит в папке Database рядом с .exe файлами.
        private readonly string connectionString =
            @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Database\DiplodokClinic.mdb;";

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработка нажатия кнопки "Войти".
        /// Проверяем логин и пароль пользователя в таблице Users.
        /// </summary>
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
            {
                try
                {
                    dbConnection.Open();

                    string query = "SELECT COUNT(*) FROM Users WHERE Login = @login AND [Password] = @password";
                    using (OleDbCommand cmd = new OleDbCommand(query, dbConnection))
                    {
                        // Параметры защищают от SQL-инъекций и проблем с кавычками.
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Успешный вход.", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Переход на форму записи питомца.
                            Form2 form2 = new Form2();
                            form2.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Кнопка "Выход" – аккуратно завершаем работу программы.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Если пользователь закрывает окно крестиком – приложение тоже полностью завершается.
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
