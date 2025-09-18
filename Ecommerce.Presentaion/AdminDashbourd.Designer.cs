namespace Ecommerce.Presentaion
{
    partial class AdminDashbourd
    {
      
        private System.ComponentModel.IContainer components = null;

        
       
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            orderManagementBtn = new Button();
            categoryManagementBtn = new Button();
            productManagementBtn = new Button();
            titleLabel = new Label();
            contentPanel = new Panel();
            orderPanel = new Panel();
            updateOrderStatusButton = new Button();
            ordersGridView = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            orderTitleLabel = new Label();
            categoryPanel = new Panel();
            categoryFormPanel = new Panel();
            removeCategoryButton = new Button();
            saveCategoryButton = new Button();
            resetCategoryButton = new Button();
            addCategoryButton = new Button();
            categoryDescriptionTextBox = new TextBox();
            categoryNameTextBox = new TextBox();
            categoryFormTitle = new Label();
            categoriesGridView = new DataGridView();
            CategoryId = new DataGridViewTextBoxColumn();
            CategoryName = new DataGridViewTextBoxColumn();
            CategoryDescription = new DataGridViewTextBoxColumn();
            categoryTitleLabel = new Label();
            productPanel = new Panel();
            productFormPanel = new Panel();
            removeProductButton = new Button();
            saveProductButton = new Button();
            resetProductButton = new Button();
            addProductButton = new Button();
            productCategoryComboBox = new ComboBox();
            productStockTextBox = new TextBox();
            productDescriptionTextBox = new TextBox();
            productImageTextBox = new TextBox();
            productPriceTextBox = new TextBox();
            productNameTextBox = new TextBox();
            productFormTitle = new Label();
            productsGridView = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductPrice = new DataGridViewTextBoxColumn();
            ProductImage = new DataGridViewTextBoxColumn();
            ProductDescription = new DataGridViewTextBoxColumn();
            ProductStock = new DataGridViewTextBoxColumn();
            ProductCategoryId = new DataGridViewTextBoxColumn();
            productTitleLabel = new Label();
            button1 = new Button();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            orderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordersGridView).BeginInit();
            categoryPanel.SuspendLayout();
            categoryFormPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesGridView).BeginInit();
            productPanel.SuspendLayout();
            productFormPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productsGridView).BeginInit();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(52, 58, 64);
            sidebarPanel.Controls.Add(button1);
            sidebarPanel.Controls.Add(orderManagementBtn);
            sidebarPanel.Controls.Add(categoryManagementBtn);
            sidebarPanel.Controls.Add(productManagementBtn);
            sidebarPanel.Controls.Add(titleLabel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Margin = new Padding(3, 4, 3, 4);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Padding = new Padding(11, 13, 11, 13);
            sidebarPanel.Size = new Size(286, 1055);
            sidebarPanel.TabIndex = 0;
            sidebarPanel.Paint += sidebarPanel_Paint;
            // 
            // orderManagementBtn
            // 
            orderManagementBtn.BackColor = Color.FromArgb(73, 80, 87);
            orderManagementBtn.Cursor = Cursors.Hand;
            orderManagementBtn.FlatAppearance.BorderSize = 0;
            orderManagementBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 58, 64);
            orderManagementBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(108, 117, 125);
            orderManagementBtn.FlatStyle = FlatStyle.Flat;
            orderManagementBtn.Font = new Font("Segoe UI", 10F);
            orderManagementBtn.ForeColor = Color.White;
            orderManagementBtn.Location = new Point(17, 267);
            orderManagementBtn.Margin = new Padding(3, 4, 3, 4);
            orderManagementBtn.Name = "orderManagementBtn";
            orderManagementBtn.Padding = new Padding(17, 0, 0, 0);
            orderManagementBtn.Size = new Size(251, 60);
            orderManagementBtn.TabIndex = 3;
            orderManagementBtn.Text = "📋 Order Management";
            orderManagementBtn.TextAlign = ContentAlignment.MiddleLeft;
            orderManagementBtn.UseVisualStyleBackColor = false;
            orderManagementBtn.Click += orderManagementBtn_Click;
            // 
            // categoryManagementBtn
            // 
            categoryManagementBtn.BackColor = Color.FromArgb(73, 80, 87);
            categoryManagementBtn.Cursor = Cursors.Hand;
            categoryManagementBtn.FlatAppearance.BorderSize = 0;
            categoryManagementBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 58, 64);
            categoryManagementBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(108, 117, 125);
            categoryManagementBtn.FlatStyle = FlatStyle.Flat;
            categoryManagementBtn.Font = new Font("Segoe UI", 10F);
            categoryManagementBtn.ForeColor = Color.White;
            categoryManagementBtn.Location = new Point(17, 187);
            categoryManagementBtn.Margin = new Padding(3, 4, 3, 4);
            categoryManagementBtn.Name = "categoryManagementBtn";
            categoryManagementBtn.Padding = new Padding(17, 0, 0, 0);
            categoryManagementBtn.Size = new Size(251, 60);
            categoryManagementBtn.TabIndex = 2;
            categoryManagementBtn.Text = "📂 Category Management";
            categoryManagementBtn.TextAlign = ContentAlignment.MiddleLeft;
            categoryManagementBtn.UseVisualStyleBackColor = false;
            categoryManagementBtn.Click += categoryManagementBtn_Click;
            // 
            // productManagementBtn
            // 
            productManagementBtn.BackColor = Color.FromArgb(40, 167, 69);
            productManagementBtn.Cursor = Cursors.Hand;
            productManagementBtn.FlatAppearance.BorderSize = 0;
            productManagementBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 58, 64);
            productManagementBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(108, 117, 125);
            productManagementBtn.FlatStyle = FlatStyle.Flat;
            productManagementBtn.Font = new Font("Segoe UI", 10F);
            productManagementBtn.ForeColor = Color.White;
            productManagementBtn.Location = new Point(17, 107);
            productManagementBtn.Margin = new Padding(3, 4, 3, 4);
            productManagementBtn.Name = "productManagementBtn";
            productManagementBtn.Padding = new Padding(17, 0, 0, 0);
            productManagementBtn.Size = new Size(251, 60);
            productManagementBtn.TabIndex = 1;
            productManagementBtn.Text = "📦 Product Management";
            productManagementBtn.TextAlign = ContentAlignment.MiddleLeft;
            productManagementBtn.UseVisualStyleBackColor = false;
            productManagementBtn.Click += productManagementBtn_Click;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(23, 40);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(150, 28);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "ADMIN PANEL";
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(248, 249, 250);
            contentPanel.Controls.Add(orderPanel);
            contentPanel.Controls.Add(categoryPanel);
            contentPanel.Controls.Add(productPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(286, 0);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(23, 27, 23, 27);
            contentPanel.Size = new Size(1085, 1055);
            contentPanel.TabIndex = 1;
            // 
            // orderPanel
            // 
            orderPanel.Controls.Add(updateOrderStatusButton);
            orderPanel.Controls.Add(ordersGridView);
            orderPanel.Controls.Add(orderTitleLabel);
            orderPanel.Dock = DockStyle.Fill;
            orderPanel.Location = new Point(23, 27);
            orderPanel.Margin = new Padding(3, 4, 3, 4);
            orderPanel.Name = "orderPanel";
            orderPanel.Size = new Size(1039, 1001);
            orderPanel.TabIndex = 2;
            orderPanel.Visible = false;
            // 
            // updateOrderStatusButton
            // 
            updateOrderStatusButton.BackColor = Color.FromArgb(255, 193, 7);
            updateOrderStatusButton.Cursor = Cursors.Hand;
            updateOrderStatusButton.FlatAppearance.BorderSize = 0;
            updateOrderStatusButton.FlatStyle = FlatStyle.Flat;
            updateOrderStatusButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            updateOrderStatusButton.ForeColor = Color.White;
            updateOrderStatusButton.Location = new Point(23, 650);
            updateOrderStatusButton.Margin = new Padding(3, 4, 3, 4);
            updateOrderStatusButton.Name = "updateOrderStatusButton";
            updateOrderStatusButton.Size = new Size(150, 47);
            updateOrderStatusButton.TabIndex = 2;
            updateOrderStatusButton.Text = "Update Status";
            updateOrderStatusButton.UseVisualStyleBackColor = false;
            updateOrderStatusButton.Click += updateOrderStatusButton_Click;
            // 
            // ordersGridView
            // 
            ordersGridView.AllowUserToAddRows = false;
            ordersGridView.AllowUserToDeleteRows = false;
            ordersGridView.BackgroundColor = Color.White;
            ordersGridView.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            ordersGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            ordersGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordersGridView.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(40, 167, 69);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            ordersGridView.DefaultCellStyle = dataGridViewCellStyle8;
            ordersGridView.GridColor = Color.FromArgb(222, 226, 230);
            ordersGridView.Location = new Point(23, 93);
            ordersGridView.Margin = new Padding(3, 4, 3, 4);
            ordersGridView.Name = "ordersGridView";
            ordersGridView.ReadOnly = true;
            ordersGridView.RowHeadersVisible = false;
            ordersGridView.RowHeadersWidth = 51;
            ordersGridView.RowTemplate.Height = 25;
            ordersGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersGridView.Size = new Size(994, 533);
            ordersGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Order ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Order Date";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Customer Name";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 200;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Total Amount";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 150;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Status";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 120;
            // 
            // orderTitleLabel
            // 
            orderTitleLabel.AutoSize = true;
            orderTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            orderTitleLabel.ForeColor = Color.FromArgb(52, 58, 64);
            orderTitleLabel.Location = new Point(23, 27);
            orderTitleLabel.Name = "orderTitleLabel";
            orderTitleLabel.Size = new Size(295, 41);
            orderTitleLabel.TabIndex = 0;
            orderTitleLabel.Text = "Order Management";
            // 
            // categoryPanel
            // 
            categoryPanel.Controls.Add(categoryFormPanel);
            categoryPanel.Controls.Add(categoriesGridView);
            categoryPanel.Controls.Add(categoryTitleLabel);
            categoryPanel.Dock = DockStyle.Fill;
            categoryPanel.Location = new Point(23, 27);
            categoryPanel.Margin = new Padding(3, 4, 3, 4);
            categoryPanel.Name = "categoryPanel";
            categoryPanel.Size = new Size(1039, 1001);
            categoryPanel.TabIndex = 1;
            categoryPanel.Visible = false;
            // 
            // categoryFormPanel
            // 
            categoryFormPanel.BackColor = Color.White;
            categoryFormPanel.Controls.Add(removeCategoryButton);
            categoryFormPanel.Controls.Add(saveCategoryButton);
            categoryFormPanel.Controls.Add(resetCategoryButton);
            categoryFormPanel.Controls.Add(addCategoryButton);
            categoryFormPanel.Controls.Add(categoryDescriptionTextBox);
            categoryFormPanel.Controls.Add(categoryNameTextBox);
            categoryFormPanel.Controls.Add(categoryFormTitle);
            categoryFormPanel.Location = new Point(23, 520);
            categoryFormPanel.Margin = new Padding(3, 4, 3, 4);
            categoryFormPanel.Name = "categoryFormPanel";
            categoryFormPanel.Padding = new Padding(23, 27, 23, 27);
            categoryFormPanel.Size = new Size(994, 200);
            categoryFormPanel.TabIndex = 2;
            // 
            // removeCategoryButton
            // 
            removeCategoryButton.BackColor = Color.FromArgb(220, 53, 69);
            removeCategoryButton.Cursor = Cursors.Hand;
            removeCategoryButton.FlatAppearance.BorderSize = 0;
            removeCategoryButton.FlatStyle = FlatStyle.Flat;
            removeCategoryButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            removeCategoryButton.ForeColor = Color.White;
            removeCategoryButton.Location = new Point(275, 133);
            removeCategoryButton.Margin = new Padding(3, 4, 3, 4);
            removeCategoryButton.Name = "removeCategoryButton";
            removeCategoryButton.Size = new Size(126, 47);
            removeCategoryButton.TabIndex = 6;
            removeCategoryButton.Text = "Remove";
            removeCategoryButton.UseVisualStyleBackColor = false;
            removeCategoryButton.Click += removeCategoryButton_Click;
            // 
            // saveCategoryButton
            // 
            saveCategoryButton.BackColor = Color.FromArgb(23, 162, 184);
            saveCategoryButton.Cursor = Cursors.Hand;
            saveCategoryButton.FlatAppearance.BorderSize = 0;
            saveCategoryButton.FlatStyle = FlatStyle.Flat;
            saveCategoryButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveCategoryButton.ForeColor = Color.White;
            saveCategoryButton.Location = new Point(412, 133);
            saveCategoryButton.Margin = new Padding(3, 4, 3, 4);
            saveCategoryButton.Name = "saveCategoryButton";
            saveCategoryButton.Size = new Size(126, 47);
            saveCategoryButton.TabIndex = 5;
            saveCategoryButton.Text = "Save";
            saveCategoryButton.UseVisualStyleBackColor = false;
            saveCategoryButton.Click += saveCategoryButton_Click;
            // 
            // resetCategoryButton
            // 
            resetCategoryButton.BackColor = Color.FromArgb(108, 117, 125);
            resetCategoryButton.Cursor = Cursors.Hand;
            resetCategoryButton.FlatAppearance.BorderSize = 0;
            resetCategoryButton.FlatStyle = FlatStyle.Flat;
            resetCategoryButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetCategoryButton.ForeColor = Color.White;
            resetCategoryButton.Location = new Point(138, 133);
            resetCategoryButton.Margin = new Padding(3, 4, 3, 4);
            resetCategoryButton.Name = "resetCategoryButton";
            resetCategoryButton.Size = new Size(126, 47);
            resetCategoryButton.TabIndex = 4;
            resetCategoryButton.Text = "Reset";
            resetCategoryButton.UseVisualStyleBackColor = false;
            resetCategoryButton.Click += resetCategoryButton_Click;
            // 
            // addCategoryButton
            // 
            addCategoryButton.BackColor = Color.FromArgb(40, 167, 69);
            addCategoryButton.Cursor = Cursors.Hand;
            addCategoryButton.FlatAppearance.BorderSize = 0;
            addCategoryButton.FlatStyle = FlatStyle.Flat;
            addCategoryButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addCategoryButton.ForeColor = Color.White;
            addCategoryButton.Location = new Point(23, 133);
            addCategoryButton.Margin = new Padding(3, 4, 3, 4);
            addCategoryButton.Name = "addCategoryButton";
            addCategoryButton.Size = new Size(106, 47);
            addCategoryButton.TabIndex = 3;
            addCategoryButton.Text = "Add";
            addCategoryButton.UseVisualStyleBackColor = false;
            addCategoryButton.Click += addCategoryButton_Click;
            // 
            // categoryDescriptionTextBox
            // 
            categoryDescriptionTextBox.BorderStyle = BorderStyle.FixedSingle;
            categoryDescriptionTextBox.Font = new Font("Segoe UI", 10F);
            categoryDescriptionTextBox.ForeColor = Color.Gray;
            categoryDescriptionTextBox.Location = new Point(412, 67);
            categoryDescriptionTextBox.Margin = new Padding(3, 4, 3, 4);
            categoryDescriptionTextBox.Multiline = true;
            categoryDescriptionTextBox.Name = "categoryDescriptionTextBox";
            categoryDescriptionTextBox.Size = new Size(343, 30);
            categoryDescriptionTextBox.TabIndex = 2;
            categoryDescriptionTextBox.Text = "Category Description";
            categoryDescriptionTextBox.Enter += categoryDescriptionTextBox_Enter;
            categoryDescriptionTextBox.Leave += categoryDescriptionTextBox_Leave;
            // 
            // categoryNameTextBox
            // 
            categoryNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            categoryNameTextBox.Font = new Font("Segoe UI", 10F);
            categoryNameTextBox.ForeColor = Color.Gray;
            categoryNameTextBox.Location = new Point(23, 67);
            categoryNameTextBox.Margin = new Padding(3, 4, 3, 4);
            categoryNameTextBox.Name = "categoryNameTextBox";
            categoryNameTextBox.Size = new Size(343, 30);
            categoryNameTextBox.TabIndex = 1;
            categoryNameTextBox.Text = "Category Name";
            categoryNameTextBox.Enter += categoryNameTextBox_Enter;
            categoryNameTextBox.Leave += categoryNameTextBox_Leave;
            // 
            // categoryFormTitle
            // 
            categoryFormTitle.AutoSize = true;
            categoryFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            categoryFormTitle.ForeColor = Color.FromArgb(52, 58, 64);
            categoryFormTitle.Location = new Point(23, 20);
            categoryFormTitle.Name = "categoryFormTitle";
            categoryFormTitle.Size = new Size(142, 28);
            categoryFormTitle.TabIndex = 0;
            categoryFormTitle.Text = "Add Category";
            // 
            // categoriesGridView
            // 
            categoriesGridView.AllowUserToAddRows = false;
            categoriesGridView.AllowUserToDeleteRows = false;
            categoriesGridView.BackgroundColor = Color.White;
            categoriesGridView.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            categoriesGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            categoriesGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            categoriesGridView.Columns.AddRange(new DataGridViewColumn[] { CategoryId, CategoryName, CategoryDescription });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(40, 167, 69);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            categoriesGridView.DefaultCellStyle = dataGridViewCellStyle10;
            categoriesGridView.GridColor = Color.FromArgb(222, 226, 230);
            categoriesGridView.Location = new Point(23, 93);
            categoriesGridView.Margin = new Padding(3, 4, 3, 4);
            categoriesGridView.Name = "categoriesGridView";
            categoriesGridView.ReadOnly = true;
            categoriesGridView.RowHeadersVisible = false;
            categoriesGridView.RowHeadersWidth = 51;
            categoriesGridView.RowTemplate.Height = 25;
            categoriesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            categoriesGridView.Size = new Size(994, 400);
            categoriesGridView.TabIndex = 1;
            categoriesGridView.SelectionChanged += categoriesGridView_SelectionChanged;
            // 
            // CategoryId
            // 
            CategoryId.HeaderText = "ID";
            CategoryId.MinimumWidth = 6;
            CategoryId.Name = "CategoryId";
            CategoryId.ReadOnly = true;
            CategoryId.Width = 70;
            // 
            // CategoryName
            // 
            CategoryName.HeaderText = "Category Name";
            CategoryName.MinimumWidth = 6;
            CategoryName.Name = "CategoryName";
            CategoryName.ReadOnly = true;
            CategoryName.Width = 250;
            // 
            // CategoryDescription
            // 
            CategoryDescription.HeaderText = "Description";
            CategoryDescription.MinimumWidth = 6;
            CategoryDescription.Name = "CategoryDescription";
            CategoryDescription.ReadOnly = true;
            CategoryDescription.Width = 250;
            // 
            // categoryTitleLabel
            // 
            categoryTitleLabel.AutoSize = true;
            categoryTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            categoryTitleLabel.ForeColor = Color.FromArgb(52, 58, 64);
            categoryTitleLabel.Location = new Point(23, 27);
            categoryTitleLabel.Name = "categoryTitleLabel";
            categoryTitleLabel.Size = new Size(342, 41);
            categoryTitleLabel.TabIndex = 0;
            categoryTitleLabel.Text = "Category Management";
            // 
            // productPanel
            // 
            productPanel.Controls.Add(productFormPanel);
            productPanel.Controls.Add(productsGridView);
            productPanel.Controls.Add(productTitleLabel);
            productPanel.Dock = DockStyle.Fill;
            productPanel.Location = new Point(23, 27);
            productPanel.Margin = new Padding(3, 4, 3, 4);
            productPanel.Name = "productPanel";
            productPanel.Size = new Size(1039, 1001);
            productPanel.TabIndex = 0;
            // 
            // productFormPanel
            // 
            productFormPanel.BackColor = Color.White;
            productFormPanel.Controls.Add(removeProductButton);
            productFormPanel.Controls.Add(saveProductButton);
            productFormPanel.Controls.Add(resetProductButton);
            productFormPanel.Controls.Add(addProductButton);
            productFormPanel.Controls.Add(productCategoryComboBox);
            productFormPanel.Controls.Add(productStockTextBox);
            productFormPanel.Controls.Add(productDescriptionTextBox);
            productFormPanel.Controls.Add(productImageTextBox);
            productFormPanel.Controls.Add(productPriceTextBox);
            productFormPanel.Controls.Add(productNameTextBox);
            productFormPanel.Controls.Add(productFormTitle);
            productFormPanel.Location = new Point(23, 520);
            productFormPanel.Margin = new Padding(3, 4, 3, 4);
            productFormPanel.Name = "productFormPanel";
            productFormPanel.Padding = new Padding(23, 27, 23, 27);
            productFormPanel.Size = new Size(994, 267);
            productFormPanel.TabIndex = 2;
            // 
            // removeProductButton
            // 
            removeProductButton.BackColor = Color.FromArgb(220, 53, 69);
            removeProductButton.Cursor = Cursors.Hand;
            removeProductButton.FlatAppearance.BorderSize = 0;
            removeProductButton.FlatStyle = FlatStyle.Flat;
            removeProductButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            removeProductButton.ForeColor = Color.White;
            removeProductButton.Location = new Point(297, 200);
            removeProductButton.Margin = new Padding(3, 4, 3, 4);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(126, 47);
            removeProductButton.TabIndex = 10;
            removeProductButton.Text = "Remove";
            removeProductButton.UseVisualStyleBackColor = false;
            removeProductButton.Click += removeProductButton_Click;
            // 
            // saveProductButton
            // 
            saveProductButton.BackColor = Color.FromArgb(23, 162, 184);
            saveProductButton.Cursor = Cursors.Hand;
            saveProductButton.FlatAppearance.BorderSize = 0;
            saveProductButton.FlatStyle = FlatStyle.Flat;
            saveProductButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveProductButton.ForeColor = Color.White;
            saveProductButton.Location = new Point(434, 200);
            saveProductButton.Margin = new Padding(3, 4, 3, 4);
            saveProductButton.Name = "saveProductButton";
            saveProductButton.Size = new Size(126, 47);
            saveProductButton.TabIndex = 9;
            saveProductButton.Text = "Save";
            saveProductButton.UseVisualStyleBackColor = false;
            saveProductButton.Click += saveProductButton_Click;
            // 
            // resetProductButton
            // 
            resetProductButton.BackColor = Color.FromArgb(108, 117, 125);
            resetProductButton.Cursor = Cursors.Hand;
            resetProductButton.FlatAppearance.BorderSize = 0;
            resetProductButton.FlatStyle = FlatStyle.Flat;
            resetProductButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetProductButton.ForeColor = Color.White;
            resetProductButton.Location = new Point(160, 200);
            resetProductButton.Margin = new Padding(3, 4, 3, 4);
            resetProductButton.Name = "resetProductButton";
            resetProductButton.Size = new Size(126, 47);
            resetProductButton.TabIndex = 8;
            resetProductButton.Text = "Reset";
            resetProductButton.UseVisualStyleBackColor = false;
            resetProductButton.Click += resetProductButton_Click;
            // 
            // addProductButton
            // 
            addProductButton.BackColor = Color.FromArgb(40, 167, 69);
            addProductButton.Cursor = Cursors.Hand;
            addProductButton.FlatAppearance.BorderSize = 0;
            addProductButton.FlatStyle = FlatStyle.Flat;
            addProductButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addProductButton.ForeColor = Color.White;
            addProductButton.Location = new Point(23, 200);
            addProductButton.Margin = new Padding(3, 4, 3, 4);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(126, 47);
            addProductButton.TabIndex = 7;
            addProductButton.Text = "Add Product";
            addProductButton.UseVisualStyleBackColor = false;
            addProductButton.Click += addProductButton_Click;
            // 
            // productCategoryComboBox
            // 
            productCategoryComboBox.BackColor = Color.White;
            productCategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            productCategoryComboBox.Font = new Font("Segoe UI", 9F);
            productCategoryComboBox.ForeColor = Color.FromArgb(52, 58, 64);
            productCategoryComboBox.FormattingEnabled = true;
            productCategoryComboBox.Items.AddRange(new object[] { "Electronics", "Clothing", "Books" });
            productCategoryComboBox.Location = new Point(526, 133);
            productCategoryComboBox.Margin = new Padding(3, 4, 3, 4);
            productCategoryComboBox.Name = "productCategoryComboBox";
            productCategoryComboBox.Size = new Size(228, 28);
            productCategoryComboBox.TabIndex = 6;
            // 
            // productStockTextBox
            // 
            productStockTextBox.BorderStyle = BorderStyle.FixedSingle;
            productStockTextBox.Font = new Font("Segoe UI", 9F);
            productStockTextBox.ForeColor = Color.Gray;
            productStockTextBox.Location = new Point(274, 133);
            productStockTextBox.Margin = new Padding(3, 4, 3, 4);
            productStockTextBox.Name = "productStockTextBox";
            productStockTextBox.Size = new Size(228, 27);
            productStockTextBox.TabIndex = 5;
            productStockTextBox.Text = "Stock Quantity";
            productStockTextBox.Enter += productStockTextBox_Enter;
            productStockTextBox.Leave += productStockTextBox_Leave;
            // 
            // productDescriptionTextBox
            // 
            productDescriptionTextBox.BorderStyle = BorderStyle.FixedSingle;
            productDescriptionTextBox.Font = new Font("Segoe UI", 9F);
            productDescriptionTextBox.ForeColor = Color.Gray;
            productDescriptionTextBox.Location = new Point(23, 133);
            productDescriptionTextBox.Margin = new Padding(3, 4, 3, 4);
            productDescriptionTextBox.Name = "productDescriptionTextBox";
            productDescriptionTextBox.Size = new Size(228, 27);
            productDescriptionTextBox.TabIndex = 4;
            productDescriptionTextBox.Text = "Description";
            productDescriptionTextBox.Enter += productDescriptionTextBox_Enter;
            productDescriptionTextBox.Leave += productDescriptionTextBox_Leave;
            // 
            // productImageTextBox
            // 
            productImageTextBox.BorderStyle = BorderStyle.FixedSingle;
            productImageTextBox.Font = new Font("Segoe UI", 9F);
            productImageTextBox.ForeColor = Color.Gray;
            productImageTextBox.Location = new Point(526, 67);
            productImageTextBox.Margin = new Padding(3, 4, 3, 4);
            productImageTextBox.Name = "productImageTextBox";
            productImageTextBox.Size = new Size(228, 27);
            productImageTextBox.TabIndex = 3;
            productImageTextBox.Text = "Image URL";
            productImageTextBox.Enter += productImageTextBox_Enter;
            productImageTextBox.Leave += productImageTextBox_Leave;
            // 
            // productPriceTextBox
            // 
            productPriceTextBox.BorderStyle = BorderStyle.FixedSingle;
            productPriceTextBox.Font = new Font("Segoe UI", 9F);
            productPriceTextBox.ForeColor = Color.Gray;
            productPriceTextBox.Location = new Point(274, 67);
            productPriceTextBox.Margin = new Padding(3, 4, 3, 4);
            productPriceTextBox.Name = "productPriceTextBox";
            productPriceTextBox.Size = new Size(228, 27);
            productPriceTextBox.TabIndex = 2;
            productPriceTextBox.Text = "Price";
            productPriceTextBox.Enter += productPriceTextBox_Enter;
            productPriceTextBox.Leave += productPriceTextBox_Leave;
            // 
            // productNameTextBox
            // 
            productNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            productNameTextBox.Font = new Font("Segoe UI", 9F);
            productNameTextBox.ForeColor = Color.Gray;
            productNameTextBox.Location = new Point(23, 67);
            productNameTextBox.Margin = new Padding(3, 4, 3, 4);
            productNameTextBox.Name = "productNameTextBox";
            productNameTextBox.Size = new Size(228, 27);
            productNameTextBox.TabIndex = 1;
            productNameTextBox.Text = "Product Name";
            productNameTextBox.Enter += productNameTextBox_Enter;
            productNameTextBox.Leave += productNameTextBox_Leave;
            // 
            // productFormTitle
            // 
            productFormTitle.AutoSize = true;
            productFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            productFormTitle.ForeColor = Color.FromArgb(52, 58, 64);
            productFormTitle.Location = new Point(23, 20);
            productFormTitle.Name = "productFormTitle";
            productFormTitle.Size = new Size(179, 28);
            productFormTitle.TabIndex = 0;
            productFormTitle.Text = "Add New Product";
            // 
            // productsGridView
            // 
            productsGridView.AllowUserToAddRows = false;
            productsGridView.AllowUserToDeleteRows = false;
            productsGridView.BackgroundColor = Color.White;
            productsGridView.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            productsGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            productsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsGridView.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, ProductPrice, ProductImage, ProductDescription, ProductStock, ProductCategoryId });
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(40, 167, 69);
            dataGridViewCellStyle12.SelectionForeColor = Color.White;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            productsGridView.DefaultCellStyle = dataGridViewCellStyle12;
            productsGridView.GridColor = Color.FromArgb(222, 226, 230);
            productsGridView.Location = new Point(23, 93);
            productsGridView.Margin = new Padding(3, 4, 3, 4);
            productsGridView.Name = "productsGridView";
            productsGridView.ReadOnly = true;
            productsGridView.RowHeadersVisible = false;
            productsGridView.RowHeadersWidth = 51;
            productsGridView.RowTemplate.Height = 25;
            productsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsGridView.Size = new Size(994, 400);
            productsGridView.TabIndex = 1;
            productsGridView.SelectionChanged += productsGridView_SelectionChanged;
            // 
            // ProductId
            // 
            ProductId.HeaderText = "ID";
            ProductId.MinimumWidth = 6;
            ProductId.Name = "ProductId";
            ProductId.ReadOnly = true;
            ProductId.Width = 50;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Name";
            ProductName.MinimumWidth = 6;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 150;
            // 
            // ProductPrice
            // 
            ProductPrice.HeaderText = "Price";
            ProductPrice.MinimumWidth = 6;
            ProductPrice.Name = "ProductPrice";
            ProductPrice.ReadOnly = true;
            ProductPrice.Width = 125;
            // 
            // ProductImage
            // 
            ProductImage.HeaderText = "Image";
            ProductImage.MinimumWidth = 6;
            ProductImage.Name = "ProductImage";
            ProductImage.ReadOnly = true;
            ProductImage.Width = 120;
            // 
            // ProductDescription
            // 
            ProductDescription.HeaderText = "Description";
            ProductDescription.MinimumWidth = 6;
            ProductDescription.Name = "ProductDescription";
            ProductDescription.ReadOnly = true;
            ProductDescription.Width = 200;
            // 
            // ProductStock
            // 
            ProductStock.HeaderText = "Stock";
            ProductStock.MinimumWidth = 6;
            ProductStock.Name = "ProductStock";
            ProductStock.ReadOnly = true;
            ProductStock.Width = 80;
            // 
            // ProductCategoryId
            // 
            ProductCategoryId.HeaderText = "Category ID";
            ProductCategoryId.MinimumWidth = 6;
            ProductCategoryId.Name = "ProductCategoryId";
            ProductCategoryId.ReadOnly = true;
            ProductCategoryId.Width = 125;
            // 
            // productTitleLabel
            // 
            productTitleLabel.AutoSize = true;
            productTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            productTitleLabel.ForeColor = Color.FromArgb(52, 58, 64);
            productTitleLabel.Location = new Point(23, 27);
            productTitleLabel.Name = "productTitleLabel";
            productTitleLabel.Size = new Size(324, 41);
            productTitleLabel.TabIndex = 0;
            productTitleLabel.Text = "Product Management";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 64, 0);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(55, 419);
            button1.Name = "button1";
            button1.Size = new Size(137, 47);
            button1.TabIndex = 2;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AdminDashbourd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1371, 1055);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminDashbourd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            Load += AdminDashbourd_Load;
            sidebarPanel.ResumeLayout(false);
            sidebarPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            orderPanel.ResumeLayout(false);
            orderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ordersGridView).EndInit();
            categoryPanel.ResumeLayout(false);
            categoryPanel.PerformLayout();
            categoryFormPanel.ResumeLayout(false);
            categoryFormPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesGridView).EndInit();
            productPanel.ResumeLayout(false);
            productPanel.PerformLayout();
            productFormPanel.ResumeLayout(false);
            productFormPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)productsGridView).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Button orderManagementBtn;
        private System.Windows.Forms.Button categoryManagementBtn;
        private System.Windows.Forms.Button productManagementBtn;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel orderPanel;
        private System.Windows.Forms.Button updateOrderStatusButton;
        private System.Windows.Forms.DataGridView ordersGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.Label orderTitleLabel;
        private System.Windows.Forms.Panel categoryPanel;
        private System.Windows.Forms.Panel categoryFormPanel;
        private System.Windows.Forms.Button removeCategoryButton;
        private System.Windows.Forms.Button saveCategoryButton;
        private System.Windows.Forms.Button resetCategoryButton;
        private System.Windows.Forms.Button addCategoryButton;
        private System.Windows.Forms.TextBox categoryDescriptionTextBox;
        private System.Windows.Forms.TextBox categoryNameTextBox;
        private System.Windows.Forms.Label categoryFormTitle;
        private System.Windows.Forms.DataGridView categoriesGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn CategoryId;
        private System.Windows.Forms.DataGridViewTextBoxColumn CategoryName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CategoryDescription;
        private System.Windows.Forms.Label categoryTitleLabel;
        private System.Windows.Forms.Panel productPanel;
        private System.Windows.Forms.Panel productFormPanel;
        private System.Windows.Forms.Button removeProductButton;
        private System.Windows.Forms.Button saveProductButton;
        private System.Windows.Forms.Button resetProductButton;
        private System.Windows.Forms.Button addProductButton;
        private System.Windows.Forms.ComboBox productCategoryComboBox;
        private System.Windows.Forms.TextBox productStockTextBox;
        private System.Windows.Forms.TextBox productDescriptionTextBox;
        private System.Windows.Forms.TextBox productImageTextBox;
        private System.Windows.Forms.TextBox productPriceTextBox;
        private System.Windows.Forms.TextBox productNameTextBox;
        private System.Windows.Forms.Label productFormTitle;
        private System.Windows.Forms.DataGridView productsGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductCategoryId;
        private System.Windows.Forms.Label productTitleLabel;
        private Button button1;
    }
}