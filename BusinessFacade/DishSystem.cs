using BusinessRule;
using Common.Data;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessFacade
{
    public class DishSystem
    {
        public List<DishData> GetDishList()
        {
            try
            {
                var result = new DishDB().GetDishList();
                return result ?? new List<DishData>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DishData GetDishByID(int dishID)
        {
            try
            {
                return new DishDB().GetDishByID(dishID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int InsertUpdateDish(DishData dish)
        {
            try
            {
                return new DishRule().InsertUpdateDish(dish);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteDishes(IEnumerable<int> dishIDs)
        {
            try
            {
                if (dishIDs == null || !dishIDs.Any())
                {
                    throw new Exception("No dish selected to delete");
                }
                return new DishRule().DeleteDishes(dishIDs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertUpdateRecipeDetail(DishData dish)
        {
            throw new NotImplementedException();
        }
    }
}
