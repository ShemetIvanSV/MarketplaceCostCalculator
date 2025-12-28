using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastracture.Entities;

[Index(nameof(Number))]
[Index(nameof(Date))]
[Index(nameof(CreatedAt))]
public class OrderEntity
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? Id { get; set; }
    
    /// <summary>
    /// Номер заказа.
    /// </summary>
    [MaxLength(20)]
    public string Number { get; set; }
    
    /// <summary>
    /// Дата.
    /// </summary>
    public DateOnly Date { get; set; }
    
    /// <summary>
    /// Комиссия.
    /// </summary>
    public decimal Commission { get; set; }
    
    /// <summary>
    /// Вес в граммах.
    /// </summary>
    public int Weight { get; set; }
    
    /// <summary>
    /// Логистика по китаю.
    /// </summary>
    public decimal LogisticsChinaPrice { get; set; }
    
    /// <summary>
    /// Логистика до Краснодара.
    /// </summary>
    public decimal LogisticsKrdPrice { get; set; }
    
    /// <summary>
    /// Логистика до Москвы.
    /// </summary>
    public decimal LogisticsMscPrice { get; set; }
    
    /// <summary>
    /// Итоговая стоимость.
    /// </summary>
    public decimal Sum { get; set; }
    
    /// <summary>
    /// Товары.
    /// </summary>
    public List<ProductEntity>? Products { get; set; }
    
    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}