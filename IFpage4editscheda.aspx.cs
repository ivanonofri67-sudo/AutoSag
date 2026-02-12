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
public partial class IFpage4editscheda : System.Web.UI.Page
{
    public SqlConnection conn;
    public int IDarticle;
    public string concatena;
    public string comandojava;
    public int slidertot;
    public int slidermax;
    protected String PostBackStr;
    protected void Page_Load(object sender, EventArgs e)
    {
        
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        IDarticle = Convert.ToInt32(Request.QueryString["IDarticle"]);
        slidertot = slider_tot();

        slidermax = 10;


        LBslidertot.Text = slidertot.ToString();
        Lbslidermax.Text = slidermax.ToString();
        //string pathupload = "C://Users//bancone//Documents//Visual Studio 2015//WebSites//AutoSag//MediaUploader";
        string pathupload = HttpContext.Current.Server.MapPath("~/MediaUploader/");
        int fCount = Directory.GetFiles(@pathupload, "*", SearchOption.TopDirectoryOnly).Length;

        concatena = "";
        comandojava = "";
        string[] fArray = Directory.GetFiles(@pathupload, "ph" + IDarticle + "-*.*").Select(Path.GetFileName).ToArray();


        for (int t = 0; t < fArray.Length; t++)
        {
            //comandojava += "<img src=\"MediaUploader/" + fArray[t] + "\" style=\"height: 70px; margin - left: 3px; display: inline; \" />";
            comandojava += "<li style=\"float: left; list-style: none;\" ><div><img src=\"MediaUploader/" + fArray[t] + "\" style = \"display: inline; height: 70px;\" /><div style = \"top:-70px;left:5px;position:relative;\" ><input id = \"Chfoto" + t + "\" type = \"checkbox\" onclick = \"selefoto();\" /></div></div ></li >";
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "popolaarray("+t+",'" + fArray[t] + "');", true);
            concatena += "'" + fArray[t] + "',";
        };
        if(concatena!="")
        {
            concatena = concatena.Substring(0, concatena.Length - 1);
        }

        Hiconcatena.Value = concatena;
        Hicomandojava.Value = comandojava;



        PostBackStr = Page.ClientScript.GetPostBackEventReference(this, "MyCustomArgument");

        string queryString = "";
        if (IsPostBack)
        {
            if (HiIDD.Value != "") { IDarticle = Convert.ToInt32(HiIDD.Value); }
            string xcbtipo = CBmarca.SelectedValue;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "divfiltri_top3(" + xcbtipo + "," + HiCBmodello.Value + "); IDarticle=" + IDarticle + "; arrayfoto.push(" + Hiconcatena.Value + "); $('#slidercontenuto').html('" + Hicomandojava.Value + "');", true);

            //string xcbtipo2 = CBmodello.SelectedValue;
            //string xcbtipo2 = HiCBmodello.Value;
            //CBmodello_bind(Convert.ToInt32(xcbtipo));
            //CBmodello.SelectedValue = xcbtipo2;
            //HiCBmodello.Value= xcbtipo2;
        }
        else
        {
            CBstatoveicolo_bind();
            CBmarca_bind();
            //CBmodello_bind(0);
            CBTipo_bind();
            CBClasse_bind();
            CBoptionals_bind();
            HiIDD.Value = IDarticle.ToString();
            if (IDarticle > 0)
            {
                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica (ID:" + IDarticle + ")";

                queryString = "SELECT IDarticle, IDstato, IDmarca, IDmodello, IDcarburante, IDtipo, IDclasse, IDoptional, prezzo, km, anno, mese, descrizionemini, CC, KW, HP, Colore, Cambio, Porte, descrizionelong, ivabile, datainserimento, offerta, slider FROM Autarticle WHERE(IDarticle = " + IDarticle +")";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBstatoveicolo.SelectedValue = drd["IDstato"].ToString();
                    CBmarca.SelectedValue = drd["IDmarca"].ToString();
                    HiCBmodello.Value = drd["IDmodello"].ToString();
                    //CBmodello.SelectedValue = HiCBmodello.Value;
                    CBCarburante.SelectedValue = drd["IDcarburante"].ToString();
                    CBTipo.SelectedValue = drd["IDtipo"].ToString();
                    CBClasse.SelectedValue = drd["IDclasse"].ToString();
                    CBoptionals.SelectedValue = drd["IDoptional"].ToString();
                    TXPrezzo.Text = Tx_formatt_leave(drd["prezzo"].ToString());
                    TXKm.Text = drd["km"].ToString().Trim();
                    TXAnno.Text = drd["anno"].ToString().Trim();
                    TXMese.Text = drd["mese"].ToString().Trim();
                    TXCC.Text = drd["CC"].ToString().Trim();
                    TXKw.Text = drd["KW"].ToString().Trim();
                    TXHP.Text = drd["HP"].ToString().Trim();
                    TXColore.Text = drd["Colore"].ToString().Trim();
                    TXCambio.Text = drd["Cambio"].ToString().Trim();
                    TXPorte.Text = drd["Porte"].ToString().Trim();
                    TXdescrizionemini.Text = drd["descrizionemini"].ToString().Trim();
                    //TXivabile.Text = drd["ivabile"].ToString().Trim();
                    TXdescrizionelong.Text = drd["descrizionelong"].ToString().Trim();
                    Chslider.Checked = Convert.ToBoolean(drd["slider"]);
                    Hislider.Value = drd["slider"].ToString();
                    CHofferta.Checked = Convert.ToBoolean(drd["offerta"]);
                    CHivabile.Checked = Convert.ToBoolean(drd["ivabile"]);
                }
                conn.Close();
                string xcbtipo = CBmarca.SelectedValue;
                //CBmodello_bind(Convert.ToInt32(xcbtipo));
                //CBmodello.SelectedValue = HiCBmodello.Value;

                ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "divfiltri_top3("+ xcbtipo + ","+ HiCBmodello.Value + "); IDarticle=" + IDarticle + "; arrayfoto.push(" + concatena + "); $('#slidercontenuto').html('" + comandojava + "');", true);

            }
            else
            {
                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Nuovo Inserimento ";
                //CBmodello_bind(0,"0");
                CBstatoveicolo.SelectedValue = "0";
                CBmarca.SelectedValue = "0";
                CBmodello.SelectedValue = "0";
                CBCarburante.SelectedValue = "0"; 
                CBTipo.SelectedValue = "0";
                CBClasse.SelectedValue = "0";
                CBoptionals.SelectedValue = "0";
                TXPrezzo.Text = "0.00";
                TXKm.Text = "0";
                TXAnno.Text = "0";
                TXMese.Text = "0";
                TXCC.Text = "0";
                TXKw.Text = "0";
                TXHP.Text = "0";
                TXColore.Text = "";
                TXCambio.Text = "";
                TXPorte.Text = "0";
                TXdescrizionemini.Text = "";
                CHivabile.Checked = false;
                TXdescrizionelong.Text = "";
                Chslider.Checked = false;
                CHofferta.Checked = false;
            }

        }






    }
    public int slider_tot()
    {
        string queryString = "SELECT ISNULL(Count(IDarticle), 0) AS MMax FROM Autarticle WHERE (slider = 1);";
        int slidertot = 0;
        SqlCommand comandoSQL = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = comandoSQL.ExecuteReader();
        while (drd.Read())
        {
            slidertot = Convert.ToInt32(drd["MMax"].ToString());
        }
        conn.Close();

        return slidertot;
    }
    protected void BTsalva_click(Object sender, EventArgs e)
    {
        bool TXvalidate = true;
        string queryString = "";
        System.Drawing.Color basecolor = TXdescrizionemini.BorderColor;
        if (CBstatoveicolo.SelectedValue == "0")
        {
            TXvalidate = false;
            CBstatoveicolo.BorderColor = System.Drawing.Color.Red;
            //CBstatoveicolo.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBstatoveicolo.BorderColor = basecolor;
        }
        if (CBmarca.SelectedValue == "0")
        {
            TXvalidate = false;
            CBmarca.BorderColor = System.Drawing.Color.Red;
            //CBmarca.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBmarca.BorderColor = basecolor;
        }
        if (HiCBmodello.Value == "0")
        {
            TXvalidate = false;
            CBmodello.BorderColor = System.Drawing.Color.Red;
            //CBmodello.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBmodello.BorderColor = basecolor;
        }
        if (CBCarburante.SelectedValue == "0")
        {
            TXvalidate = false;
            CBCarburante.BorderColor = System.Drawing.Color.Red;
            //CBCarburante.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBCarburante.BorderColor = basecolor;
        }
        if (CBTipo.SelectedValue == "0")
        {
            TXvalidate = false;
            CBTipo.BorderColor = System.Drawing.Color.Red;
            //CBTipo.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBTipo.BorderColor = basecolor;
        }
        if (CBClasse.SelectedValue == "0")
        {
            TXvalidate = false;
            CBClasse.BorderColor = System.Drawing.Color.Red;
            //CBClasse.Style.Add("style", "border-color: #FF0000");
        }
        else
        {
            CBClasse.BorderColor = basecolor;
        }
        //if (CBoptionals.SelectedValue == "0")
        //{
        //    TXvalidate = false;
        //   CBoptionals.BorderColor = System.Drawing.Color.Red;
        //    CBoptionals.Style.Add("style", "border-color: #FF0000");
        //}
        if (TXMese.Text == "" || (Convert.ToInt16(TXMese.Text)<0 || Convert.ToInt16(TXMese.Text) >12))
        {
            TXvalidate = false;
            TXMese.Text = "0";
            TXMese.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXMese.BorderColor = basecolor;
        }
        if (TXAnno.Text == "" || (Convert.ToInt16(TXAnno.Text) < 0 || Convert.ToInt16(TXAnno.Text) > 9999))
        {
            TXvalidate = false;
            TXAnno.Text = "0";
            TXAnno.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXAnno.BorderColor = basecolor;
        }
        if (TXKm.Text == "" || (Convert.ToInt32(TXKm.Text) < 0 || Convert.ToInt32(TXKm.Text) > 99999999))
        {
            TXvalidate = false;
            TXKm.Text = "0";
            TXKm.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXKm.BorderColor = basecolor;
        }
        if (TXCC.Text == "" || (Convert.ToInt32(TXCC.Text) < 0 || Convert.ToInt32(TXCC.Text) > 99999))
        {
            TXvalidate = false;
            TXCC.Text = "0";
            TXCC.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXCC.BorderColor = basecolor;
        }
        if (TXKw.Text == "" || (Convert.ToInt32(TXKw.Text) < 0 || Convert.ToInt32(TXKw.Text) > 99999))
        {
            TXvalidate = false;
            TXKw.Text = "0";
            TXKw.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXKw.BorderColor = basecolor;
        }
        if (TXHP.Text == "" || (Convert.ToInt32(TXHP.Text) < 0 || Convert.ToInt32(TXHP.Text) > 99999))
        {
            TXvalidate = false;
            TXHP.Text = "0";
            TXHP.BorderColor = System.Drawing.Color.Red;

        }
        else
        {
            TXHP.BorderColor = basecolor;
        }
        if (Chslider.Checked && !Convert.ToBoolean(Hislider.Value))
        {
            if (slidertot >= slidermax)
            {
                TXvalidate = false;
                Chslider.Checked = false;
                LBslidercherror.Text = "Numero massimo slider raggiunto";
            }
        }
        else
        {
            Chslider.BorderColor = basecolor;
            LBslidercherror.Text = "";
        }


        if (TXvalidate)
        {
            if (IDarticle > 0)
            {
                queryString = "UPDATE Autarticle SET IDstato = @MyData1, IDmarca = @MyData2, IDmodello = @MyData3, IDcarburante = @MyData4, IDtipo = @MyData5, IDclasse = @MyData6, IDoptional = @MyData7, prezzo = @MyData8, km = @MyData9, anno = @MyData10, mese = @MyData11, descrizionemini = @MyData12, CC = @MyData13, KW = @MyData14, HP = @MyData15, Colore = @MyData16, Cambio = @MyData17, Porte = @MyData18, descrizionelong = @MyData19, ivabile = @MyData20, datainserimento = @MyData21, offerta = @MyData22, slider = @MyData23 WHERE(((IDarticle ) =" + IDarticle + "));";
                SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToInt32(CBstatoveicolo.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData2", Convert.ToInt32(CBmarca.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToInt32(HiCBmodello.Value));
                comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToInt32(CBCarburante.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData5", Convert.ToInt32(CBTipo.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData6", Convert.ToInt32(CBClasse.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData7", Convert.ToInt32(CBoptionals.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData8", Convert.ToDecimal(TXPrezzo.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@MyData9", Convert.ToInt32(TXKm.Text));
                comandoSQL.Parameters.AddWithValue("@MyData10", Convert.ToInt32(TXAnno.Text));
                comandoSQL.Parameters.AddWithValue("@MyData11", Convert.ToInt32(TXMese.Text));
                comandoSQL.Parameters.AddWithValue("@MyData12", TXdescrizionemini.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData13", Convert.ToInt32(TXCC.Text));
                comandoSQL.Parameters.AddWithValue("@MyData14", Convert.ToInt32(TXKw.Text));
                comandoSQL.Parameters.AddWithValue("@MyData15", Convert.ToInt32(TXHP.Text));
                comandoSQL.Parameters.AddWithValue("@MyData16", TXColore.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData17", TXCambio.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData18", Convert.ToInt32(TXPorte.Text));
                comandoSQL.Parameters.AddWithValue("@MyData19", TXdescrizionelong.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData20", CHivabile.Checked);
                comandoSQL.Parameters.AddWithValue("@MyData21", DateTime.Now);
                comandoSQL.Parameters.AddWithValue("@MyData22", CHofferta.Checked);
                comandoSQL.Parameters.AddWithValue("@MyData23", Chslider.Checked);
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "divfiltri_top3(" + CBmarca.SelectedValue + "," + HiCBmodello.Value + ");", true);
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "divfiltri_top3(" + CBmarca.SelectedValue + "," + HiCBmodello.Value + "); IDarticle=" + IDarticle + "; arrayfoto.push(" + concatena + "); $('#slidercontenuto').html('" + comandojava + "');", true);

            }
            else
            {
                queryString = "INSERT INTO Autarticle (IDstato, IDmarca, IDmodello, IDcarburante, IDtipo, IDclasse, IDoptional, prezzo, km, anno, mese, descrizionemini, CC, KW, HP, Colore, Cambio, Porte, descrizionelong, ivabile, datainserimento, offerta, slider ) VALUES ( @MyData1, @MyData2, @MyData3, @MyData4, @MyData5, @MyData6, @MyData7, @MyData8, @MyData9, @MyData10, @MyData11, @MyData12, @MyData13, @MyData14, @MyData15, @MyData16, @MyData17, @MyData18, @MyData19, @MyData20, @MyData21, @MyData22, @MyData23);";
                SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                comandoSQL.Parameters.AddWithValue("@MyData1", Convert.ToInt32(CBstatoveicolo.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData2", Convert.ToInt32(CBmarca.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData3", Convert.ToInt32(HiCBmodello.Value));
                comandoSQL.Parameters.AddWithValue("@MyData4", Convert.ToInt32(CBCarburante.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData5", Convert.ToInt32(CBTipo.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData6", Convert.ToInt32(CBClasse.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData7", Convert.ToInt32(CBoptionals.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@MyData8", Convert.ToDecimal(TXPrezzo.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@MyData9", Convert.ToInt32(TXKm.Text));
                comandoSQL.Parameters.AddWithValue("@MyData10", Convert.ToInt32(TXAnno.Text));
                comandoSQL.Parameters.AddWithValue("@MyData11", Convert.ToInt32(TXMese.Text));
                comandoSQL.Parameters.AddWithValue("@MyData12", TXdescrizionemini.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData13", Convert.ToInt32(TXCC.Text));
                comandoSQL.Parameters.AddWithValue("@MyData14", Convert.ToInt32(TXKw.Text));
                comandoSQL.Parameters.AddWithValue("@MyData15", Convert.ToInt32(TXHP.Text));
                comandoSQL.Parameters.AddWithValue("@MyData16", TXColore.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData17", TXCambio.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData18", Convert.ToInt32(TXPorte.Text));
                comandoSQL.Parameters.AddWithValue("@MyData19", TXdescrizionelong.Text.Replace("'", "''").Trim());
                comandoSQL.Parameters.AddWithValue("@MyData20", CHivabile.Checked);
                comandoSQL.Parameters.AddWithValue("@MyData21", DateTime.Now);
                comandoSQL.Parameters.AddWithValue("@MyData22", CHofferta.Checked);
                comandoSQL.Parameters.AddWithValue("@MyData23", Chslider.Checked);
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                queryString = "SELECT ISNULL(Max(IDarticle), 0) AS MMax FROM Autarticle;";
                comandoSQL = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = comandoSQL.ExecuteReader();
                while (drd.Read())
                {
                    IDarticle = Convert.ToInt32(drd["MMax"].ToString());
                }
                conn.Close();


                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica (ID:" + IDarticle + ")";
                HiIDD.Value = IDarticle.ToString();
                Hinew.Value = "new";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "divfiltri_top3(" + CBmarca.SelectedValue + "," + HiCBmodello.Value + "); IDarticle=" + IDarticle + "; arrayfoto.push(" + concatena + "); $('#slidercontenuto').html('" + comandojava + "');", true);

            }
        }




            }
    private void CBstatoveicolo_bind()
    {
        CBstatoveicolo.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();

        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBarraytipoxx.Add(new IDlistbox("1", "USATO"));
        //while (drd.Read())
        //{
        //    CBarraytipoxx.Add(new IDlistbox(drd["IdFatGenere"].To String(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBstatoveicolo.DataSource = CBarraytipoxx;
        CBstatoveicolo.DataBind();
        CBCarburante_bind();
        CBTipo_bind();
        CBClasse_bind();
        CBoptionals_bind();
    }
    private void CBmarca_bind()
    {
        CBmarca.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT  IDmarca, marca FROM Autmarca ", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        while (drd.Read())
        {
            CBarraytipoxx.Add(new IDlistbox(drd["IDmarca"].ToString(), drd["marca"].ToString().Trim()));
        }
        conn.Close();
        CBmarca.DataSource = CBarraytipoxx;
        CBmarca.DataBind();

    }
    private void CBmodello_bind(int itt)
    {
        CBmodello.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        string querystring = "SELECT IDmodello, modello FROM Autmodello WHERE (IDmarca = " + itt + ")";
        SqlCommand cmd = new SqlCommand(querystring, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        while (drd.Read())
        {
            CBarraytipoxx.Add(new IDlistbox(drd["IDmodello"].ToString(), drd["modello"].ToString().Trim()));
        }
        conn.Close();
        CBmodello.DataSource = CBarraytipoxx;
        CBmodello.DataBind();
        

    }
    private void CBCarburante_bind()
    {
        CBCarburante.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBarraytipoxx.Add(new IDlistbox("1", "BENZINA"));
        CBarraytipoxx.Add(new IDlistbox("2", "DIESEL"));
        CBCarburante.DataSource = CBarraytipoxx;
        CBCarburante.DataBind();

    }
    private void CBTipo_bind()
    {
        CBmodello.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBarraytipoxx.Add(new IDlistbox("1", "AUTO"));
        CBarraytipoxx.Add(new IDlistbox("2", "FUORISTRADA"));
        CBarraytipoxx.Add(new IDlistbox("3", "MOTO"));
        CBTipo.DataSource = CBarraytipoxx;
        CBTipo.DataBind();

    }
    private void CBClasse_bind()
    {
        CBmodello.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBarraytipoxx.Add(new IDlistbox("1", "BERLINA 2/4 PORTE"));
        CBarraytipoxx.Add(new IDlistbox("2", "BERLINA 3/5 PORTE"));
        CBarraytipoxx.Add(new IDlistbox("3", "COUPÈ"));
        CBarraytipoxx.Add(new IDlistbox("4", "FUORISTRADA CHIUSA"));
        CBarraytipoxx.Add(new IDlistbox("5", "MONOVOLUME"));
        CBarraytipoxx.Add(new IDlistbox("6", "SCOOTER"));
        CBarraytipoxx.Add(new IDlistbox("7", "STATION WAGON"));
        CBarraytipoxx.Add(new IDlistbox("8", "SUV"));
        CBarraytipoxx.Add(new IDlistbox("9", "ALTRO"));
        CBClasse.DataSource = CBarraytipoxx;
        CBClasse.DataBind();

    }
    private void CBoptionals_bind()
    {
        CBoptionals.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBarraytipoxx.Add(new IDlistbox("1", "CERCHI IN LEGA"));
        CBarraytipoxx.Add(new IDlistbox("2", "SERVOSTERZO"));
        CBoptionals.DataSource = CBarraytipoxx;
        CBoptionals.DataBind();

    }

    public class IDlistbox
    {
        private string myShortName;
        private string myLongName;

        public IDlistbox(string strShortName, string strLongName)
        {

            this.myShortName = strShortName;
            this.myLongName = strLongName;
        }

        public string IDresti
        {
            get
            {
                return myShortName;
            }
        }

        public string VALresti
        {

            get
            {
                return myLongName;
            }
        }

    }
    public bool IsNumeric(string numero)
    {
        try
        {
            Int32.Parse(numero);
            return true;
        }
        catch (FormatException)
        {
            return false;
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