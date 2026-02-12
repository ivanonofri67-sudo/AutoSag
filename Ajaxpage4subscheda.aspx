<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ajaxpage4subscheda.aspx.cs" Inherits="Ajaxpage4subscheda" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>

</head>
<script type="text/javascript">  
    var selclip = 1;
    var selstage = 1;
    var totclip = 0;
    var IDarticle = 0;

    $(document).ready(function () {
        //alert($("#imgslider").css("width"));
        //moveclip_click(1);

    });
    function moveclip(opz) {
        //alert(opz + selclip);
        $("#sliderclip" + selclip).removeClass("selclip");
        if (opz == "previous" && selclip > 1) {
            selclip -= 1;
            slider_move(selclip);
        }
        if (opz == "next" && selclip < totclip) {
            selclip += 1;
            slider_move(selclip);
        }
        //alert(selclip);
        $("#sliderclip" + selclip).addClass("selclip");
        sliderstage_change(selclip);
    };
    function sliderstage_change(opz) {

        $("#imgslider" + selstage).animate({ "opacity": "0" }, 500);
        selstage = opz;
        $("#imgslider" + selstage).animate({ "opacity": "1" }, 500);
        $("#pika-counter").html(selstage + "/" + totclip);
    };
    function moveclip_click(opz) {
        $("#sliderclip" + selclip).removeClass("selclip");
        selclip = opz;
        $("#sliderclip" + selclip).addClass("selclip");
        slider_move(selclip);
        sliderstage_change(selclip);
    };
    function slider_move(opz) {
        if (opz < 3) {
            $("#slidercontenuto").animate({
                left: "0"
            }, 500);
        } else {
            if (opz > totclip - 4) {
                $("#slidercontenuto").animate({
                    left: "-" + (totclip - 4) * 45
                }, 500);
            } else {
                $("#slidercontenuto").animate({
                    left: "-" + (opz-2) * 45
                }, 500);
            }
        }
    };

    function modifica_click(ope) {
        if (ope == "open") {
            IFcontrol.location.href = 'IFpage4editscheda.aspx?IDarticle=' + IDarticle;
            $('#opacodiv').css('display', 'block');
            $('#opacoif').css('display', 'block');
            
        } else {
            if (IDarticle != 0) {
                $.get('Ajaxpage4subscheda.aspx', 'IDarticle=' + IDarticle, function (data) { $('#divmain').html(data); });
            } else {
                //alert($("#strrit").val());
                //$.get('AjaxPage4subarticle.aspx', $("#strrit").val(), function (data) { $('#article_main').html(data); });
                menunav_click(4);
            }
            
            //$('#opacodiv').css('display', 'none');
            //$('#opacoif').css('display', 'none');
        }
        
    };
</script>
<body>
<form id="form1" runat="server">

    <div style="position: absolute; top: 30px; left: 10px;">
        <div class="barraderatasto" style="width:100px; height:25px;" onclick="modifica_click('open');">Modifica</div>
    </div>
    <div style="position: absolute; top: 0px; width:500px;left: 10px;">
        <div class="barraderatasto" style="width:150px; height:25px;" onclick="menunav_click(4);">Torna a lista</div>
    </div>
    <div style="position: absolute; right: 0px; left: 200px; top: 0px; ">
        <div class="slider" style="overflow: hidden; margin-bottom: 20px; position: absolute; float: left; width:500px;top:40px; ">
            <div class="pika-stage" id="pika-stage" style="height: 327px; position: relative; background: #fafafa; border: 6px solid #DDDDDD; border-radius:5px; padding: 0px; text-align: center;">
                <div id="pika-stagesub">
                <img id="imgslider1" src="MediaUploader\nd.jpg" style="position:absolute; left: 0px; display: block;opacity:0; height: 327px"/>
                </div>
                <div class="pika-imgnav" style="">
                    <a class="play"></a>
                    <a class="previous" onclick="moveclip('previous')"></a>
                    <a class="next" onclick="moveclip('next')"></a>
                    <span id="pika-counter" class="pika-counter">0/0</span>

                </div>
            </div>
            <div id="slidercontenitore" style="position: relative; border-style: solid">
                <ul id="slidercontenuto" class="pika-thumbs" style="display: inline-block; overflow: hidden; position: relative; top: 0px; margin: 0px; padding: 0px; left: 0px; width: 2750px;">

                    <li style="float: left; list-style: none;">
                        <div id="sliderclip1"  class="clip" onclick="moveclip_click(1)">
                            <img src="MediaUploader\nd.jpg" class="active" style="display: inline; height: 100%; opacity: 1; left: -17.5px;"/>
                        </div>
                    </li>

                </ul>
            </div>
            <asp:Panel ID="Pnofferta" runat="server">
                <div style="background-image: url('MediaUploader/offerta.png'); background-repeat: no-repeat; width: 50px; height: 50px; left: 447px;top:3px; position: absolute"></div>
            </asp:Panel>
        </div>
        <div class="divtitoloscheda" style="position: absolute; left: 0px; top: 0px; ">
            <asp:Label ID="LBdettaglimarca" runat="server" Text="Label"></asp:Label><span class="articledettaglisub3">|</span><asp:Label ID="LBdettaglimodello" runat="server" Text="***"></asp:Label>-
            <span class="divtitoloschedamini" ><asp:Label ID="LBdettaglidescrimini" runat="server" Text="***"></asp:Label>v</span>				

        </div>
        <div class="divtitoloschedasub1" style=" left: 520px; top: 30px;width:300px; "><asp:Label ID="LBarticleHeadingsub1" runat="server" Text="***"></asp:Label></div>

        
        <div style="position: absolute; left: 520px; top: 80px; ">
            <div class="divtitolonero" style="width:300px; height:30px;">Dati auto</div>
            <div style="width:300px; height:350px;top: 35px; position: absolute; background-color: #CCCCCC;">
                <div class="divdatigeneralinormal" >Prezzo<div class="divdatigeneralibold" >€<asp:Label ID="LbPrezzo" runat="server" Text="0,00"></asp:Label></div></div>
                <asp:Panel ID="Pnivatosc" runat="server"><div style="position: absolute; background-image: url('img/iva_nofreccia.png'); background-repeat: no-repeat; top:5px; width: 85px; height: 18px; right:125px; color: #FFFFFF; text-align: center;">Ivabile</div></asp:Panel>
                <div class="divdatigeneralinormal" >Anno<div class="divdatigeneralibold" ><asp:Label ID="LbAnno" runat="server" Text="1980"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Km<div class="divdatigeneralibold" ><asp:Label ID="LbKm" runat="server" Text="0"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Alimentazione<div class="divdatigeneralibold" ><asp:Label ID="LbCarburante" runat="server" Text="***"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Cilintrata<div class="divdatigeneralibold" ><asp:Label ID="LbCC" runat="server" Text="0"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Colore<div class="divdatigeneralibold" ><asp:Label ID="LbColore" runat="server" Text="***"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Cambio<div class="divdatigeneralibold" ><asp:Label ID="LbCambio" runat="server" Text="***"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Porte<div class="divdatigeneralibold" ><asp:Label ID="LbPorte" runat="server" Text="0"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >Kw<div class="divdatigeneralibold" ><asp:Label ID="LbKw" runat="server" Text="0"></asp:Label></div></div>
                <div class="divdatigeneralinormal" >HP<div class="divdatigeneralibold" ><asp:Label ID="LbHP" runat="server" Text="0"></asp:Label></div></div>
            </div>
        </div>
        <div class="divtitoloschedamax" style="border: 1px solid #808080; border-radius:5px; padding: 5px; position: absolute; left: 0px; top: 480px; width:810px; height:60px; "><asp:Label ID="LbDettaglidescri" runat="server" Text="Label"></asp:Label></div>
        <div style="position: absolute;top: 550px;height:90px; width:10px"></div>
    </div>
   

    <div id="opacodiv" style="display:none; position: absolute; width: 100%; left: 0px; top: 0px; height:700px; opacity:0.5; background-color: #C0C0C0; z-index: 8;"></div>
    <div id="opacoif" style="display:none; border: 1px solid #808080; position: absolute; width: 800px; left: 100px; top: 10px; height:500px; border-radius:5px;background-color: #fafafa;opacity:1; z-index: 9;">
        <iframe id="IFcontrol" name="IFcontrol" runat="server" src="" marginwidth="1" marginheight="1" align="top" border="0" frameborder="0" width="100%" height="100%"></iframe>
            <div style="border: 1px solid #808080; position: absolute; width: 20px; right: 0px; top: 0px; height:20px; border-radius:5px;background-color: #DDDDDD;opacity:1; font-size: large; font-weight: bold; vertical-align: middle; text-align: center; cursor: pointer;" onclick="modifica_click('close');">x</div>
    </div>

    </form>
    
    
</body>
</html>
