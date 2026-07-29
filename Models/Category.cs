using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El Nombre de la categoria es obligatorio")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
}
