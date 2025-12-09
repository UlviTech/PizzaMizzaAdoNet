using Nese.Data;
using Nese.Models;

namespace Nese;
public class Program
{
    public static void Main(string[] args)
    {
        ProductRepository productRepo = new();
        CategoryRepository categoryRepo = new();

        categoryRepo.Add(new Category { Name = "Pizzalar" });
        categoryRepo.Add(new Category { Name = "Salatlar" });
        categoryRepo.Add(new Category { Name = "İçkilər" });
        categoryRepo.Add(new Category { Name = "Desertlər" });


        productRepo.Add(new Product { Name = "Margarita", Description = "Mozzarella, pomidor sousu, fesleğen", Price = 9.90m, Image = "margarita.jpg", CategoryId = 1 });
        productRepo.Add(new Product { Name = "Pepperoni", Description = "Pepperoni, mozzarella, sous", Price = 11.50m, Image = "pepperoni.jpg", CategoryId = 1 });
        productRepo.Add(new Product { Name = "BBQ Chicken", Description = "Toyuq, BBQ sousu, mozzarella", Price = 12.80m, Image = "bbq_chicken.jpg", CategoryId = 1 });
        productRepo.Add(new Product { Name = "Veggie Pizza", Description = "Göbələk, bibər, pomidor, zeytun", Price = 10.50m, Image = "veggie.jpg", CategoryId = 1 });
        productRepo.Add(new Product { Name = "Four Cheese", Description = "4 növ pendir qarışığı", Price = 13.20m, Image = "four_cheese.jpg", CategoryId = 1 });

        productRepo.Add(new Product { Name = "Sezar Salatı", Description = "Toyuq, kahı, kruton", Price = 7.50m, Image = "cezar.jpg", CategoryId = 2 });
        productRepo.Add(new Product { Name = "Yunan Salatı", Description = "Feta, pomidor, xiyar", Price = 6.00m, Image = "yunan.jpg", CategoryId = 2 });
        productRepo.Add(new Product { Name = "Tonnalı Salat", Description = "Tuna, qarğıdalı", Price = 7.20m, Image = "tuna.jpg", CategoryId = 2 });
        productRepo.Add(new Product { Name = "Avokado Salatı", Description = "Avokado, kahı", Price = 8.10m, Image = "avokado.jpg", CategoryId = 2 });
        productRepo.Add(new Product { Name = "Brokkoli Salatı", Description = "Brokkoli, kök", Price = 6.80m, Image = "broccoli.jpg", CategoryId = 2 });

        productRepo.Add(new Product { Name = "Coca Cola 330ml", Description = "Qazel içki", Price = 2.00m, Image = "cola.jpg", CategoryId = 3 });
        productRepo.Add(new Product { Name = "Fanta 330ml", Description = "Qazel içki", Price = 2.00m, Image = "fanta.jpg", CategoryId = 3 });
        productRepo.Add(new Product { Name = "Sprite 330ml", Description = "Qazel içki", Price = 2.00m, Image = "sprite.jpg", CategoryId = 3 });
        productRepo.Add(new Product { Name = "Ice Tea Peach", Description = "Şaftalı dadı", Price = 2.50m, Image = "icetea_peach.jpg", CategoryId = 3 });
        productRepo.Add(new Product { Name = "Americano", Description = "Espresso əsaslı qəhvə", Price = 3.50m, Image = "americano.jpg", CategoryId = 3 });

        productRepo.Add(new Product { Name = "Tiramisu", Description = "Mascarpone, kakao", Price = 5.90m, Image = "tiramisu.jpg", CategoryId = 4 });
        productRepo.Add(new Product { Name = "Cheesecake", Description = "Krem pendir", Price = 6.20m, Image = "cheesecake.jpg", CategoryId = 4 });
        productRepo.Add(new Product { Name = "Fondant", Description = "İsti şokoladlı desert", Price = 6.80m, Image = "fondant.jpg", CategoryId = 4 });
        productRepo.Add(new Product { Name = "Napoleon", Description = "Lay-lay kremli tort", Price = 5.50m, Image = "napoleon.jpg", CategoryId = 4 });
        productRepo.Add(new Product { Name = "Dondurma Trio", Description = "3 növ dondurma", Price = 4.50m, Image = "icecream_trio.jpg", CategoryId = 4 });



    }
}