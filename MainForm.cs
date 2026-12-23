using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClientServiceARM
{
    public sealed class MainForm : Form
    {
        private const string Accepted = "принято";
        private const string Resolved = "решено";

        private readonly Color _ink = Color.FromArgb(31, 41, 55);
        private readonly Color _muted = Color.FromArgb(107, 114, 128);
        private readonly Color _line = Color.FromArgb(229, 231, 235);
        private readonly Color _primary = Color.FromArgb(37, 99, 235);
        private readonly Color _green = Color.FromArgb(21, 128, 61);
        private readonly Color _amber = Color.FromArgb(180, 83, 9);

        private readonly List<Consultation> _items;

        private readonly TextBox _txtSearch = new();
        private readonly DataGridView _grid = new();
        private readonly Label _lblCount = new();
        private readonly Panel _addPanel = new();
        private readonly TextBox _txtPerson = new();
        private readonly TextBox _txtQuestion = new();
        private readonly DateTimePicker _dtDate = new();
        private readonly ComboBox _cmbStatus = new();

        public MainForm()
        {
            _items = Store.Load();
            BuildUi();
            RefreshGrid();
        }

        private void BuildUi()
        {
            Text = "АРМ специалиста клиентской службы";
            ClientSize = new Size(980, 640);
            MinimumSize = new Size(820, 520);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.FromArgb(245, 246, 248);

            var header = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Color.White };
            header.Controls.Add(new Label
            {
                Text = "АРМ специалиста клиентской службы",
                Font = new Font("Segoe UI Semibold", 13f),
                ForeColor = _ink,
                AutoSize = true,
                Location = new Point(16, 8)
            });
            header.Controls.Add(new Label
            {
                Text = "Журнал консультаций граждан",
                ForeColor = _muted,
                AutoSize = true,
                Location = new Point(18, 38)
            });

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            toolbar.Paint += (_, e) =>
                e.Graphics.DrawLine(new Pen(_line), 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);

            var searchBox = new Panel { Dock = DockStyle.Fill };
            searchBox.Controls.Add(new Label
            {
                Text = "Поиск:",
                AutoSize = true,
                ForeColor = _ink,
                Location = new Point(16, 16)
            });
            _txtSearch.Location = new Point(78, 12);
            _txtSearch.Width = 300;
            _txtSearch.PlaceholderText = "ФИО или вопрос";
            _txtSearch.TextChanged += (_, _) => RefreshGrid();
            searchBox.Controls.Add(_txtSearch);
            toolbar.Controls.Add(searchBox);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 340,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 10, 10, 0)
            };
            var btnAdd = MakeButton("Добавить", 104, primary: true);
            var btnView = MakeButton("Посмотреть", 108);
            var btnDelete = MakeButton("Удалить", 88);
            btnAdd.Click += (_, _) => ShowAddPanel();
            btnView.Click += (_, _) => ViewSelected();
            btnDelete.Click += (_, _) => DeleteSelected();
            buttons.Controls.Add(btnDelete);
            buttons.Controls.Add(btnView);
            buttons.Controls.Add(btnAdd);
            toolbar.Controls.Add(buttons);

            BuildAddPanel();

            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 12, 16, 6) };
            BuildGrid();
            _lblCount.AutoSize = false;
            _lblCount.Dock = DockStyle.Bottom;
            _lblCount.Height = 26;
            _lblCount.TextAlign = ContentAlignment.MiddleLeft;
            _lblCount.ForeColor = _muted;
            gridHost.Controls.Add(_grid);
            gridHost.Controls.Add(_lblCount);

            Controls.Add(gridHost);
            Controls.Add(_addPanel);
            Controls.Add(toolbar);
            Controls.Add(header);

            KeyPreview = true;
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape && _addPanel.Visible) HideAddPanel();
            };
        }

        private void BuildGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowHeadersVisible = false;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.FixedSingle;
            _grid.GridColor = _line;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersHeight = 38;
            _grid.RowTemplate.Height = 32;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = _ink,
                Font = new Font("Segoe UI Semibold", 9.5f),
                SelectionBackColor = Color.FromArgb(243, 244, 246),
                SelectionForeColor = _ink,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            _grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = _ink,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = _ink,
                Padding = new Padding(8, 4, 0, 4)
            };

            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            _grid.Columns.Add(Column("Person", "Кто пришёл", 60));
            _grid.Columns.Add(Column("Date", "Дата", 26));
            _grid.Columns.Add(Column("Question", "Вопрос", 120));
            _grid.Columns.Add(Column("Status", "Статус", 34));

            _grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) ViewSelected();
            };
            _grid.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Delete) DeleteSelected();
            };
        }

        private static DataGridViewTextBoxColumn Column(string name, string header, int weight) =>
            new()
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.False }
            };

        private void BuildAddPanel()
        {
            _addPanel.Dock = DockStyle.Bottom;
            _addPanel.Height = 150;
            _addPanel.BackColor = Color.White;
            _addPanel.Visible = false;
            _addPanel.Paint += (_, e) =>
                e.Graphics.DrawLine(new Pen(_line), 0, 0, _addPanel.Width, 0);

            _addPanel.Controls.Add(FieldLabel("Новая консультация", 16, 10, bold: true, color: _ink));
            _addPanel.Controls.Add(FieldLabel("Кто пришёл:", 16, 46));
            _txtPerson.Location = new Point(112, 42);
            _txtPerson.Width = 250;
            _txtPerson.PlaceholderText = "Фамилия Имя";
            _addPanel.Controls.Add(_txtPerson);

            _addPanel.Controls.Add(FieldLabel("Дата:", 382, 46));
            _dtDate.Location = new Point(432, 42);
            _dtDate.Width = 120;
            _dtDate.Format = DateTimePickerFormat.Custom;
            _dtDate.CustomFormat = "dd.MM.yyyy";
            _addPanel.Controls.Add(_dtDate);

            _addPanel.Controls.Add(FieldLabel("Статус:", 572, 46));
            _cmbStatus.Location = new Point(634, 42);
            _cmbStatus.Width = 140;
            _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbStatus.Items.AddRange(new object[] { Accepted, Resolved });
            _cmbStatus.SelectedIndex = 0;
            _addPanel.Controls.Add(_cmbStatus);

            _addPanel.Controls.Add(FieldLabel("Вопрос:", 16, 84));
            _txtQuestion.Location = new Point(112, 80);
            _txtQuestion.Width = 758;
            _txtQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _addPanel.Controls.Add(_txtQuestion);

            var btnSave = MakeButton("Сохранить", 110, primary: true);
            btnSave.Location = new Point(112, 104);
            btnSave.Margin = Padding.Empty;
            btnSave.Click += (_, _) => SaveNew();

            var btnCancel = MakeButton("Отмена", 110);
            btnCancel.Location = new Point(230, 104);
            btnCancel.Margin = Padding.Empty;
            btnCancel.Click += (_, _) => HideAddPanel();

            _addPanel.Controls.Add(btnSave);
            _addPanel.Controls.Add(btnCancel);
        }

        private Label FieldLabel(string text, int x, int y, bool bold = false, Color? color = null) =>
            new()
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                ForeColor = color ?? _muted,
                Font = new Font("Segoe UI", 9.5f, bold ? FontStyle.Bold : FontStyle.Regular)
            };

        private Button MakeButton(string text, int width, bool primary = false)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = primary ? _primary : Color.White,
                ForeColor = primary ? Color.White : _ink,
                Margin = new Padding(6, 0, 0, 0)
            };
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            return button;
        }

        private void RefreshGrid()
        {
            string query = _txtSearch.Text.Trim().ToLowerInvariant();

            var view = _items
                .Where(c => query.Length == 0
                            || c.Person.ToLowerInvariant().Contains(query)
                            || c.Question.ToLowerInvariant().Contains(query)
                            || c.Status.ToLowerInvariant().Contains(query)
                            || c.Date.ToString("dd.MM.yyyy").Contains(query))
                .OrderByDescending(c => c.Date)
                .ThenByDescending(c => c.Id)
                .ToList();

            _grid.Rows.Clear();
            foreach (var c in view)
            {
                int index = _grid.Rows.Add(c.Id, c.Person, c.Date.ToString("dd.MM.yyyy"), c.Question, c.Status);
                var row = _grid.Rows[index];
                row.Cells[3].ToolTipText = c.Question;
                row.Cells[4].Style.ForeColor = c.Status == Resolved ? _green : _amber;
            }

            _lblCount.Text = view.Count == _items.Count
                ? $"Всего записей: {_items.Count}"
                : $"Найдено: {view.Count} из {_items.Count}";

            if (_items.Count == 0 && query.Length == 0)
                _lblCount.Text = "Записей пока нет. Нажмите «Добавить».";
        }

        private void ShowAddPanel()
        {
            _txtPerson.Clear();
            _txtQuestion.Clear();
            _dtDate.Value = DateTime.Today;
            _cmbStatus.SelectedIndex = 0;
            _addPanel.Visible = true;
            _txtPerson.Focus();
        }

        private void HideAddPanel()
        {
            _addPanel.Visible = false;
        }

        private void SaveNew()
        {
            if (_txtPerson.Text.Trim().Length == 0 || _txtQuestion.Text.Trim().Length == 0)
            {
                MessageBox.Show(this,
                    "Заполните ФИО и вопрос.",
                    "Не всё заполнено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _items.Add(new Consultation
            {
                Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1,
                Person = _txtPerson.Text.Trim(),
                Date = DateTime.SpecifyKind(_dtDate.Value.Date, DateTimeKind.Unspecified),
                Question = _txtQuestion.Text.Trim(),
                Status = _cmbStatus.SelectedItem?.ToString() ?? Accepted
            });

            Store.Save(_items);
            HideAddPanel();
            RefreshGrid();
            _txtSearch.Clear();
            _txtSearch.Focus();
        }

        private Consultation? Selected()
        {
            if (_grid.CurrentRow == null) return null;
            int id = Convert.ToInt32(_grid.CurrentRow.Cells[0].Value);
            return _items.FirstOrDefault(x => x.Id == id);
        }

        private void ViewSelected()
        {
            var item = Selected();
            if (item == null)
            {
                MessageBox.Show(this, "Выберите запись в журнале.", "Посмотреть",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(this,
                $"Кто пришёл: {item.Person}\n" +
                $"Дата: {item.Date:dd.MM.yyyy}\n" +
                $"Вопрос: {item.Question}\n" +
                $"Статус: {item.Status}",
                "Консультация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DeleteSelected()
        {
            var item = Selected();
            if (item == null)
            {
                MessageBox.Show(this, "Выберите запись в журнале.", "Удалить",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show(this,
                $"Удалить запись «{item.Person}»?",
                "Удалить",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            _items.Remove(item);
            Store.Save(_items);
            RefreshGrid();
        }
    }
}
