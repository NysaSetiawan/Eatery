using System;

namespace Common.Data
{
    public class RecipeDetailData
    {
        public int RecipeDetailID { get; set; }

        public int RecipeID { get; set; }

        public string Ingredient { get; set; }

        public int Quantity { get; set; }

        public string Unit { get; set; }
    }
}