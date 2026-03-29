<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminSignup.aspx.cs" Inherits="ECommerce.AdminSignup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    .signup{
        border:2px solid black;
        border-radius:10px;
        padding-left:150px;
        padding-bottom:30px;
    }
    .signup-h1{
        font-size:60px;
    }

    .Signup-btn{
        width:250px;
        height:40px;
        border:2px solid black;
        border-radius:10px;
        background-color:darkgrey
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="signup">
    <h1 class="signup-h1">SignUp</h1>
     Name : 
     <br />
    <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Name Required" ForeColor="Red" />
    <br />
    <br />
    Email :
        <br />
    <asp:TextBox ID="txtEmail" runat="server" ></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email Required" ForeColor ="Red" />
    &nbsp;
    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Invaid Email Entered"  ValidationExpression="\w+@\w+\.\w+" ForeColor="Green" />
    <br />
    <br />
    Age : 
        <br />
    <asp:TextBox ID ="txtAge" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate ="txtAge" ErrorMessage="Age Required" ForeColor="Red" />
    <asp:RangeValidator runat="server" ControlToValidate="txtAge" MinimumValue="18" MaximumValue="100" Type="Integer" ErrorMessage="Age Must be between 18 to 100 " ForeColor="Red" />
     <br />
 <br />
    Password:
        <br />
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password Required" ForeColor="Red" />

    <br /><br />
    Confirm Password:
        <br />
    <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Confirm Password" ForeColor="Red" />
    <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" ForeColor="Red" />

<br /><br />

    <asp:Button ID="btn" runat="server" Text="Sign Up" onClick="btn_SignUp" CssClass="Signup-btn" />
            <asp:Label runat="server" ID="lbl"></asp:Label>
            <br />
            <br />

  <a href="AdminLogin.aspx">Login</a>
</div>
</asp:Content>
