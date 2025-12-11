using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        static List<Driver> drivers = new List<Driver>();
        public Form1()
        {
            InitializeComponent();
            StreamReader sr = null;
            try
            {
                sr = new StreamReader("pilotak.csv");
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string[] sor = sr.ReadLine().Split(';');
                    Driver driver1 = new Driver(sor);
                    drivers.Add(driver1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }


        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"3.feladat: {drivers.Count()}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"\n4.feladat: {drivers.Last().Name}";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"\n5.feladat:";
            foreach (var item in drivers)
            {
                if(item.Birth < DateTime.Parse("1901.01.01"))
                {
                    richTextBox1.Text += $"\n{item.Name} ({item.Birth.ToShortDateString()})";
                }
            }
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Driver driver = drivers[0];
            foreach (var item in drivers)
            {
                if(item.Rajtszam < driver.Rajtszam && driver.Rajtszam != null)
                {
                    driver = item;
                }
            }

            richTextBox1.Text += $"\n6.feladat: {driver.Rajtszam}";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "\n7.feladat:";
            Dictionary<int,int> numbers = new Dictionary<int,int>();
            foreach (var item in drivers)
            {
                if(item.Rajtszam != null)
                {
                    if (numbers.ContainsKey(item.Rajtszam.Value))
                    {
                        numbers[item.Rajtszam.Value]++;
                    }
                    else
                    {
                        numbers.Add(item.Rajtszam.Value, 1);
                    }
                }
            }
            foreach (var item in numbers)
            {
                if(item.Value > 1)
                {
                    richTextBox1.Text += item.Key +", "; 
                }
            }
        }
    }

    class Driver
    {
        private string name;
        private DateTime birth;
        private string nemzet;
        private int? rajtszam;

        public string Name { get { return name; } set { name = value; } }
        public DateTime Birth { get => birth; set { birth = value; } }
        public string Nemzet { get => nemzet; set { nemzet = value; } }
        public int? Rajtszam { get => rajtszam; set { rajtszam = value; } }

        public Driver(string[] data)
        {
            this.Name = data[0];
            this.birth = DateTime.Parse(data[1]);
            this.nemzet = data[2];
            if (data[3] != "")
            {
                this.Rajtszam = int.Parse(data[3]);
            }
            else this.Rajtszam = null;
        }
    }
}
