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
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Ingredients: {Ingredients}");
            Console.WriteLine($"Instructions: {Instructions}");
            Console.WriteLine($"Category: {Category}");
        }

        public override string SaveToFileFormat()
        {
            return $"{Name}|{Category}|{Ingredients}|{Instructions}";
        }
    }
}