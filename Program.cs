namespace Cinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter the type of projection (Premiere, Normal, Discount): ");
            string typeOfProjection = Console.ReadLine().ToLower();

            Console.WriteLine("Please enter the number of rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the number of columns: ");
            int columns = int.Parse(Console.ReadLine());

            decimal pricePremiere = 12.00m;
            decimal priceNormal = 7.50m;
            decimal priceDiscount = 5.00m;
  
            if (typeOfProjection == "premiere")
            {
                decimal ticketPrice = rows * columns * pricePremiere;
                Console.WriteLine($"Total income: {ticketPrice:F2} EUR");
            }
            else if (typeOfProjection == "normal")
            {
                decimal ticketPrice = rows * columns * priceNormal;
                Console.WriteLine($"Total income: {ticketPrice:F2} EUR");
            }
            else if (typeOfProjection == "discount")
            {
                decimal ticketPrice = rows * columns * priceDiscount;
                Console.WriteLine($"Total income: {ticketPrice:F2} EUR");
            }
            else
            {
                Console.WriteLine("Invalid type of projection.");
            }

        }
    }
}
