using System.Collections;

namespace Template_Task_3.DemoClasses;

public class Product
{
    private int _stock;  // Lagrar det godkända värdet i stock

    public string Code { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock 
    { get => _stock; 
        set 
        { if (value < 0)    // Kontrollera om värdet är giltigt
            { throw new ArgumentException("Lagersaldot kan inte vara negativt."); 
            } 
            _stock = value; 
        } 
    }

    public Product(string code, string name, decimal price, int stock)
    {
        Code = code;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public override string ToString()
    {
        return $"{Code}: {Name}, {Price:F2} kr, saldo: {Stock}";
    }
}
