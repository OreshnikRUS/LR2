using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR2.UserElement
{
    public partial class UserTile : UserControl
    {
        private Product _product;
        private Model1 model = new Model1();

        public void Fill(Product product)
        {
            _product = product;
            labelName.Text = _product.Title;
            labelCost.Text = $"Стоимость: {_product.Cost} руб.";
            try
            {
                pictureBox1.Image = Image.FromFile(_product.MainImagePath);
            }
            catch
            {
                pictureBox1.Image = LR2.Properties.Resources.beauty_logo;
            }
            BackColor = _product.IsActive ? Color.White : Color.LightGray;
        }

        public UserTile(Product product)
        {
            InitializeComponent();
            Fill(product);
        }

