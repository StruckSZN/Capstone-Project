using MealWise.Data;
using MealWise.Models;
using MealWise.Services;

namespace MealWise.Forms;

/// <summary>
/// Recipe discovery page backed by TheMealDB external API.
/// </summary>
public sealed class MealDbSearchControl : UserControl
{
    private readonly MealDbApiService _api = new();
    private readonly RecipeImportRepository _repository;

    private readonly TextBox _searchBox = new();
    private readonly ListBox _resultsList = new();
    private readonly Label _detailTitle = new();
    private readonly Label _detailMeta = new();
    private readonly ListBox _ingredientsList = new();
    private readonly TextBox _instructionsBox = new();
    private readonly PictureBox _image = new();
    private readonly Button _searchButton = new();
    private readonly Button _saveButton = new();

    private ExternalMealDetails? _selectedDetails;
    private CancellationTokenSource? _detailsLoadCts;
    private bool _isSaving;

    private static readonly Color PageColor = Color.FromArgb(245, 247, 250);
    private static readonly Color TextColor = Color.FromArgb(31, 41, 55);
    private static readonly Color MutedColor = Color.FromArgb(75, 85, 99);
    private static readonly Color AccentColor = Color.FromArgb(37, 99, 235);

    public MealDbSearchControl(DatabaseService database)
    {
        _repository = new RecipeImportRepository(database);
        BackColor = PageColor;
        Dock = DockStyle.Fill;
        MinimumSize = new Size(500, 400);
        BuildInterface();
    }

    private void BuildInterface()
    {
        SuspendLayout();

        var root = new TableLayoutPanel
        {
            Name = "mainLayout",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = PageColor,
            Padding = new Padding(16, 10, 16, 8),
            Margin = Padding.Empty
        };

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        Controls.Add(root);

        var intro = new Label
        {
            Name = "introLabel",
            Text = "Search TheMealDB for recipes, review their ingredients and instructions, then save them to your recipe library.",
            Dock = DockStyle.Fill,
            ForeColor = MutedColor,
            Font = new Font("Segoe UI", 10F),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };

        root.Controls.Add(intro, 0, 0);

        var searchRow = new TableLayoutPanel
        {
            Name = "searchLayout",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 4, 0, 8)
        };

        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));

        _searchBox.Dock = DockStyle.Fill;
        _searchBox.Font = new Font("Segoe UI", 11F);
        _searchBox.PlaceholderText = "Try chicken, pasta, salmon...";
        _searchBox.Margin = new Padding(0, 3, 10, 3);

        _searchBox.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchAsync();
            }
        };

        _searchButton.Text = "Search recipes";
        _searchButton.Dock = DockStyle.Fill;
        _searchButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _searchButton.FlatStyle = FlatStyle.Flat;
        _searchButton.BackColor = AccentColor;
        _searchButton.ForeColor = Color.White;
        _searchButton.Cursor = Cursors.Hand;
        _searchButton.FlatAppearance.BorderSize = 0;
        _searchButton.Margin = new Padding(0, 3, 0, 3);
        _searchButton.Click += async (_, _) => await SearchAsync();

        searchRow.Controls.Add(_searchBox, 0, 0);
        searchRow.Controls.Add(_searchButton, 1, 0);
        root.Controls.Add(searchRow, 0, 1);

        // Both panel minimums are zero. The divider is adjusted only
        // after the SplitContainer has a real client width.
        var split = new SplitContainer
        {
            Name = "recipeSplitContainer",
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            BackColor = PageColor,
            BorderStyle = BorderStyle.None,
            FixedPanel = FixedPanel.Panel1,
            SplitterWidth = 6,
            Panel1MinSize = 0,
            Panel2MinSize = 0,
            Margin = Padding.Empty
        };

        split.SizeChanged += (_, _) => AdjustSplitter(split);
        split.HandleCreated += (_, _) => AdjustSplitter(split);
        root.Controls.Add(split, 0, 2);

        // LEFT: SEARCH RESULTS
        var resultsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 8, 0)
        };

        var resultsHeading = new Label
        {
            Text = "Search Results",
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = TextColor,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _resultsList.Dock = DockStyle.Fill;
        _resultsList.Font = new Font("Segoe UI", 10F);
        _resultsList.IntegralHeight = false;
        _resultsList.BorderStyle = BorderStyle.None;
        _resultsList.BackColor = Color.White;

        _resultsList.SelectedIndexChanged += async (_, _) =>
            await LoadSelectedDetailsAsync();

        resultsPanel.Controls.Add(_resultsList);
        resultsPanel.Controls.Add(resultsHeading);
        split.Panel1.Controls.Add(resultsPanel);

        // RIGHT: RECIPE DETAILS
        var detailLayout = new TableLayoutPanel
        {
            Name = "detailLayout",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = PageColor,
            Padding = new Padding(4, 0, 0, 0),
            Margin = Padding.Empty
        };

        detailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        detailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

        split.Panel2.Controls.Add(detailLayout);

        // RECIPE IMAGE
        var imagePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(5),
            Margin = new Padding(0, 0, 10, 10)
        };

        _image.Dock = DockStyle.Fill;
        _image.SizeMode = PictureBoxSizeMode.Zoom;
        _image.BackColor = Color.White;

        imagePanel.Controls.Add(_image);
        detailLayout.Controls.Add(imagePanel, 0, 0);

        // RECIPE TITLE AND SAVE BUTTON
        var titlePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 10)
        };

        _detailTitle.Text = "Select a recipe";
        _detailTitle.Dock = DockStyle.Top;
        _detailTitle.Height = 38;
        _detailTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _detailTitle.ForeColor = TextColor;
        _detailTitle.AutoEllipsis = true;

        _detailMeta.Dock = DockStyle.Top;
        _detailMeta.Height = 28;
        _detailMeta.Font = new Font("Segoe UI", 9F);
        _detailMeta.ForeColor = MutedColor;
        _detailMeta.AutoEllipsis = true;

        _saveButton.Text = "Save to recipe library";
        _saveButton.AutoSize = true;
        _saveButton.Enabled = false;
        _saveButton.FlatStyle = FlatStyle.Flat;
        _saveButton.BackColor = Color.FromArgb(22, 128, 75);
        _saveButton.ForeColor = Color.White;
        _saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _saveButton.FlatAppearance.BorderSize = 0;
        _saveButton.Cursor = Cursors.Hand;
        _saveButton.Location = new Point(12, 76);
        _saveButton.Click += async (_, _) => await SaveSelectedRecipeAsync();

        titlePanel.Controls.Add(_saveButton);
        titlePanel.Controls.Add(_detailMeta);
        titlePanel.Controls.Add(_detailTitle);

        detailLayout.Controls.Add(titlePanel, 1, 0);

        // INGREDIENTS
        var ingredientsPanel = BuildTitledPanel("Ingredients", _ingredientsList);

        detailLayout.Controls.Add(ingredientsPanel, 0, 1);
        detailLayout.SetColumnSpan(ingredientsPanel, 2);

        // COOKING INSTRUCTIONS
        var instructionsPanel = BuildTitledPanel(
            "Cooking Instructions",
            _instructionsBox);

        detailLayout.Controls.Add(instructionsPanel, 0, 2);
        detailLayout.SetColumnSpan(instructionsPanel, 2);

        _instructionsBox.Dock = DockStyle.Fill;
        _instructionsBox.Multiline = true;
        _instructionsBox.ReadOnly = true;
        _instructionsBox.ScrollBars = ScrollBars.Vertical;
        _instructionsBox.BorderStyle = BorderStyle.None;
        _instructionsBox.BackColor = Color.White;
        _instructionsBox.Font = new Font("Segoe UI", 9.5F);

        // FOOTER STAYS INSIDE THE ROOT TABLE LAYOUT.
        var attribution = new Label
        {
            Text = "Recipe data provided by TheMealDB • For educational use",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8F),
            ForeColor = MutedColor,
            TextAlign = ContentAlignment.MiddleRight,
            Margin = Padding.Empty
        };

        root.Controls.Add(attribution, 0, 3);

        ResumeLayout(true);
    }

    private static void AdjustSplitter(SplitContainer split)
    {
        if (!split.IsHandleCreated)
            return;

        int availableWidth =
            split.ClientSize.Width - split.SplitterWidth;

        if (availableWidth < 2)
            return;

        int desiredDistance = Math.Clamp(
            (int)(availableWidth * 0.28),
            1,
            availableWidth - 1);

        if (split.SplitterDistance != desiredDistance)
            split.SplitterDistance = desiredDistance;
    }

    private static Panel BuildTitledPanel(string title, Control content)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 10)
        };

        var heading = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = TextColor
        };

        panel.Controls.Add(content);
        panel.Controls.Add(heading);

        content.Dock = DockStyle.Fill;

        if (content is ListBox listBox)
        {
            listBox.Font = new Font("Segoe UI", 9.5F);
            listBox.BorderStyle = BorderStyle.None;
            listBox.IntegralHeight = false;
        }

        return panel;
    }

    private async Task SearchAsync()
    {
        var term = _searchBox.Text.Trim();

        if (term.Length < 2)
        {
            MessageBox.Show(
                "Enter at least two characters to search for a recipe.",
                "Search",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        CancelDetailsLoad();

        _searchButton.Enabled = false;
        _searchButton.Text = "Searching...";

        _resultsList.DataSource = null;
        ClearDetails();

        try
        {
            var meals = await _api.SearchMealsAsync(term);

            _resultsList.DataSource = meals.ToList();

            if (meals.Count == 0)
            {
                MessageBox.Show(
                    "No recipes were found. Try another search term.",
                    "No results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Recipe search failed. Check your internet connection and try again.\n\n{ex.Message}",
                "API error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _searchButton.Enabled = true;
            _searchButton.Text = "Search recipes";
        }
    }

    private void CancelDetailsLoad()
    {
        var previousRequest = _detailsLoadCts;
        _detailsLoadCts = null;

        // The request disposes its own CancellationTokenSource in its finally block.
        previousRequest?.Cancel();
    }

    private async Task LoadSelectedDetailsAsync()
    {
        // Every selection change supersedes the previous detail request.
        CancelDetailsLoad();

        if (_resultsList.SelectedItem is not ExternalMealSummary selected)
        {
            ClearDetails();
            return;
        }

        var requestCts = new CancellationTokenSource();
        _detailsLoadCts = requestCts;

        var cancellationToken = requestCts.Token;

        // Do not leave the previous recipe available to the Save button.
        _selectedDetails = null;
        _saveButton.Enabled = false;
        _detailTitle.Text = "Loading recipe...";
        _detailMeta.Text = string.Empty;
        _ingredientsList.Items.Clear();
        _instructionsBox.Clear();
        _image.ImageLocation = null;

        try
        {
            var details = await _api.GetMealDetailsAsync(
                selected.Id,
                cancellationToken);

            // A response is allowed to update the UI only if it still belongs
            // to the currently selected recipe and the latest request.
            if (cancellationToken.IsCancellationRequested ||
                !ReferenceEquals(_detailsLoadCts, requestCts) ||
                _resultsList.SelectedItem is not ExternalMealSummary current ||
                current.Id != selected.Id)
            {
                return;
            }

            _selectedDetails = details;
            _detailTitle.Text = details.Name;

            _detailMeta.Text = string.Join(
                " • ",
                new[]
                {
                    details.Category,
                    details.Area
                }.Where(x => !string.IsNullOrWhiteSpace(x)));

            foreach (var ingredient in details.Ingredients)
            {
                _ingredientsList.Items.Add(
                    string.IsNullOrWhiteSpace(ingredient.MeasureText)
                        ? ingredient.Name
                        : $"{ingredient.MeasureText}  {ingredient.Name}");
            }

            _instructionsBox.Text =
                details.Instructions ?? "No instructions were supplied.";

            _image.ImageLocation = details.ImageUrl;
            _saveButton.Enabled = !_isSaving;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // A newer selection or search replaced this request.
        }
        catch (Exception ex)
        {
            // Ignore errors from an outdated request; only report the active one.
            if (cancellationToken.IsCancellationRequested ||
                !ReferenceEquals(_detailsLoadCts, requestCts))
            {
                return;
            }

            _selectedDetails = null;
            _detailTitle.Text = "Could not load recipe";

            MessageBox.Show(
                ex.Message,
                "Recipe details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (ReferenceEquals(_detailsLoadCts, requestCts))
            {
                _detailsLoadCts = null;
            }

            requestCts.Dispose();
        }
    }

    private async Task SaveSelectedRecipeAsync()
    {
        // Save a stable snapshot so a later selection change cannot change
        // which recipe this operation writes to the database.
        var detailsToSave = _selectedDetails;

        if (detailsToSave is null || _isSaving)
        {
            return;
        }

        _isSaving = true;
        _saveButton.Enabled = false;
        _saveButton.Text = "Saving...";

        try
        {
            var recipeId =
                await _repository.SaveOrUpdateAsync(detailsToSave);

            MessageBox.Show(
                $"'{detailsToSave.Name}' was saved to your recipe library (Recipe ID {recipeId}).",
                "Recipe saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The recipe could not be saved. Confirm that the database scripts have been run and the connection is configured.\n\n{ex.Message}",
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isSaving = false;
            _saveButton.Text = "Save to recipe library";
            _saveButton.Enabled = _selectedDetails is not null;
        }
    }

    private void ClearDetails()
    {
        _selectedDetails = null;
        _detailTitle.Text = "Select a recipe";
        _detailMeta.Text = string.Empty;
        _ingredientsList.Items.Clear();
        _instructionsBox.Clear();
        _image.ImageLocation = null;
        _saveButton.Enabled = false;
    }
}