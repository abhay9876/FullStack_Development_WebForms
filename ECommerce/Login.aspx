<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ECommerce.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .login{
            border:2px solid black;
            border-radius:10px;
            padding-left:150px;
            padding-bottom:30px;
        }
        .login-h1{
            font-size:80px;
        }

        .login-btn{
            width:250px;
            height:40px;
            border:2px solid black;
            border-radius:10px;
            background-color:darkgrey
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login" >
        <h1 class="login-h1">Login</h1>
       Email :
        <br />
        <asp:TextBox ID="txtEmail" runat="server" ></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email Required !!" ForeColor ="Red" />
        &nbsp;
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Invaid Email !!!"  ValidationExpression="\w+@\w+\.\w+" ForeColor="Red" />
        <br />
        <br />
        Password : 
        <br />
        <asp:TextBox runat="server" TextMode="Password" ID="txtPassword" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password Required !!" ForeColor="Red" />
        <br />
        <br />
        <asp:Button ID="login" runat="server" Text="Login" OnClick="btn_Login" CssClass="login-btn" />
        <br />
        <asp:Label ID="lbl" runat="server"/>
        <br />
        <a href="SignUp.aspx">Create a new account</a>
    </div>
</asp:Content>
