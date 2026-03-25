using BusinessRule;
using Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessFacade
{
    public class RecipeDetailSystem
    {
        public List<RecipeDetailData> GetRecipeDetailList(int recipeID)
        {
            try
            {
                var result = new RecipeDetailRule().GetRecipeDetailList(recipeID);
                return result ?? new List<RecipeDetailData>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public RecipeDetailData GetRecipeDetailByID(int id)
        {
            try
            {
                return new RecipeDetailRule().GetRecipeDetailByID(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<RecipeDetailData> GetRecipeDetailByRecipeID(int recipeID)
        {
            try
            {
                return new RecipeDetailRule().GetRecipeDetailByRecipeID(recipeID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertUpdateRecipeDetail(RecipeDetailData data)
        {
            try
            {
                return new RecipeDetailRule().InsertUpdateRecipeDetail(data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeleteRecipeDetail(IEnumerable<int> ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                    throw new Exception("No data selected to delete");

                return new RecipeDetailRule().DeleteRecipeDetail(ids);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}