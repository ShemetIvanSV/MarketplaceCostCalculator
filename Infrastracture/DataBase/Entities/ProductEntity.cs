using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Infrastracture.Entities;

[Index(nameof(Article))]
[Index(nameof(Dealer))]
public class ProductEntity
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? Id { get; set; }
    
    /// <summary>
    /// Посредник.
    /// </summary>
    public string? Dealer { get; set; }

    /// <summary>
    /// Наименование.
    /// </summary>
    public string Name { get; set; }
    
    /// <summary>
    /// Цвет
    /// </summary>
    public string? Color { get; set; }
    
    /// <summary>
    /// Фото.
    /// </summary>
    public byte[]? Photo { get; set; }
    
    /// <summary>
    /// Артикул.
    /// </summary>
    public string Article { get; set; }

    /// <summary>
    /// Цена в юанях.
    /// </summary>
    public decimal YuanPrice { get; set; }
    
    /// <summary>
    /// Себестоимость в рублях.
    /// </summary>
    public decimal Cost { get; set; }
    
    /// <summary>
    /// Вес в граммах.
    /// </summary>
    public int Weight { get; set; }
    
    /// <summary>
    /// Id заказа.
    /// </summary>
    public int? OrderId { get; set; }
    
    /// <summary>
    /// Заказ.
    /// </summary>
    public OrderEntity? Order { get; set; }
    
    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}