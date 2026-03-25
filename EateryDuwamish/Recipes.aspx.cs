using BusinessFacade;
using Common.Data;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using Web.Controls;

namespace EateryDuwamish
{
    public partial class Recipes : System.Web.UI.Page
    {

        //saat pertama buka
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //masih dalam bentuk encrypted
                string encryptedID = Request.QueryString["DishID"];

                //cek apakah DISH ID ada di URL
                if (!string.IsNullOrEmpty(encryptedID))
                {   //encrypt ID, decrypt, lalu disimpan di hidden field
                    string decryptedID = Web.Controls.Rijndael.Decrypt(encryptedID);
                    hfDishID.Value = decryptedID;


                    // jika dianggap 0 atau invalid, redirect ke halaman Dish
                    if (hfDishID.Value == "0")
                    {
                        Response.Redirect("Dish.aspx");
                        return;
                    }

                    LoadDishName(); //tampilkan nama dish di atas
                    LoadRecipes(); //tampilkan resep-resep yang terkait dengan dish tersebut
                }
                else
                {
                    Response.Redirect("Dish.aspx");
                }
            }
        }

        private void LoadDishName()
        {      
            int dishID = Convert.ToInt32(hfDishID.Value);
            //panggil dishsyatem untuk mendapatkan nama dish berdasarkan ID, lalu tampilkan di litDishName
            litDishName.Text = new DishSystem().GetDishByID(dishID).DishName;
        }

        private void LoadRecipes()
        {
            
            int dishID = Convert.ToInt32(hfDishID.Value);
            //mengambil daftar resep berdasarkan dish ID menggunakan RecipeSystem, lalu bind ke repeateer
            List<RecipeData> listRecipe = new RecipeSystem().GetRecipeListByDishID(dishID);
            rptRecipes.DataSource = listRecipe;
            rptRecipes.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {   
            //form untuk tambah resep baru
            formRecipe.Visible = true;
            //mengosongkan textbox
            txtRecipeName.Text = "";
            //menandakan insert
            hfRecipeID.Value = "0";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {   //apabiula textbox nama resep kosong, tampilkan pesan error
            if (string.IsNullOrWhiteSpace(txtRecipeName.Text))
            {
                lblMessage.Text = "Recipe name harus diisi!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {   
                //object untuk dikirim ke business layer
                RecipeData data = new RecipeData();
                data.RecipeID = Convert.ToInt32(hfRecipeID.Value);
                data.DishID = Convert.ToInt32(hfDishID.Value);
                data.RecipeName = txtRecipeName.Text;

                new RecipeSystem().InsertUpdateRecipe(data);

                string encryptedID = Web.Controls.Rijndael.Encrypt(data.DishID.ToString());
                //Encrypt(data.DishID.ToString());
                Response.Redirect("Recipes.aspx?DishID=" + Server.UrlEncode(encryptedID));
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (RepeaterItem item in rptRecipes.Items)
            {
                CheckBox cb = (CheckBox)item.FindControl("cbDelete");
                HiddenField hf = (HiddenField)item.FindControl("hfRecipeID");

                //jika checkbox tercentang, ambil recipe ID dari hidden field, lalu panggil method delete di RecipeSystem
                if (cb.Checked)
                {
                    int recipeID = Convert.ToInt32(hf.Value);
                    new RecipeSystem().DeleteRecipe(recipeID);
                }
            }

            string encryptedID =Web.Controls.Rijndael.Encrypt(hfDishID.Value);
            Response.Redirect("Recipes.aspx?DishID=" + Server.UrlEncode(encryptedID));
        }

        protected void rptRecipes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DETAIL")
            {
                ///command argument di aspx berisi recipe ID, lalu di-encrypt untuk dimasukkan ke URL saat redirect ke halaman detail
                string encRecipeID = Web.Controls.Rijndael.Encrypt(e.CommandArgument.ToString());
                Response.Redirect("RecipeDetail.aspx?RecipeID=" + Server.UrlEncode(encRecipeID));
            }
            else if (e.CommandName == "EDIT")
            {
                formRecipe.Visible = true;
                hfRecipeID.Value = e.CommandArgument.ToString();

                RecipeData data = new RecipeSystem().GetRecipeByID(Convert.ToInt32(hfRecipeID.Value));
                txtRecipeName.Text = data.RecipeName;
            }
        }

    }
}