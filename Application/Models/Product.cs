namespace Application.Models;

public class Product
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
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
    /// Заказ.
    /// </summary>
    public Order? Order { get; set; }
}