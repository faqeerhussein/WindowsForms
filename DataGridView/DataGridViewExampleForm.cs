// DataGridViewExampleForm.cs
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// A simple business object
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool InStock { get; set; }
}

public class DataGridViewExampleForm : Form
{
    private DataGridView productDataGridView;
    private Button addButton;
    private BindingList<Product> products;
    private int _nextId = 4;

    public DataGridViewExampleForm()
    {
        this.Text = "DataGridView Data Binding Example";
        this.Size = new Size(650, 400);
        this.StartPosition = FormStartPosition.CenterScreen;

        // --- Data Source Setup ---
        products = new BindingList<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1200.50m, InStock = true },
            new Product { Id = 2, Name = "Mouse", Price = 25.00m, InStock = true },
            new Product { Id = 3, Name = "Keyboard", Price = 75.75m, InStock = false }
        };

        // --- Control Instantiation and Configuration ---
        productDataGridView = new DataGridView
        {
            Location = new Point(10, 10),
            Size = new Size(610, 280),
            // Critical: Disable auto-generation to define columns manually
            AutoGenerateColumns = false,
            // Set the data source to our BindingList
            DataSource = products,
            // Set selection mode to select entire rows
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AllowUserToAddRows = false
        };

        // --- Manual Column Definition ---
        // ID Column
        var idColumn = new DataGridViewTextBoxColumn
        {
            Name = "Id",
            HeaderText = "Product ID",
            DataPropertyName = "Id" // Binds to the 'Id' property of the Product class
        };

        // Name Column
        var nameColumn = new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Product Name",
            DataPropertyName = "Name", // Binds to the 'Name' property
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill // Takes up remaining space
        };

        // Price Column
        var priceColumn = new DataGridViewTextBoxColumn
        {
            Name = "Price",
            HeaderText = "Price",
            DataPropertyName = "Price", // Binds to the 'Price' property
            DefaultCellStyle = { Format = "c" } // Format as currency
        };

        // In Stock Column
        var stockColumn = new DataGridViewCheckBoxColumn
        {
            Name = "InStock",
            HeaderText = "In Stock",
            DataPropertyName = "InStock" // Binds to the 'InStock' property
        };

        // Add columns to the grid
        productDataGridView.Columns.AddRange(idColumn, nameColumn, priceColumn, stockColumn);

        // --- Add Button ---
        addButton = new Button
        {
            Text = "Add New Product",
            Location = new Point(10, 310),
            Size = new Size(150, 30)
        };
        addButton.Click += AddButton_Click;

        // --- Placement ---
        this.Controls.Add(productDataGridView);
        this.Controls.Add(addButton);
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        // Because 'products' is a BindingList, adding a new item
        // will automatically update the DataGridView.
        products.Add(new Product { Id = _nextId++, Name = "Webcam", Price = 80.00m, InStock = true });
    }

   
    public static void Main()
    {
        Application.Run(new DataGridViewExampleForm());
    }
}