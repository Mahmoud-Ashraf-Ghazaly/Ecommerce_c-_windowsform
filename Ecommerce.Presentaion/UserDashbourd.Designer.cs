using System.Drawing;
using System.Windows.Forms;

namespace Ecommerce.Presentaion
{
    partial class UserDashbourd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Controls declaration
        private Panel leftPanel;
        private Panel topPanel;
        private Panel mainPanel;
        private Panel productsPanel;
        private Panel cartPanel;
        private Panel ordersPanel;

        // Search controls
        private TextBox searchTextBox;
        private Button searchButton;

        // Category controls
        private ListBox categoryListBox;
        private Label categoryLabel;

        // Tab buttons
        private Button productsTabButton;
        private Button cartTabButton;
        private Button ordersTabButton;
        private Button logoutButton; 

        // Cart controls
        private ListView cartListView;
        private Button removeFromCartButton;
        private Button updateQuantityButton;
        private Button placeOrderButton;
        private Label cartTotalLabel;

        // Order controls
        private ListView ordersListView;

       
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

      
        private void InitializeComponent()
        {
            leftPanel = new Panel();
            categoryListBox = new ListBox();
            categoryLabel = new Label();
            topPanel = new Panel();
            searchTextBox = new TextBox();
            searchButton = new Button();
            productsTabButton = new Button();
            cartTabButton = new Button();
            ordersTabButton = new Button();
            logoutButton = new Button();
            mainPanel = new Panel();
            productsPanel = new Panel();
            cartPanel = new Panel();
            cartListView = new ListView();
            removeFromCartButton = new Button();
            updateQuantityButton = new Button();
            placeOrderButton = new Button();
            cartTotalLabel = new Label();
            ordersPanel = new Panel();
            ordersListView = new ListView();
            leftPanel.SuspendLayout();
            topPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            cartPanel.SuspendLayout();
            ordersPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.LightSteelBlue;
            leftPanel.Controls.Add(categoryListBox);
            leftPanel.Controls.Add(categoryLabel);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(10);
            leftPanel.Size = new Size(200, 800);
            leftPanel.TabIndex = 2;
            // 
            // categoryListBox
            // 
            categoryListBox.BackColor = Color.AliceBlue;
            categoryListBox.Dock = DockStyle.Fill;
            categoryListBox.Font = new Font("Arial", 10F);
            categoryListBox.ItemHeight = 19;
            categoryListBox.Location = new Point(10, 40);
            categoryListBox.Name = "categoryListBox";
            categoryListBox.Size = new Size(180, 750);
            categoryListBox.TabIndex = 0;
            categoryListBox.SelectedIndexChanged += categoryListBox_SelectedIndexChanged;
            // 
            // categoryLabel
            // 
            categoryLabel.Dock = DockStyle.Top;
            categoryLabel.Font = new Font("Arial", 12F, FontStyle.Bold);
            categoryLabel.ForeColor = Color.DarkBlue;
            categoryLabel.Location = new Point(10, 10);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(180, 30);
            categoryLabel.TabIndex = 1;
            categoryLabel.Text = "Categories";
            categoryLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.SteelBlue;
            topPanel.Controls.Add(searchTextBox);
            topPanel.Controls.Add(searchButton);
            topPanel.Controls.Add(productsTabButton);
            topPanel.Controls.Add(cartTabButton);
            topPanel.Controls.Add(ordersTabButton);
            topPanel.Controls.Add(logoutButton);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(200, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(10);
            topPanel.Size = new Size(1000, 80);
            topPanel.TabIndex = 1;
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Arial", 10F);
            searchTextBox.Location = new Point(20, 20);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search products...";
            searchTextBox.Size = new Size(300, 27);
            searchTextBox.TabIndex = 0;
            searchTextBox.KeyPress += searchTextBox_KeyPress;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.White;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.Font = new Font("Arial", 9F);
            searchButton.Location = new Point(330, 18);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(80, 30);
            searchButton.TabIndex = 1;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // productsTabButton
            // 
            productsTabButton.BackColor = Color.SteelBlue;
            productsTabButton.FlatAppearance.BorderColor = Color.White;
            productsTabButton.FlatStyle = FlatStyle.Flat;
            productsTabButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            productsTabButton.ForeColor = Color.White;
            productsTabButton.Location = new Point(450, 18);
            productsTabButton.Name = "productsTabButton";
            productsTabButton.Size = new Size(100, 30);
            productsTabButton.TabIndex = 2;
            productsTabButton.Text = "Products";
            productsTabButton.UseVisualStyleBackColor = false;
            productsTabButton.Click += productsTabButton_Click;
            // 
            // cartTabButton
            // 
            cartTabButton.BackColor = Color.LightGray;
            cartTabButton.FlatStyle = FlatStyle.Flat;
            cartTabButton.Font = new Font("Arial", 9F);
            cartTabButton.Location = new Point(560, 18);
            cartTabButton.Name = "cartTabButton";
            cartTabButton.Size = new Size(100, 30);
            cartTabButton.TabIndex = 3;
            cartTabButton.Text = "Cart";
            cartTabButton.UseVisualStyleBackColor = false;
            cartTabButton.Click += cartTabButton_Click;
            // 
            // ordersTabButton
            // 
            ordersTabButton.BackColor = Color.LightGray;
            ordersTabButton.FlatStyle = FlatStyle.Flat;
            ordersTabButton.Font = new Font("Arial", 9F);
            ordersTabButton.Location = new Point(670, 18);
            ordersTabButton.Name = "ordersTabButton";
            ordersTabButton.Size = new Size(100, 30);
            ordersTabButton.TabIndex = 4;
            ordersTabButton.Text = "Orders";
            ordersTabButton.UseVisualStyleBackColor = false;
            ordersTabButton.Click += ordersTabButton_Click;
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutButton.BackColor = Color.Crimson;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(890, 18);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(80, 30);
            logoutButton.TabIndex = 5;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = false;
            logoutButton.Click += logoutButton_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(productsPanel);
            mainPanel.Controls.Add(cartPanel);
            mainPanel.Controls.Add(ordersPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(200, 80);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(10);
            mainPanel.Size = new Size(1000, 720);
            mainPanel.TabIndex = 0;
            // 
            // productsPanel
            // 
            productsPanel.AutoScroll = true;
            productsPanel.BackColor = Color.White;
            productsPanel.Dock = DockStyle.Fill;
            productsPanel.Location = new Point(10, 10);
            productsPanel.Name = "productsPanel";
            productsPanel.Padding = new Padding(10);
            productsPanel.Size = new Size(980, 700);
            productsPanel.TabIndex = 0;
            // 
            // cartPanel
            // 
            cartPanel.BackColor = Color.White;
            cartPanel.Controls.Add(cartListView);
            cartPanel.Controls.Add(removeFromCartButton);
            cartPanel.Controls.Add(updateQuantityButton);
            cartPanel.Controls.Add(placeOrderButton);
            cartPanel.Controls.Add(cartTotalLabel);
            cartPanel.Dock = DockStyle.Fill;
            cartPanel.Location = new Point(10, 10);
            cartPanel.Name = "cartPanel";
            cartPanel.Padding = new Padding(20);
            cartPanel.Size = new Size(980, 700);
            cartPanel.TabIndex = 1;
            cartPanel.Visible = false;
            // 
            // cartListView
            // 
            cartListView.BackColor = Color.White;
            cartListView.BorderStyle = BorderStyle.FixedSingle;
            cartListView.Font = new Font("Arial", 10F);
            cartListView.FullRowSelect = true;
            cartListView.GridLines = true;
            cartListView.Location = new Point(20, 20);
            cartListView.Name = "cartListView";
            cartListView.Size = new Size(700, 400);
            cartListView.TabIndex = 0;
            cartListView.UseCompatibleStateImageBehavior = false;
            cartListView.View = View.Details;
            // 
            // removeFromCartButton
            // 
            removeFromCartButton.BackColor = Color.Red;
            removeFromCartButton.FlatAppearance.BorderSize = 0;
            removeFromCartButton.FlatStyle = FlatStyle.Flat;
            removeFromCartButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            removeFromCartButton.ForeColor = Color.White;
            removeFromCartButton.Location = new Point(20, 440);
            removeFromCartButton.Name = "removeFromCartButton";
            removeFromCartButton.Size = new Size(120, 35);
            removeFromCartButton.TabIndex = 1;
            removeFromCartButton.Text = "Remove Item";
            removeFromCartButton.UseVisualStyleBackColor = false;
            removeFromCartButton.Click += removeFromCartButton_Click;
            // 
            // updateQuantityButton
            // 
            updateQuantityButton.BackColor = Color.Orange;
            updateQuantityButton.FlatAppearance.BorderSize = 0;
            updateQuantityButton.FlatStyle = FlatStyle.Flat;
            updateQuantityButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            updateQuantityButton.ForeColor = Color.White;
            updateQuantityButton.Location = new Point(150, 440);
            updateQuantityButton.Name = "updateQuantityButton";
            updateQuantityButton.Size = new Size(120, 35);
            updateQuantityButton.TabIndex = 2;
            updateQuantityButton.Text = "Update Quantity";
            updateQuantityButton.UseVisualStyleBackColor = false;
            updateQuantityButton.Click += updateQuantityButton_Click;
            // 
            // placeOrderButton
            // 
            placeOrderButton.BackColor = Color.Green;
            placeOrderButton.FlatAppearance.BorderSize = 0;
            placeOrderButton.FlatStyle = FlatStyle.Flat;
            placeOrderButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            placeOrderButton.ForeColor = Color.White;
            placeOrderButton.Location = new Point(300, 440);
            placeOrderButton.Name = "placeOrderButton";
            placeOrderButton.Size = new Size(120, 35);
            placeOrderButton.TabIndex = 3;
            placeOrderButton.Text = "Place Order";
            placeOrderButton.UseVisualStyleBackColor = false;
            placeOrderButton.Click += placeOrderButton_Click;
            // 
            // cartTotalLabel
            // 
            cartTotalLabel.Font = new Font("Arial", 12F, FontStyle.Bold);
            cartTotalLabel.ForeColor = Color.Green;
            cartTotalLabel.Location = new Point(500, 440);
            cartTotalLabel.Name = "cartTotalLabel";
            cartTotalLabel.Size = new Size(200, 35);
            cartTotalLabel.TabIndex = 4;
            cartTotalLabel.Text = "Total: $0.00";
            cartTotalLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ordersPanel
            // 
            ordersPanel.BackColor = Color.White;
            ordersPanel.Controls.Add(ordersListView);
            ordersPanel.Dock = DockStyle.Fill;
            ordersPanel.Location = new Point(10, 10);
            ordersPanel.Name = "ordersPanel";
            ordersPanel.Padding = new Padding(20);
            ordersPanel.Size = new Size(980, 700);
            ordersPanel.TabIndex = 2;
            ordersPanel.Visible = false;
            // 
            // ordersListView
            // 
            ordersListView.BackColor = Color.White;
            ordersListView.BorderStyle = BorderStyle.FixedSingle;
            ordersListView.Font = new Font("Arial", 10F);
            ordersListView.FullRowSelect = true;
            ordersListView.GridLines = true;
            ordersListView.Location = new Point(20, 20);
            ordersListView.Name = "ordersListView";
            ordersListView.Size = new Size(700, 500);
            ordersListView.TabIndex = 0;
            ordersListView.UseCompatibleStateImageBehavior = false;
            ordersListView.View = View.Details;
            ordersListView.DoubleClick += ordersListView_DoubleClick;
            // 
            // UserDashbourd
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1200, 800);
            Controls.Add(mainPanel);
            Controls.Add(topPanel);
            Controls.Add(leftPanel);
            MinimumSize = new Size(1000, 600);
            Name = "UserDashbourd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-commerce Customer Dashboard";
            leftPanel.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            cartPanel.ResumeLayout(false);
            ordersPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}