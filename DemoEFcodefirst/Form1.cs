using DemoEFcodefirst.Data;
using DemoEFcodefirst.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DemoEFcodefirst
{
    public partial class Form1 : Form
    {
        AppDbContext db = new AppDbContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {

            dgvSanPham.DataSource = null;
            //1 lay data
            var list = db.Products.Include(x => x.category).Select(x => new
            {
                x.ID,
                x.Name,
                x.Price,
                x.category.CategoryName
            }).ToList();

            cbbCategory.DataSource = db.Categories.ToList();
            cbbCategory.DisplayMember = "CategoryName";
            cbbCategory.ValueMember = "ID";

            txtID.Text = "";
            txtName.Text = "";
            txtPrice.Text = "";
            cbbCategory.SelectedIndex = -1;
            

            dgvSanPham.DataSource = list;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            Product p = new Product();
            p.Name = txtName.Text;
            p.Price = int.Parse(txtPrice.Text);
            p.CategoryID = int.Parse(cbbCategory.SelectedValue.ToString());

            db.Products.Add(p);
            db.SaveChanges();

            LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Text = "";
            txtName.Text = "";
            txtPrice.Text = "";
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvSanPham.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                txtName.Text = dgvSanPham.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtPrice.Text = dgvSanPham.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                cbbCategory.Text = dgvSanPham.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            var p = db.Products.FirstOrDefault(x => x.ID == id);
            if (p != null)
            {
                p.Name = txtName.Text;
                p.CategoryID = int.Parse(cbbCategory.SelectedValue.ToString());

                db.SaveChanges();

                LoadData();
            }
            else
            {
                MessageBox.Show("Khong tim thay");
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            var p = db.Products.FirstOrDefault(x => x.ID == id);
            if (p != null)
            {
                db.Products.Remove(p);

                db.SaveChanges();
                
                LoadData();
                MessageBox.Show("Da xoa");
            }
            else
            {
                MessageBox.Show("Khong tim thay");
            }
        }
    }
}
