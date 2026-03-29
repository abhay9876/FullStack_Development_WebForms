<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SweetHome.aspx.cs" Inherits="ECommerce.SweetHome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    .admin-btn{
        width:200px;
        height:50px;
        border:2px solid gray;
        border-radius:10px;
        box-shadow:unset;
    }

    .user-btn{
        width:200px;
        height:50px;
        border:2px solid gray;
        border-radius:10px;
    }

</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="home">
    <h1>Welcome To FS Fashion Store</h1>
    <br />
    <br />
    <asp:Button  runat="server" Text="Admin" OnClick="BtnAdmin" CssClass="admin-btn" />
    <br />
    <br />
    <asp:Button runat="server" Text="User" OnClick="BtnUser" CssClass="user-btn" />
</div>
</asp:Content>
