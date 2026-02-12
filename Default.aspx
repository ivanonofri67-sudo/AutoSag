<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html style="overflow:auto;overflow-x: hidden !important;" xmlns="http://www.w3.org/1999/xhtml">
<head  runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Home - AutoSag</title>
    <meta http-equiv="keywords" content="vendita Auto usate, vendita auto nuove, vendita auto nuove e usate, auto km0, auto da immatricolare, usato garantito, finanziamenti auto, ABT, AC Schnitzer, Acura, Alfa Romeo, Alpina, Artega, Ascari, Aston Martin, Audi, BMW, Bentley, Brabus, Breckland, Bugatti, Buick, Cadillac, Caparo, Carlsson, Caterham, Chevrolet, Chrysler, Citroen, Covini, Dacia, Daewoo, Daihatsu, Daimler, Dodge, Donkervoort, EDAG, Edo, Elfin, FM Auto, FPV, Farbio, Ferrari, Fiat, Fisker, Ford, GM, GMC, Gumpert, HSV, Hamann, Holden, Honda, Hummer, Hyundai, Infiniti, Isuzu, Italdesign, Jaguar, Jeep, KTM, Kia, Kleemann, Koenigsegg, LCC, Lada, Lamborghini, Lancia, Land Rover, Leblanc, Lexus, Lincoln, Lobini, Loremo, Lotus, MG, Mansory, Marcos, Maserati, Maybach, Mazda, Mazel, Mercedes-Benz, Mercury, Mindset, Mini, Mitsubishi, Mitsuoka, Morgan, Nismo, Nissan, Noble, ORCA, Oldsmobile, Opel, PGO, Pagani, Panoz, Peugeot, Pininfarina, Plymouth, Pontiac, Porsche, Proton, Renault, Rinspeed, Rolls-Royce, Rover, Saab, Saleen, Saturn, Scion, Seat, Skoda, Smart, Spyker, SsangYong, Startech, Stola, Strosek, StudioTorino, Subaru, Suzuki, TVR, TechArt, Tesla, Think, Toyota, Tramontana, Valmet, Vauxhall, Venturi, Volkswagen, Volvo, Wald, Wiesmann, Yes, Zagato, Home" />
    <meta http-equiv="description" content="vendita auto nuove, usate, km0, finanziamenti auto personalizzati - Home" />
    
    
    <link href="css/style.css" rel="stylesheet" type="text/css"/>

    <script src="js/jquery-1.10.2.js"></script>

</head>
    <script type="text/javascript">    
        var pagesel = 1;
        var pageselold = 1;
        var divslimvetrina_width = 0;
        var CBstatoveicolo = 0;
        var CBmarca = 0;
        var CBmodello = 0;
        var CBprezzoDa = 0;
        var CBprezzoA = 0;
        var CBannoDa = 0;
        var CBannoA = 0;
        var CBkmDa = 0;
        var CBkmA = 0;
        var CKcarburante1 = false;
        var CKcarburante2 = false;
        var CKtipo1 = false;
        var CKtipo2 = false;
        var CKtipo3 = false;
        var CKclasse1 = false;
        var CKclasse2 = false;
        var CKclasse3 = false;
        var CKclasse4 = false;
        var CKclasse5 = false;
        var CKclasse6 = false;
        var CKclasse7 = false;
        var CKclasse8 = false;
        var CKclasse9 = false;
        var CKoptional1 = false;
        var CKoptional2 = false;
        var CBordina = 0;
        var filtotop = 1;
        var filpag = 1;



        $(document).ready(function () {
            $("#menunavtasto" + pagesel).addClass("menunavtastosel");






            divmain_refresh(1);
        });
        //***** menunav barra **********************
        function menunav_click(ope) {
            $("#menunavtasto" + pageselold).removeClass("menunavtastosel");
            pageselold = ope;
            pagesel = ope;
            $("#menunavtasto" + pagesel).addClass("menunavtastosel");

            divmain_refresh(ope);
        
        }
        function divmain_refresh(page) {
            $('#divmain').html("<div align='center' style='vertical-align: middle; width: 100%; height: 100%; position: absolute'><img src='img/loading-mini.gif' alt='Attendi'/></div>")
            //alert('AjaxPage' + page + '.aspx');
            $.get('AjaxPage' + page + '.aspx', 'IDc=', function (data) { $('#divmain').html(data); });
        };

        function divfiltrimain_refresh() {
            $('#divfiltrimain').html("<div align='center' style='vertical-align: middle; width: 100%; height: 100%; position: absolute'><img src='img/loading-mini.gif' alt='Attendi'/></div>")
            //alert('AjaxPage' + page + '.aspx');
            $.get('AjaxPage1.aspx', 'IDc=', function (data) { $('#divfiltrimain').html(data); });
        };
    </script>
<body>


    <form id="form1" runat="server">

        <div id="centrato" >
            <img src="img/slider_fixed/slider2.jpg" />
            <div style="width: 100%; height: 30px; top: 0px; left: 0px; background-color: #301818; color: #FFFFFF; position: absolute; vertical-align: middle; text-align: right; line-height: 30px; padding-right: 50px;">
            info@auto.it    VIA DELLE VIE - 10100 - TORINO (TO) 011 1234567 -
            </div>
            <div class="logindivtop" style="color: #FFFFFF; position: absolute; top:40px; right: 40px; width: 180px; text-align: center;">
                <div style="border-radius:5px; opacity:0.8; border: 1px solid #000000; background-color: #660033; color: #FFFFFF; position: absolute; width: 180px; height: 90px; text-align: center;"></div>
                <div style="position: absolute; top:5px; width: 180px; text-align: center;">Area Riservata</div>
                <div style="position: absolute; top:30px; width: 180px; text-align: center; font-size: x-small;">Login : <asp:TextBox ID="TXlogin" runat="server" Font-Size="Small" BackColor="Maroon" ForeColor="White" Width="100"></asp:TextBox></div>
                <div style="position: absolute; top:55px; width: 180px; text-align: center; font-size: x-small;">Password : <asp:TextBox ID="TXpassword" runat="server" Font-Size="Small" BackColor="Maroon" ForeColor="White" Width="80" TextMode="Password"></asp:TextBox></div>
            </div>
            <div class="menunavtastodivtop" >
                <div class="menunavtastodiv" >
                    <div id="menunavtasto1" class="menunavtasto" style="width: 80px;" onclick="menunav_click(1);">HOME</div>
                    <div id="menunavtasto2" class="menunavtasto" style="width: 100px;" onclick="menunav_click(2);">CHI SIAMO</div>
                    <div id="menunavtasto3" class="menunavtasto" style="width: 100px;" onclick="menunav_click(3);">SERVIZI</div>
                    <div id="menunavtasto4" class="menunavtasto" style="width: 180px;" onclick="menunav_click(4);">LE NOSTRE AUTO</div>
                    <div id="menunavtasto5" class="menunavtasto" style="width: 100px;" onclick="menunav_click(5);">CONTATTI</div>
                </div>
            </div>
                
            <div id="divmain" style="position: relative;">












                <div id="divfiltritop" style="position: relative; width: auto; top:10px; right: 0px; left: 260px; border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #999999;">
                    <div class="filtritop filtritopsel" id="filtritop1" onclick="filtritop_click(1);">Tutti</div>
                    <div class="filtritop" id="filtritop2" onclick="filtritop_click(2);">Offerte</div>
    
                </div>
                <input id="filtritopopzione" type="hidden" value="1" />
                <div id="divfiltrimain" >
                    <div style="min-height: 42px;border: solid 1px #D8D8D8;margin: 0;font-size: 13px;padding: 0 10px;margin-top: 5px;overflow: hidden; vertical-align: middle;">
                        <div style="cursor:pointer; background-color: #CCCCCC; width: 18px; height: 17px; float: left; text-align: center; margin-left: 3px; margin-top: 13px; padding-top: 2px;">1</div>
                        <div style="cursor:pointer; background-color: #CCCCCC; width: 18px; height: 17px; float: left; text-align: center; margin-left: 3px; margin-top: 13px; padding-top: 2px;">1</div>
                        <div style="width:150px; margin-left: 450px; margin-top: 3px; padding-top: 2px; position: relative;"><nobr>Ordina per : <asp:DropDownList ID="CBordina" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList></nobr></div>


                    </div>

                    <div style="position: relative; height: 260px;">
                        <div class="articleHeading">
                            <div style="position: absolute; left: 0px; line-height: 21px; text-transform: uppercase; font-size: 13px; margin-top: 10px; margin-left: 10px; margin-bottom: 5px;">Usato | Autoveicoli | Station Wagon</div>
                            <div style="position: absolute; right: 0px; margin-left: 10px; letter-spacing: -0.8px;line-height: 21px;margin-top: 10px; margin-right: 10px;font-family: 'Open Sans';color: #25272b; margin-bottom: 10px;">
                                <div style="float: left;margin-right: 3px;"><img src="img/iconacarburante.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >Gasolio</div>
                                <div style="float: left;margin-right: 3px;"><img src="img/iconakm.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >132.000 Km</div>
                                <div style="float: left;margin-right: 3px;"><img src="img/iconacalendario.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >2/2012</div>
                                <div style="padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left; color: #0000FF;" >€ 12.000</div>
                            </div>
                        </div>
                        <div class="articledettagli" style="margin-top: 5px; padding-bottom: 5px; overflow: hidden;">
                            <div class="articledettagli2" style="position: absolute; left:0px; background-color: #E8E8E8; overflow: hidden; float: left;  width: 238px;">
                                <figure>
                                    <div style="text-align: center;">
                                        <a href="scheda.php?auto=1977"><img src="img/slider/1893_10.jpg" style="width: 230px" /></a>
                                    </div>
                                </figure>

                            </div>
                            <div class="aprischedatasto">Apri Scheda</div>
                            <div class="articledettagli2" style="position: absolute;height:200px; left:240px; right:0px; overflow: hidden; float: left;  padding-left: 10px;">
                                <h4>
                                    <a href="scheda.php?auto=1977">
					                AUDI<span style="color: #474545;font-weight: normal;margin:0 4px;">|</span>A1 Sportback 1.6 tdi<br/>
					                <span class="normal_version">Ambition 90cv</span>				
                                    </a>
                                </h4>
                                <div style="top:48px; height:60px; border-top-style: solid; border-top-width: 1px; border-top-color: #C0C0C0; border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #C0C0C0; position: absolute; right: 0px; left: 0px; padding: 5px">
                                    <div style="position: absolute;left:10px; top: 5px;">CC :<div style="position: absolute; left: 50px;top: 0px;">3000</div></div>
                                    <div style="position: absolute;left:10px; top: 25px;">Kw :<div style="position: absolute; left: 50px;top: 0px;">176</div></div>
                                    <div style="position: absolute;left:10px; top: 45px;">HP :<div style="position: absolute; left: 50px;top: 0px;">239</div></div>
                                    <div style="position: absolute;left:160px; top: 5px;">Colore :<div style="position: absolute; left: 80px;top: 0px;">Bianco</div></div>
                                    <div style="position: absolute;left:160px; top: 25px;">Cambio :<div style="position: absolute; left: 80px;top: 0px;">Automatico</div></div>
                                    <div style="position: absolute;left:160px; top: 45px;">Porte :<div style="position: absolute; left: 80px;top: 0px;">5</div></div>
                                </div>
                                <div style="top:120px;  position: absolute; right: 0px; left: 10px; padding: 5px">
                                    
                                        5 POSTI, ABS, AIRBAG, AIRBAG LATERALI, AIRBAG LATO GUIDA, AIRBAG PASSEGGERO, ALZACRISTALLI ELETTRICI, ALZACRISTALLI ELETTRICI ANT., ALZACRISTALLI ELETTRICI POST., AUTORADIO, ...
                                    
                                </div>
                                
                            </div>
                            
                        </div>
                    </div>


<div style="position: relative;height: 260px;">
                        <div class="articleHeading">
                            <div style="position: absolute; left: 0px; line-height: 21px; text-transform: uppercase; font-size: 13px; margin-top: 10px; margin-left: 10px; margin-bottom: 5px;">Usato | Autoveicoli | Station Wagon</div>
                            <div style="position: absolute; right: 0px; margin-left: 10px; letter-spacing: -0.8px;line-height: 21px;margin-top: 10px; margin-right: 10px;font-family: 'Open Sans';color: #25272b; margin-bottom: 10px;">
                                <div style="float: left;margin-right: 3px;"><img src="img/iconacarburante.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >Gasolio</div>
                                <div style="float: left;margin-right: 3px;"><img src="img/iconakm.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >132.000 Km</div>
                                <div style="float: left;margin-right: 3px;"><img src="img/iconacalendario.gif" /></div><div style="border-right: 1px solid #000; padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left;" >2/2012</div>
                                <div style="padding-right: 6px; margin-right: 6px;font-weight: 600; font-size: 18px; float: left; color: #0000FF;" >€ 12.000</div>
                            </div>
                        </div>
                        <div class="articledettagli" style="margin-top: 5px; padding-bottom: 5px; overflow: hidden;">
                            <div class="articledettagli2" style="position: absolute; left:0px; background-color: #E8E8E8; overflow: hidden; float: left;  width: 238px;">
                                <figure>
                                    <div style="text-align: center;">
                                        <a href="scheda.php?auto=1977"><img src="img/slider/1893_10.jpg" style="width: 230px" /></a>
                                    </div>
                                </figure>

                            </div>
                            <div class="aprischedatasto">Apri Scheda</div>
                            <div class="articledettagli2" style="position: absolute;height:200px; left:240px; right:0px; overflow: hidden; float: left;  padding-left: 10px;">
                                <h4>
                                    <a href="scheda.php?auto=1977">
					                AUDI<span style="color: #474545;font-weight: normal;margin:0 4px;">|</span>A1 Sportback 1.6 tdi<br/>
					                <span class="normal_version">Ambition 90cv</span>				
                                    </a>
                                </h4>
                                <div style="top:48px; height:60px; border-top-style: solid; border-top-width: 1px; border-top-color: #C0C0C0; border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #C0C0C0; position: absolute; right: 0px; left: 0px; padding: 5px">
                                    <div style="position: absolute;left:10px; top: 5px;">CC :<div style="position: absolute; left: 50px;top: 0px;">3000</div></div>
                                    <div style="position: absolute;left:10px; top: 25px;">Kw :<div style="position: absolute; left: 50px;top: 0px;">176</div></div>
                                    <div style="position: absolute;left:10px; top: 45px;">HP :<div style="position: absolute; left: 50px;top: 0px;">239</div></div>
                                    <div style="position: absolute;left:160px; top: 5px;">Colore :<div style="position: absolute; left: 80px;top: 0px;">Bianco</div></div>
                                    <div style="position: absolute;left:160px; top: 25px;">Cambio :<div style="position: absolute; left: 80px;top: 0px;">Automatico</div></div>
                                    <div style="position: absolute;left:160px; top: 45px;">Porte :<div style="position: absolute; left: 80px;top: 0px;">5</div></div>
                                </div>
                                <div style="top:120px;  position: absolute; right: 0px; left: 10px; padding: 5px">
                                    
                                        5 POSTI, ABS, AIRBAG, AIRBAG LATERALI, AIRBAG LATO GUIDA, AIRBAG PASSEGGERO, ALZACRISTALLI ELETTRICI, ALZACRISTALLI ELETTRICI ANT., ALZACRISTALLI ELETTRICI POST., AUTORADIO, ...
                                    
                                </div>
                                
                            </div>
                            
                        </div>
                    </div>



                </div>
                <div id="divfiltrisx" >
                    <div style="font-size: 20px; text-align: center;"><h1>Cerca Veicolo</h1></div>
                    <div class="Container_stato" id="Container_stato">
	                    <p>Stato veicolo</p>
                        <asp:DropDownList ID="CBstatoveicolo" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
	                    <p>Marca</p>
                        <asp:DropDownList ID="CBmarca" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
	                    <p>Modello</p>
                        <asp:DropDownList ID="CBmodello" runat="server" DataTextField="VALresti" DataValueField="IDresti"></asp:DropDownList>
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
                    <div class="filtrotasto">Ricerca</div>                                                                  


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


  
            </div>



        </div>





    
    </form>
</body>
</html>
