using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
        
namespace FinalsOOPproject
{
    public class RecipeManager : IRecipeManager
    {
        private List<Recipe> recipes = new List<Recipe>();
        private readonly string filePath;

        public RecipeManager(string username)
        {   
            filePath = BuildFilePath(username);
            EnsureStorageDirectory();
        }

        private void EnsureStorageDirectory()
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private static string BuildFilePath(string username)
        {
            string sanitizedUser = SanitizeUserName(username);
            return Path.Combine("data", $"recipes_{sanitizedUser}.txt");
        }

        private static string SanitizeUserName(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return "user";
            }

            char[] invalidChars = Path.GetInvalidFileNameChars();
            var safeChars = username.Trim().Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray();
            string result = new string(safeChars);
            return string.IsNullOrWhiteSpace(result) ? "user" : result;
        }

        public void AddRecipe(Recipe recipe)
        {
            recipes.Add(recipe);
            Console.WriteLine("Recipe added successfully!");
        }

        public List<Recipe> GetAllRecipes()
        {
            return recipes;
        }

        public void ViewRecipes()
        {
            if (recipes.Count == 0)
            {
                Console.WriteLine("No recipes found!");
                return;
            }

            foreach (var recipe in recipes)
            {
                recipe.DisplayInfo();
                Console.WriteLine("----------------------------");
            }
        }

        public Recipe? SearchRecipe(string name)
        {
            var found = recipes.Find(r => r.Name != null && r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return found;
        }

        public void RemoveRecipe(string name)
        {
            var found = recipes.Find(r => r.Name != null && r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (found != null)
            {
                recipes.Remove(found);
                Console.WriteLine("Recipe removed successfully!");
            }
            else
            {
                Console.WriteLine("Recipe not found!");
            }
        }

        public void SaveAll()
        {
            EnsureStorageDirectory();
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var recipe in recipes)
                    writer.WriteLine(recipe.SaveToFileFormat());
            }
            Console.WriteLine("Recipes saved successfully!");
        }

        public void LoadAll()
        {
            if (!File.Exists(filePath) || !HasAnyNonEmptyLine(filePath))
                return;

            string[] lines = File.ReadAllLines(filePath);
            recipes.Clear();
            foreach (var line in lines)
            {
                string[] data = line.Split('|');
                if (data.Length >= 4)
                    recipes.Add(new ConcreteRecipe(data[0], data[2], data[3], data[1]));
            }
        }

        public void SortRecipesByName()
        {
            recipes = recipes.OrderBy(r => r.Name).ToList();
            Console.WriteLine("Recipes sorted by name.");
        }

        public void SortRecipesByCategory()
        {
            recipes = recipes.OrderBy(r => r.Category).ToList();
            Console.WriteLine("Recipes sorted by category.");
        }

        private static bool HasAnyNonEmptyLine(string path)
        {
            try
            {
                foreach (var line in File.ReadLines(path))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                // treat as empty on any I/O error
            }

            return false;
        }
    }

    public class ConcreteRecipe : Recipe
    {
        public ConcreteRecipe(string name, string ingredients, string instructions, string category)
        {
            Name = name;
            Ingredients = ingredients;
            Instructions = instructions;
            Category = category;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
        }

        public override string SaveToFileFormat()
        {
            return $"{Name}|{Category}|{Ingredients}|{Instructions}";
        }
    }

    public abstract class Recipe : IRecipeActions
    {
        public string Name { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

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
            Console.WriteLine($"Recipe: {Name}");
            Console.WriteLine($"Category: {Category}");
            Console.WriteLine();

            Console.WriteLine("Ingredients:");
            var ingredientsList = GetIngredientList()
                .Select(i => i.Trim())
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .ToList();

            if (ingredientsList.Count == 0)
            {
                Console.WriteLine("  (none)");
            }
            else
            {
                foreach (var ing in ingredientsList)
                {
                    Console.WriteLine($"  - {ing}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Instructions:");
            if (string.IsNullOrWhiteSpace(Instructions))
            {
                Console.WriteLine("  (none)");
            }
            else
            {
                // Show instructions as a block, leave formatting to the user input
                Console.WriteLine(Instructions.Trim());
            }
        }

        public virtual void EditRecipe()
        {
            Console.Write("Enter new ingredients (comma separated) (leave blank to keep current): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                Ingredients = input.Trim();
            }

            Console.Write("Enter new instructions (leave blank to keep current): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                Instructions = input.Trim();
            }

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
                list.AddRange(Ingredients.Split(',', StringSplitOptions.RemoveEmptyEntries));
            return list;
        }
    }
}