<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="aspdotnet_project.Cart" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Cart</title>
   <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-4">

    <!-- Title -->

    <h2 class="text-center mb-4"> Your Cart</h2>

    <!-- GridView -->

    <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-striped"
    AutoGenerateColumns="False"
    DataKeyNames="CartId"
    OnRowDeleting="GridView1_RowDeleting">
    <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
        <asp:BoundField DataField="Price" HeaderText="Price" />
        <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" />

        <%-- Delete Button --%>

        <asp:CommandField ShowDeleteButton="True" DeleteText="Remove" />
    </Columns>
</asp:GridView>
    <!-- Total -->
    <div class="text-end">
        <asp:Label ID="Total" runat="server" Font-Bold="True" Font-Size="Large"></asp:Label>
    </div>
    <!-- Place Order Button -->
    <div class="text-center mt-3">
        <asp:Button ID="btnOrder" runat="server"
            Text="Place Order"
            CssClass="btn btn-success"
            OnClick="btnOrder_Click" />
    </div>
    <!-- Message -->
    <div class="text-center mt-2">
        <asp:Label ID="Msg" runat="server" ForeColor="Green"></asp:Label>
    </div>
        </div>
    </form>
</body>
</html>
