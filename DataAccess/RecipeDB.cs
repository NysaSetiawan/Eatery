using Common.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SystemFramework;

namespace DataAccess
{
    public class RecipeDB
    {
        public List<RecipeData> GetRecipesByDishID(int dishID)
        {
            List<RecipeData> recipes = new List<RecipeData>();

            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("dbo.Recipe_GetByDishID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DishID", dishID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RecipeData recipe = new RecipeData();
                    recipe.RecipeID = Convert.ToInt32(reader["RecipeID"]);
                    recipe.DishID = Convert.ToInt32(reader["DishID"]);
                    recipe.RecipeName = reader["RecipeName"].ToString();

                    recipes.Add(recipe);
                }
            }

            return recipes;
        }

        public RecipeData GetRecipeByID(int recipeID)
        {
            SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString);

            SqlCommand cmd = new SqlCommand("dbo.Recipe_GetByID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RecipeID", recipeID);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            RecipeData data = null;

            if (reader.Read())
            {
                data = new RecipeData();
                data.RecipeID = Convert.ToInt32(reader["RecipeID"]);
                data.DishID = Convert.ToInt32(reader["DishID"]);
                data.RecipeName = reader["RecipeName"].ToString();
            }

            conn.Close();

            return data;
        }

        public int InsertUpdateRecipe(RecipeData data)
        {
            int recipeID = 0;

            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("dbo.Recipe_InsertUpdate", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RecipeID", data.RecipeID);
                cmd.Parameters.AddWithValue("@DishID", data.DishID);
                cmd.Parameters.AddWithValue("@RecipeName", data.RecipeName);

                recipeID = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return recipeID;
        }

        public void DeleteRecipe(int recipeID)
        {
            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("dbo.Recipe_Delete", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RecipeID", recipeID);

                cmd.ExecuteNonQuery();
            }
        }

    }
}