<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ajaxpage4.aspx.cs" Inherits="Ajaxpage4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
        <script src="js/jquery-1.10.2.js"></script>
</head>
    <script type="text/javascript">  
        //var CBstatoveicolo = 0;
        //var CBmarca = 0;
        //var CBmodello = 0;
        var filtotopold = 1;
        //var filtotop = 1
        var filpagold = 1;
        //var filpag = 1
        var str_get = "";

    $(document).ready(function () {
        CBordina
        $("#<%= CBordina.ClientID %>").on("change", function () {
            filtrotasto_click();
        });
        $("#<%= CBmarca.ClientID %>").on("change", function () {
            CBmarca = $(this).val()
            divfiltri_top3( CBmarca, 0);
        });

        filtro_initialize();
        filtrotasto_click();
    });
    function divfiltri_top3(op1, op2) {
        $.get('AjaxPage4sub1.aspx', 'CBmarca=' + op1 + '&CBmodello=' + op2, function (data) { $('#divfiltri_top3').html(data); });
    };
    function filpag_click(ope) {
        $("#filpag" + filpagold).removeClass("filpagsel");
        filpagold = ope;
        filpag = ope;
        $("#filpag" + filpag).addClass("filpagsel");

        //divmain_refresh(ope);
        //divfiltrimain_refresh();
        filtrotasto_click();

    }
    function filtritop_click(ope) {
        $("#filtritop" + filtotopold).removeClass("filtritopsel");
        filtotopold = ope;
        filtotop = ope;
        $("#filtritop" + filtotop).addClass("filtritopsel");

        $("#filtritopopzione").val(filtotop);
        if (ope < 9) {
            $("#filpag" + filpagold).removeClass("filpagsel");
            filpagold = 1;
            filpag = 1;
            $("#filpag" + filpag).addClass("filpagsel");
            filtrotasto_click();
        } else {

            $.get('Ajaxpage4subscheda.aspx', 'IDarticle=0', function (data) { $('#divmain').html(data); });
        };
        
    }
    function filtro_initialize() {
        //alert(CBmodello);
        $("#<%= CBstatoveicolo.ClientID %>").val(CBstatoveicolo);
        $("#<%= CBmarca.ClientID %>").val(CBmarca);
        divfiltri_top3(CBmarca, CBmodello);
        $("#HiCBmodello").val(CBmodello);
        $("#<%= CBprezzoDa.ClientID %>").val(CBprezzoDa);
        $("#<%= CBprezzoA.ClientID %>").val(CBprezzoA);
        $("#<%= CBannoDa.ClientID %>").val(CBannoDa);
        $("#<%= CBannoA.ClientID %>").val(CBannoA);
        $("#<%= CBkmDa.ClientID %>").val(CBkmDa);
        $("#<%= CBkmA.ClientID %>").val(CBkmA);
        $("#<%= filavacarburante1.ClientID %>").prop("checked", CKcarburante1);
        $("#<%= filavacarburante2.ClientID %>").prop("checked", CKcarburante2);
        $("#<%= filavatipo1.ClientID %>").prop("checked", CKtipo1);
        $("#<%= filavatipo2.ClientID %>").prop("checked", CKtipo2);
        $("#<%= filavatipo3.ClientID %>").prop("checked", CKtipo3);
        $("#<%= filavaclasse1.ClientID %>").prop("checked", CKclasse1);
        $("#<%= filavaclasse2.ClientID %>").prop("checked", CKclasse2);
        $("#<%= filavaclasse3.ClientID %>").prop("checked", CKclasse3);
        $("#<%= filavaclasse4.ClientID %>").prop("checked", CKclasse4);
        $("#<%= filavaclasse5.ClientID %>").prop("checked", CKclasse5);
        $("#<%= filavaclasse6.ClientID %>").prop("checked", CKclasse6);
        $("#<%= filavaclasse7.ClientID %>").prop("checked", CKclasse7);
        $("#<%= filavaclasse8.ClientID %>").prop("checked", CKclasse8);
        $("#<%= filavaclasse9.ClientID %>").prop("checked", CKclasse9);
        $("#<%= filavaoptional1.ClientID %>").prop("checked", CKoptional1);
        $("#<%= filavaoptional2.ClientID %>").prop("checked", CKoptional2);

    };

    function filtrotasto_click() {
            
        CBstatoveicolo = $("#<%= CBstatoveicolo.ClientID %>").val();
        CBmarca=$("#<%= CBmarca.ClientID %>").val();

        CBmodello = $("#HiCBmodello").val();
        CBprezzoDa=$("#<%= CBprezzoDa.ClientID %>").val();
        CBprezzoA=$("#<%= CBprezzoA.ClientID %>").val();
        CBannoDa=$("#<%= CBannoDa.ClientID %>").val();
        CBannoA=$("#<%= CBannoA.ClientID %>").val();
        CBkmDa=$("#<%= CBkmDa.ClientID %>").val();
        CBkmA = $("#<%= CBkmA.ClientID %>").val();
        CKcarburante1=$("#<%= filavacarburante1.ClientID %>").is(':checked');
        CKcarburante2=$("#<%= filavacarburante2.ClientID %>").is(':checked');
        CKtipo1 = $("#<%= filavatipo1.ClientID %>").is(':checked');
        CKtipo2 = $("#<%= filavatipo2.ClientID %>").is(':checked');
        CKtipo3 = $("#<%= filavatipo3.ClientID %>").is(':checked');
        CKclasse1 = $("#<%= filavaclasse1.ClientID %>").is(':checked');
        CKclasse2 = $("#<%= filavaclasse2.ClientID %>").is(':checked');
        CKclasse3 = $("#<%= filavaclasse3.ClientID %>").is(':checked');
        CKclasse4 = $("#<%= filavaclasse4.ClientID %>").is(':checked');
        CKclasse5 = $("#<%= filavaclasse5.ClientID %>").is(':checked');
        CKclasse6 = $("#<%= filavaclasse6.ClientID %>").is(':checked');
        CKclasse7 = $("#<%= filavaclasse7.ClientID %>").is(':checked');
        CKclasse8 = $("#<%= filavaclasse8.ClientID %>").is(':checked');
        CKclasse9 = $("#<%= filavaclasse9.ClientID %>").is(':checked');
        CKoptional1 = $("#<%= filavaoptional1.ClientID %>").is(':checked');
        CKoptional2 = $("#<%= filavaoptional2.ClientID %>").is(':checked');


        str_get = "";
        str_get += "CBstatoveicolo=" + $("#<%= CBstatoveicolo.ClientID %>").val();
        str_get += "&CBmarca=" + $("#<%= CBmarca.ClientID %>").val();
        str_get += "&CBmodello=" + CBmodello;
        str_get += "&CBprezzoDa=" + $("#<%= CBprezzoDa.ClientID %>").val();
        str_get += "&CBprezzoA=" + $("#<%= CBprezzoA.ClientID %>").val();
        str_get += "&CBannoDa=" + $("#<%= CBannoDa.ClientID %>").val();
        str_get += "&CBannoA=" + $("#<%= CBannoA.ClientID %>").val();
        str_get += "&CBkmDa=" + $("#<%= CBkmDa.ClientID %>").val();
        str_get += "&CBkmA=" + $("#<%= CBkmA.ClientID %>").val();
        str_get += "&CKcarburante1=" + $("#<%= filavacarburante1.ClientID %>").is(':checked');
        str_get += "&CKcarburante2=" + $("#<%= filavacarburante2.ClientID %>").is(':checked');
        str_get += "&CKtipo1=" + $("#<%= filavatipo1.ClientID %>").is(':checked');
        str_get += "&CKtipo2=" + $("#<%= filavatipo2.ClientID %>").is(':checked');
        str_get += "&CKtipo3=" + $("#<%= filavatipo3.ClientID %>").is(':checked');
        str_get += "&CKclasse1=" + $("#<%= filavaclasse1.ClientID %>").is(':checked');
        str_get += "&CKclasse2=" + $("#<%= filavaclasse2.ClientID %>").is(':checked');
        str_get += "&CKclasse3=" + $("#<%= filavaclasse3.ClientID %>").is(':checked');
        str_get += "&CKclasse4=" + $("#<%= filavaclasse4.ClientID %>").is(':checked');
        str_get += "&CKclasse5=" + $("#<%= filavaclasse5.ClientID %>").is(':checked');
        str_get += "&CKclasse6=" + $("#<%= filavaclasse6.ClientID %>").is(':checked');
        str_get += "&CKclasse7=" + $("#<%= filavaclasse7.ClientID %>").is(':checked');
        str_get += "&CKclasse8=" + $("#<%= filavaclasse8.ClientID %>").is(':checked');
        str_get += "&CKclasse9=" + $("#<%= filavaclasse9.ClientID %>").is(':checked');
        str_get += "&CKoptional1=" + $("#<%= filavaoptional1.ClientID %>").is(':checked');
        str_get += "&CKoptional2=" + $("#<%= filavaoptional2.ClientID %>").is(':checked');
        str_get += "&CBordina=" + $("#<%= CBordina.ClientID %>").val();
        str_get += "&filtotop=" + filtotop;
        str_get += "&filpag=" + filpag;
        
        $("#filpag" + filpagold).removeClass("filpagsel");
        filpagold = 1;
        filpag = 1;
        $("#filpag" + filpag).addClass("filpagsel");
        //alert(str_get);

        $.get('AjaxPage4subarticle.aspx', str_get, function (data) { $('#article_main').html(data); });
        
    };
    function link_pagx(page, pagmax) {
        datatxt = '';
        for (i = 1; i <= pagmax; i++) {
            datatxt += '<div id="filpag' + i + '" class="filpag';
            if (page == i) { datatxt += ' filpagsel'; }
            datatxt += '" onclick="filpag_click(' + i + ');">' + i + '</div>';
        }

        //alert("page=" + page + "**pagmax=" + pagmax);
        $('#link_page').html(datatxt);
    };
</script>
<body>
    <form id="form1" runat="server">
                <div id="divfiltritop" style="position: relative; width: auto; top:10px; right: 0px; left: 260px; border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #999999;">
                    <div class="filtritop filtritopsel" id="filtritop1" onclick="filtritop_click(1);">Tutti</div>
                    <div class="filtritop" id="filtritop2" onclick="filtritop_click(2);">Offerte</div>
                    <div class="filtritop" id="filtritop3" onclick="filtritop_click(3);">Vetrina</div>
                    <div class="filtritop" id="filtritop4" onclick="filtritop_click(4);">Ivabili</div>
                    <div class="filtritop" id="filtritop10" onclick="filtritop_click(10);" style="left: 500px">Aggiungi</div>
    
                </div>
                <input id="filtritopopzione" type="hidden" value="1" />
                <div id="divfiltrimain" >
                    <div style="min-height: 42px;border: solid 1px #D8D8D8;margin: 0;font-size: 13px;padding: 0 10px;margin-top: 5px;overflow: hidden; vertical-align: middle;">
                        <div id="link_page">
                        <div id="filpag1" class="filpag filpagsel" onclick="filpag_click(1);">1</div>
                        <div id="filpag2" class="filpag" onclick="filpag_click(2);">2</div>

                        </div>
                        <div style="width:150px; margin-left: 450px; margin-top: 3px; padding-top: 2px; position: relative;"><nobr>Ordina per : <asp:DropDownList ID="CBordina" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList></nobr></div>
                    </div>

                    <div id="article_main" ></div>






                </div>
                <div id="divfiltrisx" >
                    <div style="font-size: 20px; text-align: center;"><h1>Cerca Veicolo</h1></div>
                    <div class="Container_stato" id="Container_stato">
                        <div id="divfiltri_top1">
	                    <p>Stato veicolo</p>
                        <asp:DropDownList ID="CBstatoveicolo" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>
                        <div id="divfiltri_top2">
	                    <p>Marca</p>
                        <asp:DropDownList ID="CBmarca" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
	                    </div>
                        <div id="divfiltri_top3">
                        <p>Modello</p>
                        <asp:DropDownList ID="CBmodello" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
	                    </div>
                        <input id="HiCBmodello" type="hidden" value="0" />
                        <p>Prezzo</p>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBprezzoDa" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>
                        <div class="Container_meta">.</div>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBprezzoA" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>    
	                    <p>Anno</p>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBannoDa" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>
                        <div class="Container_meta">.</div>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBannoA" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>  
	                    <p>Km</p>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBkmDa" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>
                        <div class="Container_meta">.</div>
                        <div class="Container_lato">
                            <asp:DropDownList ID="CBkmA" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
                        </div>    
                    </div>
                    <div id="filtrotasto" class="filtrotasto" onclick="filtrotasto_click();">Ricerca</div>                                                                  

                </div>
                <div id="divfiltriavasx" >
                    <div style="font-size: 20px; text-align: center;"><h1>Filtri avanzati</h1></div>
                    <ul>
                        <li class="li_filava">
                            <p>Carburante</p>
                            <ul class="ul_filava">
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavacarburante1">
                                        <asp:CheckBox ID="filavacarburante1" runat="server" />
									Benzina</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavacarburante2">
                                        <asp:CheckBox ID="filavacarburante2" runat="server" />
									Diesel</label>
                                </li>
                            </ul>
                        </li>
                        <li class="li_filava">
                            <p>Tipo</p>
                            <ul class="ul_filava">
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavatipo1">
                                        <asp:CheckBox ID="filavatipo1" runat="server" />
									Auto</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavatipo2">
                                        <asp:CheckBox ID="filavatipo2" runat="server" />
									Fuoristrada</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavatipo3">
                                        <asp:CheckBox ID="filavatipo3" runat="server" />
									Moto</label>
                                </li>
                            </ul>
                        </li>
                        <li class="li_filava">
                            <p>Classe</p>
                            <ul class="ul_filava">
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse1">
                                        <asp:CheckBox ID="filavaclasse1" runat="server" />
									Berlina 2/4 porte</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse2">
                                        <asp:CheckBox ID="filavaclasse2" runat="server" />
									Berlina 3/5 porte</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse3">
                                        <asp:CheckBox ID="filavaclasse3" runat="server" />
									Coupè</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse4">
                                        <asp:CheckBox ID="filavaclasse4" runat="server" />
									FUORISTRADA CHIUSA</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse5">
                                        <asp:CheckBox ID="filavaclasse5" runat="server" />
									MONOVOLUME</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse6">
                                        <asp:CheckBox ID="filavaclasse6" runat="server" />
									SCOOTER</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse7">
                                        <asp:CheckBox ID="filavaclasse7" runat="server" />
									STATION WAGON</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse8">
                                        <asp:CheckBox ID="filavaclasse8" runat="server" />
									SUV</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaclasse9">
                                        <asp:CheckBox ID="filavaclasse9" runat="server" />
									Altro</label>
                                </li>
                             </ul>
                        </li>
                        <li class="li_filava">
                            <p>Optionals</p>
                            <ul class="ul_filava">
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaoptional1">
                                        <asp:CheckBox ID="filavaoptional1" runat="server" />
									CERCHI IN LEGA</label>
                                </li>
                                <li class="ul_li_filava">
                                    <label class="translation" for="filavaoptional2">
                                        <asp:CheckBox ID="filavaoptional2" runat="server" />
									SERVOSTERZO</label>
                                </li>

                             </ul>
                        </li>
                    </ul>


                </div>
    </form>
</body>
</html>
