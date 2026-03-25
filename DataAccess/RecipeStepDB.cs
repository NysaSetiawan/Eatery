using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SystemFramework;

namespace DataAccess
{
    public class RecipeStepDB
    {
        public List<string> GetRecipeStepByRecipeID(int recipeID)
        {
            List<string> result = new List<string>();

            using (SqlConnection conn = new SqlConnection(SystemConfigurations.EateryConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("RecipeStep_GetByRecipeID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RecipeID", recipeID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string step = reader["StepNumber"].ToString() + ". " +
                                  reader["StepDescription"].ToString();

                    result.Add(step);
                }
            }

            return result;
        }

    }
}