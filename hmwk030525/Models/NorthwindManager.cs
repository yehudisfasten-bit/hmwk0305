using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace hmwk030525.Models
{
    public class NorthwindManager
    {
        private readonly string _connectionstring;
        public NorthwindManager(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public List<Product> GetProductsByUnitsInStock(int min, int max)
        {
            SqlConnection connection = new SqlConnection(_connectionstring);
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"Select ProductId, ProductName, UnitsInStock from Products
                                WHERE UnitsInStock Between @min AND @max";
            cmd.Parameters.AddWithValue("@min", min);
            cmd.Parameters.AddWithValue("@max", max);
            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Product> products = new List<Product>();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = (int)reader["ProductId"],
                    ProductName = (string)reader["ProductName"],
                    UnitsInStock = (short)reader["UnitsInStock"]
                });
            }
            return products;
        }
    }
}