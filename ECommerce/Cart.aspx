<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ECommerce.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
       <div class="dash"> 
    <div class="dash1">
        <a href="Dashboard.aspx"> Go To DashBoard</a> 
   </div>
        <br />
           <div style="text-align:center;">
                <h1 style="">Cart..</h1>
           </div>

           <asp:GridView ID="GridView2" runat="server" Width="70%" Height="150px" AutoGenerateColumns="false" CssClass="dashGrid" OnRowCommand="GridView_RowCart"  >
    <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="ProductName" />
        <asp:BoundField DataField="Price" HeaderText="Price"/>
        <asp:BoundField DataField="Quantity" HeaderText="Quantity"/>
        <asp:BoundField DataField="TotalPrice" HeaderText="Total" />
    <asp:TemplateField HeaderText="Action">
        <ItemTemplate>
        <asp:Button ID="btnRemove" runat="server" Text="Remove" 
            CommandName="RemoveCart"              
            CommandArgument='<%# Eval("Id") %>'   
            OnClientClick="return confirm('Remove this item?');" />
        </ItemTemplate>
    </asp:TemplateField>    </Columns>
    </asp:GridView>

     <div style="text-align:center;margin-top:20px; font-size: 18px; font-weight: bold;">
      <asp:Label ID="lblGrandTotal" runat="server" Visible="false"></asp:Label>
     </div>

     <div style="text-align: center;">
        <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order"  OnClick="BtnPlaceOrder" CssClass="btn-place-order" />

  <asp:Label ID="lblMessage" runat="server"></asp:Label>
     
    </div>
    <br />

</div>

</asp:Content>
