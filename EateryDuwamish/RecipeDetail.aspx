<%@ Page Title="Recipe Detail" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecipeDetail.aspx.cs" Inherits="EateryDuwamish.RecipeDetail" %>
<%@ Register Src="~/UserControl/NotificationControl.ascx" TagName="NotificationControl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <script type="text/javascript">

        function ConfigureDatatable() {
            if (!$.fn.dataTable.isDataTable('#htblRecipeDetail')) {
                $('#htblRecipeDetail').DataTable({
                    stateSave: false,
                    order: [[1, "asc"]],
                    columnDefs: [{ orderable: false, targets: [0] }]
                });
            }
        }

        function ConfigureCheckboxEvent() {
            $(document).on('change', '#htblRecipeDetail input[type=checkbox]', function () {

                var value = $(this).closest('tr').find('.checkDelete').attr('data-value');
                var hiddenField = $('#<%= hdfDeletedRecipeDetail.ClientID %>');
                var deletedList = [];

                console.log("Checkbox clicked:", value);

                if (hiddenField.val() != "")
                    deletedList = hiddenField.val().split(',');

                if ($(this).is(':checked')) {
                    if (deletedList.indexOf(value) === -1)
                        deletedList.push(value);
                }
                else {
                    var index = deletedList.indexOf(value);
                    if (index > -1)
                        deletedList.splice(index, 1);
                }

                hiddenField.val(deletedList.join(','));

                console.log("HiddenField:", hiddenField.val());
            });
        }

        function ConfigureElements() {
            ConfigureDatatable();
            ConfigureCheckboxEvent();
        }

        // INI PENGGANTI Sys.Application
        $(document).ready(function () {
            ConfigureElements();
        });

    </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Notification -->
    <uc1:NotificationControl ID="notifRecipeDetail" runat="server" />

    <div class="page-title">Master Recipe Detail</div>
    <hr />

    <!-- FORM -->
    <asp:Panel runat="server" ID="pnlFormRecipeDetail" Visible="false">
        <asp:HiddenField ID="hdfRecipeDetail" runat="server" Value="0"/>

        <div class="row">
            <div class="col-lg-4">
                <label>Ingredient</label>
                <asp:TextBox ID="txtIngredient" CssClass="form-control" runat="server" />
            </div>

            <div class="col-lg-4">
                <label>Quantity</label>
                <asp:TextBox ID="txtQuantity" CssClass="form-control" runat="server" />
            </div>

            <div class="col-lg-4">
                <label>Unit</label>
                <asp:DropDownList ID="ddlUnit" CssClass="form-control" runat="server">
                    <asp:ListItem Text="-- Select Unit --" Value="" />
                    <asp:ListItem Text="gram" Value="gram" />
                    <asp:ListItem Text="kg" Value="kg" />
                    <asp:ListItem Text="ml" Value="ml" />
                    <asp:ListItem Text="liter" Value="liter" />
                    <asp:ListItem Text="sendok" Value="sendok" />
                    <asp:ListItem Text="bungkus" Value="bungkus" />
                    <asp:ListItem Text="pcs" Value="pcs" />
                </asp:DropDownList>
            </div>
        </div>

        <div style="text-align:center; margin-top:15px;">
            <asp:Button 
                ID="btnSave" 
                runat="server" 
                Text="SUBMIT"
                CssClass="btn btn-info"
                OnClick="btnSave_Click" />
        </div>
    </asp:Panel>

    <!-- BUTTON -->
    <div class="table-header-button">
        <asp:Button ID="btnAdd" runat="server" Text="ADD"
            CssClass="btn btn-primary"
            OnClick="btnAdd_Click" />

        <asp:Button ID="btnDelete" runat="server" Text="DELETE"
            CssClass="btn btn-danger"
            OnClick="btnDelete_Click" />
    </div>

    <!-- HIDDEN FIELD DELETE -->
    <asp:HiddenField ID="hdfDeletedRecipeDetail" runat="server" />

    <!-- REPEATER -->
    <asp:Repeater ID="rptRecipeDetail" runat="server">
        <HeaderTemplate>
            <table class="table" id="htblRecipeDetail">
                <thead>
                    <tr>
                        <th></th>
                        <th>Ingredient</th>
                        <th>Quantity</th>
                        <th>Unit</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>

        <ItemTemplate>
            <tr>
                <td>
                    <div class="checkDelete" data-value='<%# Eval("IngredientID") %>'>
                        <asp:CheckBox ID="chkChoose" runat="server" />
                    </div>
                </td>
                <td><%# Eval("IngredientName") %></td>
                <td><%# Eval("Quantity") %></td>
                <td><%# Eval("Unit") %></td>
            </tr>
        </ItemTemplate>

        <FooterTemplate>
                </tbody>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <!-- RECIPE STEP -->
    <div class="form-group">
        <label>Recipe Description</label>
        <asp:TextBox 
            ID="txtRecipeDescription"
            runat="server"
            CssClass="form-control"
            TextMode="MultiLine"
            Rows="8"
            ReadOnly="true">
        </asp:TextBox>
    </div>

</asp:Content>