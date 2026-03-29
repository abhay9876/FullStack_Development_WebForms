<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="History.aspx.cs" Inherits="ECommerce.History" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <div class="dash">
       <div class="dash1">
             <a href="Dashboard.aspx"> Go To DashBoard</a> 
        </div>
        <br />
        <div style="text-align:center;">
         <h1 style=""> Order History</h1>

            <asp:GridView ID="gvOrderHistory" runat="server" AutoGenerateColumns="false" CssClass="dashGrid" EmptyDataText="No orders yet" Width="70%" Height="250px">
            <Columns>
                <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
                <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
                <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount " />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
</div>
<br />
   </div>
</asp:Content>
