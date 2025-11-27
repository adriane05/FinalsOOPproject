using System;
using System.IO;
using System.Linq;

namespace FinalsOOPproject
{
    internal class Program
    {

        static void Main(string[] args)
        {
            UserManager userManager = new UserManager();
            userManager.LoadUsers();

            string? currentUser = AuthenticationFlow(userManager);
            if (currentUser == null)
            {
                return;
            }

            RecipeManager manager = new RecipeManager(currentUser);
            manager.LoadAll();

            var mainOptions = new (string Key, string Label)[]
            {
                ("1", "Add Recipe"),
                ("2", "View Recipes"),
                ("3", "Search Recipe"),
                ("4", "Edit Recipe"),
                ("5", "Remove Recipe"),
                ("6", "Sort by Name"),
                ("7", "Sort by Category"),
                ("8", "Log Out")
            };

            while (true)
            {
                int selectedIndex = ConsoleUI.MenuWithArrowKeys("Digital Recipe Organizer", mainOptions);
                if (selectedIndex == -1)
                {
                    ConsoleUI.Info("Press Enter on a menu item to select it.");
                    Pause();
                    continue;
                }

                string choice = mainOptions[selectedIndex].Key;

                switch (choice.ToUpperInvariant())
                {
                    case "1":
                        AddRecipeFlow(manager);
                        break;
                    case "2":
                        ViewRecipesFlow(manager);
                        break;
                    case "3":
                        SearchFlow(manager);
                        break;
                    case "4":
                        EditFlow(manager);
                        break;
                    case "5":
                        RemoveFlow(manager);
                        break;
                    case "6":
                        manager.SortRecipesByName();
                        ConsoleUI.Success("Recipes sorted by name.");
                        Pause();
                        break;
                    case "7":
                        manager.SortRecipesByCategory();
                        ConsoleUI.Success("Recipes sorted by category.");
                        Pause();
                        break;
                    case "8":
                        manager.SaveAll();
                        ConsoleUI.Success("Goodbye!");
                        return;
                    default:
                        ConsoleUI.Warn("Invalid choice. Try again.");
                        Pause();
                        break;
                }
            }
        }

        private static string? AuthenticationFlow(UserManager userManager)
        {
            var authOptions = new (string Key, string Label)[]
            {
                ("1", "Log In"),
                ("2", "Register"),
                ("3", "Exit")
            };

            while (true)
            {
                int selectedIndex = ConsoleUI.MenuWithArrowKeys("Account Access", authOptions);
                if (selectedIndex == -1)
                {
                    ConsoleUI.Info("Press Enter on a menu item to select it.");
                    Pause();
                    continue;
                }

                string choice = authOptions[selectedIndex].Key;

                switch (choice.ToUpperInvariant())
                {
                    case "1":
                        if (!userManager.HasUsers())
                        {
                            ConsoleUI.Warn("No accounts found. Register a new account first.");
                            Pause();
                        }
                        else
                        {
                            string? loggedInUser = LoginFlow(userManager);
                            if (loggedInUser != null)
                            {
                                return loggedInUser;
                            }
                        }
                        break;
                    case "2":
                        RegisterFlow(userManager);
                        break;
                    case "3":
                        ConsoleUI.Info("Exiting application.");
                        return null;
                    default:
                        ConsoleUI.Warn("Invalid choice. Try again.");
                        Pause();
                        break;
                }
            }
        }

        private static string? LoginFlow(UserManager userManager)
        {
            ConsoleUI.DrawHeader("Log In");
            string username = ConsoleUI.Prompt("Username");
            ConsoleUI.Info("Password: ");
            string password = ReadPassword();

            if (userManager.TryAuthenticate(username, password, out string? actualUsername))
            {
                ConsoleUI.Success("Login successful. Welcome!");
                Pause();
                return actualUsername;
            }

            ConsoleUI.Error("Invalid username or password.");
            Pause();
            return null;
        }

        public static string ReadPassword()
        {
            string password = string.Empty;
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(intercept: true);
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else
                {
                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        private static void RegisterFlow(UserManager userManager)
        {
            ConsoleUI.DrawHeader("Register Account");

            while (true)
            {
                string username = ConsoleUI.Prompt("Choose a username");
                string password = ConsoleUI.Prompt("Choose a password");
                string confirm = ConsoleUI.Prompt("Confirm password");

                if (!password.Equals(confirm, StringComparison.Ordinal))
                {
                    ConsoleUI.Warn("Passwords do not match. Try again.");
                    continue;
                }

                if (userManager.RegisterUser(username, password, out string error))
                {
                    ConsoleUI.Success("Account created. You can now log in.");
                    Pause();
                    return;
                }

                ConsoleUI.Warn(error);
            }
        }

       

        private static void AddRecipeFlow(RecipeManager manager)
        {
            var categoryOptions = new (string Key, string Label)[]
            {
                ("1", "Main Dish"),
                ("2", "Dessert"),
                ("3", "Beverage"),
                ("4", "Other / Custom")
            };

            int selectedIndex = ConsoleUI.MenuWithArrowKeys("Select Recipe Category", categoryOptions);
            if (selectedIndex == -1)
            {
                ConsoleUI.Info("Recipe creation cancelled.");
                Pause();
                return;
            }

            string categoryKey = categoryOptions[selectedIndex].Key;
            string categoryLabel = categoryOptions[selectedIndex].Label;

            ConsoleUI.DrawHeader($"Add {categoryLabel}");

            string name = ConsoleUI.Prompt("Name");
            string ingredients = ConsoleUI.Prompt("Ingredients (comma separated)");
            string instructions = ConsoleUI.Prompt("Instructions");

            switch (categoryKey)
            {
                case "1":
                    {
                        int cookingTime = ConsoleUI.PromptInt("Cooking time (mins)", 0, 10000);
                        int servings = ConsoleUI.PromptInt("Servings", 1, 1000);
                        var md = new MainDish(name, ingredients, instructions, cookingTime, servings);
                        manager.AddRecipe(md);
                        ConsoleUI.Success("Main dish added.");
                        break;
                    }
                case "2":
                    {
                        int sweetness = ConsoleUI.PromptInt("Sweetness level (0-10)", 0, 10);
                        string temp = ConsoleUI.Prompt("Serving temperature");
                        var ds = new Dessert(name, ingredients, instructions, sweetness, temp);
                        manager.AddRecipe(ds);
                        ConsoleUI.Success("Dessert added.");
                        break;
                    }
                case "3":
                    {
                        string size = ConsoleUI.Prompt("Size");
                        string drinkType = ConsoleUI.Prompt("Drink type");
                        var bv = new Beverage(name, ingredients, instructions, size, drinkType);
                        manager.AddRecipe(bv);
                        ConsoleUI.Success("Beverage added.");
                        break;
                    }
                default:
                    {
                        string customCategory = ConsoleUI.Prompt("Category name (leave blank for General)", required: false);
                        var recipe = new ConcreteRecipe(name, ingredients, instructions, string.IsNullOrWhiteSpace(customCategory) ? "General" : customCategory);
                        manager.AddRecipe(recipe);
                        ConsoleUI.Success("Recipe added.");
                        break;
                    }
            }

            Pause();
        }

        private static void ViewRecipesFlow(RecipeManager manager)
        {
            ConsoleUI.DrawHeader("Recipes");
            var all = manager.GetAllRecipes();
            ConsoleUI.PrintTable(all.Select((r, i) => new { Index = i + 1, Name = r.Name, Category = r.Category }),
                ("#", x => x.Index.ToString()),
                ("Name", x => x.Name ?? string.Empty),
                ("Category", x => x.Category ?? string.Empty)
            );

            if (all.Count > 0)
            {
                Console.WriteLine();
                ConsoleUI.Info("Enter # to view details, or press Enter to go back.");
                string pick = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(pick, out int idx) && idx >= 1 && idx <= all.Count)
                {
                    ConsoleUI.DrawHeader($"Recipe: {all[idx - 1].Name}");
                    all[idx - 1].DisplayInfo();
                    Pause();
                }
            }
            else
            {
                Pause();
            }
        }

        private static void SearchFlow(RecipeManager manager)
        {
            ConsoleUI.DrawHeader("Search Recipe");
            string name = ConsoleUI.Prompt("Enter name");
            var found = manager.SearchRecipe(name);
            if (found == null)
            {
                ConsoleUI.Warn("Recipe not found.");
            }
            else
            {
                ConsoleUI.Success("Recipe found:");
                Console.WriteLine();
                found.DisplayInfo();
            }
            Pause();
        }

        private static void EditFlow(RecipeManager manager)
        {
            ConsoleUI.DrawHeader("Edit Recipe");
            var all = manager.GetAllRecipes();
            
            if (all.Count == 0)
            {
                ConsoleUI.Warn("No recipes found to edit.");
                Pause();
                return;
            }

            // Display recipes in a numbered list
            ConsoleUI.PrintTable(all.Select((r, i) => new { Index = i + 1, Name = r.Name, Category = r.Category }),
                ("#", x => x.Index.ToString()),
                ("Name", x => x.Name ?? string.Empty),
                ("Category", x => x.Category ?? string.Empty)
            );

            Console.WriteLine();
            ConsoleUI.Info("Enter the number of the recipe to edit (or press Enter to cancel):");
            string pick = Console.ReadLine() ?? string.Empty;
            
            if (string.IsNullOrWhiteSpace(pick))
            {
                ConsoleUI.Info("Cancelled. No recipe edited.");
                Pause();
                return;
            }

            if (int.TryParse(pick, out int idx) && idx >= 1 && idx <= all.Count)
            {
                var recipeToEdit = all[idx - 1];
                ConsoleUI.DrawHeader($"Editing: {recipeToEdit.Name}");
                recipeToEdit.EditRecipe();
                ConsoleUI.Success($"Recipe '{recipeToEdit.Name}' has been updated.");
            }
            else
            {
                ConsoleUI.Warn("Invalid selection. No recipe edited.");
            }
            
            Pause();
        }

        private static void RemoveFlow(RecipeManager manager)
        {
            ConsoleUI.DrawHeader("Remove Recipe");
            var all = manager.GetAllRecipes();
            
            if (all.Count == 0)
            {
                ConsoleUI.Warn("No recipes found to remove.");
                Pause();
                return;
            }

            // Display recipes in a numbered list
            ConsoleUI.PrintTable(all.Select((r, i) => new { Index = i + 1, Name = r.Name, Category = r.Category }),
                ("#", x => x.Index.ToString()),
                ("Name", x => x.Name ?? string.Empty),
                ("Category", x => x.Category ?? string.Empty)
            );

            Console.WriteLine();
            ConsoleUI.Info("Enter recipe number(s) to remove (separate multiple with spaces, e.g., 1 3 5) or press Enter to cancel:");
            string pick = Console.ReadLine() ?? string.Empty;
            
            if (string.IsNullOrWhiteSpace(pick))
            {
                ConsoleUI.Info("Cancelled. No recipe removed.");
                Pause();
                return;
            }

            // Parse space-separated numbers
            var parts = pick.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var validIndices = new List<int>();
            var invalidInputs = new List<string>();

            foreach (var part in parts)
            {
                string trimmed = part.Trim();
                if (int.TryParse(trimmed, out int idx) && idx >= 1 && idx <= all.Count)
                {
                    // Avoid duplicates
                    if (!validIndices.Contains(idx))
                    {
                        validIndices.Add(idx);
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(trimmed))
                    {
                        invalidInputs.Add(trimmed);
                    }
                }
            }

            
            if (invalidInputs.Count > 0)
            {
                ConsoleUI.Warn($"Invalid input(s) ignored: {string.Join("  ", invalidInputs)}");
            }

            
            if (validIndices.Count > 0)
            {
                var removedRecipes = new List<string>();
                
                // Sort indices in descending order to avoid index shifting issues
                validIndices.Sort();
                validIndices.Reverse();

                foreach (int idx in validIndices)
                {
                    string recipeName = all[idx - 1].Name ?? string.Empty;
                    if (!string.IsNullOrEmpty(recipeName))
                    {
                        manager.RemoveRecipe(recipeName);
                        removedRecipes.Add(recipeName);
                    }
                }

                if (removedRecipes.Count > 0)
                {
                    if (removedRecipes.Count == 1)
                    {
                        ConsoleUI.Success($"Recipe '{removedRecipes[0]}' has been removed.");
                    }
                    else
                    {
                        ConsoleUI.Success($"Successfully removed {removedRecipes.Count} recipes:");
                        foreach (var name in removedRecipes)
                        {
                            Console.WriteLine($"  - {name}");
                        }
                    }
                }
            }
            else
            {
                ConsoleUI.Warn("No valid recipes selected. Nothing was removed.");
            }
            
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine();
            ConsoleUI.Info("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
