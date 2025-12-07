using System;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class database
{
    public void Database()
    {
        SqlConnection sqlConnection;
        string sqlDatabase = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=C:\Users\Ryzen 7\source\repos\Bluebird Meadows\Database1.mdf;
Integrated Security=True;";

        try
        {
            SqlConnection newSqlDatabase = new SqlConnection(sqlDatabase);
            newSqlDatabase.Open();
            Console.WriteLine("name");
            string name = Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nes: {ex.Message}");
        }


    }


}