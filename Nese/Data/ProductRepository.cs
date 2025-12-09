using Microsoft.Data.SqlClient;
using Nese.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nese.Data
{
    internal class ProductRepository
    {
        public void Add(Product product)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnString);
            conn.Open();

            string query = @"INSERT INTO Products (Name, Description, Price, Image, CategoryId)
                             VALUES (@Name, @Description, @Price, @Image, @CategoryId)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Description", product.Description ?? "");
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Image", product.Image ?? "");
            cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnString);
            conn.Open();

            string query = "DELETE FROM Products WHERE Id = @Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }


        public List<Product> GetAll()
        {
            List<Product> products = new();

            using (SqlConnection conn = new SqlConnection(DbConfig.ConnString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", conn);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = (decimal)reader["Price"],
                        Image = reader["Image"].ToString(),
                        CategoryId = (int)reader["CategoryId"]
                    });
                }
            }
            return products;
        }

        public Product GetById(int id)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnString);
            conn.Open();

            string query = "SELECT * FROM Products WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Product
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"]),
                    Image = reader["Image"].ToString(),
                    CategoryId = (int)reader["CategoryId"],
                };
            }
            return null!;
        }
    }
}
