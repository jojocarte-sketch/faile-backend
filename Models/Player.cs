using System.ComponentModel.DataAnnotations;

public class Player
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public string SaveDataJson { get; set; } = "{}";
}