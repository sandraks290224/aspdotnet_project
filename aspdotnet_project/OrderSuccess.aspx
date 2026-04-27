<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="aspdotnet_project.OrderSuccess" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Success</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background-color: #f8f9fa;
        }
        .success-box {
            margin-top: 100px;
            padding: 40px;
            border-radius: 15px;
            background-color: white;
            box-shadow: 0px 0px 10px rgba(0,0,0,0.1);
        }
        .success-icon {
            font-size: 60px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            div class="container text-center">
    <div class="success-box">
        <!-- Icon -->
        <div class="success-icon"></div>
        <!-- Heading -->
        <h1 class="mt-3">Order Successful!</h1>
        <!-- Message -->
        <p class="mt-3">Your delicious ice cream is on the way </p>
        <!-- Button -->
        <asp:Button ID="btnHome" runat="server"
            Text="Back to Home"
            CssClass="btn btn-primary mt-3"
            OnClick="btnHome_Click" />
    </div>
        </div>
    </form>
</body>
</html>
