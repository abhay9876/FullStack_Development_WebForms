<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="ECommerce.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .login-btn{
            width:200px;
            height:50px;
            border:2px solid gray;
            border-radius:10px;
            box-shadow:unset;
        }

        .signup-btn{
            width:200px;
            height:50px;
            border:2px solid gray;
            border-radius:10px;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
    <div class="home">
        <h1>Welcome To FS Fashion Store</h1>
        <br />
        <br />
        <asp:Button  runat="server" Text="Login" OnClick="Btn_Login" CssClass="login-btn" />
        <br />
        <br />
        <asp:Button runat="server" Text="SignUp" OnClick="Btn_SignUp" CssClass="signup-btn" />
    </div>
</asp:Content>
