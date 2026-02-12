<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ajaxpage4subarticle.aspx.cs" Inherits="Ajaxpage4subarticle" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
    <body>
    <form id="form1" runat="server">

        <asp:Repeater runat="server" ID="DGarticle" OnItemDataBound="DGarticle_Bound">
        <ItemTemplate>
        <div style="position: relative; height: 260px;">
        <div class="articleHeading">
            <div class="articleHeadingsub1"><asp:Label ID="LBarticleHeadingsub1" runat="server" Text="Label"></asp:Label></div>
            <div class="articleHeadingsub2">
                <div class="articleHeadingsub3"><img src="img/iconacarburante.gif" /></div><div class="articleHeadingsub4" ><asp:Label ID="LBarticleHeadingcarburante" runat="server" Text="Label"></asp:Label></div>
                <div class="articleHeadingsub3"><img src="img/iconakm.gif" /></div><div class="articleHeadingsub4" ><asp:Label ID="LBarticleHeadingkm" runat="server" Text="Label"></asp:Label></div>
                <div class="articleHeadingsub3"><img src="img/iconacalendario.gif" /></div><div class="articleHeadingsub4" ><asp:Label ID="LBarticleHeadingdata" runat="server" Text="Label"></asp:Label></div>
                <div class="articleHeadingsub5"><asp:Label ID="LBarticleHeadingprezzo" runat="server" Text="Label"></asp:Label></div>

            </div>
         
        </div>
            <asp:Panel ID="Pnivato" runat="server">
                    <div style="position:absolute; background-image: url('img/iva_esposta.png'); background-repeat: no-repeat; width: 85px; height: 28px; right: 10px;top:50px; text-align: center; padding-top: 10px; color: #FFFFFF;">Ivabile</div>
                </asp:Panel>   
        <div class="articledettagli">
            <div class="articledettaglisub1">
                <figure>
                    <div style="text-align: center;">
                        <a href="#" onclick="$.get('Ajaxpage4subscheda.aspx', 'IDarticle=<%# DataBinder.Eval(Container.DataItem, "IDarticle") %>', function (data) { $('#divmain').html(data); });"><asp:Image ID="Imgarticle" runat="server" style="width: 230px"/></a>
                    </div>
                </figure>

                <asp:Panel ID="PnoffertaSC" runat="server">
                    <div style="position:absolute; background-image: url('MediaUploader/offerta.png'); background-repeat: no-repeat; width: 50px; height: 50px; left: 185px;top:3px;"></div>
                </asp:Panel>

            </div>

            <div class="articledettagliaprischedatasto" onclick="$.get('Ajaxpage4subscheda.aspx', 'IDarticle=<%# DataBinder.Eval(Container.DataItem, "IDarticle") %>', function (data) { $('#divmain').html(data); });">Apri Scheda</div>
            
            <asp:Panel ID="divinvetrina" runat="server"><div class="articledettagliinvetrina">In vetrina</div></asp:Panel>
            <div class="articledettaglisub2">
                <h4>
                    <a href="#" onclick="$.get('Ajaxpage4subscheda.aspx', 'IDarticle=<%# DataBinder.Eval(Container.DataItem, "IDarticle") %>', function (data) { $('#divmain').html(data); });">
                    <asp:Label ID="LBdettaglimarca" runat="server" Text="Label"></asp:Label><span class="articledettaglisub3">|</span><asp:Label ID="LBdettaglimodello" runat="server" Text="Label"></asp:Label><br/>
                    <span><asp:Label ID="LBdettaglidescrimini" runat="server" Text="Label"></asp:Label>v</span>				
                    </a>
                </h4>
                <div class="articledettaglisub4">
                    <div style="position: absolute;left:10px; top: 5px;">CC :<div style="position: absolute; left: 50px;top: 0px;"><asp:Label ID="LBdettagliCC" runat="server" Text="Label"></asp:Label></div></div>
                    <div style="position: absolute;left:10px; top: 25px;">Kw :<div style="position: absolute; left: 50px;top: 0px;"><asp:Label ID="LBdettagliKw" runat="server" Text="Label"></asp:Label></div></div>
                    <div style="position: absolute;left:10px; top: 45px;">HP :<div style="position: absolute; left: 50px;top: 0px;"><asp:Label ID="LBdettagliHP" runat="server" Text="Label"></asp:Label></div></div>
                    <div style="position: absolute;left:160px; top: 5px;">Colore :<div style="position: absolute; left: 80px;top: 0px;"><asp:Label ID="LBdettagliColore" runat="server" Text="Label"></asp:Label></div></div>
                    <div style="position: absolute;left:160px; top: 25px;">Cambio :<div style="position: absolute; left: 80px;top: 0px;"><asp:Label ID="LBdettagliCambio" runat="server" Text="Label"></asp:Label></div></div>
                    <div style="position: absolute;left:160px; top: 45px;">Porte :<div style="position: absolute; left: 80px;top: 0px;"><asp:Label ID="LBdettagliPorte" runat="server" Text="Label"></asp:Label></div></div>
                </div>
                <div class="articledettaglisub5"><asp:Label ID="LBdettaglidescri" runat="server" Text="Label"></asp:Label></div>
            </div>
          
        </div>
        </div>
        </ItemTemplate>
        </asp:Repeater>

    </form>
</body>
</html>
