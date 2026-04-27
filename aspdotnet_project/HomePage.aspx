<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HomePage.aspx.cs" Inherits="aspdotnet_project.HomePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        
            <div style="display:flex; height:600px;">
    <div style="width:200px; background:#4B2E83; color:white; padding:20px;">
        <h2>FROST</h2>
        <asp:HyperLink ID="lnkHome" runat="server" NavigateUrl="Home.aspx" ForeColor="White">Home</asp:HyperLink><br /><br />
        <asp:HyperLink ID="lnkFlavors" runat="server" NavigateUrl="Flavors.aspx" ForeColor="White">Flavors</asp:HyperLink><br /><br />
        <asp:HyperLink ID="lnkCart" runat="server" NavigateUrl="Cart.aspx" ForeColor="White">Cart</asp:HyperLink><br /><br />
        <asp:HyperLink ID="lnkLogout" runat="server" NavigateUrl="Login.aspx" ForeColor="White">Logout</asp:HyperLink>
    </div>
    <div style="flex:1; padding:50px;">
        <h1>Welcome to Ice Cream Bar </h1>
        <asp:Button ID="btnExplore" runat="server" Text="Explore Flavors"
            OnClick="btnExplore_Click" />

    </div>
        </div>
    </form>
</body>
</html>
