using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

public class CRUDApp : Form
{
    // Database and state fields
    private string _connectionString = "Data Source=crud_app.db";
    private int _selectedUserId = -1;

    // UI Controls
    private DataGridView _dataGridView;
    private TextBox _nameTextBox;
    private TextBox _emailTextBox;
    private Button _addButton;
    private Button _updateButton;
    private Button _deleteButton;
    private Label _nameLabel;
    private Label _emailLabel;


    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new CRUDApp());
    }

    public CRUDApp()
    {
        this.Text = "Simple CRUD App";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;


        // to keep space between adjacent Controls
        int gap = 10;

        // Initialize Labels
        _nameLabel = new Label()
        {
            Text = "Name:",
            Location = new Point(10, 15)
        };
        _emailLabel = new Label()
        {
            Text = "Email:",
            Location = new Point(10, 45)
        };

        // Initialize TextBoxes
        _nameTextBox = new TextBox()
        {
            Location = new Point(_nameLabel.Right + gap, _nameLabel.Top),
            Size = new Size(150, 20)
        };
        _emailTextBox = new TextBox()
        {
            Location = new Point(_emailLabel.Right + gap, _emailLabel.Top),
            Size = new Size(150, 20)
        };

        // Initialize Buttons
        _addButton = new Button() { Text = "Add", Location = new Point(10, 75) };
        _updateButton = new Button() { Text = "Update", Location = new Point(90, 75) };
        _deleteButton = new Button() { Text = "Delete", Location = new Point(170, 75) };

        // Initialize DataGridView (details in next section)
        _dataGridView = new DataGridView();

        // In the CRUDApp() constructor, after instantiating _dataGridView:
        _dataGridView.Location = new Point(10, 110);
        _dataGridView.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 120);
        _dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dataGridView.MultiSelect = false;
        _dataGridView.ReadOnly = true;
        _dataGridView.AllowUserToAddRows = false;


        // Add all controls to the form
        this.Controls.Add(_nameLabel);
        this.Controls.Add(_emailLabel);
        this.Controls.Add(_nameTextBox);
        this.Controls.Add(_emailTextBox);
        this.Controls.Add(_addButton);
        this.Controls.Add(_updateButton);
        this.Controls.Add(_deleteButton);
        this.Controls.Add(_dataGridView);

        // Wire up event handlers
        _addButton.Click += AddButton_Click;
        _updateButton.Click += UpdateButton_Click;
        _deleteButton.Click += DeleteButton_Click;
        _dataGridView.SelectionChanged += DataGridView_SelectionChanged;

        // Initialize Database and Load Data
        InitializeDatabase();
        LoadData();
    }

    // Event handler methods
    private void AddButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_nameTextBox.Text)
            ||
            string.IsNullOrWhiteSpace(_emailTextBox.Text))
        {
            MessageBox.Show("Name and Email cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";

                command.Parameters.AddWithValue("@Name", _nameTextBox.Text);
                command.Parameters.AddWithValue("@Email", _emailTextBox.Text);

                command.ExecuteNonQuery();
            }
        }
        catch (SQLiteException ex) when (ex.ErrorCode == 19) // Constraint violation
        {
            MessageBox.Show("An account with this email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Clear inputs and refresh the grid
        _nameTextBox.Clear();
        _emailTextBox.Clear();
        LoadData();
    }

    private void UpdateButton_Click(object sender, EventArgs e)
    {
        if (_selectedUserId == -1)
        {
            MessageBox.Show("Please select a user to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        // Add validation similar to the Add method...

        try
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Users SET Name = @Name, Email = @Email WHERE Id = @Id";

            command.Parameters.AddWithValue("@Name", _nameTextBox.Text);
            command.Parameters.AddWithValue("@Email", _emailTextBox.Text);
            command.Parameters.AddWithValue("@Id", _selectedUserId);

            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            // Handle exceptions...
            return;
        }
        LoadData(); // Refresh the grid
    }
    private void DeleteButton_Click(object sender, EventArgs e)
    {
        if (_selectedUserId == -1)
        {
            MessageBox.Show("Please select a user to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmResult = MessageBox.Show("Are you sure you want to delete this user?",
                                             "Confirm Delete",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);

        if (confirmResult == DialogResult.Yes)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM Users WHERE Id = @Id";
                    command.Parameters.AddWithValue("@Id", _selectedUserId);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions...
                return;
            }

            // Clear inputs and refresh grid
            _nameTextBox.Clear();
            _emailTextBox.Clear();
            _selectedUserId = -1;
            LoadData();
        }
    }
    private void DataGridView_SelectionChanged(object sender, EventArgs e)
    {
        if (_dataGridView.SelectedRows.Count > 0)
        {
            var selectedRow = _dataGridView.SelectedRows[0];
            _selectedUserId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            _nameTextBox.Text = selectedRow.Cells["Name"].Value.ToString();
            _emailTextBox.Text = selectedRow.Cells["Email"].Value.ToString();
        }
        else
        {
            _selectedUserId = -1;
        }
    }
    private void InitializeDatabase()
    {
        using (var connection = new SQLiteConnection(_connectionString))
        {
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE
            );
        ";
            command.ExecuteNonQuery();
        }
    }
    private void LoadData()
    {
        try
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                // The DataAdapter will open and close the connection automatically
                var adapter = new SQLiteDataAdapter("SELECT Id, Name, Email FROM Users ORDER BY Name", connection);
                var table = new DataTable();
                adapter.Fill(table);

                _dataGridView.DataSource = table;

                // Hide the 'Id' column as it's not user-facing
                if (_dataGridView.Columns["Id"] != null)
                {
                    _dataGridView.Columns["Id"].Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}