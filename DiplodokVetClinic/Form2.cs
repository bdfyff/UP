using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace DiplodokVetClinic
{
    public partial class Form2 : Form
    {
        // Строка подключения к базе данных записей на приём.
        private readonly string connectionString =
            @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Database\DiplodokClinic.mdb;";

        public Form2()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Сохраняем новую запись на приём питомца в таблицу Appointments.
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
        {
            string ownerName = textBoxOwnerName.Text.Trim();
            string phone = textBoxPhone.Text.Trim();
            string petName = textBoxPetName.Text.Trim();
            string species = textBoxSpecies.Text.Trim();
            string breed = textBoxBreed.Text.Trim();
            string ageText = textBoxAge.Text.Trim();
            string service = textBoxService.Text.Trim();
            string comment = textBoxComment.Text.Trim();
            DateTime visitDate = dateTimePickerDate.Value.Date;
            string visitTime = maskedTextBoxTime.Text.Trim();

            if (string.IsNullOrWhiteSpace(ownerName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(petName))
            {
                MessageBox.Show("Заполните минимум: ФИО владельца, телефон и кличку питомца.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int age = 0;
            if (!int.TryParse(ageText, out age))
            {
                // Если возраст ввести не смогли – считаем 0.
                age = 0;
            }

            using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
            {
                try
                {
                    dbConnection.Open();

                    string query = @"INSERT INTO Appointments 
                                    (OwnerName, Phone, PetName, Species, Breed, Age, VisitDate, VisitTime, Service, Comment)
                                     VALUES
                                    (@OwnerName, @Phone, @PetName, @Species, @Breed, @Age, @VisitDate, @VisitTime, @Service, @Comment)";

                    using (OleDbCommand cmd = new OleDbCommand(query, dbConnection))
                    {
                        cmd.Parameters.AddWithValue("@OwnerName", ownerName);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@PetName", petName);
                        cmd.Parameters.AddWithValue("@Species", species);
                        cmd.Parameters.AddWithValue("@Breed", breed);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@VisitDate", visitDate);
                        cmd.Parameters.AddWithValue("@VisitTime", visitTime);
                        cmd.Parameters.AddWithValue("@Service", service);
                        cmd.Parameters.AddWithValue("@Comment", comment);

                        int result = cmd.ExecuteNonQuery();
                        if (result == 1)
                        {
                            MessageBox.Show("Запись успешно сохранена.", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при добавлении записи.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка работы с базой данных:\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Открываем окно с общей информацией о клинике.
        /// </summary>
        private void buttonInfo_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }

        /// <summary>
        /// При закрытии этой формы выходим из приложения.
        /// </summary>
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
