using System;

class Product
{
    // Private Fields
    private int _productId;
    private string _modelName;
    private double _price;

    // Public Properties (Encapsulation)
    public int ProductId
    {
        get { return _productId; }
        set { _productId = value; }
    }

    public string ModelName
    {
        get { return _modelName; }
        set { _modelName = value; }
    }

    public double Price
    {
        get { return _price; }
        set { _price = value; }
    }

    // Constructor
    public Product(int productId, string modelName, double price)
    {
        ProductId = productId;
        ModelName = modelName;
        Price = price;
    }

    // Method แสดงข้อมูล
    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {ProductId} | Model: {ModelName} | Price: {Price:F2}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        // ประกาศ Array ขนาด 3
        Product[] products = new Product[3];

        // รับข้อมูล 3 รอบ
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\n--- กรอกข้อมูลสินค้าชิ้นที่ {i + 1} ---");

            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Model: ");
            string model = Console.ReadLine();

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            // สร้าง Object และเก็บลง Array
            products[i] = new Product(id, model, price);
        }

        // แสดงรายงาน
        Console.WriteLine("\n===== INVENTORY SUMMARY REPORT =====");

        foreach (Product p in products)
        {
            p.DisplayInfo();
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
