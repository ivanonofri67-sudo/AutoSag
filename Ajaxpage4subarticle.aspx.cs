using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.IO;

public partial class Ajaxpage4subarticle : System.Web.UI.Page
{
    public SqlConnection conn;
    public int CBstatoveicolo;
    public int CBmarca;
    public int CBmodello;
    public int CBprezzoDa;
    public int CBprezzoA;
    public int CBannoDa;
    public int CBannoA;
    public int CBkmDa;
    public int CBkmA;
    public bool CKcarburante1;
    public bool CKcarburante2;
    public bool CKtipo1;
    public bool CKtipo2;
    public bool CKtipo3;
    public bool CKclasse1;
    public bool CKclasse2;
    public bool CKclasse3;
    public bool CKclasse4;
    public bool CKclasse5;
    public bool CKclasse6;
    public bool CKclasse7;
    public bool CKclasse8;
    public bool CKclasse9;
    public bool CKoptional1;
    public bool CKoptional2;
    public int CBordina;
    public int filtotop;
    public int filpag;
    public string sqltxt;
    public string sqltxtorder;
    public int TotalSize;
    public int PageSize;

    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        PageSize = 5;
        


        CBstatoveicolo = Convert.ToInt32(Request.QueryString["CBstatoveicolo"]);
        CBmarca = Convert.ToInt32(Request.QueryString["CBmarca"]);
        CBmodello = Convert.ToInt32(Request.QueryString["CBmodello"]);
        CBprezzoDa = Convert.ToInt32(Request.QueryString["CBprezzoDa"]);
        CBprezzoA = Convert.ToInt32(Request.QueryString["CBprezzoA"]);
        CBannoDa = Convert.ToInt32(Request.QueryString["CBannoDa"]);
        CBannoA = Convert.ToInt32(Request.QueryString["CBannoA"]);
        CBkmDa = Convert.ToInt32(Request.QueryString["CBkmDa"]);
        CBkmA = Convert.ToInt32(Request.QueryString["CBkmA"]);
        CKcarburante1 = Convert.ToBoolean(Request.QueryString["CKcarburante1"]);
        CKcarburante2 = Convert.ToBoolean(Request.QueryString["CKcarburante2"]);
        CKtipo1 = Convert.ToBoolean(Request.QueryString["CKtipo1"]);
        CKtipo2 = Convert.ToBoolean(Request.QueryString["CKtipo2"]);
        CKtipo3 = Convert.ToBoolean(Request.QueryString["CKtipo3"]);
        CKclasse1 = Convert.ToBoolean(Request.QueryString["CKclasse1"]);
        CKclasse2 = Convert.ToBoolean(Request.QueryString["CKclasse2"]);
        CKclasse3 = Convert.ToBoolean(Request.QueryString["CKclasse3"]);
        CKclasse4 = Convert.ToBoolean(Request.QueryString["CKclasse4"]);
        CKclasse5 = Convert.ToBoolean(Request.QueryString["CKclasse5"]);
        CKclasse6 = Convert.ToBoolean(Request.QueryString["CKclasse6"]);
        CKclasse7 = Convert.ToBoolean(Request.QueryString["CKclasse7"]);
        CKclasse8 = Convert.ToBoolean(Request.QueryString["CKclasse8"]);
        CKclasse9 = Convert.ToBoolean(Request.QueryString["CKclasse9"]);
        CKoptional1 = Convert.ToBoolean(Request.QueryString["CKoptional1"]);
        CKoptional2 = Convert.ToBoolean(Request.QueryString["CKoptional2"]);
        CBordina = Convert.ToInt32(Request.QueryString["CBordina"]);
        filtotop = Convert.ToInt32(Request.QueryString["filtotop"]);
        filpag = Convert.ToInt32(Request.QueryString["filpag"]);

        sqltxt = "SELECT Autarticle.IDarticle, Autarticle.IDstato, Autarticle.IDmarca, Autarticle.IDmodello, Autarticle.IDcarburante, Autarticle.IDtipo, Autarticle.IDclasse, Autarticle.IDoptional, Autarticle.prezzo, Autarticle.km, Autarticle.anno, Autarticle.mese, Autarticle.descrizionemini, Autarticle.CC, Autarticle.KW, Autarticle.HP, Autarticle.Colore, Autarticle.Cambio, Autarticle.Porte, Autarticle.descrizionelong, Autarticle.ivabile, Autarticle.datainserimento, Autarticle.offerta, Autarticle.slider, autmarca.marca, autmodello.modello FROM Autarticle INNER JOIN autmarca ON Autarticle.IDmarca = autmarca.IDmarca INNER JOIN autmodello ON Autarticle.IDmodello = autmodello.IDmodello WHERE ";
        if (CBprezzoA == 0) { CBprezzoA = 99999999; };
        if (CBkmA == 0) { CBkmA = 9999999; };
        if (CBannoA == 0) { CBannoA = 2200; };
        sqltxt += " (Autarticle.prezzo BETWEEN " + CBprezzoDa + " AND " + CBprezzoA + ")";
        sqltxt += " AND (Autarticle.km BETWEEN " + CBkmDa + " AND " + CBkmA + ")";
        sqltxt += " AND (Autarticle.anno BETWEEN " + CBannoDa + " AND " + CBannoA + ")";

        if (filtotop == 2) { sqltxt += " AND (Autarticle.offerta = 1) "; };
        if (filtotop == 3) { sqltxt += " AND (Autarticle.slider = 1) "; };
        if (filtotop == 4) { sqltxt += " AND (Autarticle.ivabile = 1) "; };

        if (CBstatoveicolo > 0) { sqltxt += " AND (Autarticle.IDstato = " + CBstatoveicolo + ") "; };
        if (CBmarca > 0) { sqltxt += " AND (Autarticle.IDmarca = " + CBmarca + ") "; };
        if (CBmodello > 0) { sqltxt += " AND (Autarticle.IDmodello = " + CBmodello + ") "; };

        string andor = " AND (";
        if (CKcarburante1) { sqltxt += andor + " (Autarticle.IDcarburante = 1) "; andor = " OR "; }
        if (CKcarburante2) { sqltxt += andor + " (Autarticle.IDcarburante = 2) "; andor = " OR "; }
        if (andor== " OR ") { sqltxt += ")";}
        andor = " AND (";
        if (CKtipo1) { sqltxt += andor + " (Autarticle.IDtipo = 1) "; andor = " OR "; }
        if (CKtipo2) { sqltxt += andor + " (Autarticle.IDtipo = 2) "; andor = " OR "; }
        if (CKtipo3) { sqltxt += andor + " (Autarticle.IDtipo = 3) "; andor = " OR "; }
        if (andor == " OR ") { sqltxt += ")"; }
        andor = " AND (";
        if (CKclasse1) { sqltxt += andor + " (Autarticle.IDclasse = 1) "; andor = " OR "; }
        if (CKclasse2) { sqltxt += andor + " (Autarticle.IDclasse = 2) "; andor = " OR "; }
        if (CKclasse3) { sqltxt += andor + " (Autarticle.IDclasse = 3) "; andor = " OR "; }
        if (CKclasse4) { sqltxt += andor + " (Autarticle.IDclasse = 4) "; andor = " OR "; }
        if (CKclasse5) { sqltxt += andor + " (Autarticle.IDclasse = 5) "; andor = " OR "; }
        if (CKclasse6) { sqltxt += andor + " (Autarticle.IDclasse = 6) "; andor = " OR "; }
        if (CKclasse7) { sqltxt += andor + " (Autarticle.IDclasse = 7) "; andor = " OR "; }
        if (CKclasse8) { sqltxt += andor + " (Autarticle.Autarticle.IDclasse = 8) "; andor = " OR "; }
        if (CKclasse9) { sqltxt += andor + " (Autarticle.IDclasse = 9) "; andor = " OR "; }
        if (andor == " OR ") { sqltxt += ")"; }
        andor = " AND (";
        if (CKoptional1) { sqltxt += andor + " (Autarticle.IDoptional = 1) "; andor = " OR "; }
        if (CKoptional2) { sqltxt += andor + " (Autarticle.IDoptional = 2) "; andor = " OR "; }
        if (andor == " OR ") { sqltxt += ")"; }
        switch (CBordina)
        {
            case  1:
                sqltxtorder = " ORDER BY IDmarca";
                break;
            case 2:
                sqltxtorder = " ORDER BY prezzo";
                break;
            case 3:
                sqltxtorder = " ORDER BY anno";
                break;
            case 4:
                sqltxtorder = " ORDER BY km";
                break;
            case 5:
                sqltxtorder = " ORDER BY CC";
                break;
            case 6:
                sqltxtorder = " ORDER BY anno, mese";
                break;
        }

  
        SqlCommand comandoSQL = new SqlCommand("SELECT Count(*) AS ccont FROM (" + sqltxt + ") AS derivedtbl_1", conn);
        conn.Open();
        SqlDataReader drd = comandoSQL.ExecuteReader();
        while (drd.Read())
        {
            TotalSize = Convert.ToInt32(drd["ccont"].ToString());
        }
        conn.Close();
        TotalSize = Convert.ToInt32(Math.Truncate((Int32.Parse(TotalSize.ToString()) - 0.1) / Int32.Parse(PageSize.ToString()) + 1).ToString());
        if (filpag == 0)
        {
            filpag = TotalSize;
            //BuildPagers();
        }
        BuildGrid();
        ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "link_pagx("+ filpag + "," + TotalSize + ");", true);



        //LBarticleHeadingsub1.Text = "Usato | Autoveicoli | Station Wagon ++";
        //LBarticleHeadingcarburante.Text = "Gasolio";
        //LBarticleHeadingkm.Text = "132.000 Km";
        //LBarticleHeadingdata.Text = "2/2012";
        //LBarticleHeadingprezzo.Text = "€ 12.000";
        //LBdettaglimarca.Text = "Audi";
        //LBdettaglidescrimini.Text = "A1 Sportback 1.6 tdiv";
        //LBdettagliCC.Text = "3000";
        //LBdettagliKw.Text = "176";
        //LBdettagliHP.Text = "239";
        //LBdettagliColore.Text = "Nero";
        //LBdettagliCambio.Text = "Automatico";
        //LBdettagliPorte.Text = "5";
        //LBdettaglidescri.Text = "5 POSTI, ABS, AIRBAG, AIRBAG LATERALI, AIRBAG LATO GUIDA, AIRBAG PASSEGGERO, ALZACRISTALLI ELETTRICI, ALZACRISTALLI ELETTRICI ANT., ALZACRISTALLI ELETTRICI POST., AUTORADIO";
    }
    protected void BuildGrid()
    {
        SqlDataAdapter myAdapter = new SqlDataAdapter();
        myAdapter.SelectCommand = new SqlCommand(sqltxt + sqltxtorder, conn);
        DataSet ds = new DataSet();
        //myAdapter.Fill(new DataSet);
        int startRecord = 0;
        if (TotalSize > 0)
        {
            startRecord = (Int32.Parse(filpag.ToString()) - 1) * Int32.Parse(PageSize.ToString());
        }
        myAdapter.Fill(ds, startRecord, Int32.Parse(PageSize.ToString()), "Autarticle");
        DGarticle.DataSource = ds.Tables["Autarticle"].DefaultView;
        DGarticle.DataBind();
        conn.Close();
        //BuildPagers();
    }
    protected void DGarticle_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LBarticleHeadingsub1")).Text = statoveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDstato"))) + " | " + tipoveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDtipo"))) + " | " + classeveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDclasse"))) + " | " + optionalveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDoptional")));
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDcarburante")) == 1) { ((Label)e.Item.FindControl("LBarticleHeadingcarburante")).Text = "Benzina"; };
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDcarburante")) == 2) { ((Label)e.Item.FindControl("LBarticleHeadingcarburante")).Text = "Gasolio"; };
            ((Label)e.Item.FindControl("LBarticleHeadingkm")).Text = Tx_formatt_nodec(DataBinder.Eval(e.Item.DataItem, "km").ToString());
            ((Label)e.Item.FindControl("LBarticleHeadingdata")).Text = DataBinder.Eval(e.Item.DataItem, "mese").ToString() + "/" + DataBinder.Eval(e.Item.DataItem, "anno").ToString();
            ((Label)e.Item.FindControl("LBarticleHeadingprezzo")).Text = "€ " + Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "prezzo").ToString());
            ((Label)e.Item.FindControl("LBdettaglimarca")).Text = DataBinder.Eval(e.Item.DataItem, "marca").ToString();
            ((Label)e.Item.FindControl("LBdettaglimodello")).Text = DataBinder.Eval(e.Item.DataItem, "modello").ToString();
            ((Label)e.Item.FindControl("LBdettaglidescrimini")).Text = DataBinder.Eval(e.Item.DataItem, "descrizionemini").ToString();
            ((Label)e.Item.FindControl("LBdettagliCC")).Text = DataBinder.Eval(e.Item.DataItem, "CC").ToString();
            ((Label)e.Item.FindControl("LBdettagliKw")).Text = DataBinder.Eval(e.Item.DataItem, "KW").ToString();
            ((Label)e.Item.FindControl("LBdettagliHP")).Text = DataBinder.Eval(e.Item.DataItem, "HP").ToString();
            ((Label)e.Item.FindControl("LBdettagliColore")).Text = DataBinder.Eval(e.Item.DataItem, "Colore").ToString();
            ((Label)e.Item.FindControl("LBdettagliCambio")).Text = DataBinder.Eval(e.Item.DataItem, "Cambio").ToString();
            ((Label)e.Item.FindControl("LBdettagliPorte")).Text = DataBinder.Eval(e.Item.DataItem, "Porte").ToString();
            ((Label)e.Item.FindControl("LBdettaglidescri")).Text = DataBinder.Eval(e.Item.DataItem, "descrizionelong").ToString();
            ((Panel)e.Item.FindControl("Pnivato")).Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ivabile"));
            ((Panel)e.Item.FindControl("divinvetrina")).Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "slider"));
            ((Panel)e.Item.FindControl("PnoffertaSC")).Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "offerta"));
            
            int numFiles = 0;
            string pathToSave_100 = "";
            string str_image = "";
            bool passok = false;
            //string dirFullPath = HttpContext.Current.Server.MapPath("~/MediaUploader/");
            do
            {
                passok = true;
                numFiles += 1;
                pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") + "ph" + DataBinder.Eval(e.Item.DataItem, "IDarticle") + "-" + numFiles.ToString() + ".jpg";
                str_image = "~/MediaUploader/ph" + DataBinder.Eval(e.Item.DataItem, "IDarticle") + "-" + numFiles.ToString() + ".jpg";
            } while (!File.Exists(pathToSave_100) && numFiles<20);
            if (!passok || numFiles >19)
            {
                str_image = "~/MediaUploader/nd.jpg";
            }
            ((Image)e.Item.FindControl("Imgarticle")).ImageUrl = str_image;
            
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
    private string Tx_formatt_nodec(string e)
    {
        if (e.Trim() == "") { e = "0"; };
        decimal value = Convert.ToDecimal(e.Replace(".", ","));
        if (value == 0)
        {
            return "0";
        }
        else
        {
            return value.ToString("#,###", CultureInfo.InvariantCulture);
        }
    }
    private string DateForSQL(DateTime data)
    {
        return data.Year + ("00" + data.Month).Substring(("00" + data.Month).Length - 2, 2) + ("00" + data.Day).Substring(("00" + data.Day).Length - 2, 2);
    }
}