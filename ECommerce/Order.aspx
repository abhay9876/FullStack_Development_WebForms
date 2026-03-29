<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Order.aspx.cs" Inherits="ECommerce.Order" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
   <div class="dash">
        <div class="dash1">
            <a href="Dashboard.aspx"> Go To DashBoard</a> 
        </div>
        <br />
        <div style="text-align:center;">
             <h1 style="">My Orders</h1>
        </div>
        <br />
         <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false"  CssClass="dashGrid" EmptyDataText="No orders found" Width="70%" Height="250px">
            <Columns>
                <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
                <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="ProductName" HeaderText="Product" />
                <asp:BoundField DataField="Price" HeaderText="Price" />
                <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                <asp:BoundField DataField="TotalPrice" HeaderText="Total" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
       <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

   </div>
</asp:Content>
