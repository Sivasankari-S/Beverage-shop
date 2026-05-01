namespace Beverage_shop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalBill = 0;
            Console.WriteLine("WELCOME TO SNACKS & DRINKS SHOP");
        START:
            Console.WriteLine("1. Cappuccino");
            Console.WriteLine("2. Latte");
            Console.WriteLine("3. Coke");
            Console.WriteLine("4. Sprite");
            Console.WriteLine("5. Pizza");
            Console.WriteLine("6. Pasta");
            Console.WriteLine("7. Popcorn");
            Console.Write("Choose your item (1–7): ");

            int choice = Convert.ToInt32(Console.ReadLine());

            int basePrice = 0;

            switch (choice)
            {
                case 1: 
                    basePrice = 80; 
                    break;
                case 2: 
                    basePrice = 90; 
                    break;
                case 3: 
                    basePrice = 40; 
                    break;
                case 4: 
                    basePrice = 45; 
                    break;
                case 5: 
                    basePrice = 120; 
                    break;
                case 6: 
                    basePrice = 100; 
                    break;
                case 7: 
                    basePrice = 70; 
                    break;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    goto START;
            }

            Console.Write("Choose size (small / medium / large): ");
            string size = Console.ReadLine().ToLower();

            int finalPrice = basePrice;

            switch (size)
            {
                case "small": 
                    finalPrice += 20;
                    break;
                case "medium": 
                    finalPrice += 40; 
                    break;
                case "large": 
                    finalPrice += 60; 
                    break;
                default:
                    Console.WriteLine("Invalid size! Try again.");
                    goto START;
            }

            
            Console.Write("How many do you want? (quantity): ");
            int qty = Convert.ToInt32(Console.ReadLine());

            int totalItemPrice = finalPrice * qty;
            totalBill += totalItemPrice;

            Console.WriteLine($" Your total prize to pay = Rs.{totalItemPrice}");

            
            Console.Write("\nDo you want to order another item? (yes/no): ");
            string again = Console.ReadLine().ToLower();

            if (again == "yes")
                goto START;

            
            
            Console.WriteLine($"Your Total Bill: Rs.{totalBill}");
            Console.WriteLine("Thank you! Enjoy your snacks");
            
        }
    }
    }

