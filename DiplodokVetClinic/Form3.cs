using System;
using System.Windows.Forms;

namespace DiplodokVetClinic
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Закрываем только это окно, не трогая всё приложение.
        /// </summary>
        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
