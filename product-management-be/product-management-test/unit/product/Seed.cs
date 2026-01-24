using ProductManangent.Entity;

public static class Seed
{
    public static List<Product> ListProductSeed()
    {
        return new List<Product>
        {
            new Product
            {
                name = "ข้าวผัด",
                sku = "FOOD001",
                price = 45,
                stock = 20,
                category = "อาหาร"
            },
            new Product
            {
                name = "ข้าวต้ม",
                sku = "FOOD002",
                price = 50,
                stock = 20,
                category = "อาหาร"
            },
            new Product
            {
                name = "น้ำเปล่า",
                sku = "DRINK001",
                price = 20,
                stock = 10,
                category = "เครื่องดื่ม"

            }
        };


    }
}

