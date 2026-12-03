using System;
using System.Drawing;
using System.Windows.Forms;

namespace MealWise.Forms;

/// <summary>
/// Dialog used to add a recipe or edit an existing recipe's basic details.
/// </summary>
internal sealed class RecipeEditDialog : Form
{
    private readonly TextBox _name = new()
    {
        Dock = DockStyle.Fill
    };

    private readonly TextBox _instructions = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ScrollBars = ScrollBars.Vertical
    };

    private readonly NumericUpDown _servings = new()
    {
        Minimum = 1,
        Maximum = 255,
        Value = 4,
        Width = 90
    };

    public string RecipeName => _name.Text.Trim();
    public string Instructions => _instructions.Text.Trim();
    public int Servings => (int)_servings.Value;

    public RecipeEditDialog(
        string name = "",
        string instructions = "",
        int servings = 4)
    {
        Text = string.IsNullOrWhiteSpace(name)
            ? "Add recipe"
            : "Edit recipe";

        Width = 560;
        Height = 430;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;

        _name.Text = name;
        _instructions.Text = instructions;
        _servings.Value = Math.Clamp(servings, 1, 255);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            RowCount = 4
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 48));

        layout.Controls.Add(
            new Label
            {
                Text = "Recipe name",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            }, 0, 0);
        layout.Controls.Add(_name, 1, 0);

        layout.Controls.Add(
            new Label
            {
                Text = "Servings",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            }, 0, 1);
        layout.Controls.Add(_servings, 1, 1);

        layout.Controls.Add(
            new Label
            {
                Text = "Instructions",
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            }, 0, 2);
        layout.Controls.Add(_instructions, 1, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        var save = new Button
        {
            Text = "Save",
            DialogResult = DialogResult.OK,
            Width = 90
        };

        var cancel = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Width = 90
        };

        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 3);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;

        save.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_name.Text))
            {
                return;
            }

            MessageBox.Show(
                "Recipe name is required.",
                "Recipe details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.None;
        };
    }
}
