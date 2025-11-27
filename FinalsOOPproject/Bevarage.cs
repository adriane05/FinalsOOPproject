using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FinalsOOPproject
{
    public class Beverage : Recipe
    {
        public string Size { get; set; }
        public string DrinkType { get; set; }

        public Beverage(string name, string ingredients, string instructions, string size, string drinkType)
            : base(name, ingredients, instructions, "Beverage")
        {
            Size = size;
            DrinkType = drinkType;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Size: {Size}");
            Console.WriteLine($"Drink Type: {DrinkType}");
        }

        public override void EditRecipe()
        {
            base.EditRecipe();
            Console.Write("Enter new Size: ");
            Size = Console.ReadLine();
            Console.Write("Enter new DrinkType: ");
            DrinkType = Console.ReadLine();
        }

        public override string SaveToFileFormat()
        {
            return $"{base.SaveToFileFormat()}|{Size}|{DrinkType}";
        }
    }
}