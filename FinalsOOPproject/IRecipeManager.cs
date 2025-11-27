using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FinalsOOPproject
{
    public interface IRecipeManager
    {
        void AddRecipe(Recipe recipe);
        void RemoveRecipe(string name);
        Recipe? SearchRecipe(string name);
        List<Recipe> GetAllRecipes();
        void SaveAll();
        void LoadAll();
        void SortRecipesByCategory();
        void SortRecipesByName();
    }
}