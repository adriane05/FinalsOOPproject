using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FinalsOOPproject
{
    public interface IRecipeActions
    { void DisplayInfo();                    
        void EditRecipe();                     
        string SaveToFileFormat();             
        string GetSummary();                  
        string GetCategory();                  
        List<string> GetIngredientList();  
    }
}