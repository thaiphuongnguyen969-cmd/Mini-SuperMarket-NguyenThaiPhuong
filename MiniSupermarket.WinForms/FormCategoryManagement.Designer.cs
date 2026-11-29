namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblId = new Label();
            lblName = new Label();
            lblKeyword = new Label();
            lblDesc = new Label();
            txtId = new TextBox();
            txtKeyword = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            btnSearch = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 25);
            lblId.Name = "lblId";
            lblId.Size = new Size(75, 20);
            lblId.TabIndex = 0;
            lblId.Text = "Mã nhóm:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 65);
            lblName.Name = "lblName";
            lblName.Size = new Size(114, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Tên nhóm hàng:";
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(473, 27);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(65, 20);
            lblKeyword.TabIndex = 3;
            lblKeyword.Text = "Từ khóa:";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(486, 83);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(48, 20);
            lblDesc.TabIndex = 4;
            lblDesc.Text = "Mô tả";
            // 
            // txtId
            // 
            txtId.Location = new Point(130, 22);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(200, 27);
            txtId.TabIndex = 5;
            txtId.TextChanged += btnDelete_Click;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(544, 22);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(180, 27);
            txtKeyword.TabIndex = 6;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(140, 65);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(200, 27);
            txtCategoryName.TabIndex = 7;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(544, 83);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(180, 27);
            txtDescription.TabIndex = 8;
            txtDescription.TextChanged += txtKeyword_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(380, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 35);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(380, 65);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(380, 110);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 35);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(730, 18);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 35);
            btnLoad.TabIndex = 12;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(730, 79);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 35);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvCategories
            // 
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(20, 170);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.Size = new Size(850, 370);
            dgvCategories.TabIndex = 14;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(882, 553);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtKeyword);
            Controls.Add(txtId);
            Controls.Add(lblDesc);
            Controls.Add(lblKeyword);
            Controls.Add(lblName);
            Controls.Add(lblId);
            Name = "FormCategoryManagement";
            Text = "Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private Label lblName;
        private Label lblKeyword;
        private Label lblDesc;
        private TextBox txtId;
        private TextBox txtKeyword;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private Button btnSearch;
        private DataGridView dgvCategories;
    }
}