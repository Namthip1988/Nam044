using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StoreApp
{
    public class Form1 : Form
    {
        private List<Product> products;
        
        // UI Controls
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPrice;
        private TextBox txtStock;
        private Button btnAdd;
        private DataGridView dgvProducts;

        public Form1()
        {
            products = new List<Product>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Product Management System";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            Label lblId = new Label() { Text = "รหัสสินค้า (ID):", Location = new Point(20, 20), AutoSize = true };
            Label lblName = new Label() { Text = "ชื่อสินค้า (Name):", Location = new Point(20, 60), AutoSize = true };
            Label lblPrice = new Label() { Text = "ราคา (Price):", Location = new Point(20, 100), AutoSize = true };
            Label lblStock = new Label() { Text = "จำนวน (Stock):", Location = new Point(20, 140), AutoSize = true };

            // TextBoxes
            txtId = new TextBox() { Location = new Point(140, 20), Width = 150 };
            txtName = new TextBox() { Location = new Point(140, 60), Width = 150 };
            txtPrice = new TextBox() { Location = new Point(140, 100), Width = 150 };
            txtStock = new TextBox() { Location = new Point(140, 140), Width = 150 };

            // Add Button
            btnAdd = new Button() { Text = "เพิ่มสินค้า (Add)", Location = new Point(140, 180), Width = 150, Height = 30 };
            btnAdd.Click += BtnAdd_Click;

            // DataGridView
            dgvProducts = new DataGridView();
            dgvProducts.Location = new Point(20, 230);
            dgvProducts.Size = new Size(540, 150);
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Add Controls to Form
            this.Controls.Add(lblId);
            this.Controls.Add(lblName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(lblStock);
            this.Controls.Add(txtId);
            this.Controls.Add(txtName);
            this.Controls.Add(txtPrice);
            this.Controls.Add(txtStock);
            this.Controls.Add(btnAdd);
            this.Controls.Add(dgvProducts);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string id = txtId.Text;
                string name = txtName.Text;
                
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("กรุณากรอกรหัสสินค้าและชื่อสินค้า", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("กรุณากรอกราคาสินค้าเป็นตัวเลข", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int stock;
                if (!int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("กรุณากรอกจำนวนสินค้าเป็นตัวเลขจำนวนเต็ม", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // สร้าง Object จากคลาส Product
                Product newProduct = new Product(id, name, price, stock);
                
                // เก็บไว้ใน List<Product>
                products.Add(newProduct);

                // เคลียร์หน้าจอ
                txtId.Clear();
                txtName.Clear();
                txtPrice.Clear();
                txtStock.Clear();
                txtId.Focus();

                // แสดงผลใน DataGridView
                RefreshDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDataGridView()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;
        }
    }
}
