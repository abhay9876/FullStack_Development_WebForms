<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ECommerce.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="dash"> 
    <div class="dash1">
        <a href="Cart.aspx"> Go To Cart </a>
        <a href="Wishlist.aspx">WishList</a>
        <a href="Order.aspx">Orders</a>
        <a href="History.aspx">History</a>
        <asp:Button runat="server" ID="LogOut" Text="Log Out" OnClick="Btn_LogOut"  />
   </div>
        <br />
        <br />

    <asp:GridView ID="GridView1" runat="server" Width="70%" Height="250px"  AutoGenerateColumns="false" CssClass="dashGrid" OnRowCommand="Grid_Row" CommandName="AddCart">
    <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="ProductName" />
        <asp:BoundField DataField="Price" HeaderText="Price"/>
        <asp:BoundField DataField="Category" HeaderText="Category"/>  
        <asp:ButtonField ButtonType = "Button" Text="Add To Cart" CommandName="AddCart"  />
        <asp:ButtonField ButtonType="Button" Text="Add To WishList" CommandName="Wishlist" />
    </Columns>
</asp:GridView>
      <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
</asp:Content>
