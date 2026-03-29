<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="ECommerce.AdminDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <div class="dash"> 
    <div class="dash1">
        <a href="Cart.aspx"> User </a>
        <a href="Wishlist.aspx">Product</a>
        <asp:Button runat="server" ID="LogOut" Text="Log Out" OnClick="Btn_LogOut"  />
   </div>
        <br />
        <br />

    <asp:GridView ID="GridView1" runat="server" Width="70%" Height="250px"  AutoGenerateColumns="false" CssClass="dashGrid" OnRowCommand="Grid_Row" CommandName="AddCart">
    <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="ProductName" />
        <asp:BoundField DataField="Price" HeaderText="Price"/>
        <asp:BoundField DataField="Category" HeaderText="Category"/>  
    </Columns>
</asp:GridView>
      <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
</asp:Content>
