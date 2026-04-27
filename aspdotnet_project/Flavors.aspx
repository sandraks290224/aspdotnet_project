<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Flavors.aspx.cs" Inherits="aspdotnet_project.Flavors" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Repeater ID="rptProducts" runat="server">
    <ItemTemplate>
        <div style="width:200px; border:1px solid #ccc; border-radius:10px;
                    padding:10px; margin:10px; display:inline-block; text-align:center;">
            <!-- Image -->
            <img src='<%# Eval("ProductImage") %>' width="150" height="150" />
            <!-- Name -->
            <h4><%# Eval("ProductName") %></h4>
            <!-- Price -->
            <p>₹ <%# Eval("Price") %></p>
            <!-- Button -->
            <asp:Button runat="server" Text="Add to Cart"
                CommandArgument='<%# Eval("ProductId") %>'
                OnClick="AddToCart_Click"
                BackColor="#4CAF50" ForeColor="White"/>
        </div>
    </ItemTemplate>

</asp:Repeater>
            <asp:Button ID="btnCart" runat="server" 
    Text="Go to Cart 🛒" 
    BackColor="#FF6600" 
    ForeColor="White"
    OnClick="btnCart_Click" />


        </div>
    </form>
</body>
</html>
