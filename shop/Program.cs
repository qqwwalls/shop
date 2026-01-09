namespace shop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shop shop = new Shop("Silpo", "Lviv");

            shop.AddProduct(new Product("Meat", 240));
            shop.AddProduct(new Product("Milk", 60));
            shop.AddProduct(new Product("Potato", 38));

            foreach (Product product in shop)
            {
                Console.WriteLine(product);
            }
        }
    }
}
