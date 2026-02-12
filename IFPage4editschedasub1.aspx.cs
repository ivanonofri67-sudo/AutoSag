using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;


public partial class IFPage4editschedasub1 : System.Web.UI.Page
{
    public SqlConnection conn;
    public int vCBstatoveicolo;
    public int vCBmarca;
    public int vCBmodello;
    protected void Page_Load(object sender, EventArgs e)
    {
        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);


        vCBmarca = Convert.ToInt32(Request.QueryString["CBmarca"]);
        vCBmodello = Convert.ToInt32(Request.QueryString["CBmodello"]);

        CBmodello_bind();
        //if (vCBmarca > 0) { CBmodello_bind(); }
    }

    private void CBmodello_bind()
    {
        CBmodello.DataSource = null;

        ArrayList CBarraytipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT  IDmodello, modello FROM Autmodello WHERE (IDmarca = " + vCBmarca + ")", conn);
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
        CBmodello.SelectedValue = vCBmodello.ToString();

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