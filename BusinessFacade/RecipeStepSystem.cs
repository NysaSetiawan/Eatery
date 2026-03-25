using DataAccess;
using System.Collections.Generic;

namespace BusinessFacade
{
    public class RecipeStepSystem
    {

        public List<string> GetRecipeStepByRecipeID(int recipeID)
        {
            return new RecipeStepDB().GetRecipeStepByRecipeID(recipeID);
        }

    }
}