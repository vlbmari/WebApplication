<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditarUsuario.aspx.cs" Inherits="WebApplication.EditarUsuario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
            <br>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br><br>
            <asp:Label ID="Label4" runat="server" Text="Lastname"></asp:Label>
            <br>
            <asp:TextBox ID="txtLastname" runat="server"></asp:TextBox>
            <br><br>
            <asp:Label ID="Label2" runat="server" Text="Mail"></asp:Label>
            <br>
            <asp:TextBox ID="txtMail" runat="server"></asp:TextBox>
            <br><br>
            <asp:Label ID="Label3" runat="server" Text="Cidade"></asp:Label>
            <br>
            <asp:TextBox ID="txtCidade" runat="server"></asp:TextBox>
            <br><br>

        </div>
    </form>
</body>
</html>
