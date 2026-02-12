using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class Ajaxpage4 : System.Web.UI.Page
{
    public SqlConnection conn;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        CBstatoveicolo_bind();
        CBmarca_bind();
        CBmodello_bind();
        CBprezzoDa_bind();
        CBprezzoA_bind();
        CBannoDa_bind();
        CBannoA_bind();
        CBkmDa_bind();
        CBkmA_bind();
        CBordina_bind();
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "UniqueID", "alert('This pops up')", true);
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
    private void CBmodello_bind()
    {
        CBmodello.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        CBmodello.DataSource = CBarraytipoxx;
        CBmodello.DataBind();

    }
    private void CBprezzoDa_bind()
    {
        CBprezzoDa.DataSource = null;
        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Da ..."));
        CBarraytipoxx.Add(new IDlistbox("500", "€ 500"));
        CBarraytipoxx.Add(new IDlistbox("1000", "€ 1.000"));
        CBarraytipoxx.Add(new IDlistbox("5000", "€ 5.000"));
        CBarraytipoxx.Add(new IDlistbox("10000", "€ 10.000"));
        CBarraytipoxx.Add(new IDlistbox("20000", "€ 20.000"));
        CBarraytipoxx.Add(new IDlistbox("50000", "€ 50.000"));

        CBprezzoDa.DataSource = CBarraytipoxx;
        CBprezzoDa.DataBind();

    }
    private void CBprezzoA_bind()
    {
        CBprezzoA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        CBarraytipoxx.Add(new IDlistbox("500", "€ 500"));
        CBarraytipoxx.Add(new IDlistbox("1000", "€ 1.000"));
        CBarraytipoxx.Add(new IDlistbox("5000", "€ 5.000"));
        CBarraytipoxx.Add(new IDlistbox("10000", "€ 10.000"));
        CBarraytipoxx.Add(new IDlistbox("20000", "€ 20.000"));
        CBarraytipoxx.Add(new IDlistbox("50000", "€ 50.000"));

        CBprezzoA.DataSource = CBarraytipoxx;
        CBprezzoA.DataBind();

    }
    private void CBannoDa_bind()
    {
        CBannoDa.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "Da ..."));
        for (int t=1980; t<2017; t++)
        {
            CBarraytipoxx.Add(new IDlistbox(t.ToString(), t.ToString()));
        }

        CBannoDa.DataSource = CBarraytipoxx;
        CBannoDa.DataBind();

    }
    private void CBannoA_bind()
    {
        CBannoA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        for (int t = 1980; t < 2017; t++)
        {
            CBarraytipoxx.Add(new IDlistbox(t.ToString(), t.ToString()));
        }
        CBannoA.DataSource = CBarraytipoxx;
        CBannoA.DataBind();

    }
    private void CBkmDa_bind()
    {
        CBkmDa.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        CBarraytipoxx.Add(new IDlistbox("5000", "5.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("10000", "10.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("20000", "20.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("50000", "50.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("100000", "100.000 Km"));

        CBkmDa.DataSource = CBarraytipoxx;
        CBkmDa.DataBind();

    }
    private void CBkmA_bind()
    {
        CBkmA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        CBarraytipoxx.Add(new IDlistbox("5000", "5.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("10000", "10.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("20000", "20.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("50000", "50.000 Km"));
        CBarraytipoxx.Add(new IDlistbox("100000", "100.000 Km"));
        CBkmA.DataSource = CBarraytipoxx;
        CBkmA.DataBind();

    }
    private void CBordina_bind()
    {
        CBordina.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        CBarraytipoxx.Add(new IDlistbox("1", "Marca"));
        CBarraytipoxx.Add(new IDlistbox("2", "Prezzo"));
        CBarraytipoxx.Add(new IDlistbox("3", "Anno"));
        CBarraytipoxx.Add(new IDlistbox("4", "Km"));
        CBarraytipoxx.Add(new IDlistbox("5", "Cilintrada"));
        CBarraytipoxx.Add(new IDlistbox("6", "Data immatricolazione"));
        CBordina.DataSource = CBarraytipoxx;
        CBordina.DataBind();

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
}