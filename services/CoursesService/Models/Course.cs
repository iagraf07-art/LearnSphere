using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CoursesService.Models;

[Table("courses")]
public class Course
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(160)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    [Column("slug")]
    public string Slug { get; set; } = string.Empty;

    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(40)]
    [Column("level")]
    public string Level { get; set; } = "Начальный";

    [MaxLength(80)]
    [Column("category")]
    public string Category { get; set; } = "Программирование";

    [Column("is_published")]
    [JsonPropertyName("is_published")]
    public bool IsPublished { get; set; } = true;
}
