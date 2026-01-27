using DemoEFcodefirst.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoEFcodefirst.Model;

namespace DemoEFcodefirst
{
    public partial class Form2 : Form
    {
        private AppDbContext db = new AppDbContext();
        public Form2()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            //Đọc dữ liệu ra từ db
            var list = db.Categories.Select(x => new
            {
                x.ID,
                x.CategoryName
            }).ToList();


            //Gán dữ liệu vừa đọc cho DataSource của dgv
            dgvCategory.DataSource = list;

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Tạo đối tượng
            Category c = new Category();
            c.CategoryName = txtCategoryName.Text;

            //2. Lưu vào db
            db.Categories.Add(c);
            db.SaveChanges();

            //3.Load lại dữ liệu

            LoadData();
        }

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvCategory.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                txtCategoryName.Text = dgvCategory.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //1. Tìm đối tượng trong db
            int id = int.Parse(txtID.Text);
            var c = db.Categories.FirstOrDefault(x => x.ID == id);
            if (c == null)
            {//neu ko thay thi bao
                MessageBox.Show("Khong tim thay danh muc can sua");
            }
            else
            {// neu thay thi sua va lu
                c.CategoryName = txtCategoryName.Text;
                db.SaveChanges();

            }

            //Load lai trang
            LoadData();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //1. Tìm đối tượng trong db
            int id = int.Parse(txtID.Text);
            var c = db.Categories.FirstOrDefault(x => x.ID == id);
            if (c == null)
            {//neu ko thay thi bao
                MessageBox.Show("Khong tim thay danh muc can xoa");
            }
            else
            {// neu thay thi xoa va luu
                db.Categories.Remove(c);
                db.SaveChanges();

            }

            //Load lai trang
            LoadData();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            // đọc dữ liệu cần tìm
            var findStr = txtTimKiem.Text;

            // truy van theo dieu kien
            var list = db.Categories.Where(x=>x.CategoryName.Contains(findStr))
                .Select(x => new
            {
                x.ID,
                x.CategoryName
            }).ToList();

            //Gán dữ liệu vừa đọc cho DataSource của dgv
            dgvCategory.DataSource = list;

        }
    }
}
