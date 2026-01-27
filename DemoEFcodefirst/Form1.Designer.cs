namespace DemoEFcodefirst
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvSanPham = new DataGridView();
            txtID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtPrice = new TextBox();
            label3 = new Label();
            txtName = new TextBox();
            label4 = new Label();
            cbbCategory = new ComboBox();
            btnClear = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDel = new Button();
            txtMin = new TextBox();
            txtMax = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cbbBoLocCategory = new ComboBox();
            label8 = new Label();
            btnLoc = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // dgvSanPham
            // 
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Dock = DockStyle.Bottom;
            dgvSanPham.Location = new Point(0, 343);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.Size = new Size(928, 358);
            dgvSanPham.TabIndex = 0;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            // 
            // txtID
            // 
            txtID.Location = new Point(139, 32);
            txtID.Name = "txtID";
            txtID.Size = new Size(121, 23);
            txtID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 34);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 2;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 99);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 4;
            label2.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(139, 97);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(121, 23);
            txtPrice.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(316, 36);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 6;
            label3.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(407, 34);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 23);
            txtName.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(316, 101);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 8;
            label4.Text = "Category";
            // 
            // cbbCategory
            // 
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Location = new Point(407, 97);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(121, 23);
            cbbCategory.TabIndex = 9;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(713, 91);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(601, 36);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(713, 34);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(601, 95);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(75, 23);
            btnDel.TabIndex = 13;
            btnDel.Text = "Delete";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(93, 237);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(121, 23);
            txtMin.TabIndex = 14;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(316, 237);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(121, 23);
            txtMax.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 202);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 16;
            label5.Text = "Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 240);
            label6.Name = "label6";
            label6.Size = new Size(28, 15);
            label6.TabIndex = 17;
            label6.Text = "Min";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(259, 240);
            label7.Name = "label7";
            label7.Size = new Size(29, 15);
            label7.TabIndex = 18;
            label7.Text = "Max";
            // 
            // cbbBoLocCategory
            // 
            cbbBoLocCategory.FormattingEnabled = true;
            cbbBoLocCategory.Location = new Point(93, 286);
            cbbBoLocCategory.Name = "cbbBoLocCategory";
            cbbBoLocCategory.Size = new Size(121, 23);
            cbbBoLocCategory.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(2, 290);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 19;
            label8.Text = "Category";
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(316, 290);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(75, 23);
            btnLoc.TabIndex = 21;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 701);
            Controls.Add(btnLoc);
            Controls.Add(cbbBoLocCategory);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtMax);
            Controls.Add(txtMin);
            Controls.Add(btnDel);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Controls.Add(cbbCategory);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(txtPrice);
            Controls.Add(label1);
            Controls.Add(txtID);
            Controls.Add(dgvSanPham);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSanPham;
        private TextBox txtID;
        private Label label1;
        private Label label2;
        private TextBox txtPrice;
        private Label label3;
        private TextBox txtName;
        private Label label4;
        private ComboBox cbbCategory;
        private Button btnClear;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDel;
        private TextBox txtMin;
        private TextBox txtMax;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cbbBoLocCategory;
        private Label label8;
        private Button btnLoc;
    }
}
