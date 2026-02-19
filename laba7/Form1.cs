using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using laba7.DBCon;
using laba7.BuilderBurger;

namespace laba7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            BurgerBuilder burgerBuilder = new BurgerBuilder();
            BurgerDirector burgerDirector = new BurgerDirector(burgerBuilder);
            if (ComboBoxBurger.SelectedItem.ToString() == "БУРГЕР СТАНДАРТ")
                burgerDirector.BuildDefault();
            else
                burgerDirector.BuildWithBacone();
            try
            {
                model.Burgers.Add(burgerBuilder.GetBurgers());
                model.SaveChanges();

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            LoadData();
        }
        private void LoadData()
        {
            ComboBoxBurger.SelectedIndex = 0;
            dataGridView1.DataSource = model.Burgers.ToList();
        }

        private void ComboBoxBurger_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
