using Microsoft.Data.SqlClient;

namespace HW2_25_List.Data
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    public class PeopleDB
    {
        private string _connectionString;
        public PeopleDB(string connectionString)
        {
            _connectionString = connectionString;
        }
        public List<Person> GetPeople()
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM People";
            conn.Open();
            var reader = cmd.ExecuteReader();
            List<Person> people = new List<Person>();

            while (reader.Read())
            {
                Person p = new Person
                {
                    Id = (int)reader["Id"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    Age = (int)reader["age"]
                };
                people.Add(p);
            }
            conn.Close();
            return people;
        }

        public void AddPeople(List<Person> people)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "INSERT INTO People(FirstName,LastName,Age) VALUES(@first,@last,@age)";
            conn.Open();
            for(int i=0;i<people.Count;i++)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue($"@first", people[i].FirstName);
                cmd.Parameters.AddWithValue($"@last", people[i].LastName);
                cmd.Parameters.AddWithValue($"@age", people[i].Age);
                cmd.ExecuteNonQuery();
            }
            conn.Close();
        }

        public void DeleteMultiple(List<int> ids)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();

            string sql = "DELETE FROM People WHERE Id in(";
            for(int i = 0; i < ids.Count; i++)
            {
                sql += $"@id{i}";
                if (i < ids.Count - 1)
                {
                    sql += ",";
                }
            }
            sql += ")";

            cmd.CommandText = sql;
            conn.Open();
            for (int i = 0; i < ids.Count; i++)
            {
                cmd.Parameters.AddWithValue($"@id{i}", ids[i]);
            }
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }


}
