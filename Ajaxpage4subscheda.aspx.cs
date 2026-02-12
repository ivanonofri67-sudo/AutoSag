using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class Ajaxpage4subscheda : System.Web.UI.Page
{
    public SqlConnection conn;
    public int IDarticle;
    
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        IDarticle = Convert.ToInt32(Request.QueryString["IDarticle"]);
        //string pathupload = "C://Users//bancone//Documents//Visual Studio 2015//WebSites//AutoSag//MediaUploader";
        


        if (IDarticle == 0)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "IDarticle=" + IDarticle + ";totclip=0;$('#pika-stagesub').html('');$('#slidercontenuto').html('');moveclip_click(1);modifica_click('open')", true);

        }
        else
        {
            string pathupload = HttpContext.Current.Server.MapPath("~/MediaUploader/");
            //string[] fArray = Directory.GetFiles(@pathupload, "ph" + IDarticle + "-*.*", SearchOption.TopDirectoryOnly);
            string[] fArray = Directory.GetFiles(@pathupload, "ph" + IDarticle + "-*.*").Select(Path.GetFileName).ToArray();

            int fCount = fArray.Length;
            string txtresult1 = "";
            string txtresult2 = "";
            for (int t = 0; t < fCount; t++)
            {
                txtresult1 += "<img id=\"imgslider" + (t + 1) + "\" src =\"MediaUploader/" + fArray[t] + "\" style = \"position:absolute; left: 0px; display: block;opacity:0; height: 327px\" />";
                txtresult2 += "<li style=\"float: left; list-style: none;\" ><div id=\"sliderclip" + (t + 1) + "\"  class=\"clip\" onclick=\"moveclip_click(" + (t + 1) + ")\"><img src = \"MediaUploader/" + fArray[t] + "\" class=\"active\" style=\"display: inline; height: 100%; opacity: 1; left: -17.5px;\"/></div></li>";
            }
            //string queryString = "SELECT IDarticle, IDstato, IDmarca, IDmodello, IDcarburante, IDtipo, IDclasse, IDoptional, prezzo, km, anno, mese, descrizionemini, CC, KW, HP, Colore, Cambio, Porte, descrizionelong, ivabile, datainserimento FROM Autarticle WHERE(IDarticle = " + IDarticle + ")";
            string queryString  = "SELECT Autarticle.IDarticle, Autarticle.IDstato, Autarticle.IDmarca, Autarticle.IDmodello, Autarticle.IDcarburante, Autarticle.IDtipo, Autarticle.IDclasse, Autarticle.IDoptional, Autarticle.prezzo, Autarticle.km, Autarticle.anno, Autarticle.mese, Autarticle.descrizionemini, Autarticle.CC, Autarticle.KW, Autarticle.HP, Autarticle.Colore, Autarticle.Cambio, Autarticle.Porte, Autarticle.descrizionelong, Autarticle.ivabile, Autarticle.datainserimento, Autarticle.offerta, Autarticle.slider, autmarca.marca, autmodello.modello FROM Autarticle INNER JOIN autmarca ON Autarticle.IDmarca = autmarca.IDmarca INNER JOIN autmodello ON Autarticle.IDmodello = autmodello.IDmodello WHERE (Autarticle.IDarticle = " + IDarticle + ")";

            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {

                LbPrezzo.Text= Tx_formatt_leave(drd["prezzo"].ToString());
                LbAnno.Text= drd["anno"].ToString().Trim();
                LbKm.Text= drd["km"].ToString().Trim();
                LbCarburante.Text = Carburante_txt(Convert.ToInt32(drd["IDcarburante"].ToString()));
                LbCC.Text= drd["CC"].ToString().Trim();
                LbColore.Text= drd["Colore"].ToString().Trim();
                LbCambio.Text= drd["Cambio"].ToString().Trim();
                LbPorte.Text= drd["Porte"].ToString().Trim();
                LbKw.Text= drd["KW"].ToString().Trim();
                LbHP.Text= drd["HP"].ToString().Trim();
                LBarticleHeadingsub1.Text= statoveicolo_txt(Convert.ToInt32(drd["IDstato"].ToString())) + " | " + tipoveicolo_txt(Convert.ToInt32(drd["IDtipo"].ToString())) + " | " + classeveicolo_txt(Convert.ToInt32(drd["IDclasse"].ToString())) + " | " + optionalveicolo_txt(Convert.ToInt32(drd["IDoptional"].ToString()));
                LBdettaglimarca.Text= drd["marca"].ToString().Trim();
                LBdettaglimodello.Text= drd["modello"].ToString().Trim();
                LBdettaglidescrimini.Text= drd["descrizionemini"].ToString().Trim();
                LbDettaglidescri.Text= drd["descrizionelong"].ToString().Trim();
                if (Convert.ToBoolean(drd["offerta"])) { Pnofferta.Visible = true; } else { Pnofferta.Visible = false; };
                if (Convert.ToBoolean(drd["ivabile"])) { Pnivatosc.Visible = true; } else { Pnivatosc.Visible = false; };
                
            }
            conn.Close();




            ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "IDarticle="+ IDarticle + ";totclip="+ fCount + ";$('#pika-stagesub').html('" + txtresult1 + "');$('#slidercontenuto').html('" + txtresult2 + "');moveclip_click(1);", true);

        }

    }
    private string Carburante_txt(int opz)
    {
        switch (opz)
        {
            case 1:
                return "BENZINA";
            case 2:
                return "DIESEL";
            default:
                return "";
        }

    }
    private string statoveicolo_txt(int e)
    {
        switch (e)
        {
            case 1:
                return "USATO";
            case 2:
                return "NUOVO";
            default:
                return "";
        }
    }
    private string tipoveicolo_txt(int e)
    {
        switch (e)
        {
            case 1:
                return "AUTOVEICOLO";
            case 2:
                return "FUORISTRADA";
            case 3:
                return "MOTOVEICOLO";
            default:
                return "";
        }
    }
    private string classeveicolo_txt(int e)
    {
        switch (e)
        {
            case 1:
                return "BERLINA 2/4 PORTE";
            case 2:
                return "BERLINA 3/5 PORTE";
            case 3:
                return "COUPÈ";
            case 4:
                return "FUORISTRADA CHIUSA";
            case 5:
                return "SCOOTER";
            case 6:
                return "STATION WAGON";
            case 7:
                return "SUV";
            case 8:
                return "ALTRO";
            default:
                return "";
        }
    }
    private string optionalveicolo_txt(int e)
    {
        switch (e)
        {
            case 1:
                return "CERCHI IN LEGA";
            case 2:
                return "SERVOSTERZO";
            default:
                return "";
        }
    }
    private string Tx_formatt_leave(string e)
    {
        if (e.Trim() == "") { e = "0.00"; };
        decimal value = Convert.ToDecimal(e.Replace(".", ","));
        if (value == 0)
        {
            return "0.00";
        }
        else
        {
            return value.ToString("#,###.00", CultureInfo.InvariantCulture);
        }
    }
}