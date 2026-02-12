<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFpage4editscheda.aspx.cs" Inherits="IFpage4editscheda" validateRequest="false"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="css/style.css" rel="stylesheet" />
    <script src="js/jquery-1.10.2.js"></script>
    <script src="js/jquery.maskMoney.min.js"></script>
</head>
<script type="text/javascript">
var arrayfoto = new Array();
var IDarticle = 0;
var CBmarca = 0;

$(document).ready(function()
{
    
    if ($("#<%= Hinew.ClientID %>").val() != "") {
        parent.IDarticle = $("#<%= HiIDD.ClientID %>").val() * 1;
        parent.modifica_click("open");
    }
    $("#<%= TXPrezzo.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true, allowNegative: true });
    $("#<%= TXPrezzo.ClientID %>").css("text-align", "right");
    if ($("#<%= HiIDD.ClientID %>").val() != "0") {
        IDarticle = $("#<%= HiIDD.ClientID %>").val() * 1;
    }

    var _URL = window.URL || window.webkitURL;
    if (IDarticle != 0) {



        $("#f_UploadImage").on('change', function () {

            var file, img;
            if ((file = this.files[0])) {
                img = new Image();
                img.onload = function () {
                    sendFile(file);
                };
                img.onerror = function () {
                    alert("Formato immagine non valido :" + file.type);
                };
                img.src = _URL.createObjectURL(file);
            }
        });
        $("#divfotoedit").css("display", "block");
    } else {
        
        $("#divfotoedit").css("display", "none");
        $("#diveditcorpo").css("top", "5px");
        
    }
$("#<%= CBmarca.ClientID %>").on("change", function () {
    CBmarca = $(this).val();
    divfiltri_top3(CBmarca, 0);
});


    
});


function CBmodello_change(CBmodello) {
    $("#<%= HiCBmodello.ClientID %>").val(CBmodello);
};
function divfiltri_top3(op1, op2) {
    $.get('IFPage4editschedasub1.aspx', 'CBmarca=' + op1 + '&CBmodello=' + op2, function (data) { $('#divmodello').html(data); });
};

function sendFile(file) {

    var formData = new FormData();
    formData.append('file', $('#f_UploadImage')[0].files[0]);
    $.ajax({
        type: 'post',
        url: 'fileUploader.ashx?IDarticle=' + IDarticle,
        data: formData,
        success: function (status) {
            if (status != 'error') {
                location.reload();
                var my_path = "MediaUploader/" + status;
                $("#myUploadedImg").attr("src", my_path);
            }
        },
        processData: false,
        contentType: false,
        error: function () {
            alert("Errore Update immagine!");
        }
    });
}
function selefoto() {
    //alert(arrayfoto.length);
    $("#buttondisabled").css("display", "block");
    for (var i = 0; i < arrayfoto.length; i++) {
        if ($("#Chfoto" + i).prop('checked')) {
            //alert($("#Chfoto" + i).prop('checked'));
            $("#buttondisabled").css("display", "none");
        }
    }
}
function eliminafoto(opz) {
    if (opz == 1) {
        var coutchecked = 0;
        for (t = 0; t < arrayfoto.length; t++) {
            if ($("#Chfoto" + t).prop('checked')) { coutchecked++ };
        }
        $("#eliminaconfermasfondo").css("display", "block");
        $("#eliminaconferma").css("display", "block");
        $("#eliminaconfermatxt").html("Confermi eliminazione n." + coutchecked + " foto?");
    }
    if (opz == 2) {
        var deleteok = false;
        for (t = 0; t < arrayfoto.length; t++) {
            if ($("#Chfoto" + t).prop('checked')) {
                var formData = new FormData();
                formData.append('file', arrayfoto[t]);
                deleteok = true;
                $.ajax({
                    type: 'post',
                    url: 'fileDelete.ashx',
                    data: formData,
                    success: function (status) {
                        if (status != 'error') {
                            deleteok = true;
                        }
                        
                    },
                    processData: false,
                    contentType: false,
                    error: function () {
                        alert("Errore Update immagine!");
                    }
                });
            };
        }
        //alert(deleteok);
        if (deleteok) {
            location.reload();
        }
    }
    if (opz == 3) {
        $("#eliminaconfermatxt").html("");
        $("#eliminaconfermasfondo").css("display", "none");
        $("#eliminaconferma").css("display", "none");
    }
}
</script>
<body>
    <form id="form1" runat="server">
        <div id="divfotoedit" style="display:none;">
        <div style="position: absolute;overflow-x:auto; overflow-y: hidden; white-space: nowrap; left: 5px;right:30px;top:5px; height: 90px; border: 1px solid #808080; padding: 3px; border-radius:5px; ">
            <div id="slidercontenitore" style="position: absolute;border-style: solid">
                <ul id="slidercontenuto" class="pika-thumbsedit" style="display: inline-block; overflow: hidden; position: relative; top: 0px; margin: 0px; padding: 0px; left: 0px; width: 2750px;">
                    
                    <li style="float: left; list-style: none;">
                        <div>
                            <img src="img/slider/1893_10.jpg" style=" display: inline; height: 70px;"/>
                            <div style="top:-70px;left:5px;position:relative;"><input id="Chfoto1" type="checkbox" onclick="selefoto();"/></div>
                        </div>
                    </li>

                </ul>
            </div>
        </div>
        <div style="position: absolute;left: 10px;top:110px;"><input id="Button1" type="button" value="Elimina selezionati" onclick="eliminafoto(1);"/></div>
        <div id="buttondisabled" style="position: absolute;display:block; left: 5px;top:105px;width:140px;height:30px;opacity:0.3;background-color:white;"></div>

        <div style="position:absolute;left: 190px;top:110px;">
            Aggiungi Foto formato .jpg
            <input type="file" class="upload"  id="f_UploadImage" />

        </div>
        </div>
        <div id="diveditcorpo" style="position:absolute;left: 5px;top:160px;">
                 <div id="LBtitolo" style="position:absolute; left: 650px; top: 0px; font-weight: bold; font-size: 12px;" runat="server"></div>

                <div style="position: absolute;left: 0px;top:0px;">
                    Stato veicolo
                    <asp:DropDownList ID="CBstatoveicolo" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div style="position: absolute;left: 0px;top:45px;">
                    Marca
                    <asp:DropDownList ID="CBmarca" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div id="divmodello" style="position: absolute;left: 0px;top:90px;">
                    Modello
                    <asp:DropDownList ID="CBmodello" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                
                <div style="position: absolute;left: 250px;top:0px;">
                    Carburante
                    <asp:DropDownList ID="CBCarburante" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div style="position: absolute;left: 250px;top:45px;">
                    Tipo
                    <asp:DropDownList ID="CBTipo" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div style="position: absolute;left: 250px;top:90px;">
                    Classe
                    <asp:DropDownList ID="CBClasse" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div style="position: absolute;left: 250px;top:135px;">
                    Optionals
                    <asp:DropDownList ID="CBoptionals" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                </div>
                <div style="position: absolute;left: 500px;top:0px;">
                    PREZZO
                    <asp:TextBox ID="TXPrezzo" runat="server" Width="100" MaxLength="12"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 500px;top:45px;">
                    MESE
                    <asp:TextBox ID="TXMese" runat="server" Width="40" MaxLength="2"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 550px;top:45px;">
                    ANNO
                    <asp:TextBox ID="TXAnno" runat="server" Width="50" MaxLength="4"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 610px;top:45px;">
                    Km
                    <asp:TextBox ID="TXKm" runat="server" Width="50" MaxLength="12"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 500px;top:90px;">
                    CC
                    <asp:TextBox ID="TXCC" runat="server" Width="50" MaxLength="6"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 560px;top:90px;">
                    Kw
                    <asp:TextBox ID="TXKw" runat="server" Width="40" MaxLength="5"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 610px;top:90px;">
                    HP
                    <asp:TextBox ID="TXHP" runat="server" Width="40" MaxLength="5"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 500px;top:135px;">
                    Colore
                    <asp:TextBox ID="TXColore" runat="server" Width="200" MaxLength="100"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 500px;top:180px;">
                    Cambio
                    <asp:TextBox ID="TXCambio" runat="server" Width="150" MaxLength="50"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 660px;top:180px;">
                    Porte
                    <asp:TextBox ID="TXPorte" runat="server" Width="30" MaxLength="2"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 0px;top:180px;">
                    Destrizione Corta
                    <asp:TextBox ID="TXdescrizionemini" runat="server" Width="490" MaxLength="100"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 0px;top:225px;">
                    Destrizione Dettaglio
                    <asp:TextBox ID="TXdescrizionelong" runat="server" Width="600" MaxLength="100" TextMode="MultiLine" Rows="3"></asp:TextBox>
                </div>
                <div style="position: absolute;left: 0px;top:295px; width:500px;">
                    Inserisci in slider Home page (<asp:Label ID="LBslidertot" runat="server" Text="0"></asp:Label>/<asp:Label ID="Lbslidermax" runat="server" Text="0"></asp:Label>) :
                    <asp:CheckBox ID="Chslider" runat="server" />
                    <asp:Label ID="LBslidercherror" runat="server" Text="" ForeColor="Red"></asp:Label>
                </div>
                <div style="position: absolute;left: 0px;top:320px; width:500px;">
                    Offerta :
                    <asp:CheckBox ID="CHofferta" runat="server" />
                </div>  
                <div style="position: absolute;left: 200px;top:320px; width:500px;">
                    Ivabile :
                    <asp:CheckBox ID="CHivabile" runat="server" />
                </div>               
                <asp:HiddenField ID="HiIDD" Value="" runat="server" />  
                <asp:HiddenField ID="Hinew" Value="" runat="server" /> 
                <asp:HiddenField ID="Hislider" Value="" runat="server" />  
                <div style="position:absolute; left: 620px; top: 245px"><asp:Button ID="BTsalva" runat="server" Text="Salva"  OnClick="BTsalva_click" /></div>
        </div>





 
        <div id="eliminaconfermasfondo" style="position: absolute;display:none; width:100%;height:100%;opacity:0.3;background-color:white;"></div>
        <div id="eliminaconferma" style="border: 2px solid #808080; position: absolute; display:none; left: 100px; top:150px; width:250px; height:70px; background-color:white;border-radius:3px;">
            <div id="eliminaconfermatxt" style="position: absolute;left: 5px;top:5px;">Confermi eliminazione?</div>
            <div style="position: absolute;left: 5px;top:35px;"><input id="Buttoneliminasi" type="button" value="Si" onclick="eliminafoto(2);"/></div>
            <div style="position: absolute;left: 65px;top:35px;"><input id="Buttoneliminano" type="button" value="No" onclick="eliminafoto(3);"/></div>
        </div>
        <asp:HiddenField ID="HiCBmodello" runat="server" Value="0" />
        <asp:HiddenField ID="Hiconcatena" runat="server" Value="" />
        <asp:HiddenField ID="Hicomandojava" runat="server" Value="" />
        

    </form>
</body>
</html>
