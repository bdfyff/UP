using System;
using System.Windows.Forms;

namespace DiplodokVetClinic
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа в приложение.
        /// Здесь настраивается внешний вид Windows Forms
        /// и запускается первая форма – окно авторизации.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Включаем современные визуальные стили для контролов (кнопки, поля ввода и т.д.)
            Application.EnableVisualStyles();

            // Настройка совместимости отрисовки текста.
            // Обычно оставляют false для корректной работы стандартных шрифтов.
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем основной цикл приложения, стартуя с формы авторизации.
            Application.Run(new Form1());
        }
    }
}
