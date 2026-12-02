using BloodDonorFinder.Models;
using Microsoft.Data.SqlClient;

namespace BloodDonorFinder.Data;

public class DonorRepository
{
    private readonly string _conn;

    public DonorRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    public List<Donor> GetAll(string? bloodGroup = null, string? city = null)
    {
        var list = new List<Donor>();
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand(@"
            SELECT Id, Name, Age, Gender, BloodGroup, Phone, City, RegisteredOn
            FROM Donors
            WHERE (@bg IS NULL OR BloodGroup = @bg)
              AND (@city IS NULL OR City LIKE '%' + @city + '%')
            ORDER BY RegisteredOn DESC", con);
        cmd.Parameters.AddWithValue("@bg", string.IsNullOrWhiteSpace(bloodGroup) ? DBNull.Value : bloodGroup);
        cmd.Parameters.AddWithValue("@city", string.IsNullOrWhiteSpace(city) ? DBNull.Value : city.Trim());
        con.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Donor
            {
                Id = r.GetInt32(0),
                Name = r.GetString(1),
                Age = r.GetInt32(2),
                Gender = r.GetString(3),
                BloodGroup = r.GetString(4),
                Phone = r.GetString(5),
                City = r.GetString(6),
                RegisteredOn = r.GetDateTime(7)
            });
        }
        return list;
    }

    public void Add(Donor d)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand(
            "INSERT INTO Donors (Name, Age, Gender, BloodGroup, Phone, City) VALUES (@n, @a, @g, @b, @p, @c)", con);
        cmd.Parameters.AddWithValue("@n", d.Name);
        cmd.Parameters.AddWithValue("@a", d.Age);
        cmd.Parameters.AddWithValue("@g", d.Gender);
        cmd.Parameters.AddWithValue("@b", d.BloodGroup);
        cmd.Parameters.AddWithValue("@p", d.Phone);
        cmd.Parameters.AddWithValue("@c", d.City);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("DELETE FROM Donors WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        con.Open();
        cmd.ExecuteNonQuery();
    }
}