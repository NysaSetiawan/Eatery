using Common.Data;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SystemFramework;

namespace BusinessRule
{
    public class RecipeDetailRule
    {
        RecipeDetailDB db = new RecipeDetailDB();

        public List<RecipeDetailData> GetRecipeDetailList(int recipeID)
        {
            return db.GetRecipeDetailByRecipeID(recipeID);
        }

        public RecipeDetailData GetRecipeDetailByID(int id)
        {
            return db.GetRecipeDetailByID(id);
        }

        public List<RecipeDetailData> GetRecipeDetailByRecipeID(int recipeID)
        {
            return new RecipeDetailDB().GetRecipeDetailByRecipeID(recipeID);
        }

        public int InsertUpdateRecipeDetail(RecipeDetailData data)
        {
            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    int result = db.InsertUpdateRecipeDetail(data, tran);
                    tran.Commit();
                    conn.Close();
                    return result;
                }
                catch
                {
                    tran.Rollback();
                    conn.Close();
                    throw;
                }
            }
        }

        public int DeleteRecipeDetail(IEnumerable<int> ids)
        {
            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    int total = 0;
                    foreach (int id in ids)
                    {
                        db.DeleteRecipeDetail(id, tran);
                        total++;
                    }

                    tran.Commit();
                    conn.Close();
                    return total;
                }
                catch
                {
                    tran.Rollback();
                    conn.Close();
                    throw;
                }
            }
        }
    }
}