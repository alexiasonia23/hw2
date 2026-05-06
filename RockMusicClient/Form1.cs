using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace RockMusicClient
{
    public partial class Form1 : Form
    {
        private readonly ApiService _api = new ApiService();
        private List<Band> _bands = new();
        private Band? _selected;

        // UI Components
        private DataGridView grid = new();
        private TextBox txtName = new(), txtGenre = new(), txtCountry = new(), txtYear = new();
        private CheckBox chkActive = new();
        private Button btnAdd = new(), btnUpdate = new(), btnDelete = new();
        private Label lblStatus = new();

        public Form1()
        {
            // --- EDITORIAL PALETTE ---
            var inkBlack = Color.FromArgb(25, 25, 25);
            var softBeige = Color.FromArgb(242, 238, 226); // Classic editorial beige
            var mutedGold = Color.FromArgb(180, 160, 120);

            Text = "ROCK MINIMALIST ARCHIVE // v1.0";
            Size = new Size(1100, 700);
            BackColor = softBeige;
            Font = new Font("Segoe UI", 9f);

            // Header - Playfair Display Style
            var title = new Label
            {
                Text = "BAND ARCHIVE",
                Dock = DockStyle.Top,
                Height = 100,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(40, 20, 0, 0),
                // Tries Playfair Display, falls back to Times New Roman
                Font = GetEditorialFont("Playfair Display", 28f, FontStyle.Bold | FontStyle.Italic),
                ForeColor = inkBlack
            };

            // Layout
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 700,
                IsSplitterFixed = true,
                Padding = new Padding(20, 0, 20, 20)
            };
            split.Panel2.BackColor = Color.FromArgb(235, 230, 215); // Slightly darker beige for form contrast

            // --- REFINED TABLE (Minimalist Lines) ---
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = softBeige;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; // Only horizontal lines
            grid.GridColor = Color.FromArgb(210, 205, 190); // Subtle beige lines
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.RowTemplate.Height = 45;

            // Table Header Styling
            grid.ColumnHeadersDefaultCellStyle.BackColor = softBeige;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gray;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = softBeige;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Table Row Styling
            grid.DefaultCellStyle.BackColor = softBeige;
            grid.DefaultCellStyle.ForeColor = inkBlack;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 220, 200);
            grid.DefaultCellStyle.SelectionForeColor = inkBlack;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10f);

            grid.SelectionChanged += Grid_SelectionChanged;

            // Form Panel (Right)
            var formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                FlowDirection = FlowDirection.TopDown
            };

            // Labels & Custom Inputs
            AddEditorialField(formPanel, "BAND NAME", txtName = CreateInput(250));
            AddEditorialField(formPanel, "GENRE", txtGenre = CreateInput(250));
            AddEditorialField(formPanel, "ORIGIN", txtCountry = CreateInput(250));
            AddEditorialField(formPanel, "ESTABLISHED", txtYear = CreateInput(100));

            chkActive = new CheckBox { Text = "CURRENTLY ACTIVE", Font = new Font("Segoe UI", 7f, FontStyle.Bold), Margin = new Padding(0, 20, 0, 20), AutoSize = true };
            formPanel.Controls.Add(chkActive);

            // Buttons
            btnAdd = CreateBtn("CATALOG ENTRY", inkBlack, softBeige);
            btnUpdate = CreateBtn("UPDATE ARCHIVE", Color.Gray, Color.White);
            btnDelete = CreateBtn("REMOVE FROM RECORDS", Color.Maroon, Color.White);

            formPanel.Controls.Add(btnAdd);
            formPanel.Controls.Add(btnUpdate);
            formPanel.Controls.Add(btnDelete);

            // Status Bar
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 30;
            lblStatus.Text = "  System Initialized";
            lblStatus.BackColor = softBeige;
            lblStatus.ForeColor = Color.Gray;

            // Assembly
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(formPanel);
            Controls.Add(split);
            Controls.Add(title);
            Controls.Add(lblStatus);

            // Events
            btnAdd.Click += async (s, e) => await AddAsync();
            btnUpdate.Click += async (s, e) => await UpdateAsync();
            btnDelete.Click += async (s, e) => await DeleteAsync();
            Load += async (s, e) => await LoadAllAsync();
        }

        // --- STYLING HELPERS ---

        private Font GetEditorialFont(string name, float size, FontStyle style)
        {
            using (Font testFont = new Font(name, size, style))
            {
                if (testFont.Name == name) return new Font(name, size, style);
                return new Font("Times New Roman", size, style); // Editorial fallback
            }
        }

        private void AddEditorialField(Control panel, string labelText, Control input)
        {
            panel.Controls.Add(new Label { Text = labelText, Font = new Font("Segoe UI", 7f, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Margin = new Padding(0, 15, 0, 2) });
            panel.Controls.Add(input);
        }

        private TextBox CreateInput(int w) => new TextBox { Width = w, Font = new Font("Segoe UI", 11f), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(250, 248, 240) };

        private Button CreateBtn(string t, Color b, Color f) => new Button
        {
            Text = t,
            Width = 250,
            Height = 45,
            FlatStyle = FlatStyle.Flat,
            BackColor = b,
            ForeColor = f,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            Margin = new Padding(0, 5, 0, 0),
            FlatAppearance = { BorderSize = 0 }
        };

        // --- DATA LOGIC ---

        private async Task LoadAllAsync()
        {
            try
            {
                SetStatus("Retrieving archive...");
                _bands = await _api.GetAllAsync();
                grid.DataSource = null;
                grid.DataSource = _bands;
                if (grid.Columns["Id"] != null) grid.Columns["Id"].Visible = false;
                SetStatus($"{_bands.Count} Records in Archive");
            }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private async Task AddAsync()
        {
            if (!ValidateInputs(out var b)) return;
            try { await _api.CreateAsync(b!); ClearForm(); await LoadAllAsync(); SetStatus("Entry cataloged."); }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private async Task UpdateAsync()
        {
            if (_selected == null) return;
            if (!ValidateInputs(out var b)) return;
            b!.Id = _selected.Id;
            try { await _api.UpdateAsync(b); ClearForm(); await LoadAllAsync(); SetStatus("Archive updated."); }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private async Task DeleteAsync()
        {
            if (_selected == null) return;
            if (MessageBox.Show($"Remove '{_selected.Name}'?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { await _api.DeleteAsync(_selected.Id); ClearForm(); await LoadAllAsync(); SetStatus("Entry removed."); }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is Band b)
            {
                _selected = b;
                txtName.Text = b.Name; txtGenre.Text = b.Genre;
                txtCountry.Text = b.Country; txtYear.Text = b.FormedYear.ToString();
                chkActive.Checked = b.IsActive;
            }
        }

        private bool ValidateInputs(out Band? band)
        {
            band = null;
            if (string.IsNullOrWhiteSpace(txtName.Text) || !int.TryParse(txtYear.Text, out int yr)) return false;
            band = new Band { Name = txtName.Text.Trim(), Genre = txtGenre.Text.Trim(), Country = txtCountry.Text.Trim(), FormedYear = yr, IsActive = chkActive.Checked };
            return true;
        }

        private void ClearForm() { _selected = null; txtName.Clear(); txtGenre.Clear(); txtCountry.Clear(); txtYear.Clear(); chkActive.Checked = false; }
        private void SetStatus(string msg) => lblStatus.Text = "  " + msg;
    }
}