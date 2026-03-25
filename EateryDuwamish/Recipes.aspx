<%@ Page Title="Recipes" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Recipes.aspx.cs" 
    Inherits="EateryDuwamish.Recipes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-title">RECIPES</div>
    <hr />

    <h3>
        <asp:Literal ID="litDishName" runat="server"></asp:Literal>
    </h3>

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <asp:HiddenField ID="hfDishID" runat="server" />
    <asp:HiddenField ID="hfRecipeID" runat="server" />

    <div id="formRecipe" runat="server" visible="false">
        <h4>Form Recipe</h4>

        <asp:TextBox
            ID="txtRecipeName"
            runat="server"
            CssClass="form-control"
            Style="margin-bottom:20px;"
            placeholder="Recipe Name">
        </asp:TextBox>

        <asp:Button
            ID="btnSubmit"
            runat="server"
            Text="SUBMIT"
            CssClass="btn btn-primary"
            OnClick="btnSubmit_Click" />

        <hr />
    </div>

    <div class="table-header">
        <asp:Button
            ID="btnAdd"
            runat="server"
            Text="ADD"
            CssClass="btn btn-primary"
            OnClick="btnAdd_Click" />

        <asp:Button
            ID="btnDelete"
            runat="server"
            Text="DELETE"
            CssClass="btn btn-danger"
            OnClick="btnDelete_Click"
            OnClientClick="return confirm('Yakin ingin menghapus recipe ini?');" />
    </div>

    <div class="table-main">
        <asp:Repeater ID="rptRecipes" runat="server" OnItemCommand="rptRecipes_ItemCommand">
            <HeaderTemplate>
                <table class="table">
                    <thead>
                        <tr>
                            <th></th>
                            <th>Recipe Name</th>
                            <th>Action</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td>
                        <asp:CheckBox ID="cbDelete" runat="server" />
                        <asp:HiddenField ID="hfRecipeID" runat="server"
                            Value='<%# Eval("RecipeID") %>' />
                    </td>

                    <td>
                        <asp:Literal ID="litRecipeName" runat="server"
                            Text='<%# Eval("RecipeName") %>'>
                        </asp:Literal>
                    </td>

                    <td>
                        <asp:LinkButton ID="lbDetail" runat="server"
                            Text="Detail"
                            CommandName="DETAIL"
                            CommandArgument='<%# Eval("RecipeID") %>' />
                        
                        |
                        
                        <asp:LinkButton ID="lbEdit" runat="server"
                            Text="Edit"
                            CommandName="EDIT"
                            CommandArgument='<%# Eval("RecipeID") %>' />
                    </td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>

        </asp:Repeater>
    </div>

</asp:Content>