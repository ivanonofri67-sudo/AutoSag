using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

public partial class _Default : System.Web.UI.Page
{
    public SqlConnection conn;
    protected void Page_Load(object sender, EventArgs e)
    {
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
    }
    private void CBstatoveicolo_bind()
    {
        CBstatoveicolo.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBstatoveicolo.DataSource = CBarraytipoxx;
        CBstatoveicolo.DataBind();

    }
    private void CBmarca_bind()
    {
        CBmarca.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBmarca.DataSource = CBarraytipoxx;
        CBmarca.DataBind();

    }
    private void CBmodello_bind()
    {
        CBmodello.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "Seleziona ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBmodello.DataSource = CBarraytipoxx;
        CBmodello.DataBind();

    }
    private void CBprezzoDa_bind()
    {
        CBprezzoDa.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "DA ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBprezzoDa.DataSource = CBarraytipoxx;
        CBprezzoDa.DataBind();

    }
    private void CBprezzoA_bind()
    {
        CBprezzoA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBprezzoA.DataSource = CBarraytipoxx;
        CBprezzoA.DataBind();

    }
    private void CBannoDa_bind()
    {
        CBannoDa.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBannoDa.DataSource = CBarraytipoxx;
        CBannoDa.DataBind();

    }
    private void CBannoA_bind()
    {
        CBannoA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBannoA.DataSource = CBarraytipoxx;
        CBannoA.DataBind();

    }
    private void CBkmDa_bind()
    {
        CBkmDa.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
        CBkmDa.DataSource = CBarraytipoxx;
        CBkmDa.DataBind();

    }
    private void CBkmA_bind()
    {
        CBkmA.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        //SqlCommand cmd = new SqlCommand("SELECT  IdFatGenere, Genere FROM " + SkinTB + "FatGenere WHERE(((IDAz) =" + IDAz + "))", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        CBarraytipoxx.Add(new IDlistbox("0", "A ..."));
        //while (drd.Read())
        //{
        //    CBcondotipoxx.Add(new IDlistbox(drd["IdFatGenere"].ToString(), drd["Genere"].ToString().Trim()));
        //}
        //conn.Close();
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