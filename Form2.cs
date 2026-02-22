using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projest2
{
    public partial class Form1 : Form
    {

        private decimal pricePerItemMargarita = 179;
        private decimal pricePerItemFourCheese = 366;
        private decimal pricePerItemPapperoni = 319;
        private decimal pricePerItemAmericana = 209;
        private decimal pricePerItemTea = 30;
        private decimal pricePerItemCoffe = 45;
        private decimal pricePerItemCola = 60;
        private decimal pricePerItemSprite = 64;
        private decimal pricePerItemEnergetic = 150;
        public Form1()
        {

            InitializeComponent();
            pictureBox1.Image = Image.FromFile(@"D:\фотографії\marg.jpg");
            pictureBox3.Image = Image.FromFile(@"D:\фотографії\chees.jpg");
            pictureBox2.Image = Image.FromFile(@"D:\фотографії\papperoni.jpg");
            pictureBox4.Image = Image.FromFile(@"D:\фотографії\амерік.jpg");

            this.AcceptButton = btnAccept;
            this.CancelButton = btnClose;

            UpdateTotal();

        }

        private void UpdateTotal()
        {
            decimal quantityMargarita = nudMargarita.Value;
            decimal totalMargarita = quantityMargarita * pricePerItemMargarita;

            decimal quantityFourCheese = nudFourCheese.Value;
            decimal totalFourCheese = quantityFourCheese * pricePerItemFourCheese;

            decimal quantityPapperoni = nudPapperoni.Value;
            decimal totalPapperoni = quantityPapperoni * pricePerItemPapperoni;

            decimal quantityAmericana = nudAmericana.Value;
            decimal totalAmericana = quantityAmericana * pricePerItemAmericana;

            decimal quantityTea = nudTea.Value;
            decimal totalTea = quantityTea * pricePerItemTea;

            decimal quantityCoffe = nudCoffe.Value;
            decimal totalCoffe = quantityCoffe * pricePerItemCoffe;

            decimal quantityCola = nudCola.Value;
            decimal totalCola = quantityCola * pricePerItemCola;

            decimal quantitySprite = nudSprite.Value;
            decimal totalSprite = quantitySprite * pricePerItemSprite;

            decimal quantityEnergetic = nudEnergetic.Value;
            decimal totalEnergetic = quantityEnergetic * pricePerItemEnergetic;

            textBox1.Text = totalMargarita.ToString("0.00") + " грн.";
            textBox2.Text = totalFourCheese.ToString("0.00") + " грн.";
            textBox3.Text = totalPapperoni.ToString("0.00") + " грн.";
            textBox4.Text = totalAmericana.ToString("0.00") + " грн.";
            textBox5.Text = totalTea.ToString("0.00") + " грн.";
            textBox6.Text = totalCoffe.ToString("0.00") + " грн.";
            textBox7.Text = totalCola.ToString("0.00") + " грн.";
            textBox8.Text = totalSprite.ToString("0.00") + " грн.";
            textBox9.Text = totalEnergetic.ToString("0.00") + " грн.";

            decimal total = totalAmericana + totalMargarita + totalFourCheese + totalPapperoni + 
                totalCoffe + totalTea + totalCola + totalSprite + totalEnergetic;
            textBox10.Text = total.ToString("0.00") + " грн.";

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            nudMargarita.Value = 0;
            nudFourCheese.Value = 0;
            nudPapperoni.Value = 0;
            nudAmericana.Value = 0;
            nudTea.Value = 0;
            nudCoffe.Value = 0;
            nudCola.Value = 0;
            nudSprite.Value = 0;
            nudEnergetic.Value = 0;
        }

        private void nudMargarita_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudFourCheese_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudPapperoni_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudAmericana_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudTea_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudCoffe_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudCola_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudSprite_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void nudEnergetic_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        public double Cost { get; set; }
        private void btnAccept_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Загальна ціна для оплати: " + textBox10.Text);
        }
    }
}
