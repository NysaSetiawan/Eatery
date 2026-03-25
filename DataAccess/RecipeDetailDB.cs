using Common.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SystemFramework;

namespace DataAccess
{
    public class RecipeDetailDB
    {

        public int InsertUpdateRecipeDetail(RecipeDetailData data, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand("RecipeDetail_InsertUpdate", tran.Connection, tran);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter paramID = new SqlParameter("@IngredientID", SqlDbType.Int);
            paramID.Direction = ParameterDirection.InputOutput;
            paramID.Value = data.RecipeDetailID;
            cmd.Parameters.Add(paramID);

            cmd.Parameters.AddWithValue("@RecipeID", data.RecipeID);
            cmd.Parameters.AddWithValue("@IngredientName", data.Ingredient);
            cmd.Parameters.AddWithValue("@Quantity", data.Quantity);
            cmd.Parameters.AddWithValue("@Unit", data.Unit);

            cmd.ExecuteNonQuery();

            return Convert.ToInt32(paramID.Value);
        }


        public List<RecipeDetailData> GetRecipeDetailByRecipeID(int recipeID)
        {
            List<RecipeDetailData> result = new List<RecipeDetailData>();

            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("RecipeDetail_GetByRecipeID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RecipeID", recipeID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RecipeDetailData data = new RecipeDetailData();

                    data.RecipeDetailID = Convert.ToInt32(reader["IngredientID"]);
                    data.RecipeID = Convert.ToInt32(reader["RecipeID"]);
                    data.Ingredient = reader["IngredientName"].ToString();
                    data.Quantity = Convert.ToInt32(reader["Quantity"]);
                    data.Unit = reader["Unit"].ToString();

                    result.Add(data);
                }
            }

            return result;
        }


        public void DeleteRecipeDetail(int ingredientID, SqlTransaction sqlTran)
        {
            SqlCommand cmd = new SqlCommand("RecipeDetail_Delete", sqlTran.Connection, sqlTran);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IngredientID", ingredientID);

            cmd.ExecuteNonQuery();
        }


        public RecipeDetailData GetRecipeDetailByID(int recipeDetailID)
        {
            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("RecipeDetail_GetByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IngredientID", recipeDetailID);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    RecipeDetailData data = new RecipeDetailData();

                    data.RecipeDetailID = Convert.ToInt32(reader["IngredientID"]);
                    data.RecipeID = Convert.ToInt32(reader["RecipeID"]);
                    data.Ingredient = reader["IngredientName"].ToString();
                    data.Quantity = Convert.ToInt32(reader["Quantity"]);
                    data.Unit = reader["Unit"].ToString();

                    return data;
                }
            }

            return null;
        }

    }
}