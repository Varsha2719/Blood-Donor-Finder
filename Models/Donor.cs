using System.ComponentModel.DataAnnotations;

namespace BloodDonorFinder.Models;

public class Donor
{
    public static readonly string[] BloodGroups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Range(18, 65, ErrorMessage = "Age 18 se 65 ke beech honi chahiye")]
    public int Age { get; set; }

    [Required]
    public string Gender { get; set; } = "";

    [Required, Display(Name = "Blood Group")]
    public string BloodGroup { get; set; } = "";

    [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "10 digit ka phone number daalein")]
    public string Phone { get; set; } = "";

    [Required, StringLength(100)]
    public string City { get; set; } = "";

    public DateTime RegisteredOn { get; set; }
}