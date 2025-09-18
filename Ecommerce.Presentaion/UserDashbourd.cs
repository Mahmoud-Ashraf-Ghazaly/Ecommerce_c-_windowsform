using Autofac;
using Ecommerce.Application.Helper;
using Ecommerce.Application.Services;
using Ecommerce.Application.Services.Adminservices;
using Ecommerce.Application.Services.customerservices;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Ecommerce.Presentaion
{
    public partial class UserDashbourd : Form
    {
        #region Fields
        private int currentPage = 0;
        private const int ProductsPerPage = 9;
        private Panel[] productPanels;
        ICategoryservice categoryservice;
        IProductservice productservice;
        IcartServices cartServices;
        IOrderservice Orderservice;

        #endregion

        #region Constructor and Initialization
        public UserDashbourd()
        {
            InitializeComponent();

            var builder = Autofac.inject();
            categoryservice = builder.Resolve<ICategoryservice>();
            productservice = builder.Resolve<IProductservice>();
            cartServices = builder.Resolve<IcartServices>();
            Orderservice = builder.Resolve<IOrderservice>();
            InitializeUI();
        }
        private void InitializeUI()
        {
            LoadCategories();
            var allProducts = productservice.GetAllProducts().Where(s=>s.Unitstock>0).ToList();
            DisplayProducts(allProducts);

        }
        private void LoadCategories()
        {
            categoryListBox.Items.Clear();
            categoryListBox.Items.Add("All Categories");

            var categories = categoryservice.GetAllCategories().ToList();
            foreach (var cat in categories)
            {
                categoryListBox.Items.Add(cat.Name);
            }

            categoryListBox.SelectedIndexChanged += CategoryListBox_SelectedIndexChanged;
            categoryListBox.SelectedIndex = 0;
        }
        private void CategoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = categoryListBox.SelectedItem.ToString();

            List<Product> products;
            if (selectedCategory == "All Categories")
            {
                products = productservice.GetAllProducts().ToList();
            }
            else
            {
                products = productservice.GetProductsByCategory(selectedCategory).ToList();
            }

            DisplayProducts(products);
        }
        #endregion

        #region Product Display
        private void DisplayProducts(List<Product> products)
        {
          
            productsPanel.Controls.Clear();

            int x = 20;
            int y = 20;
            int counter = 0;

            foreach (var product in products)
            {
                Panel productPanel = CreateProductPanel(product);

                productPanel.Location = new Point(x, y);
                productPanel.Visible = true;

                productsPanel.Controls.Add(productPanel);

                counter++;
                x += 220; 
                if (counter % 3 == 0)
                {
                    x = 20;
                    y += 300; 
                }
            }
        }

        private Panel CreateProductPanel(Product product)
        {
            Panel panel = new Panel
            {
                Size = new Size(200, 280),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            PictureBox pictureBox = new PictureBox
            {
                Name = "productImage",
                Size = new Size(180, 120),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.LightGray
            };
            if (!string.IsNullOrEmpty(product.Image))
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", product.Image);

                if (File.Exists(imagePath))
                {
                    pictureBox.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pictureBox.BackColor = Color.LightGray; 
                }

            }

            Label nameLabel = new Label
            {
                Name = "nameLabel",
                Size = new Size(180, 25),
                Location = new Point(10, 140),
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = product.Name
            };

            Label descLabel = new Label
            {
                Name = "descLabel",
                Size = new Size(180, 40),
                Location = new Point(10, 170),
                Font = new Font("Arial", 8),
                TextAlign = ContentAlignment.TopCenter,
                Text = product.Descripation
            };

            Label priceLabel = new Label
            {
                Name = "priceLabel",
                Size = new Size(180, 20),
                Location = new Point(10, 215),
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Green,
                Text = "$" + product.Price.ToString("F2")
            };

            Button addToCartBtn = new Button
            {
                Name = "addToCartBtn",
                Size = new Size(120, 30),
                Location = new Point(40, 240),
                Text = "Add to Cart",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,



            };
            addToCartBtn.Click += (s, e) =>
            {
                AddProductToCart(product);
            };
            pictureBox.Click += (s, e) =>
            {
                ShowProductPopup(product);
            };

            nameLabel.Click += (s, e) =>
            {
                ShowProductPopup(product);
            };


            panel.Controls.AddRange(new Control[] { pictureBox, nameLabel, descLabel, priceLabel, addToCartBtn });

            return panel;

        }
        #endregion
        private void ShowProductPopup(Product product)
        {
            Form popup = new Form()
            {
                Width = 400,
                Height = 400,
                Text = product.Name,
                StartPosition = FormStartPosition.CenterParent
            };

            PictureBox pic = new PictureBox()
            {
                Size = new Size(200, 150),
                Location = new Point(100, 20),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            if (!string.IsNullOrEmpty(product.Image))
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", product.Image);
                if (File.Exists(imagePath))
                    pic.Image = Image.FromFile(imagePath);
            }

            Label nameLbl = new Label()
            {
                Text = product.Name,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(20, 180),
                AutoSize = true
            };

            Label descLbl = new Label()
            {
                Text = product.Descripation,
                Location = new Point(20, 210),
                Size = new Size(350, 60)
            };

            Label priceLbl = new Label()
            {
                Text = $"Price: ${product.Price:F2}",
                ForeColor = Color.Green,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(20, 280),
                AutoSize = true
            };

            Button addBtn = new Button()
            {
                Text = "Add to Cart",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Size = new Size(100, 30),
                Location = new Point(250, 320)
            };

            addBtn.Click += (s, e) =>
            {
                AddProductToCart(product);
                popup.Close(); 
            };

            popup.Controls.Add(pic);
            popup.Controls.Add(nameLbl);
            popup.Controls.Add(descLbl);
            popup.Controls.Add(priceLbl);
            popup.Controls.Add(addBtn);

            popup.ShowDialog();
        }

        
        private void AddProductToCart(Product product)
        {
            if (!SessionMangment.IsLoggedIn || SessionMangment.CurrentUser == null)
            {
                MessageBox.Show("Please login first to add products to your cart.",
                                "Not Logged In",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int userId = SessionMangment.CurrentUser.Id;

            cartServices.AddToCart(userId, product.Id, 1);

            MessageBox.Show($"{product.Name} added to cart!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        #region Event Handlers
        private void PerformSearch()
        {
            string searchText = searchTextBox.Text.Trim().ToLower();
            string selectedCategory = categoryListBox.SelectedItem.ToString();

            List<Product> products;

            if (selectedCategory == "All Categories")
            {

                products = productservice.GetAllProducts().ToList();
            }
            else
            {

                products = productservice.GetProductsByCategory(selectedCategory).ToList();
            }


            var filteredProducts = products
                .Where(p => p.Name.ToLower().Contains(searchText) ||
                            p.Descripation.ToLower().Contains(searchText))
                .ToList();
            DisplayProducts(filteredProducts);
        }
        private void searchButton_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void searchTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                PerformSearch();
                e.Handled = true;
            }
        }


        private void categoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Category filter functionality to be implemented
        }

        //private void prevButton_Click(object sender, EventArgs e)
        //{
        //    if (currentPage > 0)
        //    {
        //        currentPage--;
        //        DisplayProducts();
        //    }
        //}

        private void nextButton_Click(object sender, EventArgs e)
        {
            // Pagination functionality to be implemented
        }


        private void logoutButton_Click(object sender, EventArgs e)
        {
            SessionMangment.Logout();
            this.Close();
            Login loginForm = new Login();
            loginForm.Show();

        }
        private void cartTabButton_Click(object sender, EventArgs e)
        {
            ShowCartTab();
        }

        private void ordersTabButton_Click(object sender, EventArgs e)
        {
            ShowOrdersTab();
        }

        private void productsTabButton_Click(object sender, EventArgs e)
        {
            ShowProductsTab();
        }

        private void placeOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = SessionMangment.CurrentUser.Id;

                Orderservice.PlaceOrder(userId);

                MessageBox.Show("Order placed successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                DisplayCartItems(); 
                UpdateOrderHistoryDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        #endregion
        #region Tab Management
        private void ShowProductsTab()
        {
            productsPanel.Visible = true;
            cartPanel.Visible = false;
            ordersPanel.Visible = false;

            productsTabButton.BackColor = Color.SteelBlue;
            cartTabButton.BackColor = Color.LightGray;
            ordersTabButton.BackColor = Color.LightGray;
        }

        private void ShowCartTab()
        {
            productsPanel.Visible = false;
            cartPanel.Visible = true;
            ordersPanel.Visible = false;

            productsTabButton.BackColor = Color.LightGray;
            cartTabButton.BackColor = Color.SteelBlue;
            ordersTabButton.BackColor = Color.LightGray;

            //UpdateCartDisplay();
            DisplayCartItems();

        }

        private void ShowOrdersTab()
        {
            productsPanel.Visible = false;
            cartPanel.Visible = false;
            ordersPanel.Visible = true;

            productsTabButton.BackColor = Color.LightGray;
            cartTabButton.BackColor = Color.LightGray;
            ordersTabButton.BackColor = Color.SteelBlue;

            UpdateOrderHistoryDisplay();
        }
        #endregion

        #region Cart Management
        private void DisplayCartItems()
        {
            cartListView.Items.Clear();
            decimal total = 0;
            if (cartListView.Columns.Count == 0)
            {
                cartListView.View = View.Details;
                cartListView.FullRowSelect = true;
                cartListView.GridLines = true;

                cartListView.Columns.Add("Product", 150);
                cartListView.Columns.Add("Price", 70);
                cartListView.Columns.Add("Quantity", 70);
                cartListView.Columns.Add("Total", 100);
            }

            var cart = cartServices.GetCartByUser(SessionMangment.CurrentUser.Id);

            if (cart != null && cart.CartItems.Any())
            {
                foreach (var item in cart.CartItems)
                {
                    if (item.Product == null)
                        item.Product = productservice.GetProductById(item.ProductId);

                    var listItem = new ListViewItem(item.Product.Name);
                    listItem.SubItems.Add(item.Product.Price.ToString("C"));
                    listItem.SubItems.Add(item.Quantity.ToString());
                    listItem.SubItems.Add((item.Product.Price * item.Quantity).ToString("C"));
                    listItem.Tag = item;

                    cartListView.Items.Add(listItem);

                    total += item.Product.Price * item.Quantity;
                }
            }

            cartTotalLabel.Text = $"Total: {total:C}";
        }
        private void UpdateCartDisplay()
        {
            cartListView.Items.Clear();
            cartTotalLabel.Text = "Total: $0.00";
        }

        private void removeFromCartButton_Click(object sender, EventArgs e)
        {
            if (cartListView.SelectedItems.Count > 0)
            {
                var selectedItem = cartListView.SelectedItems[0];
                var cartItem = selectedItem.Tag as CartItem;

                if (cartItem != null)
                {
                    cartServices.RemoveFromCart(cartItem.Id);
                    DisplayCartItems();
                }
            }
        }

        private void updateQuantityButton_Click(object sender, EventArgs e)
        {
            if (cartListView.SelectedItems.Count == 0) return;

            var cartItem = cartListView.SelectedItems[0].Tag as CartItem;

            string input = PromptForInput("Enter new quantity:", "Update Quantity", cartItem.Quantity.ToString());
            if (!int.TryParse(input, out int newQuantity)) return;

            if (newQuantity > 0)
                cartServices.UpdateQuantity(cartItem.Id, newQuantity);
            else if(newQuantity==0)
                cartServices.RemoveFromCart(cartItem.Id);
            else
            {
                MessageBox.Show("You can't add nagtive value");
                                
            }

                DisplayCartItems();
        }

        #endregion

        #region Order History
        private void UpdateOrderHistoryDisplay()
        {
            ordersListView.Items.Clear();
            ordersListView.Columns.Clear();
            ordersListView.View = View.Details;
            ordersListView.FullRowSelect = true;
            ordersListView.MultiSelect = false;

            ordersListView.Columns.Add("Order ID", 80);
            ordersListView.Columns.Add("User ID", 80);
            ordersListView.Columns.Add("Total Price", 100);
            ordersListView.Columns.Add("Total Items", 100);
            ordersListView.Columns.Add("Created At", 120);
            ordersListView.Columns.Add("Status", 100);
            ordersListView.DoubleClick -= OrdersListView_DoubleClick;
            ordersListView.DoubleClick += OrdersListView_DoubleClick;
            var orders = Orderservice.GetUserOrders(SessionMangment.CurrentUser.Id);

            foreach (var order in orders)
            {
                var totalItems = order.TotalItems;
                var status = string.IsNullOrEmpty(order.Status) ? "Processing" : order.Status;

                var listItem = new ListViewItem(order.Id.ToString());
                listItem.SubItems.Add(order.UserId.ToString());
                listItem.SubItems.Add(order.TotalAmount.ToString("C"));
                listItem.SubItems.Add(totalItems.ToString());
                listItem.SubItems.Add(order.CreatedAt.ToString());
                listItem.SubItems.Add(status);

                ordersListView.Items.Add(listItem);
            }
        }

        private void OrdersListView_DoubleClick(object sender, EventArgs e)
        {
            if (ordersListView.SelectedItems.Count == 0) return;

            var selectedItem = ordersListView.SelectedItems[0];
            int orderId = int.Parse(selectedItem.SubItems[0].Text); 

            var order = Orderservice.GetOrderById(orderId);
            if (order != null)
            {
                StringBuilder details = new StringBuilder();
                details.AppendLine($"Order ID: {order.Id}");
                details.AppendLine($"User ID: {order.UserId}");
                details.AppendLine($"Total Price: {order.TotalAmount:C}");
                details.AppendLine($"Created At: {order.CreatedAt}");

                details.AppendLine("\n--- Products ---");
                foreach (var item in order.OrderItems)
                {
                    string productName = item.Product?.Name ?? "Deleted Product";
                    details.AppendLine($"{productName} - Quantity: {item.Quantity} - Price: {item.UnitPrice* item.Quantity}");
                }

                MessageBox.Show(details.ToString(), "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ordersListView_DoubleClick(object sender, EventArgs e)
        {
            
        }
        #endregion
        private string PromptForInput(string prompt, string title, string defaultValue)
        {
            Form inputForm = new Form()
            {
                Width = 400,
                Height = 150,
                Text = title,
                StartPosition = FormStartPosition.CenterParent
            };

            Label lblPrompt = new Label() { Left = 20, Top = 20, Width = 350, Text = prompt };
            TextBox txtInput = new TextBox() { Left = 20, Top = 50, Width = 350, Text = defaultValue };
            Button btnOK = new Button() { Text = "OK", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button btnCancel = new Button() { Text = "Cancel", Left = 290, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            btnOK.Click += (sender, e) => { inputForm.Close(); };
            btnCancel.Click += (sender, e) => { inputForm.Close(); };

            inputForm.Controls.Add(lblPrompt);
            inputForm.Controls.Add(txtInput);
            inputForm.Controls.Add(btnOK);
            inputForm.Controls.Add(btnCancel);
            inputForm.AcceptButton = btnOK;
            inputForm.CancelButton = btnCancel;

            return inputForm.ShowDialog() == DialogResult.OK ? txtInput.Text : defaultValue;
        }
    }
}