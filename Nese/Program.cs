using Nese.Data;
using Nese.Models;
using System.Text;

namespace Nese;
public class Program
{
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;



        ProductRepository productRepo = new();
        CategoryRepository categoryRepo = new();


        while (true)
        {
            Console.WriteLine("\n===== PRODUCT MENU =====");
            Console.WriteLine("1. Bütün məhsullara bax");
            Console.WriteLine("2. ID-ə görə məhsulu göstər");
            Console.WriteLine("3. Çıxış");
            Console.Write("Seçim edin: ");

            string choice = Console.ReadLine();
            Console.Clear();
            switch (choice)
            {
                case "1":
                    var products = productRepo.GetAll();
                    foreach (var p in products)
                    {
                        Console.WriteLine($"[{p.Id}] {p.Name} - {p.Price}₼");
                    }
                    break;

                case "2":
                    Console.Write("ID daxil edin: ");
                    int id = int.Parse(Console.ReadLine());

                    var product = productRepo.GetById(id);

                    if (product != null)
                        Console.WriteLine($"\n{product.Name}\n{product.Description}\nQiymət: {product.Price}₼\n");
                    else
                        Console.WriteLine("Bu ID-də məhsul tapılmadı!");
                    break;

                case "3":
                    Console.WriteLine("Çıxılır...");
                    return;

                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }

    }
}