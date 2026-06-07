using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pezz_projekt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            //https://www.hr-plates.com/hr/
            //mijesto ".\\"     =>    pezz_projekt\bin\Debug\
            //ZG-8884-P
            //ZG-248-AB

            //test



            //test
            DateTime sad = DateTime.Now;
            string RegTab = tbRegTab.Text.Trim(' ').ToUpper();
            string Zona = cbZona.Text;
            string Sati = tbSati.Text.Trim(' ');
            string format = ""; //format tablice G-grad, c-crta, 1-broj, A-slovo
            bool reg = false, zon = false, tribr = false, frm = false, netraje = false;
            float fincijena=0;
            List<string> zapis = new List<string>();
            List<string> zone = new List<string>();
            if (Zona == "")
            {
                lblStatus.Text = "Nije odabrana zona.";
                lblUspijeh.Text = "Nije uneseno.";
            }
            else
            {
                zon = true;
            }
            foreach (char c in RegTab)
            {
                if (char.IsLetter(c))
                {
                    format += "A";
                }
                if (char.IsDigit(c))
                {
                    format += "1";
                }
                if (c == '-')
                {
                    format += "c";
                }
            }
            List<string> Formati = new List<string>();
            StreamReader srf = new StreamReader(".\\podaci\\kontrola\\Formati.txt");
            while (!srf.EndOfStream)
            {
                Formati.Add(srf.ReadLine());
            }
            if (Formati.Contains(format))
            {
                frm = true;
            }
            srf.Close();
            if (frm)
            {
                if (format != "111c111")
                {
                    //Provjera oznake
                    List<string> Gradovi = new List<string>();
                    StreamReader srg = new StreamReader(".\\podaci\\kontrola\\Gradovi.txt");
                    while (!srg.EndOfStream)
                    {
                        Gradovi.Add(srg.ReadLine());
                    }
                    string grad = string.Concat((char)RegTab[0], (char)RegTab[1], (char)RegTab[2]);
                    if (Gradovi.Contains(grad))
                    {
                        reg = true;
                    }
                    srg.Close();
                }
                else
                {
                    reg = true;
                }
            }
            if (!reg)
            {
                lblStatus.Text = "Format tablice nije točan";
                lblUspijeh.Text = "Nije uneseno.";
            }
            else
            {
                try
                {
                    int parkingsati = int.Parse(Sati);
                    netraje = true;
                }
                catch
                {
                    //tusamstao
                    lblStatus.Text = "Neispravan unos sati";
                    lblUspijeh.Text = "Nije uneseno.";
                    
                }
            }
            if (reg && netraje)
            {
                StreamReader tablice = new StreamReader(".\\podaci\\zapisi.txt");
                while (!tablice.EndOfStream)
                {
                    zapis.Add(tablice.ReadLine());
                }
                tablice.Close();
                foreach (string zp in zapis)
                {
                    string[] str = zp.Split(';');
                    if (str[0] == RegTab && str[2]==Zona)
                    {
                        if (sad < DateTime.Parse(str[1]))
                        {
                            lblStatus.Text = "Za ove registracijske tablice već traje parking.";
                            lblUspijeh.Text = "";
                            netraje = false;
                        }
                        else
                        {
                            netraje = true;
                        }
                    }
                }
            }
            if (reg && netraje)
            {
                DateTime kraj = sad.AddHours(int.Parse(Sati));
                zapis.Add(RegTab+';'+kraj+';'+Zona);
                File.Delete(".\\podaci\\staro\\zapisistari.txt");
                File.Move(".\\podaci\\zapisi.txt", ".\\podaci\\staro\\zapisistari.txt");
                StreamWriter sw = new StreamWriter(".\\podaci\\zapisi.txt");
                foreach (string s in zapis)
                {
                    sw.WriteLine(s);
                }
                sw.Close();
                StreamReader cijene = new StreamReader(".\\podaci\\kontrola\\Zone.txt");
                while (!cijene.EndOfStream)
                {
                    zone.Add(cijene.ReadLine());
                }
                foreach(string c in zone)
                {
                    string[] cc = c.Split(';');
                    if (Zona == cc[0])
                    {
                        fincijena = int.Parse(Sati) * float.Parse(cc[1]);
                    }
                }
                lblStatus.Text = "Kupljen parking.";
                lblUspijeh.Text = $"Cijena: {fincijena:F2}€";
                tbRegTab.Text="";
                cbZona.Text="";
                tbSati.Text="";
                cijene.Close();
            }
        }
    }
}
