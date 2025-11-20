using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Library_ADO.NET
{
    internal class Services
    {
        public int InsertData(string connectionString)
        {
            string? name, description, path;
            int categoty;
            decimal price;
            Console.WriteLine("insert category");
            categoty = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("insert name");
            name = Console.ReadLine();
            Console.WriteLine("insert price");
            price = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("insert description");
            description = Console.ReadLine();
            Console.WriteLine("insert ImagePath");
            path = Console.ReadLine();

            string query = "INSERT INTO Products(CategoryId, ProductName, ProductDescription, ProductPrice, ImagePath)" +
                            "VALUES (@CategotyId, @ProductName, @ProductDescription, @ProductPrice, @ImagePath)";

            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@CategotyId", SqlDbType.Int).Value = categoty;
                cmd.Parameters.Add("@ProductName", SqlDbType.VarChar).Value = name;
                cmd.Parameters.Add("@ProductDescription", SqlDbType.VarChar).Value = description;
                cmd.Parameters.Add("@ProductPrice", SqlDbType.Decimal).Value = price;
                cmd.Parameters.Add("@ImagePath", SqlDbType.VarChar).Value = path;

                cn.Open();
                int rowAffected = cmd.ExecuteNonQuery();
                cn.Close();

                return rowAffected;
            }
        }

        public void PrintData(string connection)
        {
            string query = "SELECT * FROM Products";

            using (SqlConnection cn = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader[0]}\t{reader[1]}\t{reader[2]}\t{reader[3]}\t{reader[4]}\t{reader[5]}");
                    }
                }
                else
                {
                    Console.WriteLine("No rows found.");
                }
                reader.Close();
                cn.Close();
            }
        }
    }
}
