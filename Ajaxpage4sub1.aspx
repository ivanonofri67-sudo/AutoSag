<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ajaxpage4sub1.aspx.cs" Inherits="Ajaxpage4sub1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <script src="js/jquery-1.10.2.js"></script>
</head>
<script type="text/javascript">    
    $(document).ready(function () {
        $("#<%= CBmodello.ClientID %>").on("change", function () {
            $("#HiCBmodello").val($("#<%= CBmodello.ClientID %>").val())
        });

    });

</script>
<body>
    <form id="form1" runat="server">
        <p>Modello</p>
        <asp:DropDownList ID="CBmodello" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>

    </form>
</body>
</html>
