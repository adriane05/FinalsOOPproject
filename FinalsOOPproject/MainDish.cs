using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FinalsOOPproject
{
    public class MainDish : Recipe
    {
        
        public int CookingTime { get; set; }
        public int Servings { get; set; }

        public MainDish(string name, string ingredients, string instructions, int cookingTime, int servings)
            : base(name, ingredients, instructions, "Main Dish")
        {
            CookingTime = cookingTime;
            Servings = servings;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Cooking Time: {CookingTime} mins");
            Console.WriteLine($"Servings: {Servings}");
        }


        public override void EditRecipe()
        {
            base.EditRecipe();
            Console.Write("Enter new Cooking Time: ");
            CookingTime = int.Parse(Console.ReadLine());
            Console.Write("Enter new servings: ");
            Servings = int.Parse(Console.ReadLine());
        }
        public override string SaveToFileFormat()
        {
            return $"{base.SaveToFileFormat()}|{CookingTime}|{Servings}";
        }
    }
}