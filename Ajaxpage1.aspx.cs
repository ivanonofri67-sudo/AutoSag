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


public partial class Ajaxpage1 : System.Web.UI.Page
{
    public SqlConnection conn;
    public string SkinTB = "";
    public int IDc;
    public int IDAz;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        string querystring = "SELECT Autarticle.IDarticle, Autarticle.IDstato, Autarticle.IDmarca, Autarticle.IDmodello, Autarticle.IDcarburante, Autarticle.IDtipo, Autarticle.IDclasse, Autarticle.IDoptional, Autarticle.prezzo, Autarticle.km, Autarticle.anno, Autarticle.mese, Autarticle.descrizionemini, Autarticle.CC, Autarticle.KW, Autarticle.HP, Autarticle.Colore, Autarticle.Cambio, Autarticle.Porte, Autarticle.descrizionelong, Autarticle.ivabile, Autarticle.datainserimento, Autarticle.offerta, Autarticle.slider, autmarca.marca, autmodello.modello FROM Autarticle INNER JOIN autmarca ON Autarticle.IDmarca = autmarca.IDmarca INNER JOIN autmodello ON Autarticle.IDmodello = autmodello.IDmodello WHERE Autarticle.slider = 1;";
        SqlCommand cmd = new SqlCommand(querystring, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        DGslider.DataSource = drd;
        DGslider.DataBind();
        conn.Close();
        int totlelslider = 0;
        querystring = "SELECT ISNULL(count(Autarticle.IDarticle), 0) AS Mmax FROM Autarticle INNER JOIN autmarca ON Autarticle.IDmarca = autmarca.IDmarca INNER JOIN autmodello ON Autarticle.IDmodello = autmodello.IDmodello WHERE Autarticle.slider = 1;";
        cmd = new SqlCommand(querystring, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            totlelslider= Convert.ToInt32(drd["Mmax"]);
        }
        conn.Close();
        
        Hidivslimvetrina_width.Value = (360 * totlelslider).ToString();
    }
    protected void DGslider_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {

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
            } while (!File.Exists(pathToSave_100) && numFiles < 20);
            if (!passok || numFiles > 19)
            {
                str_image = "~/MediaUploader/nd.jpg";
            }
            ((Image)e.Item.FindControl("Imgarticle")).ImageUrl = str_image;
            ((Label)e.Item.FindControl("LBdettaglimarca")).Text = DataBinder.Eval(e.Item.DataItem, "marca").ToString();
            ((Label)e.Item.FindControl("LBdettaglimodello")).Text = DataBinder.Eval(e.Item.DataItem, "modello").ToString();
            ((Label)e.Item.FindControl("LBdettaglidescrimini")).Text = DataBinder.Eval(e.Item.DataItem, "descrizionemini").ToString();
            ((Label)e.Item.FindControl("LBarticleHeadingsub1")).Text = statoveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDstato"))) + " | " + tipoveicolo_txt(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDtipo"))) ;
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDcarburante")) == 1) { ((Label)e.Item.FindControl("LBarticleHeadingcarburante")).Text = "Benzina"; };
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDcarburante")) == 2) { ((Label)e.Item.FindControl("LBarticleHeadingcarburante")).Text = "Gasolio"; };
            ((Label)e.Item.FindControl("LBarticleHeadingkm")).Text = Tx_formatt_nodec(DataBinder.Eval(e.Item.DataItem, "km").ToString())+" Km";
            ((Label)e.Item.FindControl("LBarticleHeadingdata")).Text = DataBinder.Eval(e.Item.DataItem, "mese").ToString() + "/" + DataBinder.Eval(e.Item.DataItem, "anno").ToString();
            ((Label)e.Item.FindControl("LBarticleHeadingprezzo")).Text = "€ " + Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "prezzo").ToString());
            ((Panel)e.Item.FindControl("pnivatosl")).Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ivabile"));
            ((Panel)e.Item.FindControl("PnoffertaSl")).Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "offerta"));
            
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
}