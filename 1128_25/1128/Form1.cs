using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace _1128
{

    public partial class Form1 : Form
    {
        private static List<Versenyzo> Versenyzok = new List<Versenyzo>();
        private static List<Versenyzo> Dontosok = new List<Versenyzo>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region versenyzok
            StreamReader sr = null;
            string filepath = "rovidprogram.csv";
            try
            {
                sr = new StreamReader(filepath);
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    try
                    {
                        Versenyzok.Add(new Versenyzo(sr.ReadLine().Split(';')));
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message, "Hiba a versenyzo hozzáadásakor");
                    }
                    
                }
                MessageBox.Show($"Sikeres olvasás: {filepath}");
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nincs ilyen: {filepath}");
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                if (sr != null)
                {
                    sr.Close();
                }
            }
            #endregion

            #region donto
            StreamReader sr2 = null;
            string filepath2 = "donto.csv";
            try
            {
                sr2 = new StreamReader(filepath2);
                sr2.ReadLine();
                while (!sr2.EndOfStream)
                {
                    try
                    {
                        Dontosok.Add(new Versenyzo(sr2.ReadLine().Split(';')));
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message, "Hiba a versenyzo hozzáadásakor");
                    }
                    
                }
                MessageBox.Show($"Sikeres olvasás: {filepath2}");
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"Nincs ilyen: {filepath2}");
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                if (sr2 != null)
                {
                    sr2.Close();
                }
            }

            #endregion
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"2.feladat\n\tA rövidprogramban {Versenyzok.Count} indulo volt";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bool vanilyen = false; 
            foreach (var i in Dontosok)
            {
                if(i.Orszag == "HUN")
                {
                    vanilyen = true;
                }
            }
            if (vanilyen)
            {
                richTextBox1.Text += $"\n3.feladat\n\tA dontosok kozott volt magyar indulo";
            }
            else
            {
                richTextBox1.Text += $"\n3.feladat\n\tA dontosok kozott nem volt magyar indulo";
            }
        }

        private double Oszzpontszam()
        {
            return 0d;  
        }


    }

    public class Versenyzo
    {
        #region Mezok
        private string nev;
        private string orszag;
        private double technikai;
        private double komponens;
        private int levonas;
        #endregion
        #region Propertyk
        public string Nev { get { return nev; } set { nev = value; } }
        public string Orszag { get => orszag;  set => orszag = value; } 
        public double Technikai { get => technikai;  set => technikai = value; } 
        public double Komponens { get => komponens; set => komponens = value; }
        public int Levonas { get => levonas; set => levonas = value; }
        #endregion
        #region Konstruktor
        public Versenyzo(string[] adatok) 
        {
            Nev = adatok[0];
            Orszag = adatok[1];
            Technikai = double.Parse(adatok[2].Replace('.',','));
            Komponens = double.Parse(adatok[3].Replace(".",","));
            Levonas = Convert.ToInt32(adatok[4]);
        }
        #endregion
    }
}
