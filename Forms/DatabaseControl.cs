using System;
using System.Drawing;
using System.Windows.Forms;
using MealWise.Data;

namespace MealWise.Forms;

/// <summary>
/// Displays the database connection status and provides a connection test.
/// </summary>
public sealed class DatabaseControl : UserControl
{
    private readonly DatabaseService _database;
    private readonly Label _status;
    private readonly Button _testButton;

    public DatabaseControl(DatabaseService database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));

        BackColor = Color.FromArgb(245, 247, 250);
        Padding = new Padding(4);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(22),
            Margin = Padding.Empty
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var heading = new Label
        {
            Text = "Database connection",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var description = new Label
        {
            Text = "Test the configured SQL Server connection used by MealWise.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(75, 85, 99),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _status = new Label
        {
            Text = "Connection has not been tested.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(75, 85, 99),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _testButton = new Button
        {
            Text = "Test database connection",
            AutoSize = true,
            Height = 36,
            Width = 220,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(22, 128, 75),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Left
        };

        _testButton.FlatAppearance.BorderSize = 0;
        _testButton.Click += TestConnectionAsync;

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(description, 0, 1);
        layout.Controls.Add(_status, 0, 2);

        var buttonPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = BackColor
        };
        buttonPanel.Controls.Add(_testButton);
        _testButton.Location = new Point(0, 8);

        Controls.Add(buttonPanel);
        Controls.Add(layout);
    }

    private async void TestConnectionAsync(object? sender, EventArgs e)
    {
        _testButton.Enabled = false;
        _status.ForeColor = Color.FromArgb(75, 85, 99);
        _status.Text = "Connecting to SQL Server...";

        try
        {
            var databaseName = await _database.TestConnectionAsync();
            _status.ForeColor = Color.FromArgb(21, 128, 61);
            _status.Text = $"Connected successfully. Database: {databaseName}";
        }
        catch (Exception ex)
        {
            _status.ForeColor = Color.FromArgb(185, 28, 28);
            _status.Text = $"Connection failed: {ex.Message}";
        }
        finally
        {
            _testButton.Enabled = true;
        }
    }
}
