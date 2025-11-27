using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FinalsOOPproject
{
    public abstract class Recipe : IRecipeActions
    {

        public string Name { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }
        public string Category { get; set; }

        public Recipe() { }

        public Recipe(string name, string ingredients, string instructions, string category)
        {
            Name = name;
            Ingredients = ingredients;
            Instructions = instructions;
            Category = category;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Recipe Name: {Name}");
            Console.WriteLine($"Category: {Category}");
            Console.WriteLine($"Ingredients: {Ingredients}");
            Console.WriteLine($"Instructions: {Instructions}");
        }

        public virtual void EditRecipe()
        {
            Console.Write("Enter new ingredients: ");
            Ingredients = Console.ReadLine();
            Console.Write("Enter new instructions: ");
            Instructions = Console.ReadLine();
            Console.WriteLine("Recipe updated successfully!");
        }

        public virtual string SaveToFileFormat()
        {
            return $"{Name}|{Category}|{Ingredients}|{Instructions}";
        }

        public string GetSummary()
        {
            return $"{Name} ({Category})";
        }

        public string GetCategory() => Category;

        public List<string> GetIngredientList()
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(Ingredients))
                list.AddRange(Ingredients.Split(','));
            return list;
        }
    }
}