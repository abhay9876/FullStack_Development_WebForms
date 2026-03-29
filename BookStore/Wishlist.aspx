<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Wishlist.aspx.cs" Inherits="Bookstore.Wishlist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="dash"> 
        <div class="dash1">
                <a href="Dashboard.aspx"> Go To DashBoard</a> 
        </div>
        <br />
           <div style="text-align:center;">
                <h1 style="">My Wishlist</h1>
           </div>
          
        <br />

  <asp:GridView ID="GridView3" runat="server" Width="549px" AutoGenerateColumns="false" CssClass="dashGrid"  EmptyDataText="Wishlist is Empty !!" OnRowCommand="GridView_RowWish" >
    <Columns>
        <asp:BoundField DataField="BookName" HeaderText="Book Name" />
        <asp:BoundField DataField="Price" HeaderText="Price"/>
        <asp:TemplateField HeaderText="Action">
             <ItemTemplate>
                <asp:Button ID="btnRemove" runat="server" Text="Remove" 
                 CommandName="RemoveWish"              
                 CommandArgument='<%# Eval("Id") %>'   
                 OnClientClick="return confirm('Remove this item?');" />
             </ItemTemplate>
        </asp:TemplateField>

        <asp:ButtonField ButtonType = "Button" Text="Add To Cart" CommandName="AddCart"  />
      </Columns>
    </asp:GridView>
    <br />

  <asp:Label ID="lblMessage" runat="server"></asp:Label>
     
</div>
</asp:Content>
