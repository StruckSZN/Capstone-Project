using MealWise.Data;

namespace MealWise.Forms;

public sealed class MainForm : Form
{
    private readonly DatabaseService _database;
    private readonly Panel _contentPanel;
    private readonly Label _pageTitle;

    public MainForm(DatabaseService database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));

        Text = "MealWise | Meal Planner";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1040, 680);
        Size = new Size(1320, 850);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        root.Controls.Add(BuildSidebar(), 0, 0);

        var mainArea = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BackColor,
            Padding = new Padding(26),
            Margin = Padding.Empty
        };
        root.Controls.Add(mainArea, 1, 0);

        // Keep the page title and page content in separate layout rows.
        // This prevents dock-order overlap when the form is resized.
        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        mainArea.Controls.Add(mainLayout);

        _pageTitle = new Label
        {
            Text = "Dashboard",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        mainLayout.Controls.Add(_pageTitle, 0, 0);

        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BackColor,
            Padding = new Padding(0, 8, 0, 0),
            Margin = Padding.Empty
        };
        mainLayout.Controls.Add(_contentPanel, 0, 1);

        ShowPage("Dashboard", new DashboardControl(_database));
    }

    private Control BuildSidebar()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(25, 55, 47),
            Padding = new Padding(16),
            Margin = Padding.Empty
        };

        var sidebarLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        sidebar.Controls.Add(sidebarLayout);

        var brand = new Label
        {
            Text = "MEALWISE",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
        sidebarLayout.Controls.Add(brand, 0, 0);

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            AutoSize = false,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        sidebarLayout.Controls.Add(nav, 0, 1);

        AddNavButton(nav, "Dashboard", () =>
            ShowPage("Dashboard", new DashboardControl(_database)));

        AddNavButton(nav, "Find Recipes (API)", () =>
            ShowPage("Find Recipes", new MealDbSearchControl(_database)));

        AddNavButton(nav, "Recipe Library", () =>
            ShowPage("Recipe Library", new RecipeLibraryControl(_database)));

        AddNavButton(nav, "Weekly Meal Planner", () =>
            ShowPage("Weekly Meal Planner", new WeeklyMealPlannerControl(_database)));

        AddNavButton(nav, "Grocery List", () =>
            ShowPage("Grocery List", new GroceryListControl(_database)));

        AddNavButton(nav, "Database", () =>
            ShowPage("Database", new DatabaseControl(_database)));

        var footer = new Label
        {
            Text = ".NET 8 • Windows Forms",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(205, 220, 213),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.5F),
            Margin = Padding.Empty
        };
        sidebarLayout.Controls.Add(footer, 0, 2);

        return sidebar;
    }

    private static void AddNavButton(
        FlowLayoutPanel parent,
        string text,
        Action onClick)
    {
        var button = new Button
        {
            Text = text,
            Width = 190,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            BackColor = Color.FromArgb(25, 55, 47),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F),
            Margin = new Padding(0, 3, 0, 3),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 79, 68);
        button.Click += (_, _) => onClick();
        parent.Controls.Add(button);
    }

    private void ShowPage(string title, Control page)
    {
        _pageTitle.Text = title;
        _contentPanel.SuspendLayout();

        try
        {
            while (_contentPanel.Controls.Count > 0)
            {
                var oldPage = _contentPanel.Controls[0];
                _contentPanel.Controls.RemoveAt(0);
                oldPage.Dispose();
            }

            page.Dock = DockStyle.Fill;
            page.Margin = Padding.Empty;
            _contentPanel.Controls.Add(page);
        }
        finally
        {
            _contentPanel.ResumeLayout(true);
        }
    }
}
