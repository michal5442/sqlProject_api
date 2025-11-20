using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace SqlProject2
{
    public class Program
    {
        static void Main(string[] args)
        {
            string connection = "Data Source=DESKTOP-1VUANBN;Initial Catalog=MyShop;Integrated Security=True;TrustServerCertificate=True;";
            SqlTables sql_tables = new SqlTables();
            sql_tables.readCategoriesData(connection);
            sql_tables.readProductsData(connection);
            sql_tables.AddRowsInCategories(connection);
            sql_tables.AddRowsInProducts(connection);
           
        }




    }
}
