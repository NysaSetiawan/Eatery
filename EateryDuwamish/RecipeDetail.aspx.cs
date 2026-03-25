using BusinessFacade;
using Common.Data;
using Common.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Web.Controls;

namespace EateryDuwamish

{
    public partial class RecipeDetail : System.Web.UI.Page
    {
        protected const string DEFAULT_DDL_VALUE = "0";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                pnlFormRecipeDetail.Visible = true;
            }

            if (!IsPostBack)
            {
                ShowNotificationIfExists();
                LoadRecipeDetailTable();
                LoadRecipeStep();
            }
        }

        protected int RecipeID
        {
            get
            {
                if (Request.QueryString["RecipeID"] != null)
                {
                    string encryptedID = Request.QueryString["RecipeID"];
                    string decryptedID = Web.Controls.Rijndael.Decrypt(encryptedID);
                    return Convert.ToInt32(Request.QueryString["decryptedID"]);
                }
                return 0;
            }
        }
        private void ResetForm()
        {
            hdfRecipeDetail.Value = String.Empty;
            txtIngredient.Text = String.Empty;
            txtQuantity.Text = String.Empty;
            ddlUnit.Text = String.Empty;
        }

        private RecipeDetailData GetFormData()
        {
            RecipeDetailData data = new RecipeDetailData();

            data.RecipeDetailID = String.IsNullOrEmpty(hdfRecipeDetail.Value)
                ? 0
                : Convert.ToInt32(hdfRecipeDetail.Value);

            data.RecipeID = Convert.ToInt32(Request.QueryString["RecipeID"]);
            data.Ingredient = txtIngredient.Text;
            data.Quantity = Convert.ToInt32(txtQuantity.Text);
            data.Unit = ddlUnit.SelectedValue;

            return data;
        }

        //private void LoadRecipeDetailTable()
        //{
        //    try
        //    {
        //        int recipeID = Convert.ToInt32(Request.QueryString["RecipeID"]);
        //        List<RecipeDetailData> listData = new RecipeDetailSystem().GetRecipeDetailByRecipeID(recipeID);
        //        rptRecipeDetail.DataSource = listData;
        //        rptRecipeDetail.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        notifRecipeDetail.Show($"ERROR LOAD TABLE: {ex.Message}", NotificationType.Danger);
        //    }
        //}


        private void LoadRecipeDetailTable()
        {
            string connStr = @"Data Source=localhost;Initial Catalog=Eatery;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("RecipeDetail_GetByRecipeID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                string encryptedRecipeID = Request.QueryString["RecipeID"];
                string decryptedRecipeID = Web.Controls.Rijndael.Decrypt(encryptedRecipeID);
                int recipeID = Convert.ToInt32(decryptedRecipeID);

                cmd.Parameters.AddWithValue("@RecipeID", recipeID);
                SqlDataReader reader = cmd.ExecuteReader();

                rptRecipeDetail.DataSource = reader;
                rptRecipeDetail.DataBind();
            }
        }

        #region DATA TABLE MANAGEMENT
        private void LoadDishTable()
        {
            try
            {
                int recipeID = RecipeID;

                if (recipeID == 0)
                    throw new Exception("RecipeID not found");

                RecipeData recipe = new RecipeSystem().GetRecipeByID(recipeID);

                if (recipe == null)
                    throw new Exception("Recipe not found in database");

                int dishID = recipe.DishID;

                List<RecipeDetailData> listDetail =
                    new RecipeDetailSystem().GetRecipeDetailList(recipeID);

                rptRecipeDetail.DataSource = listDetail;
                rptRecipeDetail.DataBind();
            }
            catch (Exception ex)
            {
                notifRecipeDetail.Show($"ERROR LOAD TABLE: {ex.Message}", NotificationType.Danger);
            }
        }

        protected void rptRecipeDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                RecipeDetailData detail = (RecipeDetailData)e.Item.DataItem;

                LinkButton lbRecipeDetail = (LinkButton)e.Item.FindControl("lbRecipeDetail");
                Literal litPrice = (Literal)e.Item.FindControl("litPrice");

                lbRecipeDetail.Text = detail.Ingredient;
                lbRecipeDetail.CommandArgument = detail.RecipeDetailID.ToString();

                litPrice.Text = detail.Quantity.ToString();

                CheckBox chkChoose = (CheckBox)e.Item.FindControl("chkChoose");
                chkChoose.Attributes.Add("data-value", detail.RecipeDetailID.ToString());
            }
        }
        protected void rptRecipeDetail_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EDIT")
            {
                int recipeDetailID = Convert.ToInt32(e.CommandArgument);

                RecipeDetailData detail =
                    new RecipeDetailSystem().GetRecipeDetailByID(recipeDetailID);

                hdfRecipeDetail.Value = detail.RecipeDetailID.ToString();

                txtIngredient.Text = detail.Ingredient;
                txtQuantity.Text = detail.Quantity.ToString();
                ddlUnit.Text = detail.Unit;

                pnlFormRecipeDetail.Visible = true;

                txtIngredient.Focus();
            }
        }
        #endregion

        #region BUTTON EVENT MANAGEMENT






        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        RecipeDetailData data = GetFormData();
        //        int rowAffected = new RecipeDetailSystem().InsertUpdateRecipeDetail(data);

        //        if (rowAffected <= 0)
        //            throw new Exception("No Data Recorded");

        //        Session["save-success"] = 1;
        //        Response.Redirect(Request.RawUrl);
        //    }
        //    catch (Exception ex)
        //    {
        //        notifRecipeDetail.Show($"ERROR SAVE DATA: {ex.Message}", NotificationType.Danger);
        //    }
        //}





        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = @"Data Source=localhost;Initial Catalog=Eatery;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("RecipeDetail_InsertUpdate", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter paramID = new SqlParameter("@IngredientID", SqlDbType.Int);
                    paramID.Direction = ParameterDirection.InputOutput;
                    paramID.Value = string.IsNullOrEmpty(hdfRecipeDetail.Value) ? 0 : Convert.ToInt32(hdfRecipeDetail.Value);
                    cmd.Parameters.Add(paramID);

                    string encryptedRecipeID = Request.QueryString["RecipeID"];
                    string decryptedRecipeID = Web.Controls.Rijndael.Decrypt(encryptedRecipeID);
                    int recipeID = Convert.ToInt32(decryptedRecipeID);

                    cmd.Parameters.AddWithValue("@RecipeID", recipeID);
                    cmd.Parameters.AddWithValue("@DishID", 1);
                    cmd.Parameters.AddWithValue("@IngredientName", txtIngredient.Text);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@Unit", ddlUnit.Text);

                    cmd.ExecuteNonQuery();
                }

                LoadRecipeDetailTable();

                pnlFormRecipeDetail.Visible = false;

                notifRecipeDetail.Show("Data berhasil disimpan", NotificationType.Success);
            }
            catch (Exception ex)
            {
                notifRecipeDetail.Show(ex.Message, NotificationType.Danger);
            }

            if (ddlUnit.SelectedValue == "")
            {
                notifRecipeDetail.Show("Unit must be selected", NotificationType.Warning);
                return;
            }
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlFormRecipeDetail.Visible = true;

            txtIngredient.Text = "";
            txtQuantity.Text = "";
            ddlUnit.Text = "";
            hdfRecipeDetail.Value = "0";
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hdfDeletedRecipeDetail.Value))
                    throw new Exception("No data selected to delete");

                using (SqlConnection conn = new SqlConnection(@"Data Source=localhost;Initial Catalog=Eatery;Integrated Security=True"))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("RecipeDetail_Delete", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IngredientIDs", hdfDeletedRecipeDetail.Value);
                    cmd.ExecuteNonQuery();
                }

                LoadRecipeDetailTable();
                notifRecipeDetail.Show("Data berhasil dihapus", NotificationType.Success);
            }
            catch (Exception ex)
            {
                notifRecipeDetail.Show("ERROR DELETE DATA: " + ex.Message, NotificationType.Danger);
                notifRecipeDetail.Show("Selected IDs: " + hdfDeletedRecipeDetail.Value, NotificationType.Warning);

            }
        }
        #endregion

        #region NOTIFICATION MANAGEMENT
        private void ShowNotificationIfExists()
        {
            if (Session["save-success"] != null)
            {
                notifRecipeDetail.Show("Data sukses disimpan", NotificationType.Success);
                Session.Remove("save-success");
            }
            if (Session["delete-success"] != null)
            {
                notifRecipeDetail.Show("Data sukses dihapus", NotificationType.Success);
                Session.Remove("delete-success");
            }
        }

        private void LoadRecipeStep()
        {
            try
            {
                int recipeID = RecipeID;

                List<string> steps =
                    new RecipeStepSystem().GetRecipeStepByRecipeID(recipeID);

                txtRecipeDescription.Text = string.Join("\r\n", steps);
            }
            catch (Exception ex)
            {
                notifRecipeDetail.Show(ex.Message, NotificationType.Danger);
            }
        }
        #endregion


    }
}