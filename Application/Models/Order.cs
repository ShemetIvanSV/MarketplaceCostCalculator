using System.ComponentModel.DataAnnotations;

namespace Application.Models;

public class Order
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int? Id { get; set; }
    
    /// <summary>
    /// Номер заказа.
    /// </summary>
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
    
    //TODO: Возможно вычисляемое поле.
    /// <summary>
    /// Итоговая стоимость.
    /// </summary>
    public decimal Sum { get; set; }
    
    /// <summary>
    /// Товары.
    /// </summary>
    public List<Product>? Products { get; set; }
}