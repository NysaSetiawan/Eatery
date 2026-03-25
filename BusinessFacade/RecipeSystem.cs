using Common.Data;
using DataAccess;
using System.Collections.Generic;

namespace BusinessFacade
{
    public class RecipeSystem
    {
        public List<RecipeData> GetRecipeListByDishID(int dishID)
        {
            return new RecipeDB().GetRecipesByDishID(dishID);
        }

        public RecipeData GetRecipeByID(int recipeID)
        {
            return new RecipeDB().GetRecipeByID(recipeID);
        }

        public int InsertUpdateRecipe(RecipeData data)
        {
            return new RecipeDB().InsertUpdateRecipe(data);
        }

        public void DeleteRecipe(int recipeID)
        {
            new RecipeDB().DeleteRecipe(recipeID);
        }
    }
}