using Autofac;
using Ecommerce.Application.Mapper;
using Microsoft.Data.SqlClient;
using Ecommerce.Application.Services.Adminservices;
using Ecommerce.Dtos;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Models.Ecommerce;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ecommerce.Presentaion
{
    public partial class AdminDashbourd : Form
    {
        #region Fields & Properties
        IProductservice productservice;
        ICategoryservice categoryservice;
        IOrderservice orderservice;
        List<CatogryDto> categories;
        BindingSource categoriesBindingSource;
        BindingSource productsBindingSource;
        BindingSource ordersBindingSource;
        #endregion

        #region Constructor & Form Events
        public AdminDashbourd()
        {
            InitializeComponent();
            MapsterConfig.RegidterMapsterConfiguration();
            var builder = Autofac.inject();
            productservice = builder.Resolve<IProductservice>();
            categoryservice = builder.Resolve<ICategoryservice>();
            orderservice = builder.Resolve<IOrderservice>();

            categories = new();
        }
        private void AdminDashbourd_Load(object sender, EventArgs e)
        {
            productPanel.Visible = true;
            categoryPanel.Visible = false;
            orderPanel.Visible = false;

            LoadCategoriesForProducts(); 
            LoadProducts();             
        }
        #endregion

        #region Sidebar Navigation
        private void productManagementBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(productManagementBtn);
            ShowPanel(productPanel);
            LoadProducts();
        }

        private void categoryManagementBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(categoryManagementBtn);
            ShowPanel(categoryPanel);
            LoadCategories();
            
        }
        private void orderManagementBtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(orderManagementBtn);
            ShowPanel(orderPanel);
            LoadOrders();
        }
        private void SetActiveButton(Button activeButton)
        {
            productManagementBtn.BackColor = Color.FromArgb(73, 80, 87);
            categoryManagementBtn.BackColor = Color.FromArgb(73, 80, 87);
            orderManagementBtn.BackColor = Color.FromArgb(73, 80, 87);

            activeButton.BackColor = Color.FromArgb(40, 167, 69);
        }
        private void ShowPanel(Panel panelToShow)
        {
            productPanel.Visible = false;
            categoryPanel.Visible = false;
            orderPanel.Visible = false;
            panelToShow.Visible = true;
        }
        #endregion

        #region Product Management
        private int selectedProductId = -1;
        private void addProductButton_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = productNameTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(productName) || productName == "Product Name")
                {
                    MessageBox.Show("Please enter a product name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(productPriceTextBox.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price greater than 0.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(productStockTextBox.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Please enter a valid stock quantity (0 or more).", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (productCategoryComboBox.SelectedValue == null || (int)productCategoryComboBox.SelectedValue <= 0)
                {
                    MessageBox.Show("Please select a valid category.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int categoryId = (int)productCategoryComboBox.SelectedValue;
                var existingProduct = productservice.GetAllProducts()
                    .FirstOrDefault(p => p.Name == productName && p.CategoryId == categoryId);
                if (existingProduct != null)
                {
                    MessageBox.Show("This product already exists in the selected category.",
                        "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var product = new Product()
                {
                    Name = productName,
                    Price = price,
                    Unitstock = stock,
                    Descripation = string.IsNullOrWhiteSpace(productDescriptionTextBox.Text)
                    || productDescriptionTextBox.Text == "Product Description"
                    ? productName
                    : productDescriptionTextBox.Text.Trim(),
                    Image = string.IsNullOrWhiteSpace(productImageTextBox.Text)
                    || productImageTextBox.Text == "Product Image"
                    ? null
                    : productImageTextBox.Text.Trim(),
                    CategoryId = categoryId
                };
                productservice.CreateProduct(product);
                productservice.Save();
                LoadProducts();
                ResetProductForm();

                MessageBox.Show("Product added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void saveProductButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProductId <= 0)
                {
                    MessageBox.Show("Please select a product to update.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string productName = productNameTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(productName) || productName == "Product Name")
                {
                    MessageBox.Show("Please enter a valid product name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(productPriceTextBox.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Price must be greater than 0.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(productStockTextBox.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Stock cannot be negative.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (productCategoryComboBox.SelectedValue == null || (int)productCategoryComboBox.SelectedValue <= 0)
                {
                    MessageBox.Show("Please select a valid category.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int categoryId = (int)productCategoryComboBox.SelectedValue;
                var duplicateProduct = productservice.GetAllProducts()
                    .FirstOrDefault(p => p.Id != selectedProductId &&
                                         p.Name == productName &&
                                         p.CategoryId == categoryId);

                if (duplicateProduct != null)
                {
                    MessageBox.Show("Another product with the same name exists in this category.",
                        "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = productservice.GetProductById(selectedProductId);
                if (product == null)
                {
                    MessageBox.Show("Product not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                product.Name = productName;
                product.Price = price;
                product.Unitstock = stock;
                product.Descripation = string.IsNullOrWhiteSpace(productDescriptionTextBox.Text)
                    ? productName
                    : productDescriptionTextBox.Text.Trim();
                product.Image = string.IsNullOrWhiteSpace(productImageTextBox.Text)
                    ? null
                    : productImageTextBox.Text.Trim();
                product.CategoryId = categoryId;

                productservice.UpdateProduct(product);
                productservice.Save();

                LoadProducts();
                ResetProductForm();

                MessageBox.Show("Product updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void removeProductButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedProductId <= 0)
                {
                    MessageBox.Show("Please select a product to remove.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this product?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    productservice.DeleteProduct(selectedProductId);

                    try
                    {
                        productservice.Save();

                        LoadProducts();
                        ResetProductForm();

                        MessageBox.Show("Product removed successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (DbUpdateException)
                    {
                        MessageBox.Show("This product cannot be deleted because it is linked to existing orders.",
                                        "Delete Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                       
                        productservice.ClearChangeTracker();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void productsGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (productsGridView.SelectedRows.Count == 0) return;

            var product = productsGridView.SelectedRows[0].DataBoundItem as Models.Ecommerce.Product;
            if (product == null) return;

            selectedProductId = product.Id;
            productNameTextBox.Text = product.Name;
            productPriceTextBox.Text = product.Price.ToString();
            productStockTextBox.Text = product.Unitstock.ToString();
            productDescriptionTextBox.Text = product.Descripation;
            productImageTextBox.Text = product.Image;

            productCategoryComboBox.SelectedValue = product.CategoryId;
        }

        private void LoadProducts()
        {
            var products = productservice.GetAllProducts()
                                         .ToList();

            productsBindingSource = new BindingSource();
            productsBindingSource.DataSource = products;

            productsGridView.AutoGenerateColumns = false;
            productsGridView.DataSource = productsBindingSource;
            productsGridView.Columns.Clear();

            productsGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Product Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            productsGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Price",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            productsGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Unitstock",
                HeaderText = "Stock",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            productsGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripation",
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            productsGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Image",
                HeaderText = "Image Path",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

       
            var categoryColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            };
            productsGridView.Columns.Add(categoryColumn);

           
            foreach (DataGridViewRow row in productsGridView.Rows)
            {
                if (row.DataBoundItem is Models.Ecommerce.Product product && product.Category != null)
                {
                    row.Cells[productsGridView.Columns.Count - 1].Value = product.Category.Name;
                }
            }
            productsGridView.ReadOnly = true;  
            productsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsGridView.MultiSelect = false;
            productsGridView.AllowUserToAddRows = false;
            productsGridView.AllowUserToDeleteRows = false;
            productsGridView.EditMode = DataGridViewEditMode.EditProgrammatically; 
        }
        private void productsGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var product = productsGridView.Rows[e.RowIndex].DataBoundItem as Models.Ecommerce.Product;
                if (product != null)
                {
                    productservice.UpdateProduct(product);
                    productservice.Save();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving inline edit: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadCategoriesForProducts()
        {
            var categories = categoryservice.GetAllCategories().ToList();

            productCategoryComboBox.DataSource = categories;
            productCategoryComboBox.DisplayMember = "Name";
            productCategoryComboBox.ValueMember = "Id";
        }
        private void resetProductButton_Click(object sender, EventArgs e)
        {
            ResetProductForm();
        }
        private void ResetProductForm()
        {
            selectedProductId = -1;
            productNameTextBox.Text = "Product Name";
            productPriceTextBox.Text = "Price";
            productStockTextBox.Text = "Stock Quantity";
            productDescriptionTextBox.Text = "Description";
            productImageTextBox.Text = "Image URL";

            if (productCategoryComboBox.Items.Count > 0)
                productCategoryComboBox.SelectedIndex = 0;
        }
        #endregion

        #region Category Management
        private void addCategoryButton_Click(object sender, EventArgs e)
        {
            try
            {
                string name = categoryNameTextBox.Text.Trim();
                string description = categoryDescriptionTextBox.Text.Trim();
                string namePlaceholder = "Category Name";
                string descriptionPlaceholder = "Description";
                if (string.IsNullOrWhiteSpace(name) || name == namePlaceholder)
                {
                    MessageBox.Show("Please enter a valid category name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(description) || description == descriptionPlaceholder)
                {
                    description = null; 
                }
                if (categoryservice.GetAllCategories()
                    .Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Category name already exists.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var category = new Category
                {
                    Name = name,
                    Descripation = description
                };
                categoryservice.CreateCategory(category);
                categoryservice.Save();

                LoadCategories();
                ResetCategoryForm();

                MessageBox.Show("Category added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void saveCategoryButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (categoriesGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a category to update.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = categoriesGridView.SelectedRows[0];
                var selectedCategory = (Category)selectedRow.DataBoundItem;

                if (string.IsNullOrWhiteSpace(selectedCategory.Name))
                {
                    MessageBox.Show("Category name cannot be empty.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool exists = categoryservice.GetAllCategories()
                    .Any(c => c.Name.Equals(selectedCategory.Name, StringComparison.OrdinalIgnoreCase)
                           && c.Id != selectedCategory.Id);

                if (exists)
                {
                    MessageBox.Show("Category name already exists.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ReloadCategories();
                    return;
                }
                categoryservice.UpdateCategory(selectedCategory);
                categoryservice.Save();

                LoadCategories();

                MessageBox.Show("Category updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void removeCategoryButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (categoriesGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a category to remove.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = categoriesGridView.SelectedRows[0];
                var selectedCategory = (Category)selectedRow.DataBoundItem;

                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete '{selectedCategory.Name}'?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    categoryservice.DeleteCategory(selectedCategory.Id);
                    categoryservice.Save();

                    LoadCategories();
                    ResetCategoryForm();

                    MessageBox.Show("Category removed successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void resetCategoryButton_Click(object sender, EventArgs e)
        {
            categoryNameTextBox.Text = "";
            categoryDescriptionTextBox.Text = "";
        }

        private void categoriesGridView_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void LoadCategories()
        {
            var categories = categoryservice.GetAllCategories().ToList();

            categoriesBindingSource = new BindingSource();
            categoriesBindingSource.DataSource = categories;

            categoriesGridView.AutoGenerateColumns = false;
            categoriesGridView.DataSource = categoriesBindingSource;

            categoriesGridView.Columns.Clear();

            var nameColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Category Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            categoriesGridView.Columns.Add(nameColumn);

            var descColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripation",
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            categoriesGridView.Columns.Add(descColumn);

            categoriesGridView.ReadOnly = false;
            nameColumn.ReadOnly = false;
            descColumn.ReadOnly = false;

            categoriesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            categoriesGridView.MultiSelect = false;
            categoriesGridView.EditMode = DataGridViewEditMode.EditOnEnter;
        }
        private void ReloadCategories()
        {
            var categories = categoryservice.GetAllCategories().ToList();

            if (categoriesBindingSource == null)
                categoriesBindingSource = new BindingSource();

            categoriesBindingSource.DataSource = categories;
            categoriesGridView.DataSource = categoriesBindingSource;
        }

        private void ResetCategoryForm()
        {
            categoryNameTextBox.Text = "Category Name";
            categoryNameTextBox.ForeColor = Color.Gray;

            categoryDescriptionTextBox.Text = "Category Description";
            categoryDescriptionTextBox.ForeColor = Color.Gray;
        }
        #endregion

        #region Order Management
        private int selectedOrderId = -1;


        #region Order Management
        private void LoadOrders()
        {
            try
            {
                var orders = orderservice.GetAllOrders()?.ToList() ?? new List<Order>();

                ordersBindingSource = new BindingSource();
                ordersBindingSource.DataSource = orders;

                ordersGridView.AutoGenerateColumns = false;
                ordersGridView.DataSource = ordersBindingSource;
                ordersGridView.Columns.Clear();
                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Id",
                    HeaderText = "Order ID",
                    Name = "Id",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    ReadOnly = true
                });

                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Customer Name",
                    Name = "UserName",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    ReadOnly = true
                });

                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Status",
                    HeaderText = "Status",
                    Name = "Status",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    ReadOnly = true
                });

                
                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "TotalAmount",
                    HeaderText = "Total Price",
                    Name = "TotalAmount",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    ReadOnly = true
                });

               
                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "TotalItems",
                    HeaderText = "Total Items",
                    Name = "TotalItems",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    ReadOnly = true
                });

               
                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "CreatedAt",
                    HeaderText = "Order Date",
                    Name = "CreatedAt",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    ReadOnly = true,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "yyyy-MM-dd HH:mm"
                    }
                });

               
                ordersGridView.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Products",
                    Name = "Products",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    ReadOnly = true
                });

                foreach (DataGridViewRow row in ordersGridView.Rows)
                {
                    if (row.DataBoundItem is Order order)
                    {
                       
                        row.Cells["UserName"].Value = order.User?.Name ?? "Unknown";
                        var productNames = string.Join(", ",
                            order.OrderItems.Select(oi =>
                                $"{(oi.Product != null ? oi.Product.Name : "Deleted Product")} ({oi.Quantity})"));

                        row.Cells["Products"].Value = productNames;
                    }
                }

                ordersGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                ordersGridView.MultiSelect = false;
                ordersGridView.AllowUserToAddRows = false;
                ordersGridView.AllowUserToDeleteRows = false;
                ordersGridView.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void updateOrderStatusButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ordersGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an order first.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = ordersGridView.SelectedRows[0];

                var orderIdValue = selectedRow.Cells["Id"]?.Value ?? selectedRow.Cells[0]?.Value;

                if (orderIdValue != null && int.TryParse(orderIdValue.ToString(), out selectedOrderId))
                {
                   
                    var currentStatus = selectedRow.Cells["Status"]?.Value?.ToString() ?? "Unknown";
                    ShowUpdateStatusDialog(currentStatus);
                }
                else
                {
                    MessageBox.Show("Invalid order selection.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowUpdateStatusDialog(string currentStatus)
        {
            using (var statusForm = new Form())
            {
                statusForm.Text = "Update Status";
                statusForm.Size = new Size(300, 180);
                statusForm.StartPosition = FormStartPosition.CenterParent;
                statusForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                statusForm.MaximizeBox = false;
                statusForm.MinimizeBox = false;

                var label = new Label()
                {
                    Text = $"Order #{selectedOrderId} - Current: {currentStatus}",
                    Location = new Point(20, 20),
                    Size = new Size(250, 20)
                };

                var statusCombo = new ComboBox()
                {
                    Location = new Point(20, 50),
                    Size = new Size(240, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                statusCombo.Items.AddRange(new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" });

              
                var currentIndex = statusCombo.Items.IndexOf(currentStatus);
                statusCombo.SelectedIndex = currentIndex >= 0 ? currentIndex : 0;

                var updateBtn = new Button()
                {
                    Text = "Update",
                    Location = new Point(20, 90),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.OK
                };

                var cancelBtn = new Button()
                {
                    Text = "Cancel",
                    Location = new Point(110, 90),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.Cancel
                };

                updateBtn.Click += (s, e) =>
                {
                    try
                    {
                        string newStatus = statusCombo.SelectedItem.ToString();

                    
                        var order = orderservice.GetOrderById(selectedOrderId);
                        if (order != null)
                        {
                            order.Status = newStatus;
                            orderservice.UpdateOrder(order);
                            orderservice.Save();

                       
                            var selectedRow = ordersGridView.SelectedRows[0];
                            selectedRow.Cells["Status"].Value = newStatus;

                            MessageBox.Show($"Status updated to: {newStatus}", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            statusForm.Close();
                        }
                        else
                        {
                            MessageBox.Show("Order not found.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating status: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                cancelBtn.Click += (s, e) => statusForm.Close();

                statusForm.Controls.AddRange(new Control[] { label, statusCombo, updateBtn, cancelBtn });
                statusForm.ShowDialog();
            }
        }
        private void ShowUpdateStatusDialog()
        {
            using (var statusForm = new Form())
            {
                statusForm.Text = "Update Status";
                statusForm.Size = new Size(300, 180);
                statusForm.StartPosition = FormStartPosition.CenterParent;
                statusForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                statusForm.MaximizeBox = false;
                statusForm.MinimizeBox = false;

                var label = new Label()
                {
                    Text = $"Order #{selectedOrderId} - Select Status:",
                    Location = new Point(20, 20),
                    Size = new Size(250, 20)
                };

                var statusCombo = new ComboBox()
                {
                    Location = new Point(20, 50),
                    Size = new Size(240, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                statusCombo.Items.AddRange(new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" });
                statusCombo.SelectedIndex = 0;

                var updateBtn = new Button()
                {
                    Text = "Update",
                    Location = new Point(20, 90),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.OK
                };

                var cancelBtn = new Button()
                {
                    Text = "Cancel",
                    Location = new Point(110, 90),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.Cancel
                };

                updateBtn.Click += (s, e) =>
                {
                    try
                    {
                        string newStatus = statusCombo.SelectedItem.ToString();

                     
                        var order = orderservice.GetOrderById(selectedOrderId);
                        if (order != null)
                        {
                            order.Status = newStatus;
                            orderservice.UpdateOrder(order);
                            orderservice.Save();

                        
                            UpdateStatusInGrid(selectedOrderId, newStatus);
                            MessageBox.Show($"Status updated to: {newStatus}", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Order not found.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating status: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                statusForm.Controls.AddRange(new Control[] { label, statusCombo, updateBtn, cancelBtn });
                statusForm.ShowDialog();
            }
        }
        private void UpdateStatusInGrid(int orderId, string newStatus)
        {
            foreach (DataGridViewRow row in ordersGridView.Rows)
            {
                if (row.Cells["OrderId"]?.Value != null &&
                    Convert.ToInt32(row.Cells["OrderId"].Value) == orderId)
                {
                    row.Cells["Status"].Value = newStatus;

                 
                    Color statusColor = newStatus.ToLower() switch
                    {
                        "delivered" => Color.LightGreen,
                        "cancelled" => Color.LightCoral,
                        "shipped" => Color.LightBlue,
                        "processing" => Color.LightYellow,
                        _ => Color.White
                    };

                    row.DefaultCellStyle.BackColor = statusColor;
                    break;
                }
            }
        }
        #endregion

        #region TextBox Placeholder Handling
        private void productNameTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(productNameTextBox, "Product Name");
        private void productNameTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(productNameTextBox, "Product Name");

        private void productPriceTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(productPriceTextBox, "Price");
        private void productPriceTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(productPriceTextBox, "Price");

        private void productImageTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(productImageTextBox, "Image URL");
        private void productImageTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(productImageTextBox, "Image URL");

        private void productDescriptionTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(productDescriptionTextBox, "Description");
        private void productDescriptionTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(productDescriptionTextBox, "Description");

        private void productStockTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(productStockTextBox, "Stock Quantity");
        private void productStockTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(productStockTextBox, "Stock Quantity");

        private void categoryNameTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(categoryNameTextBox, "Category Name");
        private void categoryNameTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(categoryNameTextBox, "Category Name");

        private void categoryDescriptionTextBox_Enter(object sender, EventArgs e) => HandleTextBoxEnter(categoryDescriptionTextBox, "Category Description");
        private void categoryDescriptionTextBox_Leave(object sender, EventArgs e) => HandleTextBoxLeave(categoryDescriptionTextBox, "Category Description");

        private void HandleTextBoxEnter(TextBox textBox, string placeholder)
        {
            if (textBox.Text == placeholder)
            {
                textBox.Text = "";
                textBox.ForeColor = Color.FromArgb(52, 58, 64);
            }
        }

        private void HandleTextBoxLeave(TextBox textBox, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
            }
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();
        }

        private void sidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
#endregion