using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;

namespace PersonsApp;

public class DbContext
{
    private const string ConnectionString = @"Data Source=C:\Programming\PersonsApp\persons.db;";
    
    private readonly SqliteConnection _db;

    public DbContext()
    {
        _db = new SqliteConnection(ConnectionString);
    }

    public IEnumerable<Person>? GetAllPersons()
    {
        var persons = new List<Person>();
        
        _db.Open();
        
        const string sql = "SELECT * FROM table_persons";
        using var command = new SqliteCommand(sql, _db);
        var reader = command.ExecuteReader();
        if (!reader.HasRows) return null;
        while (reader.Read())
        {
            var id = reader.GetInt32("id");
            var lastName = reader.GetString("last_name");
            var firstName = reader.GetString("first_name");
            var patronymic = reader.IsDBNull("patronymic") 
                ? null 
                : reader.GetString("patronymic");
            var dateOfBirth = DateOnly.FromDateTime(reader.GetDateTime("date_of_birth"));
            persons.Add(new Person()
            {
                Id = id,
                LastName = lastName,
                FirstName = firstName,
                Patronymic = patronymic,
                BirthDate = dateOfBirth
            });
        }
        
        _db.Close();

        return persons;
    }

    public bool AddPerson(Person person)
    {
        _db.Open();

        const string sql = """
                           INSERT INTO table_persons(last_name,first_name,patronymic,date_of_birth)
                           VALUES (@lastName, @firstName, @patronymic, @birthDay);
                           """;
        using var command = new SqliteCommand(sql, _db);
        command.Parameters.AddWithValue("@lastName", person.LastName);
        command.Parameters.AddWithValue("@firstName", person.FirstName);
        command.Parameters.AddWithValue("@patronymic", person.Patronymic ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@birthDay", person.BirthDate);
        var result = command.ExecuteNonQuery();
        
        _db.Close();
        
        return result > 0;
    }
}