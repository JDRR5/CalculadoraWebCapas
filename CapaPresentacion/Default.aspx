<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CapaPresentacion.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Mini Calculadora Mejorada</title>
    <link rel="stylesheet" href="Css/estilos.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="calculadora">
            <div>
            <asp:Label ID="Label1" runat="server" Text="Mini Calculadora"></asp:Label>
            </div>
        <asp:TextBox ID="txtNum1" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtNum2" runat="server"></asp:TextBox>

            <asp:Button ID="btnSumar" runat="server" Text="Sumar" CssClass="btn" OnClick="btnSumar_Click"/>
            <asp:Button ID="btnRestar" runat="server" Text="Restar" CssClass="btn" OnClick="btnRestar_Click"/>
            <asp:Button ID="btnMultiplicar" runat="server" Text="Multiplicar" CssClass="btn" OnClick="btnMultiplicar_Click"/>
            <asp:Button ID="btnDividir" runat="server" Text="Dividir" CssClass="btn" OnClick="btnDividir_Click"/>
            <br />
            <asp:Label ID="lblResultado" runat="server" Text=""></asp:Label>
            <br />
            <asp:GridView ID="dgvHistorial" runat="server"></asp:GridView>
        </div>
    </form>
</body>
</html>
