using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlProject2;

namespace SqlProject2
{
    public class SqlTables
    {
        public void AddRowsInCategories(string connection)
        {
            string flag = "y";
            int rowEffected = 0;
            while (flag != "n")
            {
                rowEffected += AddRowInCategory(connection);
                Console.WriteLine("Would you like to continue?(y/n)");
                flag = Console.ReadLine();
            }
            Console.WriteLine(rowEffected + "rows affected");

        }
        public int AddRowInCategory(string connection)
        {
            int rowEffected;
            string name;
            Console.WriteLine("Insert category name");
            name = Console.ReadLine();

            string query = "INSERT INTO Categories (Name) VALUES (@Name)";

            using (SqlConnection cn = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cn.Open();
                rowEffected = cmd.ExecuteNonQuery();
                cn.Close();
            }
            return rowEffected;
        }

        public void AddRowsInProducts(string connection)
        {
            string flag = "y";
            int rowEffected = 0;
            while (flag != "n")
            {
                rowEffected += AddRowInProduct(connection);
                Console.WriteLine("Would you like to continue?(y/n)");
                flag = Console.ReadLine();
            }
            Console.WriteLine(rowEffected + "rows affected");

        }

        public int AddRowInProduct(string connection)
        {
            int rowEffected;
            string name, description, img;
            int categoryID;
            double price;
            Console.WriteLine("Insert product name");
            name = Console.ReadLine();
            Console.WriteLine("Insert description name");
            description = Console.ReadLine();
            Console.WriteLine("Insert img name");
            img = Console.ReadLine();
            Console.WriteLine("Insert categoryID name");
            categoryID = int.Parse(Console.ReadLine());
            Console.WriteLine("Insert price name");
            price = double.Parse(Console.ReadLine());

            string query = "INSERT INTO Products (categoryID,name,description,price,img) VALUES (@Categoryid,@Name,@Description,@Price,@Img)";

            using (SqlConnection cn = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@Categoryid", categoryID);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Img", img);
                cn.Open();
                rowEffected = cmd.ExecuteNonQuery();
                cn.Close();
            }
            return rowEffected;
        }

        public void readCategoriesData(string connection)
        {
            string querystring = "select * from Categories";
            using(SqlConnection cn = new SqlConnection(connection)) 
            { 
                SqlCommand command = new SqlCommand(querystring, cn);

                try
                {
                    cn.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}",
                            reader[0], reader[1]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadLine();
            }
        }

        public void readProductsData(string connection)
        {
            string querystring = "select * from Products";
            using (SqlConnection cn = new SqlConnection(connection))
            {
                SqlCommand command = new SqlCommand(querystring, cn);

                try
                {
                    cn.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                            reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadLine();
            }
        }
    }
}


