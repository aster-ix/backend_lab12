using System.ComponentModel.DataAnnotations;

namespace backend_lab12.Models;


public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "название должно быть от 2 до 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999, ErrorMessage = "цена должна быть от 0.01 до 999999")] // штуки для валидации
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "количество не может быть отрицательным")]
    public int Stock { get; set; }
}