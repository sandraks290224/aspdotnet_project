<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="aspdotnet_project.Logout" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Logout</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f8f9fa;
        }
        .logout-box {
            margin-top: 100px;
            padding: 40px;
            border-radius: 15px;
            background-color: white;
            box-shadow: 0px 0px 10px rgba(0,0,0,0.1);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
            <div class="container text-center">
    <div class="logout-box">
        <h2> Logged Out Successfully</h2>
        <p class="mt-3">Thank you for visiting our Ice Cream Bar </p>
        <asp:Button ID="btnLogin" runat="server"
            Text="Go to Login"
            CssClass="btn btn-primary mt-3"
            OnClick="btnLogin_Click" />
        </div>
        </div>
    </form>
</body>
</html>
