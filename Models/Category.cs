using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El Nombre de la categoria es obligatorio")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime CreationDate { get; set; }
}
