using System;
using Npgsql;
using System.Windows.Forms;

namespace OOPLab2
{
    public static class DatabaseConnection
    {
        // Параметры подключения
        private static string connectionString = "Server=127.0.0.1;Port=5432;User Id=postgres;Password=1488;Database=OOPLab2;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}

/*
public static bool TestConnection()
{
    try
    {
        using (var conn = GetConnection())
        {
            conn.Open(); // Пытаемся открыть соединение
            return true;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Ошибка подключения к БД:\n\n{ex.Message}",
            "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return false;
    }
}*/