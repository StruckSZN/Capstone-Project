using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MealWise.Forms;

/// <summary>
/// Small UI helpers shared by the recipe, planner, and grocery screens.
/// </summary>
internal static class ModuleUi
{
    public static Button Button(string text, Func<Task> action)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 34,
            Margin = new Padding(4),
            FlatStyle = FlatStyle.Flat,
            BackColor = System.Drawing.Color.FromArgb(37, 99, 235),
            ForeColor = System.Drawing.Color.White,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += async (_, _) =>
        {
            button.Enabled = false;

            try
            {
                await action();
            }
            finally
            {
                button.Enabled = true;
            }
        };

        return button;
    }

    public static string? Prompt(
        string label,
        string title,
        string defaultValue = "")
    {
        using var form = new Form
        {
            Text = title,
            Width = 440,
            Height = 170,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false
        };

        var caption = new Label
        {
            Text = label,
            Left = 16,
            Top = 0,
            Width = 390
        };

        var text = new TextBox
        {
            Left = 16,
            Top = 18,
            Width = 390,
            Text = defaultValue
        };

        var ok = new Button
        {
            Text = "OK",
            Left = 230,
            Top = 58,
            Width = 80,
            DialogResult = DialogResult.OK
        };

        var cancel = new Button
        {
            Text = "Cancel",
            Left = 320,
            Top = 58,
            Width = 80,
            DialogResult = DialogResult.Cancel
        };

        form.Controls.AddRange([caption, text, ok, cancel]);
        form.AcceptButton = ok;
        form.CancelButton = cancel;

        return form.ShowDialog() == DialogResult.OK
            ? text.Text.Trim()
            : null;
    }
}
