<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFPage4editschedasub1.aspx.cs" Inherits="IFPage4editschedasub1" %>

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
            CBmodello = $(this).val();
            CBmodello_change(CBmodello);
        });
    });

</script>
<body>
    <form id="form00" runat="server">
        Modello
        <asp:DropDownList ID="CBmodello" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
    </form>
</body>
</html>
