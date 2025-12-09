using Microsoft.Data.SqlClient;
using Nese.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nese.Data
{
    internal class CategoryRepository
    {
        public void Add(Category category)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnString);
            conn.Open();

            string query = "INSERT INTO Categories (Name) VALUES (@Name)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", category.Name);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection conn = new SqlConnection(DbConfig.ConnString);
            conn.Open();

            string query = "DELETE FROM Categories WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }

    }
}
