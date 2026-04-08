using System;
using System.Windows.Forms;

namespace SystemControlStudy
{
    static class Program
    {
        // Текущий авторизованный пользователь (глобальный)
        public static User CurrentUser { get; set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Проверяем соединение с БД
            try
            {
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(
                    DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось подключиться к базе данных MySQL.\n\n" +
                    $"Проверьте:\n• MySQL запущен\n• Параметры в DatabaseHelper.cs верны\n\n" +
                    $"Ошибка: {ex.Message}",
                    "Ошибка подключения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Запускаем форму авторизации
            Application.Run(new FormLogin());
        }
    }
}
