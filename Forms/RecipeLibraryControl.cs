using System.Data;
using Microsoft.Data.SqlClient;
using MealWise.Data;

namespace MealWise.Forms;

public sealed class RecipeLibraryControl : UserControl
{
    private readonly DatabaseService _database;
    private readonly DataGridView _grid = new();
    private readonly TextBox _search = new();
    private readonly Label _status = new();

    public RecipeLibraryControl(DatabaseService database)
    {
        _database = database;
        BackColor = Color.FromArgb(245, 247, 250);
        BuildUi();
        Load += async (_, _) => await RefreshRecipesAsync();
    }

    private void BuildUi()
    {
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, WrapContents = false, Padding = new Padding(0, 5, 0, 5) };
        _search.Width = 280;
        _search.PlaceholderText = "Search recipe name...";
        _search.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await RefreshRecipesAsync(); } };
        top.Controls.Add(_search);
        top.Controls.Add(ModuleUi.Button("Search", async () => await RefreshRecipesAsync()));
        top.Controls.Add(ModuleUi.Button("Add recipe", async () => await EditRecipeAsync(null)));
        top.Controls.Add(ModuleUi.Button("Edit selected", async () =>
        {
            var id = SelectedRecipeId();

            if (id is null)
            {
                MessageBox.Show(
                    "Select a recipe first.",
                    "Edit recipe",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            await EditRecipeAsync(id);
        }));
        top.Controls.Add(ModuleUi.Button("Delete selected", async () => await DeleteRecipeAsync()));
        Controls.Add(top);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.RowHeadersVisible = false;
        Controls.Add(_grid);

        _status.Dock = DockStyle.Bottom;
        _status.Height = 28;
        _status.ForeColor = Color.FromArgb(75, 85, 99);
        Controls.Add(_status);
    }

    private int? SelectedRecipeId()
    {
        if (_grid.CurrentRow?.Cells["RecipeId"].Value is null) return null;
        return Convert.ToInt32(_grid.CurrentRow.Cells["RecipeId"].Value);
    }

    private async Task RefreshRecipesAsync()
    {
        try
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand("""
                SELECT r.RecipeId, r.RecipeName, COALESCE(c.CategoryName, '') AS Category,
                       COALESCE(u.CuisineName, '') AS Cuisine, r.DefaultServings,
                       COALESCE(r.PrepMinutes, 0) AS PrepMinutes, COALESCE(r.CookMinutes, 0) AS CookMinutes,
                       r.Instructions, r.SourceName
                FROM dbo.Recipes r
                LEFT JOIN dbo.RecipeCategories c ON c.CategoryId = r.CategoryId
                LEFT JOIN dbo.Cuisines u ON u.CuisineId = r.CuisineId
                WHERE (@Search = N'' OR r.RecipeName LIKE N'%' + @Search + N'%')
                ORDER BY r.RecipeName;
                """, connection);
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 160).Value = _search.Text.Trim();
            var table = new DataTable();
            await using var reader = await command.ExecuteReaderAsync();
            table.Load(reader);
            _grid.DataSource = table;
            if (_grid.Columns["RecipeId"] is not null) _grid.Columns["RecipeId"].Visible = false;
            if (_grid.Columns["Instructions"] is not null) _grid.Columns["Instructions"].Visible = false;
            _status.Text = $"{table.Rows.Count} recipe(s) found. Imported API recipes and locally created recipes appear here.";
        }
        catch (Exception ex) { ShowError("Could not load recipes", ex); }
    }

    private async Task EditRecipeAsync(int? recipeId)
    {
        RecipeEditDialog dialog;
        if (recipeId is null) dialog = new RecipeEditDialog();
        else
        {
            var row = _grid.CurrentRow;
            if (row is null) { MessageBox.Show("Select a recipe first."); return; }
            dialog = new RecipeEditDialog(
                Convert.ToString(row.Cells["RecipeName"].Value) ?? "",
                Convert.ToString(row.Cells["Instructions"].Value) ?? "",
                Convert.ToInt32(row.Cells["DefaultServings"].Value));
        }

        using (dialog)
        {
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                await using var connection = _database.CreateConnection();
                await connection.OpenAsync();
                if (recipeId is null)
                {
                    await using var command = new SqlCommand("""
                        INSERT dbo.Recipes (RecipeName, Instructions, DefaultServings)
                        VALUES (@Name, @Instructions, @Servings);
                        """, connection);
                    AddRecipeParameters(command, dialog);
                    await command.ExecuteNonQueryAsync();
                }
                else
                {
                    await using var command = new SqlCommand("""
                        UPDATE dbo.Recipes SET RecipeName=@Name, Instructions=@Instructions,
                            DefaultServings=@Servings, UpdatedAt=SYSUTCDATETIME()
                        WHERE RecipeId=@Id;
                        """, connection);
                    AddRecipeParameters(command, dialog);
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = recipeId.Value;
                    await command.ExecuteNonQueryAsync();
                }
                await RefreshRecipesAsync();
            }
            catch (Exception ex) { ShowError("Could not save recipe", ex); }
        }
    }

    private static void AddRecipeParameters(SqlCommand command, RecipeEditDialog dialog)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 160).Value = dialog.RecipeName;
        command.Parameters.Add("@Instructions", SqlDbType.NVarChar).Value =
            string.IsNullOrWhiteSpace(dialog.Instructions) ? DBNull.Value : dialog.Instructions;
        command.Parameters.Add("@Servings", SqlDbType.TinyInt).Value = dialog.Servings;
    }

    private async Task DeleteRecipeAsync()
    {
        var id = SelectedRecipeId();
        if (id is null) { MessageBox.Show("Select a recipe first."); return; }
        if (MessageBox.Show("Delete this recipe? Recipes used by a meal plan cannot be deleted until those plan entries are removed.",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand("DELETE dbo.Recipes WHERE RecipeId=@Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id.Value;
            await command.ExecuteNonQueryAsync();
            await RefreshRecipesAsync();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show("This recipe is used by a meal plan. Remove its planned entries before deleting it.", "Recipe in use", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError("Could not delete recipe", ex); }
    }

    private static void ShowError(string title, Exception ex) =>
        MessageBox.Show($"{ex.Message}\n\nConfirm the database is configured and scripts 00–02 have been run.", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
