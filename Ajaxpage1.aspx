<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ajaxpage1.aspx.cs" Inherits="Ajaxpage1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<script type="text/javascript">    
    $(document).ready(function () {
        setInterval(function () { animateslider(); }, 5000);
        //divslimvetrina_width = (-1 * $("#divslimvetrina").width());
        divslimvetrina_width = (-1 *$("#<%= Hidivslimvetrina_width.ClientID %>").val());
        //alert(divslimvetrina_width);
        $("#divarrowsx_click").click(function () {
            //alert($("#divslimvetrina").position().left);
            if ($("#divslimvetrina").position().left < -1) {
                $("#divslimvetrina").animate({
                    left: "+=360"
                }, 500, function () {
                    // Animation complete.
                });
            }
        });
        $("#divarrowdx_click").click(function () {
            //alert(($("#divslimvetrina").position().left - $("#divslimvetrinatop").width()) + "--" + divslimvetrina_width);

            if ($("#divslimvetrina").position().left - $("#divslimvetrinatop").width() > divslimvetrina_width) {
                $("#divslimvetrina").animate({
                    left: "-=360"
                }, 500, function () {
                    // Animation complete.
                });
            }
        });






    })
    function animateslider() {
        if ($("#divslimvetrina").position().left - $("#divslimvetrinatop").width() > divslimvetrina_width) {
            $("#divslimvetrina").animate({
                left: "-=360"
            }, 500, function () {
                // Animation complete.
            });
        } else {
            $("#divslimvetrina").animate({
                left: "30"
            }, 500, function () {
                // Animation complete.
            });
        }
    }
</script>
<body>
    <form id="form1" runat="server">
                <div id="divslimvetrinabarra" >
                    Vetrina
                    <div id="divarrowsx_click" class="divarrowsx" style="right: 40px; top: 5px;"></div>
                    <div id="divarrowdx_click" class="divarrowdx" style="right: 10px; top: 5px;"></div>
                </div>
                <div id="divslimvetrinatop" >
                    <div id="divslimvetrina" >
                        <asp:Repeater runat="server" ID="DGslider" OnItemDataBound="DGslider_Bound">
                             <ItemTemplate>
                                <div style=" position: relative;float:left; width: 300px; height: 400px; top: 0px; padding: 30px; " >
                                    <div style=" border: 3px solid #C0C0C0; position: absolute; width: 300px; height: 205px; top: 10px; left: 10px;" >
                                        <asp:Image ID="Imgarticle" runat="server" style="width: 300px; height: 205px"/>
                                    </div>
                                    <asp:Panel ID="PnoffertaSl" runat="server">
                                        <div style="position:absolute; background-image: url('MediaUploader/offerta.png'); background-repeat: no-repeat; width: 50px; height: 50px; left: 263px;top:13px;"></div>
                                    </asp:Panel>
                    <div style=" position: absolute; width: 300px; height: 40px; top: 230px; left: 10px; color: #800000; font-size: large;" >
                        <a href="#" onclick="$.get('Ajaxpage4subscheda.aspx', 'IDarticle=<%# DataBinder.Eval(Container.DataItem, "IDarticle") %>', function (data) { $('#divmain').html(data); });">
                            <asp:Label ID="LBdettaglimarca" runat="server" Text="Label" ForeColor="Maroon"></asp:Label><span class="articledettaglisub3">|</span><asp:Label ID="LBdettaglimodello" runat="server" Text="Label" ForeColor="Maroon"></asp:Label><br/>
                            <span><asp:Label ID="LBdettaglidescrimini" runat="server" Text="Label"></asp:Label>v</span>				
                        </a>
                    </div>
                    <div style=" position: absolute; width: 300px; height: 100px; top: 270px; left: 10px; font-size: large; border-top-style: solid; border-top-width: 1px; border-top-color: #808080; padding-top: 5px;" >
                        <div><asp:Label ID="LBarticleHeadingsub1" runat="server" Text="Label" Font-Size="Small"></asp:Label></div>
                        <div><img src="img/iconacarburante.gif" style="margin-right: 10px" /><asp:Label ID="LBarticleHeadingcarburante" runat="server" Text="Label" Font-Bold="True"></asp:Label></div>
                        <div><img src="img/iconakm.gif" style="margin-right: 10px" /><asp:Label ID="LBarticleHeadingkm" runat="server" Text="Label" Font-Bold="True"></asp:Label></div>
                        <div style="border-width: 1px; border-color: #000000; float: left; margin-right: 10px; padding-right: 5px; border-right-style: solid;"><img src="img/iconacalendario.gif" style="margin-right: 10px" /><asp:Label ID="LBarticleHeadingdata" runat="server" Text="Label" Font-Bold="True"></asp:Label></div>
                        <div style="float: left;"><asp:Label ID="LBarticleHeadingprezzo" runat="server" Text="Label" ForeColor="#0066FF" Font-Bold="True"></asp:Label></div>
                        <asp:Panel ID="pnivatosl" runat="server">
                            <div style="background-image: url('img/iva_FrecciaLateraleUnita.png'); background-repeat: no-repeat; width: 70px; height: 19px; float: right; color: #FFFFFF; padding-left: 20px;">Ivabile</div>
                        </asp:Panel>
                    </div>
                                </div>

                            </ItemTemplate>
                        </asp:Repeater>




                    <div style=" position: relative;float:left; width: 300px; height: 400px; top: 0px; padding: 30px; " >
                    <div style=" border: 3px solid #C0C0C0; position: absolute; width: 300px; height: 205px; top: 10px; left: 10px;" >
                        <img src="img/slider/1893_10.jpg" style="width: 300px; height: 205px" />
                    </div>
                    <div style=" position: absolute; width: 300px; height: 40px; top: 230px; left: 10px; color: #800000; font-size: large;" >
                        NISSAN asdads
                    </div>
                    <div style=" position: absolute; width: 300px; height: 100px; top: 270px; left: 10px; color: #800000; font-size: large;" >
                        NISSAN asdads
                    </div>
                    </div>


                    

                    
                    </div>
                </div>
                <div style="position: absolute; top: 420px; left: 0px; right: 0px; text-align: center">
                    <img src="img/loghi_marchi.png" />

                </div>
        
                <div id="divdown" style="position: absolute; top: 510px; width: 100%; height: 400px; background-color: #000000; color: #FFFFFF; font-size: x-large;">
                jjjj
                </div>
        <asp:HiddenField ID="Hidivslimvetrina_width" runat="server" />
    </form>
</body>
</html>
