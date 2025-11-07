using System;
using System.Data.SqlClient;


public class  Program
{
    
static string connectionString = "Server=.;Database=ContactsDB;User Id=sa;Password=sa123456;";

    static void Printallcontacts()
    {

    SqlConnection connection = new SqlConnection(connectionString);
        string query = "SELECT * FROM Contacts";



    }
    public static void Main(string[] args)
    {
        



    }
}