using Common.Data;
using DataAccess;
using System.Collections.Generic;

namespace BusinessRule
{
    public class RecipeRule
    {
        public List<RecipeData> GetRecipesByDishID(int dishID)
        {
            return new RecipeDB().GetRecipesByDishID(dishID);
        }

        public RecipeData GetRecipeByID(int recipeID)
        {
            return new RecipeDB().GetRecipeByID(recipeID);
        }
    }
}