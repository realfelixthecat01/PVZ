// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;
using PVZ.Player;

namespace PVZ
{
    public partial class Form1 : Form
    {
        private readonly List<TaskbookTaskDto> _tasks = new();
        private readonly List<Button> _taskTabButtons = new();
        private readonly List<Button> _taskRemoveButtons = new();
        private readonly List<string?> _taskProblems = new();
        private int _currentTaskIndex;
        private bool _suppressUiSync;
        private bool _showPassword;

        private FlowLayoutPanel _testsFlow = null!;
        private Panel _taskTabsScroll = null!;
        private Panel _headerPanel = null!;
        private Panel _headerAccent = null!;
        private Label _headerEyebrow = null!;
        private Label _headerTitle = null!;
        private Label _headerSubtitle = null!;
        private FlowLayoutPanel _taskTabsFlow = null!;
        private Panel _kindHintPanel = null!;
        private Panel _kindHintAccent = null!;
        private Label _kindHintLabel = null!;
        private Button _btnInsertBlank = null!;
        private Panel _descriptionCard = null!;
        private Panel _footerPanel = null!;
        private Label _footerSectionLabel = null!;
        private Button _btnTogglePassword = null!;
        private Label _itemsCountLabel = null!;
        private bool _layingOutTests;
        private TaskbookCompilerFlags _allowedCompilers = TaskbookCompilerFlags.All;
        private BuilderThemeMode _themeMode = BuilderThemeMode.Dark;
        private Button _btnAllowedCompilers = null!;
        private Button _btnColorScheme = null!;
        private Color _canvasColor = Color.FromArgb(13, 17, 27);
        private Color _surfaceColor = Color.FromArgb(21, 27, 42);
        private Color _raisedSurfaceColor = Color.FromArgb(30, 38, 56);
        private Color _inkColor = Color.FromArgb(226, 232, 240);
        private Color _mutedColor = Color.FromArgb(148, 163, 184);
        private Color _borderColor = Color.FromArgb(55, 65, 95);
        private Color _accentColor = Color.FromArgb(99, 102, 241);

        private const int TaskTabRowHeight = 32;
        private const string TestRemoveButtonTag = "test-remove";
        private const string TestHeaderName = "testHeader";
        private const string TestOutputHeaderName = "testOutputHeader";
        private const string TestInputName = "testInput";
        private const string TestOutputName = "testOutput";
        private const string TestShowName = "testShow";
        private const string TestPointsLabelName = "testPointsLabel";
        private const string TestPointsName = "testPoints";
        private const string BlankHeaderName = "blankHeader";
        private const string BlankContextName = "blankContext";
        private const string BlankAnswerLabelName = "blankAnswerLabel";
        private const string BlankAnswerName = "blankAnswer";
        private const string BlankPointsLabelName = "blankPointsLabel";
        private const string BlankPointsName = "blankPoints";
        private const string BlankShowName = "blankShow";
        private const string OptionHeaderName = "optionHeader";
        private const string OptionTextName = "optionText";
        private const string OptionCorrectName = "optionCorrect";
        private const string OptionPointsLabelName = "optionPointsLabel";
        private const string OptionPointsName = "optionPoints";
        private const string PairHeaderName = "pairHeader";
        private const string PairLeftLabelName = "pairLeftLabel";
        private const string PairRightLabelName = "pairRightLabel";
        private const string PairArrowName = "pairArrow";
        private const string PairLeftName = "pairLeft";
        private const string PairRightName = "pairRight";
        private const string PairPointsLabelName = "pairPointsLabel";
        private const string PairPointsName = "pairPoints";

        private static readonly (TaskbookTaskKind Kind, string Caption)[] KindChips =
        [
            (TaskbookTaskKind.CodeTests, "Код и тесты"),
            (TaskbookTaskKind.FillInBlanks, "Пропуски «_»"),
            (TaskbookTaskKind.Choice, "Выбор ответа"),
            (TaskbookTaskKind.Matching, "Соответствие"),
            (TaskbookTaskKind.ShortAnswer, "Короткий ответ"),
        ];

        private Button _btnLoadTaskbook = null!;
        private Button _btnDuplicateTask = null!;
        private FlowLayoutPanel _kindChips = null!;
        private readonly List<Button> _kindChipButtons = new();
        private Label _statusLabel = null!;
        private Label _taskPointsLabel = null!;
        private readonly ToolTip _tabsTip = new();

        public Form1()
        {
            InitializeComponent();
            PvzFormIcon.TryApply(this);
            var settings = BuilderThemePreferences.Load(out var settingsWarning);
            _themeMode = settings.Mode;
            _accentColor = Color.FromArgb(settings.AccentArgb);
            SetThemeColors();
            if (settingsWarning != null)
                MessageBox.Show(settingsWarning, "Настройки темы", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            MinimumSize = new Size(1160, 730);
            ClientSize = new Size(1220, 760);
            AutoScroll = true;
            BackColor = _canvasColor;
            ForeColor = _inkColor;
            Font = new Font("Segoe UI", 9.5F);
            SetupUi();
            Resize += (_, _) => LayoutEditor();
            PvzTheme.FitToScreen(this);
            WireEvents();

            var firstTask = new TaskbookTaskDto
            {
                Description = textBox1.Text,
                BonusPointsForAllTests = ParseIntOrDefault(textBox5.Text, 10),
            };
            firstTask.Tests.Add(new TestCaseDto
            {
                Input = textBox2.Text,
                Output = textBox3.Text,
                ShowToStudent = checkBox4.Checked,
                Points = ParseIntOrDefault(textBox6.Text, 25),
            });
            _tasks.Add(firstTask);

            panel4.Parent?.Controls.Remove(panel4);
            panel4.Dispose();

            RebuildTaskTabs();
            LoadTaskToUi(0);
        }

        private Color SuccessColor => _themeMode == BuilderThemeMode.Light
            ? Color.FromArgb(22, 163, 74)
            : Color.FromArgb(74, 222, 128);

        private Color WarningColor => _themeMode == BuilderThemeMode.Light
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(248, 113, 113);

        private void SetupUi()
        {
            textBox4.PasswordChar = '•';
            textBox1.PlaceholderText = "Введите условие задачи...";
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 10.5F);
            label1.Text = "УСЛОВИЕ ЗАДАЧИ";
            label2.Text = "ТЕСТОВЫЕ ПРИМЕРЫ";
            button2.Text = "+  Добавить тест";
            button4.Text = "+ Задача";
            button1.Text = "Создать задачник";

            button3.Visible = false;
            panel1.BorderStyle = BorderStyle.None;
            panel1.BackColor = _raisedSurfaceColor;
            AttachBorder(panel1, () => _borderColor);

            panel2.BorderStyle = BorderStyle.None;
            panel2.BackColor = _surfaceColor;
            AttachBorder(panel2, () => _borderColor);

            panel3.BorderStyle = BorderStyle.None;
            panel3.BackColor = _raisedSurfaceColor;
            AttachBorder(panel3, () => _borderColor);

            _descriptionCard = new Panel
            {
                Name = "descriptionCard",
                BackColor = _surfaceColor,
                Padding = new Padding(10),
            };
            AttachBorder(_descriptionCard, () => _borderColor);
            panel2.Controls.Remove(textBox1);
            _descriptionCard.Controls.Add(textBox1);
            panel2.Controls.Add(_descriptionCard);

            _headerPanel = new Panel { Name = "headerPanel", BackColor = _canvasColor };
            _headerAccent = new Panel { Name = "headerAccent", BackColor = _accentColor };
            _headerEyebrow = new Label
            {
                Name = "headerEyebrow",
                Text = "КОНСТРУКТОР ЗАДАЧНИКОВ",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _accentColor,
            };
            _headerTitle = new Label
            {
                Name = "headerTitle",
                Text = "Пункт выдачи задач",
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = _inkColor,
            };
            _headerSubtitle = new Label
            {
                Name = "headerSubtitle",
                Text = "Соберите задания, настройте критерии оценки и выберите способ выдачи ученикам",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _mutedColor,
            };

            _btnLoadTaskbook = new Button
            {
                Name = "headerSecondaryBtn",
                Text = "Открыть .pvz",
                Size = new Size(124, 34),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            };
            _btnLoadTaskbook.Click += (_, _) => OnLoadTaskbook();
            _tabsTip.SetToolTip(_btnLoadTaskbook, "Загрузить существующий файл .pvz для правки");

            _btnColorScheme = new Button
            {
                Name = "headerSecondaryBtn",
                Text = "Тема",
                Size = new Size(88, 34),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            };
            _btnColorScheme.Click += (_, _) =>
            {
                if (!BuilderSettingsDialogs.TryPickColorScheme(
                        this,
                        _themeMode,
                        _accentColor,
                        out var mode,
                        out var accent))
                    return;

                ApplyBuilderTheme(mode, accent);
            };
            _tabsTip.SetToolTip(_btnColorScheme, "Сменить светлую/тёмную тему и акцентный цвет");

            _headerPanel.Controls.AddRange([_headerAccent, _headerEyebrow, _headerTitle, _headerSubtitle, _btnLoadTaskbook, _btnColorScheme]);
            Controls.Add(_headerPanel);

            _taskTabsScroll = new Panel
            {
                Location = new Point(10, 6),
                Size = new Size(panel1.Width - 220, 34),
                AutoScroll = true,
                BackColor = _raisedSurfaceColor,
            };
            _taskTabsFlow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = _raisedSurfaceColor,
            };
            _taskTabsScroll.Controls.Add(_taskTabsFlow);
            panel1.Controls.Add(_taskTabsScroll);

            _btnDuplicateTask = new Button
            {
                Name = "duplicateTask",
                Text = "Дублировать",
                Size = new Size(106, 30),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            };
            _btnDuplicateTask.Click += (_, _) => DuplicateCurrentTask();
            _tabsTip.SetToolTip(_btnDuplicateTask, "Создать копию текущей задачи");
            _tabsTip.SetToolTip(button4, "Добавить новую задачу в задачник");
            panel1.Controls.Add(_btnDuplicateTask);

            _kindChips = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
            };
            for (var i = 0; i < KindChips.Length; i++)
            {
                var kind = KindChips[i].Kind;
                var chip = new Button
                {
                    Name = "kindChip",
                    Text = KindChips[i].Caption,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 6, 0),
                    Padding = new Padding(10, 4, 10, 4),
                    Height = 28,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                };
                chip.FlatAppearance.BorderSize = 1;
                chip.Click += (_, _) => SetTaskKind(kind);
                _kindChipButtons.Add(chip);
                _kindChips.Controls.Add(chip);
            }
            panel2.Controls.Add(_kindChips);

            _kindHintPanel = new Panel
            {
                Name = "kindHintPanel",
                BackColor = _raisedSurfaceColor,
            };
            AttachBorder(_kindHintPanel, () => _borderColor);
            _kindHintAccent = new Panel
            {
                Name = "kindHintAccent",
                BackColor = _accentColor,
            };
            _kindHintLabel = new Label
            {
                Name = "kindHintLabel",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = _mutedColor,
            };
            _btnInsertBlank = new Button
            {
                Name = "insertBlankBtn",
                Text = "Вставить «_»",
                Size = new Size(106, 26),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Visible = false,
            };
            _btnInsertBlank.Click += (_, _) => InsertBlankAtCursor();
            _tabsTip.SetToolTip(_btnInsertBlank, "Вставить пропуск «_» в текущую позицию курсора");
            _kindHintPanel.Controls.AddRange([_kindHintAccent, _kindHintLabel, _btnInsertBlank]);
            panel2.Controls.Add(_kindHintPanel);

            _taskPointsLabel = new Label
            {
                Name = "taskPointsLabel",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _mutedColor,
            };
            panel2.Controls.Add(_taskPointsLabel);

            _itemsCountLabel = new Label
            {
                Name = "itemsCountLabel",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _mutedColor,
            };
            panel2.Controls.Add(_itemsCountLabel);

            _testsFlow = new FlowLayoutPanel
            {
                Location = new Point(10, 10),
                Size = new Size(336, panel3.Height - button2.Height - 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = _raisedSurfaceColor,
            };
            _testsFlow.HorizontalScroll.Enabled = false;
            _testsFlow.HorizontalScroll.Visible = false;
            _testsFlow.Resize += (_, _) => LayoutTestPanels();
            _testsFlow.ControlAdded += (_, _) => ScheduleLayoutTestPanels();
            _testsFlow.ControlRemoved += (_, _) => ScheduleLayoutTestPanels();
            panel3.Controls.Add(_testsFlow);

            _footerPanel = new Panel
            {
                Name = "footerPanel",
                BackColor = _surfaceColor,
            };
            AttachBorder(_footerPanel, () => _borderColor);

            _footerSectionLabel = new Label
            {
                Name = "footerSectionLabel",
                Text = "НАСТРОЙКИ ЗАДАЧНИКА",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = _mutedColor,
            };

            _btnTogglePassword = new Button
            {
                Name = "togglePasswordBtn",
                Text = "Показать",
                Size = new Size(76, 28),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 8.5F),
            };
            _btnTogglePassword.Click += (_, _) =>
            {
                _showPassword = !_showPassword;
                textBox4.PasswordChar = _showPassword ? '\0' : '•';
                _btnTogglePassword.Text = _showPassword ? "Скрыть" : "Показать";
            };

            _btnAllowedCompilers = new Button
            {
                Name = "compilersBtn",
                AutoSize = false,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            };
            _btnAllowedCompilers.Click += (_, _) =>
            {
                var allowed = _allowedCompilers;
                if (!BuilderSettingsDialogs.TryPickAllowedCompilers(this, ref allowed))
                    return;

                _allowedCompilers = allowed;
                UpdateAllowedCompilersButtonText();
            };

            _statusLabel = new Label
            {
                Name = "statusLabel",
                AutoSize = false,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Cursor = Cursors.Hand,
            };
            _statusLabel.Click += (_, _) => JumpToFirstProblemTask();

            label3.Text = "Пароль учителя:";
            textBox4.PlaceholderText = "придумайте пароль";
            _tabsTip.SetToolTip(textBox4, "Защищает файл .pvz от редактирования. Ученикам этот пароль не нужен.");
            checkBox1.Text = "Окно поверх остальных";
            checkBox2.Text = "Полный экран";
            checkBox3.Text = "Задачи открывать по порядку";
            checkBox5.Text = "Скрыть проводник на время работы";

            Controls.Remove(label3);
            Controls.Remove(textBox4);
            Controls.Remove(checkBox1);
            Controls.Remove(checkBox2);
            Controls.Remove(checkBox3);
            Controls.Remove(checkBox5);
            Controls.Remove(button1);

            _footerPanel.Controls.AddRange([
                _footerSectionLabel,
                label3,
                textBox4,
                _btnTogglePassword,
                checkBox1,
                checkBox2,
                checkBox3,
                checkBox5,
                _btnAllowedCompilers,
                button1,
                _statusLabel,
            ]);
            Controls.Add(_footerPanel);

            UpdateAllowedCompilersButtonText();
            StyleEditorControls(this);
            LayoutEditor();
            _headerPanel.BringToFront();
        }

        private void AttachBorder(Panel panel, Func<Color> colorProvider)
        {
            panel.Paint += (sender, e) =>
            {
                if (sender is not Panel target || target.Width < 2 || target.Height < 2)
                    return;

                using var pen = new Pen(colorProvider(), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, target.Width - 1, target.Height - 1);
            };
        }

        private void UpdateAllowedCompilersButtonText()
        {
            _btnAllowedCompilers.Text = _allowedCompilers switch
            {
                TaskbookCompilerFlags.Python => "Языки: только Python",
                TaskbookCompilerFlags.PascalAbc => "Языки: только PascalABC",
                _ => "Языки: Python и PascalABC",
            };
        }

        private void InsertBlankAtCursor()
        {
            var position = Math.Clamp(textBox1.SelectionStart, 0, textBox1.Text.Length);
            var needSpaceBefore = position > 0 && !char.IsWhiteSpace(textBox1.Text[position - 1]);
            var needSpaceAfter = position < textBox1.Text.Length && !char.IsWhiteSpace(textBox1.Text[position]);
            var token = (needSpaceBefore ? " " : "") + "_" + (needSpaceAfter ? " " : "");
            textBox1.SelectedText = token;
            textBox1.Focus();
        }

        private void LayoutEditor()
        {
            if (_taskTabsScroll == null || _testsFlow == null)
                return;

            const int margin = 16;
            const int gap = 10;
            const int headerHeight = 68;
            const int tabsHeight = 44;
            const int footerHeight = 122;
            const int testsWidth = 356;

            var contentWidth = Math.Max(760, ClientSize.Width - margin * 2);
            var headerTop = margin;
            var tabsTop = headerTop + headerHeight + gap;
            var contentTop = tabsTop + tabsHeight + gap;
            var contentHeight = Math.Max(310, ClientSize.Height - contentTop - footerHeight - gap - margin);

            _headerPanel.SetBounds(margin, headerTop, contentWidth, headerHeight);
            _headerAccent.SetBounds(0, 8, 4, 52);
            _headerEyebrow.Location = new Point(16, 2);
            _headerTitle.Location = new Point(14, 15);
            _headerSubtitle.Location = new Point(16, 46);
            _btnColorScheme.SetBounds(contentWidth - _btnColorScheme.Width, 16, _btnColorScheme.Width, 34);
            _btnLoadTaskbook.SetBounds(_btnColorScheme.Left - _btnLoadTaskbook.Width - 8, 16, _btnLoadTaskbook.Width, 34);

            panel1.SetBounds(margin, tabsTop, contentWidth, tabsHeight);
            button4.SetBounds(panel1.ClientSize.Width - 102, 7, 92, 30);
            _btnDuplicateTask.SetBounds(button4.Left - 114, 7, 106, 30);
            _taskTabsScroll.SetBounds(10, 6, Math.Max(120, _btnDuplicateTask.Left - 20), 32);

            panel2.SetBounds(margin, contentTop, contentWidth, contentHeight);

            const int pad = 16;
            var testsLeft = panel2.ClientSize.Width - testsWidth - pad;
            var leftPaneWidth = Math.Max(260, testsLeft - pad - 16);

            _kindChips.PerformLayout();
            _kindChips.Location = new Point(
                Math.Max(pad + 180, testsLeft - 16 - _kindChips.Width),
                10);
            label1.SetBounds(pad, 14, Math.Max(120, _kindChips.Left - pad - 10), 22);

            const int hintTop = 44;
            const int hintHeight = 36;
            _kindHintPanel.SetBounds(pad, hintTop, leftPaneWidth, hintHeight);
            _kindHintAccent.SetBounds(0, 0, 3, hintHeight);
            if (_btnInsertBlank.Visible)
            {
                _btnInsertBlank.SetBounds(leftPaneWidth - _btnInsertBlank.Width - 8, 5, _btnInsertBlank.Width, 26);
                _kindHintLabel.SetBounds(12, 4, Math.Max(100, _btnInsertBlank.Left - 18), hintHeight - 8);
            }
            else
            {
                _kindHintLabel.SetBounds(12, 4, Math.Max(100, leftPaneWidth - 20), hintHeight - 8);
            }

            var descTop = hintTop + hintHeight + 10;
            var descHeight = Math.Max(140, panel2.ClientSize.Height - descTop - 36);
            _descriptionCard.SetBounds(pad, descTop, leftPaneWidth, descHeight);
            textBox1.SetBounds(10, 10, Math.Max(120, _descriptionCard.ClientSize.Width - 20), Math.Max(100, _descriptionCard.ClientSize.Height - 20));
            _taskPointsLabel.Location = new Point(pad, panel2.ClientSize.Height - 26);

            label2.SetBounds(testsLeft, 14, testsWidth - 70, 22);
            _itemsCountLabel.Location = new Point(panel2.ClientSize.Width - pad - _itemsCountLabel.Width, 16);

            panel3.SetBounds(testsLeft, hintTop, testsWidth, panel2.ClientSize.Height - hintTop - 48);
            _testsFlow.SetBounds(10, 10, panel3.ClientSize.Width - 20, Math.Max(100, panel3.ClientSize.Height - 62));
            button2.SetBounds(10, panel3.ClientSize.Height - 44, panel3.ClientSize.Width - 20, 34);

            textBox5.SetBounds(panel2.ClientSize.Width - pad - 54, panel2.ClientSize.Height - 38, 54, 26);
            label4.SetBounds(testsLeft, panel2.ClientSize.Height - 35, Math.Max(120, textBox5.Left - testsLeft - 8), 22);

            var footerTop = panel2.Bottom + gap;
            _footerPanel.SetBounds(margin, footerTop, contentWidth, footerHeight);
            _footerSectionLabel.Location = new Point(pad, 10);

            label3.SetBounds(pad, 36, 126, 24);
            textBox4.SetBounds(pad + 130, 33, 140, 28);
            _btnTogglePassword.SetBounds(textBox4.Right + 6, 33, 76, 28);
            checkBox1.SetBounds(pad, 68, 195, 22);
            checkBox2.SetBounds(pad + 205, 68, 145, 22);

            var midX = pad + 372;
            checkBox3.SetBounds(midX, 36, 290, 22);
            checkBox5.SetBounds(midX, 68, 290, 22);

            button1.SetBounds(_footerPanel.ClientSize.Width - pad - 216, 28, 216, 44);
            _btnAllowedCompilers.SetBounds(button1.Left - 224, 34, 210, 32);

            _statusLabel.SetBounds(pad, 92, Math.Max(220, _footerPanel.ClientSize.Width - pad * 2), 22);

            LayoutTaskTabsScroll();
            LayoutTestPanels();
        }

        private void StyleEditorControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name is not ("headerEyebrow" or "headerTitle" or "headerSubtitle"
                    or "kindChip" or "statusLabel" or "taskPointsLabel" or "duplicateTask"
                    or "headerSecondaryBtn" or "kindHintLabel" or "insertBlankBtn"
                    or "footerSectionLabel" or "togglePasswordBtn" or "compilersBtn"
                    or "itemsCountLabel")
                    && control != textBox1)
                {
                    control.Font = new Font("Segoe UI", 9.5F);
                }

                control.ForeColor = _inkColor;

                switch (control)
                {
                    case TextBox textBox:
                        textBox.BorderStyle = textBox == textBox1 ? BorderStyle.None : BorderStyle.FixedSingle;
                        textBox.BackColor = textBox == textBox1 ? _surfaceColor : _raisedSurfaceColor;
                        break;
                    case ComboBox combo:
                        combo.FlatStyle = FlatStyle.Flat;
                        combo.BackColor = _themeMode == BuilderThemeMode.Light ? Color.White : _surfaceColor;
                        combo.ForeColor = _inkColor;
                        break;
                    case Button button:
                        button.FlatStyle = FlatStyle.Flat;
                        button.FlatAppearance.BorderColor = _borderColor;
                        button.BackColor = _themeMode == BuilderThemeMode.Light
                            ? Color.FromArgb(241, 245, 249)
                            : _raisedSurfaceColor;
                        button.Cursor = Cursors.Hand;
                        button.Height = Math.Max(button.Height, 26);

                        if (button.Name == "button1")
                        {
                            button.BackColor = _accentColor;
                            button.ForeColor = GetContrastingTextColor(_accentColor);
                            button.FlatAppearance.BorderColor = _accentColor;
                            button.FlatAppearance.MouseOverBackColor = PvzTheme.Lighten(_accentColor, 18);
                            button.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                        }
                        else if (button.Name == "button2" || button.Name == "button4" || button.Name == "insertBlankBtn")
                        {
                            button.BackColor = _surfaceColor;
                            button.ForeColor = HasAccentContrast() ? _accentColor : _inkColor;
                            button.FlatAppearance.BorderColor = HasAccentContrast() ? _accentColor : _borderColor;
                            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        }
                        else if (button.Name is "headerSecondaryBtn" or "compilersBtn" or "duplicateTask" or "togglePasswordBtn")
                        {
                            button.BackColor = _surfaceColor;
                            button.ForeColor = _inkColor;
                            button.FlatAppearance.BorderColor = _borderColor;
                        }
                        break;
                    case Label label:
                        label.ForeColor = _mutedColor;
                        if (label.Name == "headerTitle")
                        {
                            label.ForeColor = _inkColor;
                        }
                        else if (label.Name == "headerEyebrow")
                        {
                            label.ForeColor = HasAccentContrast()
                                ? _accentColor
                                : _mutedColor;
                        }
                        else if (label.Name is "label1" or "label2")
                        {
                            label.ForeColor = _inkColor;
                            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                        }
                        else if (label.Name is "footerSectionLabel" or "itemsCountLabel")
                        {
                            label.ForeColor = _mutedColor;
                        }
                        break;
                    case CheckBox:
                        control.ForeColor = _mutedColor;
                        break;
                }

                if (control.HasChildren)
                    StyleEditorControls(control);
            }
        }

        private void ApplyBuilderTheme(BuilderThemeMode mode, Color accentColor)
        {
            _themeMode = mode;
            _accentColor = accentColor;
            SetThemeColors();

            BackColor = _canvasColor;
            ForeColor = _inkColor;
            _headerPanel.BackColor = _canvasColor;
            _headerAccent.BackColor = _accentColor;
            _headerEyebrow.ForeColor = HasAccentContrast()
                ? _accentColor
                : _mutedColor;
            _headerTitle.ForeColor = _inkColor;
            _headerSubtitle.ForeColor = _mutedColor;
            panel1.BackColor = _raisedSurfaceColor;
            panel2.BackColor = _surfaceColor;
            panel3.BackColor = _raisedSurfaceColor;
            _descriptionCard.BackColor = _surfaceColor;
            _kindHintPanel.BackColor = _raisedSurfaceColor;
            _kindHintAccent.BackColor = _accentColor;
            _footerPanel.BackColor = _surfaceColor;
            _taskTabsScroll.BackColor = _raisedSurfaceColor;
            _taskTabsFlow.BackColor = _raisedSurfaceColor;
            _testsFlow.BackColor = _raisedSurfaceColor;

            StyleEditorControls(this);
            UpdateTaskTabSelection();
            UpdateKindChips();
            UpdateEditorStatus();
            RefreshThemeOnItemPanels();

            panel1.Invalidate();
            panel2.Invalidate();
            panel3.Invalidate();
            _descriptionCard.Invalidate();
            _kindHintPanel.Invalidate();
            _footerPanel.Invalidate();

            if (!BuilderThemePreferences.TrySave(
                    new BuilderThemeSettings(_themeMode, _accentColor.ToArgb()),
                    out var error))
                MessageBox.Show(this, $"Не удалось сохранить настройки темы: {error}", "Настройки темы", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void RefreshThemeOnItemPanels()
        {
            foreach (Control control in _testsFlow.Controls)
            {
                if (control is not Panel panel)
                    continue;

                panel.BackColor = _surfaceColor;
                panel.Invalidate();
                foreach (Control child in panel.Controls)
                {
                    switch (child)
                    {
                        case Button button when (string?)button.Tag == TestRemoveButtonTag:
                            button.BackColor = _raisedSurfaceColor;
                            button.ForeColor = _mutedColor;
                            break;
                        case TextBox textBox:
                            textBox.BackColor = _raisedSurfaceColor;
                            textBox.ForeColor = _inkColor;
                            break;
                        case CheckBox checkBox:
                            checkBox.ForeColor = child.Name == OptionCorrectName && checkBox.Checked
                                ? SuccessColor
                                : _mutedColor;
                            break;
                        case Label label:
                            label.ForeColor = label.Name is BlankHeaderName or OptionHeaderName or PairHeaderName or TestHeaderName
                                ? _inkColor
                                : _mutedColor;
                            break;
                    }
                }
            }
        }

        private void SetThemeColors()
        {
            if (_themeMode == BuilderThemeMode.Light)
            {
                _canvasColor = Color.FromArgb(241, 245, 249);
                _surfaceColor = Color.White;
                _raisedSurfaceColor = Color.FromArgb(248, 250, 252);
                _inkColor = Color.FromArgb(15, 23, 42);
                _mutedColor = Color.FromArgb(100, 116, 139);
                _borderColor = Color.FromArgb(203, 213, 225);
            }
            else
            {
                _canvasColor = Color.FromArgb(13, 17, 27);
                _surfaceColor = Color.FromArgb(21, 27, 42);
                _raisedSurfaceColor = Color.FromArgb(30, 38, 56);
                _inkColor = Color.FromArgb(226, 232, 240);
                _mutedColor = Color.FromArgb(148, 163, 184);
                _borderColor = Color.FromArgb(55, 65, 95);
            }
        }

        private bool HasAccentContrast()
        {
            static double Luminance(Color color)
            {
                static double Linearize(byte channel)
                {
                    var value = channel / 255d;
                    return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
                }

                return 0.2126 * Linearize(color.R)
                    + 0.7152 * Linearize(color.G)
                    + 0.0722 * Linearize(color.B);
            }

            var accentLuminance = Luminance(_accentColor);
            var canvasLuminance = Luminance(_canvasColor);
            var contrast = (Math.Max(accentLuminance, canvasLuminance) + 0.05)
                / (Math.Min(accentLuminance, canvasLuminance) + 0.05);
            return contrast >= 3;
        }

        private static Color GetContrastingTextColor(Color background) =>
            background.R * 299 + background.G * 587 + background.B * 114 >= 150_000
                ? Color.FromArgb(13, 17, 27)
                : Color.White;

        private void WireEvents()
        {
            button2.Click += (_, _) => AddTestToCurrentTask();
            button4.Click += (_, _) => AddTask();
            button1.Click += (_, _) => OnCreateTaskbook();

            textBox1.TextChanged += (_, _) => SyncDescriptionFromUi();
            textBox5.TextChanged += (_, _) => SyncBonusPointsFromUi();
        }

        private void AddTask()
        {
            SaveCurrentTaskFromUi();

            // Новая задача повторяет тип и бонус последней: набор обычно однотипный.
            var template = _tasks.Count > 0 ? _tasks[^1] : null;
            var task = new TaskbookTaskDto
            {
                Kind = template?.Kind ?? TaskbookTaskKind.CodeTests,
                BonusPointsForAllTests = template?.BonusPointsForAllTests ?? 10,
            };
            EnsureKindItems(task);

            _tasks.Add(task);
            _currentTaskIndex = _tasks.Count - 1;
            RebuildTaskTabs();
            LoadTaskToUi(_currentTaskIndex);
            textBox1.Focus();
        }

        private void SelectTask(int index)
        {
            if (index < 0 || index >= _tasks.Count || index == _currentTaskIndex)
                return;

            SaveCurrentTaskFromUi();
            _currentTaskIndex = index;
            LoadTaskToUi(_currentTaskIndex);
            UpdateTaskTabSelection();
        }

        private void RebuildTaskTabs()
        {
            for (var i = _taskTabsFlow.Controls.Count - 1; i >= 0; i--)
                _taskTabsFlow.Controls[i].Dispose();
            _taskTabButtons.Clear();
            _taskRemoveButtons.Clear();

            RefreshProblems();

            for (var i = 0; i < _tasks.Count; i++)
            {
                var index = i;
                var tabRow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    Margin = new Padding(0, 0, 8, 0),
                };

                var task = _tasks[i];
                var problem = _taskProblems[i];
                var caption = $"{i + 1:00} · {KindWord(task.Kind)}" + (problem == null ? "" : " !");
                var tab = new Button
                {
                    Text = caption,
                    Size = new Size(Math.Max(92, 24 + caption.Length * 7), TaskTabRowHeight),
                    Margin = new Padding(0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = _surfaceColor,
                    ForeColor = _inkColor,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                };
                tab.FlatAppearance.BorderSize = 1;
                tab.FlatAppearance.BorderColor = problem == null ? _borderColor : WarningColor;
                _tabsTip.SetToolTip(tab, problem == null
                    ? $"Задача {i + 1}: всё заполнено, максимум {TaskbookScoring.GetTaskMaxScore(task)} б."
                    : $"Задача {i + 1}: {problem}");
                tab.Click += (_, _) => SelectTask(index);

                var removeTask = new Button
                {
                    Text = "×",
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    Size = new Size(28, TaskTabRowHeight),
                    Margin = new Padding(-1, 0, 0, 0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = _surfaceColor,
                    ForeColor = _mutedColor,
                    Cursor = Cursors.Hand,
                };
                removeTask.FlatAppearance.BorderSize = 1;
                removeTask.FlatAppearance.BorderColor = _borderColor;
                removeTask.FlatAppearance.MouseOverBackColor = PvzTheme.DangerSoft;
                _tabsTip.SetToolTip(removeTask, $"Удалить задачу {i + 1}");
                removeTask.Click += (_, _) => DeleteTask(index);

                tabRow.Controls.Add(tab);
                tabRow.Controls.Add(removeTask);
                _taskTabButtons.Add(tab);
                _taskRemoveButtons.Add(removeTask);
                _taskTabsFlow.Controls.Add(tabRow);
            }

            UpdateTaskTabSelection();
            LayoutTaskTabsScroll();
        }

        private void DeleteTask(int index)
        {
            if (_tasks.Count <= 1)
            {
                MessageBox.Show("Нельзя удалить последнюю задачу.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveCurrentTaskFromUi();
            _tasks.RemoveAt(index);

            if (_currentTaskIndex > index)
                _currentTaskIndex--;
            else if (_currentTaskIndex == index)
                _currentTaskIndex = Math.Min(index, _tasks.Count - 1);

            RebuildTaskTabs();
            LoadTaskToUi(_currentTaskIndex);
        }

        private void LayoutTaskTabsScroll()
        {
            _taskTabsFlow.PerformLayout();
        }

        private void UpdateTaskTabSelection()
        {
            for (var i = 0; i < _taskTabButtons.Count; i++)
            {
                var selected = i == _currentTaskIndex;
                var hasProblem = i < _taskProblems.Count && _taskProblems[i] != null;
                var tab = _taskTabButtons[i];
                tab.Font = new Font(tab.Font, selected ? FontStyle.Bold : FontStyle.Regular);
                tab.FlatStyle = FlatStyle.Flat;
                tab.FlatAppearance.BorderSize = hasProblem || selected ? 2 : 1;
                tab.FlatAppearance.BorderColor = hasProblem
                    ? WarningColor
                    : selected
                        ? _accentColor
                        : _borderColor;
                tab.BackColor = selected ? _accentColor : _surfaceColor;
                tab.ForeColor = selected ? GetContrastingTextColor(_accentColor) : _inkColor;

                if (i < _taskRemoveButtons.Count)
                {
                    var remove = _taskRemoveButtons[i];
                    remove.BackColor = _surfaceColor;
                    remove.ForeColor = _mutedColor;
                    remove.FlatAppearance.BorderColor = _borderColor;
                }
            }

            if (_currentTaskIndex >= 0 && _currentTaskIndex < _taskTabButtons.Count)
                _taskTabsScroll.ScrollControlIntoView(_taskTabButtons[_currentTaskIndex]);
        }

        private void LoadTaskToUi(int index)
        {
            _suppressUiSync = true;
            var task = _tasks[index];
            var kind = task.Kind;

            UpdateKindChips();

            switch (kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                    FillBlankRules.SyncBlanks(task.Blanks, task.Description);
                    label1.Text = $"ЗАДАНИЕ №{index + 1} · ТЕКСТ С ПРОПУСКАМИ";
                    textBox1.PlaceholderText = "Напишите текст, отмечая пропуски знаком «_», например: I _ to school every day.";
                    _kindHintLabel.Text = "Ставьте «_» на месте пропусков — справа сразу появятся поля для ответов. Синонимы перечисляйте через «|».";
                    label2.Text = "ОТВЕТЫ НА ПРОПУСКИ";
                    label4.Text = "Бонус, если все пропуски верны:";
                    break;
                case TaskbookTaskKind.Choice:
                    label1.Text = $"ЗАДАНИЕ №{index + 1} · ВЫБОР ОТВЕТА";
                    textBox1.PlaceholderText = "Введите вопрос для выбора одного или нескольких вариантов...";
                    _kindHintLabel.Text = "Добавьте варианты ответа справа и отметьте верные галочкой. За лишний выбранный вариант снимаются баллы.";
                    label2.Text = "ВАРИАНТЫ ОТВЕТА";
                    label4.Text = "Бонус за полностью верный выбор:";
                    break;
                case TaskbookTaskKind.Matching:
                    label1.Text = $"ЗАДАНИЕ №{index + 1} · СООТВЕТСТВИЕ";
                    textBox1.PlaceholderText = "Введите инструкцию, например: Соотнесите английские слова с переводом.";
                    _kindHintLabel.Text = "Заполните пары «левое ↔ правое» справа. При выдаче ученику правые значения перемешаются автоматически.";
                    label2.Text = "ПАРЫ (ЛЕВОЕ ↔ ПРАВОЕ)";
                    label4.Text = "Бонус, если все пары верны:";
                    break;
                case TaskbookTaskKind.ShortAnswer:
                    if (task.Blanks.Count == 0)
                        task.Blanks.Add(new FillBlankDto());
                    label1.Text = $"ЗАДАНИЕ №{index + 1} · КОРОТКИЙ ОТВЕТ";
                    textBox1.PlaceholderText = "Введите вопрос, на который ученик отвечает словом или числом...";
                    _kindHintLabel.Text = "Ученик введёт ответ в одно поле. Допустимые варианты записи укажите через «|» (например: 0.5 | 0,5 | 1/2).";
                    label2.Text = "ПРАВИЛЬНЫЙ ОТВЕТ";
                    label4.Text = "Бонус за верный ответ:";
                    break;
                default:
                    label1.Text = $"ЗАДАНИЕ №{index + 1} · КОД И ТЕСТЫ";
                    textBox1.PlaceholderText = "Введите условие задачи, формат входных и выходных данных...";
                    _kindHintLabel.Text = "Добавьте тесты ввода и вывода справа. Отметьте «Показывать ученику» для открытых примеров.";
                    label2.Text = "ТЕСТОВЫЕ ПРИМЕРЫ";
                    label4.Text = "Бонус за прохождение всех тестов:";
                    break;
            }

            _btnInsertBlank.Visible = kind == TaskbookTaskKind.FillInBlanks;
            button2.Visible = kind is not (TaskbookTaskKind.FillInBlanks or TaskbookTaskKind.ShortAnswer);
            button2.Text = kind switch
            {
                TaskbookTaskKind.Choice => "+  Добавить вариант",
                TaskbookTaskKind.Matching => "+  Добавить пару",
                _ => "+  Добавить тест",
            };

            textBox1.Text = task.Description;
            textBox5.Text = task.BonusPointsForAllTests.ToString();

            _testsFlow.SuspendLayout();
            _testsFlow.Controls.Clear();
            switch (kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                    for (var i = 0; i < task.Blanks.Count; i++)
                        _testsFlow.Controls.Add(CreateBlankPanel(task.Blanks[i], i));
                    break;
                case TaskbookTaskKind.Choice:
                    for (var i = 0; i < task.Options.Count; i++)
                        _testsFlow.Controls.Add(CreateOptionPanel(task.Options[i], i));
                    break;
                case TaskbookTaskKind.Matching:
                    for (var i = 0; i < task.Pairs.Count; i++)
                        _testsFlow.Controls.Add(CreatePairPanel(task.Pairs[i], i));
                    break;
                case TaskbookTaskKind.ShortAnswer:
                    _testsFlow.Controls.Add(CreateBlankPanel(task.Blanks[0], 0, "ЭТАЛОННЫЙ ОТВЕТ"));
                    break;
                default:
                    for (var i = 0; i < task.Tests.Count; i++)
                        _testsFlow.Controls.Add(CreateTestPanel(task.Tests[i], i));
                    break;
            }
            _testsFlow.ResumeLayout(true);

            _suppressUiSync = false;
            LayoutEditor();
            UpdateEditorStatus();
        }

        private void SaveCurrentTaskFromUi()
        {
            if (_tasks.Count == 0 || _currentTaskIndex < 0 || _currentTaskIndex >= _tasks.Count)
                return;

            var task = _tasks[_currentTaskIndex];
            task.Description = textBox1.Text;
            task.BonusPointsForAllTests = ParseIntOrDefault(textBox5.Text, task.BonusPointsForAllTests);

            switch (task.Kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                    task.Blanks.Clear();
                    CollectPanels(task.Blanks);
                    FillBlankRules.SyncBlanks(task.Blanks, task.Description);
                    return;
                case TaskbookTaskKind.Choice:
                    task.Options.Clear();
                    CollectPanels(task.Options);
                    return;
                case TaskbookTaskKind.Matching:
                    task.Pairs.Clear();
                    CollectPanels(task.Pairs);
                    return;
                case TaskbookTaskKind.ShortAnswer:
                    var answers = new List<FillBlankDto>();
                    CollectPanels(answers);
                    task.Blanks.Clear();
                    task.Blanks.Add(answers.Count > 0 ? answers[0] : new FillBlankDto());
                    return;
            }

            task.Tests.Clear();
            foreach (Control control in _testsFlow.Controls)
            {
                if (control is Panel panel && panel.Tag is TestCaseDto test)
                {
                    ReadTestFromPanel(panel, test);
                    task.Tests.Add(test);
                }
            }
        }

        private void CollectPanels<T>(List<T> target) where T : class
        {
            foreach (Control control in _testsFlow.Controls)
            {
                if (control is Panel panel && panel.Tag is T item)
                    target.Add(item);
            }
        }

        private void SyncDescriptionFromUi()
        {
            if (_suppressUiSync) return;

            var task = _tasks[_currentTaskIndex];
            task.Description = textBox1.Text;

            if (task.Kind == TaskbookTaskKind.FillInBlanks)
            {
                var countBefore = task.Blanks.Count;
                FillBlankRules.SyncBlanks(task.Blanks, task.Description);
                if (task.Blanks.Count != countBefore)
                    RefreshFillAnswerPanels();
                else
                    UpdateBlankContexts();
            }

            UpdateEditorStatus();
        }

        private void SyncBonusPointsFromUi()
        {
            if (_suppressUiSync) return;
            _tasks[_currentTaskIndex].BonusPointsForAllTests =
                ParseIntOrDefault(textBox5.Text, _tasks[_currentTaskIndex].BonusPointsForAllTests);
            UpdateEditorStatus();
        }

        private void AddTestToCurrentTask()
        {
            var task = _tasks[_currentTaskIndex];
            Control added;
            switch (task.Kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                case TaskbookTaskKind.ShortAnswer:
                    return;
                case TaskbookTaskKind.Choice:
                    SaveCurrentTaskFromUi();
                    var option = new ChoiceOptionDto();
                    task.Options.Add(option);
                    added = CreateOptionPanel(option, task.Options.Count - 1);
                    break;
                case TaskbookTaskKind.Matching:
                    SaveCurrentTaskFromUi();
                    var pair = new MatchPairDto();
                    task.Pairs.Add(pair);
                    added = CreatePairPanel(pair, task.Pairs.Count - 1);
                    break;
                default:
                    SaveCurrentTaskFromUi();
                    var test = new TestCaseDto();
                    task.Tests.Add(test);
                    added = CreateTestPanel(test, task.Tests.Count - 1);
                    break;
            }

            _testsFlow.Controls.Add(added);
            LayoutTestPanels();
            _testsFlow.ScrollControlIntoView(added);
            FocusFirstEmptyField();
            UpdateEditorStatus();
        }

        private void FocusFirstEmptyField()
        {
            if (_testsFlow.Controls.Count == 0)
                return;

            var panel = (Control)_testsFlow.Controls[^1];
            TextBox? fallback = null;
            foreach (Control child in panel.Controls)
            {
                if (child is not TextBox box
                    || box.Name is BlankPointsName or OptionPointsName or PairPointsName or TestPointsName)
                    continue;

                fallback ??= box;
                if (box.Text.Length != 0)
                    continue;

                box.Focus();
                return;
            }

            fallback?.Focus();
        }

        private void ScheduleLayoutTestPanels()
        {
            if (IsDisposed)
                return;

            if (!IsHandleCreated)
            {
                LayoutTestPanels();
                return;
            }

            BeginInvoke(LayoutTestPanels);
        }

        private void LayoutTestPanels()
        {
            if (_layingOutTests || _testsFlow.Controls.Count == 0)
                return;

            _layingOutTests = true;
            try
            {
                ApplyTestPanelWidths();
            }
            finally
            {
                _layingOutTests = false;
            }
        }

        private void ApplyTestPanelWidths()
        {
            var width = Math.Max(220, _testsFlow.ClientSize.Width - 4);

            foreach (Control control in _testsFlow.Controls)
            {
                if (control is not Panel panel)
                    continue;

                panel.Width = width;

                switch (panel.Tag)
                {
                    case FillBlankDto:
                        ApplyBlankPanelWidths(panel);
                        break;
                    case ChoiceOptionDto:
                        ApplyOptionPanelWidths(panel);
                        break;
                    case MatchPairDto:
                        ApplyPairPanelWidths(panel);
                        break;
                    case TestCaseDto:
                        ApplyCodeTestPanelWidths(panel);
                        break;
                }
            }
        }

        private void RemoveItemPanel(Panel panel)
        {
            var task = _tasks[_currentTaskIndex];
            switch (panel.Tag)
            {
                case TestCaseDto test:
                    if (task.Tests.Count <= 1)
                    {
                        MessageBox.Show("Нельзя удалить последний тест.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    SaveCurrentTaskFromUi();
                    task.Tests.Remove(test);
                    break;
                case ChoiceOptionDto option:
                    if (task.Options.Count <= 2)
                    {
                        MessageBox.Show("Нужно хотя бы два варианта ответа.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    SaveCurrentTaskFromUi();
                    task.Options.Remove(option);
                    break;
                case MatchPairDto pair:
                    if (task.Pairs.Count <= 2)
                    {
                        MessageBox.Show("Нужно хотя бы две пары.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    SaveCurrentTaskFromUi();
                    task.Pairs.Remove(pair);
                    break;
                default:
                    return;
            }

            _testsFlow.Controls.Remove(panel);
            panel.Dispose();
            LoadTaskToUi(_currentTaskIndex);
        }

        private Panel CreateItemCardPanel(int height, object tag, Func<Color>? borderProvider = null)
        {
            var panel = new Panel
            {
                BorderStyle = BorderStyle.None,
                Size = new Size(320, height),
                BackColor = _surfaceColor,
                Margin = new Padding(0, 0, 0, 8),
                Tag = tag,
            };
            AttachBorder(panel, borderProvider ?? (() => _borderColor));
            return panel;
        }

        private Panel CreateTestPanel(TestCaseDto test, int index)
        {
            var panel = CreateItemCardPanel(142, test);

            var header = new Label
            {
                Name = TestHeaderName,
                Text = $"ТЕСТ  {index + 1:00}",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = _inkColor,
                Location = new Point(10, 8),
            };
            var remove = CreatePanelRemoveButton();
            remove.Click += (_, _) => RemoveItemPanel(panel);

            var inputLabel = new Label
            {
                Text = "ВВОД",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Location = new Point(10, 28),
            };
            var outputLabel = new Label
            {
                Name = TestOutputHeaderName,
                Text = "РЕЗУЛЬТАТ",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Location = new Point(160, 28),
            };
            var input = new TextBox
            {
                Name = TestInputName,
                Multiline = true,
                PlaceholderText = "Входные данные",
                Location = new Point(10, 46),
                Size = new Size(140, 56),
                Text = test.Input,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F),
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var output = new TextBox
            {
                Name = TestOutputName,
                Multiline = true,
                PlaceholderText = "Результат",
                Location = new Point(158, 46),
                Size = new Size(140, 56),
                Text = test.Output,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F),
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var show = new CheckBox
            {
                Name = TestShowName,
                Text = "Показывать ученику",
                AutoSize = true,
                Location = new Point(10, 111),
                Checked = test.ShowToStudent,
                ForeColor = _mutedColor,
            };
            var pointsLabel = new Label
            {
                Name = TestPointsLabelName,
                Text = "Баллы:",
                AutoSize = true,
                Location = new Point(210, 112),
                ForeColor = _mutedColor,
            };
            var points = new TextBox
            {
                Name = TestPointsName,
                PlaceholderText = "25",
                Location = new Point(260, 109),
                Size = new Size(44, 24),
                Text = test.Points > 0 ? test.Points.ToString() : "",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };

            void Bind()
            {
                test.Input = input.Text;
                test.Output = output.Text;
                test.ShowToStudent = show.Checked;
                test.Points = ParseIntOrDefault(points.Text, 25);
                UpdateEditorStatus();
            }

            void AddNextTest()
            {
                AddTestToCurrentTask();
                FocusFirstEmptyField();
            }

            void OnMultilineKeyDown(object? sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter || !e.Control)
                    return;

                e.SuppressKeyPress = true;
                AddNextTest();
            }

            input.KeyDown += OnMultilineKeyDown;
            output.KeyDown += OnMultilineKeyDown;
            points.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                AddNextTest();
            };

            input.TextChanged += (_, _) => Bind();
            output.TextChanged += (_, _) => Bind();
            show.CheckedChanged += (_, _) => Bind();
            points.TextChanged += (_, _) => Bind();

            panel.Controls.AddRange([header, remove, inputLabel, outputLabel, input, output, show, pointsLabel, points]);
            return panel;
        }

        private static void ApplyCodeTestPanelWidths(Panel panel)
        {
            var width = panel.Width;
            Button? remove = null;
            TextBox? input = null;
            TextBox? output = null;
            Label? outputHeader = null;
            Label? pointsLabel = null;
            TextBox? points = null;

            foreach (Control child in panel.Controls)
            {
                if (child is Button button && (string?)button.Tag == TestRemoveButtonTag)
                    remove = button;
                else if (child.Name == TestInputName)
                    input = (TextBox)child;
                else if (child.Name == TestOutputName)
                    output = (TextBox)child;
                else if (child.Name == TestOutputHeaderName)
                    outputHeader = (Label)child;
                else if (child.Name == TestPointsLabelName)
                    pointsLabel = (Label)child;
                else if (child.Name == TestPointsName)
                    points = (TextBox)child;
            }

            if (remove != null)
                remove.Location = new Point(width - remove.Width - 6, 5);

            if (input != null && output != null)
            {
                var fieldWidth = Math.Max(70, (width - 28) / 2);
                input.SetBounds(10, 46, fieldWidth, 56);
                output.SetBounds(input.Right + 8, 46, Math.Max(70, width - input.Right - 18), 56);
                if (outputHeader != null)
                    outputHeader.Left = output.Left;
            }

            if (points != null)
            {
                points.Location = new Point(Math.Max(180, width - points.Width - 10), 109);
                if (pointsLabel != null)
                    pointsLabel.Location = new Point(Math.Max(120, points.Left - pointsLabel.Width - 6), 112);
            }
        }

        private static void ReadTestFromPanel(Panel panel, TestCaseDto test)
        {
            foreach (Control c in panel.Controls)
            {
                switch (c)
                {
                    case TextBox tb when tb.Name == TestInputName:
                        test.Input = tb.Text;
                        break;
                    case TextBox tb when tb.Name == TestOutputName:
                        test.Output = tb.Text;
                        break;
                    case TextBox tb when tb.Name == TestPointsName:
                        test.Points = ParseIntOrDefault(tb.Text, 25);
                        break;
                    case CheckBox cb when cb.Name == TestShowName:
                        test.ShowToStudent = cb.Checked;
                        break;
                }
            }
        }

        private void SetTaskKind(TaskbookTaskKind kind)
        {
            if (_currentTaskIndex < 0 || _currentTaskIndex >= _tasks.Count)
                return;

            SaveCurrentTaskFromUi();
            var task = _tasks[_currentTaskIndex];
            if (task.Kind == kind)
                return;

            task.Kind = kind;
            EnsureKindItems(task);
            RebuildTaskTabs();
            LoadTaskToUi(_currentTaskIndex);
        }

        // Пустое наполнение по типу задачи: без него в редакторе нечего показывать.
        private static void EnsureKindItems(TaskbookTaskDto task)
        {
            switch (task.Kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                    FillBlankRules.SyncBlanks(task.Blanks, task.Description);
                    break;
                case TaskbookTaskKind.Choice:
                    if (task.Options.Count == 0)
                    {
                        task.Options.Add(new ChoiceOptionDto { Correct = true });
                        task.Options.Add(new ChoiceOptionDto());
                    }
                    break;
                case TaskbookTaskKind.Matching:
                    if (task.Pairs.Count == 0)
                    {
                        task.Pairs.Add(new MatchPairDto());
                        task.Pairs.Add(new MatchPairDto());
                    }
                    break;
                case TaskbookTaskKind.ShortAnswer:
                    if (task.Blanks.Count == 0)
                        task.Blanks.Add(new FillBlankDto());
                    break;
                default:
                    if (task.Tests.Count == 0)
                        task.Tests.Add(new TestCaseDto());
                    break;
            }
        }

        private void UpdateKindChips()
        {
            var kind = _tasks.Count > 0 && _currentTaskIndex >= 0 && _currentTaskIndex < _tasks.Count
                ? _tasks[_currentTaskIndex].Kind
                : (TaskbookTaskKind?)null;

            for (var i = 0; i < _kindChipButtons.Count; i++)
            {
                var selected = kind.HasValue && KindChips[i].Kind == kind.Value;
                var chip = _kindChipButtons[i];
                chip.BackColor = selected ? _accentColor : _raisedSurfaceColor;
                chip.ForeColor = selected
                    ? GetContrastingTextColor(_accentColor)
                    : _inkColor;
                chip.FlatAppearance.BorderColor = selected ? _accentColor : _borderColor;
            }
        }

        private static string KindWord(TaskbookTaskKind kind) => kind switch
        {
            TaskbookTaskKind.FillInBlanks => "пропуски",
            TaskbookTaskKind.Choice => "выбор",
            TaskbookTaskKind.Matching => "пары",
            TaskbookTaskKind.ShortAnswer => "ответ",
            _ => "код",
        };

        // Что мешает собрать задачник: то же самое проверяется при сохранении, только заранее.
        private static string? TaskProblem(TaskbookTaskDto task)
        {
            if (string.IsNullOrWhiteSpace(task.Description))
                return "заполните условие задачи";

            switch (task.Kind)
            {
                case TaskbookTaskKind.FillInBlanks:
                    if (FillBlankRules.CountBlanks(task.Description) == 0)
                        return "отметьте пропуски знаком «_» в тексте";
                    if (task.Blanks.Any(blank => string.IsNullOrWhiteSpace(blank.Answer)))
                        return "у каждого пропуска «_» должен быть ответ";
                    return null;
                case TaskbookTaskKind.Choice:
                    if (task.Options.Count < 2)
                        return "нужно хотя бы два варианта ответа";
                    if (task.Options.Any(option => string.IsNullOrWhiteSpace(option.Text)))
                        return "у каждого варианта должен быть текст";
                    if (!task.Options.Any(option => option.Correct))
                        return "отметьте галочкой хотя бы один верный вариант";
                    return null;
                case TaskbookTaskKind.Matching:
                    if (task.Pairs.Count < 2)
                        return "нужно хотя бы две пары";
                    if (task.Pairs.Any(pair => string.IsNullOrWhiteSpace(pair.Left) || string.IsNullOrWhiteSpace(pair.Right)))
                        return "заполните обе части каждой пары";
                    return null;
                case TaskbookTaskKind.ShortAnswer:
                    if (task.Blanks.All(blank => string.IsNullOrWhiteSpace(blank.Answer)))
                        return "укажите правильный ответ";
                    return null;
                default:
                    if (task.Tests.Count == 0)
                        return "нужен хотя бы один тест";
                    return null;
            }
        }

        private void RefreshProblems()
        {
            _taskProblems.Clear();
            foreach (var task in _tasks)
                _taskProblems.Add(TaskProblem(task));
        }

        private void UpdateEditorStatus()
        {
            if (_suppressUiSync || _tasks.Count == 0 || _taskTabButtons.Count != _tasks.Count)
                return;

            RefreshProblems();

            for (var i = 0; i < _tasks.Count; i++)
            {
                var problem = _taskProblems[i];
                var caption = $"{i + 1:00} · {KindWord(_tasks[i].Kind)}" + (problem == null ? "" : " !");
                var tab = _taskTabButtons[i];
                if (tab.Text != caption)
                {
                    tab.Text = caption;
                    tab.Width = Math.Max(92, 24 + caption.Length * 7);
                }
                _tabsTip.SetToolTip(tab, problem == null
                    ? $"Задача {i + 1}: всё заполнено, максимум {TaskbookScoring.GetTaskMaxScore(_tasks[i])} б."
                    : $"Задача {i + 1}: {problem}");
            }

            UpdateTaskTabSelection();

            var current = _tasks[_currentTaskIndex];
            var itemsCount = current.Kind switch
            {
                TaskbookTaskKind.FillInBlanks => current.Blanks.Count,
                TaskbookTaskKind.Choice => current.Options.Count,
                TaskbookTaskKind.Matching => current.Pairs.Count,
                TaskbookTaskKind.ShortAnswer => 1,
                _ => current.Tests.Count,
            };
            _itemsCountLabel.Text = $"{itemsCount} шт.";
            _itemsCountLabel.Left = panel2.ClientSize.Width - 16 - _itemsCountLabel.Width;

            _taskPointsLabel.Text = $"Максимум за задачу: {TaskbookScoring.GetTaskMaxScore(current)} б. (за ответы: {TaskbookScoring.GetAllTestsPointsMax(current)} б. + бонус: {current.BonusPointsForAllTests} б.)";

            var readyCount = _taskProblems.Count(problem => problem == null);
            var firstProblem = _taskProblems.FindIndex(problem => problem != null);
            if (firstProblem >= 0)
            {
                _statusLabel.ForeColor = WarningColor;
                _statusLabel.Text = $"Готово {readyCount} из {_tasks.Count} · задача {firstProblem + 1}: {_taskProblems[firstProblem]} · нажмите, чтобы перейти";
            }
            else
            {
                _statusLabel.ForeColor = SuccessColor;
                _statusLabel.Text = $"Все {_tasks.Count} задач готовы · максимум в задачнике {_tasks.Sum(TaskbookScoring.GetTaskMaxScore)} б.";
            }
        }

        private void JumpToFirstProblemTask()
        {
            RefreshProblems();
            var index = _taskProblems.FindIndex(problem => problem != null);
            if (index < 0)
                return;

            if (index == _currentTaskIndex)
            {
                UpdateEditorStatus();
                return;
            }

            SelectTask(index);
        }

        private void DuplicateCurrentTask()
        {
            if (_tasks.Count == 0)
                return;

            SaveCurrentTaskFromUi();
            _tasks.Insert(_currentTaskIndex + 1, CloneTask(_tasks[_currentTaskIndex]));
            _currentTaskIndex++;
            RebuildTaskTabs();
            LoadTaskToUi(_currentTaskIndex);
        }

        private static TaskbookTaskDto CloneTask(TaskbookTaskDto source) => new()
        {
            Description = source.Description,
            BonusPointsForAllTests = source.BonusPointsForAllTests,
            Kind = source.Kind,
            Tests = source.Tests.Select(test => new TestCaseDto
            {
                Input = test.Input,
                Output = test.Output,
                ShowToStudent = test.ShowToStudent,
                Points = test.Points,
            }).ToList(),
            Blanks = source.Blanks.Select(blank => new FillBlankDto
            {
                Answer = blank.Answer,
                AcceptedAnswers = blank.AcceptedAnswers.ToList(),
                Points = blank.Points,
                ShowToStudent = blank.ShowToStudent,
            }).ToList(),
            Options = source.Options.Select(option => new ChoiceOptionDto
            {
                Text = option.Text,
                Correct = option.Correct,
                Points = option.Points,
            }).ToList(),
            Pairs = source.Pairs.Select(pair => new MatchPairDto
            {
                Left = pair.Left,
                Right = pair.Right,
                Points = pair.Points,
            }).ToList(),
        };

        private Panel CreateBlankPanel(FillBlankDto blank, int index, string? headerText = null)
        {
            var panel = CreateItemCardPanel(136, blank);

            var header = new Label
            {
                Name = BlankHeaderName,
                Text = headerText ?? $"ПРОПУСК  {index + 1:00}",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = _inkColor,
                Location = new Point(10, 8),
            };
            var context = new Label
            {
                Name = BlankContextName,
                Text = BuildBlankContext(textBox1.Text, index),
                AutoSize = false,
                UseMnemonic = false,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 8.2F),
                ForeColor = _mutedColor,
                Location = new Point(10, 28),
                Size = new Size(290, 18),
            };
            var answerLabel = new Label
            {
                Name = BlankAnswerLabelName,
                Text = "Допустимые ответы (варианты через «|»):",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F),
                ForeColor = _mutedColor,
                Location = new Point(10, 50),
            };
            var answer = new TextBox
            {
                Name = BlankAnswerName,
                PlaceholderText = "went | go | goes",
                Location = new Point(10, 68),
                Size = new Size(290, 24),
                Text = ComposeAnswerText(blank),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var pointsLabel = new Label
            {
                Name = BlankPointsLabelName,
                Text = "Баллы:",
                AutoSize = true,
                ForeColor = _mutedColor,
                Location = new Point(10, 103),
            };
            var points = new TextBox
            {
                Name = BlankPointsName,
                PlaceholderText = "25",
                Location = new Point(62, 100),
                Size = new Size(44, 24),
                Text = blank.Points > 0 ? blank.Points.ToString() : "",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var show = new CheckBox
            {
                Name = BlankShowName,
                Text = "Раскрывать ответ",
                AutoSize = true,
                ForeColor = _mutedColor,
                Checked = blank.ShowToStudent,
                Location = new Point(150, 102),
            };

            void Bind()
            {
                var (answerText, extraVariants) = FillBlankRules.SplitAnswerVariants(answer.Text);
                blank.Answer = answerText;
                blank.AcceptedAnswers = extraVariants.ToList();
                blank.Points = ParseIntOrDefault(points.Text, 25);
                blank.ShowToStudent = show.Checked;
                UpdateEditorStatus();
            }

            answer.TextChanged += (_, _) => Bind();
            points.TextChanged += (_, _) => Bind();
            show.CheckedChanged += (_, _) => Bind();

            panel.Controls.AddRange([header, context, answerLabel, answer, pointsLabel, points, show]);
            return panel;
        }

        private static string ComposeAnswerText(FillBlankDto blank)
        {
            if (blank.AcceptedAnswers.Count == 0)
                return blank.Answer;

            return string.Join(" | ", new[] { blank.Answer }.Concat(blank.AcceptedAnswers));
        }

        private static void ApplyBlankPanelWidths(Panel panel)
        {
            var width = panel.Width;
            foreach (Control child in panel.Controls)
            {
                switch (child.Name)
                {
                    case BlankContextName:
                        child.SetBounds(10, 28, Math.Max(80, width - 20), 18);
                        break;
                    case BlankAnswerName:
                        child.SetBounds(10, 68, Math.Max(80, width - 20), 24);
                        break;
                    case BlankShowName:
                        child.Location = new Point(Math.Max(120, width - child.Width - 10), 102);
                        break;
                }
            }
        }

        private void RefreshFillAnswerPanels()
        {
            var task = _tasks[_currentTaskIndex];
            if (task.Kind != TaskbookTaskKind.FillInBlanks)
                return;

            _suppressUiSync = true;
            _testsFlow.SuspendLayout();
            _testsFlow.Controls.Clear();
            for (var i = 0; i < task.Blanks.Count; i++)
                _testsFlow.Controls.Add(CreateBlankPanel(task.Blanks[i], i));
            _testsFlow.ResumeLayout(true);
            _suppressUiSync = false;
            LayoutTestPanels();
        }

        private void UpdateBlankContexts()
        {
            var text = textBox1.Text;
            var index = 0;
            foreach (Control control in _testsFlow.Controls)
            {
                if (control is not Panel panel || panel.Tag is not FillBlankDto)
                    continue;

                foreach (Control child in panel.Controls)
                {
                    if (child.Name == BlankContextName)
                        child.Text = BuildBlankContext(text, index);
                }
                index++;
            }
        }

        private static string BuildBlankContext(string description, int blankIndex)
        {
            var segments = FillBlankRules.SplitSegments(description);
            if (blankIndex + 1 >= segments.Length)
                return "";

            static string Snippet(string value, int count, bool fromEnd)
            {
                var compact = value.Replace('\n', ' ').Replace('\r', ' ').Trim();
                while (compact.Contains("  ", StringComparison.Ordinal))
                    compact = compact.Replace("  ", " ", StringComparison.Ordinal);
                if (compact.Length <= count)
                    return compact;
                return fromEnd ? compact[^count..] : compact[..count];
            }

            var before = Snippet(segments[blankIndex], 20, fromEnd: true);
            var after = Snippet(segments[blankIndex + 1], 16, fromEnd: false);
            var combined = $"…{before} ___ {after}…";
            return combined.Length > 56 ? combined[..56] + "…" : combined;
        }

        private Button CreatePanelRemoveButton()
        {
            var remove = new Button
            {
                Text = "×",
                Tag = TestRemoveButtonTag,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(24, 22),
                TabStop = false,
                FlatStyle = FlatStyle.Flat,
                BackColor = _raisedSurfaceColor,
                ForeColor = _mutedColor,
                Cursor = Cursors.Hand,
            };
            remove.FlatAppearance.BorderSize = 0;
            remove.FlatAppearance.MouseOverBackColor = PvzTheme.DangerSoft;
            _tabsTip.SetToolTip(remove, "Удалить элемент");
            return remove;
        }

        private Panel CreateOptionPanel(ChoiceOptionDto option, int index)
        {
            var panel = CreateItemCardPanel(98, option, () => option.Correct ? SuccessColor : _borderColor);

            var header = new Label
            {
                Name = OptionHeaderName,
                Text = $"ВАРИАНТ  {index + 1:00}",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = _inkColor,
                Location = new Point(10, 8),
            };
            var remove = CreatePanelRemoveButton();
            remove.Click += (_, _) => RemoveItemPanel(panel);

            var text = new TextBox
            {
                Name = OptionTextName,
                PlaceholderText = "Текст варианта ответа",
                Location = new Point(10, 30),
                Size = new Size(290, 24),
                Text = option.Text,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var correct = new CheckBox
            {
                Name = OptionCorrectName,
                Text = "Верный ответ",
                AutoSize = true,
                ForeColor = option.Correct ? SuccessColor : _mutedColor,
                Checked = option.Correct,
                Location = new Point(10, 65),
            };
            var pointsLabel = new Label
            {
                Name = OptionPointsLabelName,
                Text = "Баллы:",
                AutoSize = true,
                ForeColor = _mutedColor,
                Location = new Point(210, 67),
            };
            var points = new TextBox
            {
                Name = OptionPointsName,
                PlaceholderText = "25",
                Location = new Point(260, 64),
                Size = new Size(44, 24),
                Text = option.Points > 0 ? option.Points.ToString() : "",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };

            void Bind()
            {
                option.Text = text.Text;
                option.Correct = correct.Checked;
                option.Points = ParseIntOrDefault(points.Text, 25);
                correct.ForeColor = option.Correct ? SuccessColor : _mutedColor;
                panel.Invalidate();
                UpdateEditorStatus();
            }

            void AddNextOption()
            {
                AddTestToCurrentTask();
                FocusFirstEmptyField();
            }

            text.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                AddNextOption();
            };

            text.TextChanged += (_, _) => Bind();
            correct.CheckedChanged += (_, _) => Bind();
            points.TextChanged += (_, _) => Bind();

            panel.Controls.AddRange([header, remove, text, correct, pointsLabel, points]);
            return panel;
        }

        private Panel CreatePairPanel(MatchPairDto pair, int index)
        {
            var panel = CreateItemCardPanel(112, pair);

            var header = new Label
            {
                Name = PairHeaderName,
                Text = $"ПАРА  {index + 1:00}",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = _inkColor,
                Location = new Point(10, 8),
            };
            var remove = CreatePanelRemoveButton();
            remove.Click += (_, _) => RemoveItemPanel(panel);

            var leftLabel = new Label
            {
                Name = PairLeftLabelName,
                Text = "ЛЕВАЯ ЧАСТЬ",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.6F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Location = new Point(10, 28),
            };
            var rightLabel = new Label
            {
                Name = PairRightLabelName,
                Text = "ПРАВАЯ ЧАСТЬ",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.6F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Location = new Point(170, 28),
            };
            var left = new TextBox
            {
                Name = PairLeftName,
                PlaceholderText = "Слово / термин",
                Location = new Point(10, 46),
                Size = new Size(134, 24),
                Text = pair.Left,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var arrow = new Label
            {
                Name = PairArrowName,
                Text = "↔",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = _mutedColor,
                Location = new Point(146, 46),
                Size = new Size(20, 24),
            };
            var right = new TextBox
            {
                Name = PairRightName,
                PlaceholderText = "Пара / перевод",
                Location = new Point(168, 46),
                Size = new Size(134, 24),
                Text = pair.Right,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };
            var pointsLabel = new Label
            {
                Name = PairPointsLabelName,
                Text = "Баллы за пару:",
                AutoSize = true,
                ForeColor = _mutedColor,
                Location = new Point(10, 82),
            };
            var points = new TextBox
            {
                Name = PairPointsName,
                PlaceholderText = "25",
                Location = new Point(112, 79),
                Size = new Size(44, 24),
                Text = pair.Points > 0 ? pair.Points.ToString() : "",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _raisedSurfaceColor,
                ForeColor = _inkColor,
            };

            void Bind()
            {
                pair.Left = left.Text;
                pair.Right = right.Text;
                pair.Points = ParseIntOrDefault(points.Text, 25);
                UpdateEditorStatus();
            }

            void AddNextPair()
            {
                AddTestToCurrentTask();
                FocusFirstEmptyField();
            }

            left.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                AddNextPair();
            };
            right.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                AddNextPair();
            };

            left.TextChanged += (_, _) => Bind();
            right.TextChanged += (_, _) => Bind();
            points.TextChanged += (_, _) => Bind();

            panel.Controls.AddRange([header, remove, leftLabel, rightLabel, left, arrow, right, pointsLabel, points]);
            return panel;
        }

        private static void ApplyOptionPanelWidths(Panel panel)
        {
            var width = panel.Width;
            Button? remove = null;
            Label? pointsLabel = null;
            TextBox? points = null;

            foreach (Control child in panel.Controls)
            {
                if (child is Button button && (string?)button.Tag == TestRemoveButtonTag)
                    remove = button;
                else if (child.Name == OptionTextName)
                    child.SetBounds(10, 30, Math.Max(80, width - 20), 24);
                else if (child.Name == OptionCorrectName)
                    child.Location = new Point(10, 65);
                else if (child.Name == OptionPointsLabelName)
                    pointsLabel = (Label)child;
                else if (child.Name == OptionPointsName)
                    points = (TextBox)child;
            }

            if (remove != null)
                remove.Location = new Point(width - remove.Width - 6, 5);

            if (points != null)
            {
                points.Location = new Point(Math.Max(180, width - points.Width - 10), 64);
                if (pointsLabel != null)
                    pointsLabel.Location = new Point(Math.Max(120, points.Left - pointsLabel.Width - 6), 67);
            }
        }

        private static void ApplyPairPanelWidths(Panel panel)
        {
            var width = panel.Width;
            Button? remove = null;
            TextBox? left = null;
            Label? arrow = null;
            TextBox? right = null;
            Label? rightLabel = null;
            Label? pointsLabel = null;
            TextBox? points = null;

            foreach (Control child in panel.Controls)
            {
                if (child is Button button && (string?)button.Tag == TestRemoveButtonTag)
                    remove = button;
                else if (child.Name == PairLeftName)
                    left = (TextBox)child;
                else if (child.Name == PairArrowName)
                    arrow = (Label)child;
                else if (child.Name == PairRightName)
                    right = (TextBox)child;
                else if (child.Name == PairRightLabelName)
                    rightLabel = (Label)child;
                else if (child.Name == PairPointsLabelName)
                    pointsLabel = (Label)child;
                else if (child.Name == PairPointsName)
                    points = (TextBox)child;
            }

            if (remove != null)
                remove.Location = new Point(width - remove.Width - 6, 5);

            if (left != null && right != null)
            {
                var sideWidth = Math.Max(60, (width - 42) / 2);
                left.SetBounds(10, 46, sideWidth, 24);
                if (arrow != null)
                    arrow.SetBounds(left.Right + 1, 46, 20, 24);
                var rightX = left.Right + 22;
                right.SetBounds(rightX, 46, Math.Max(60, width - rightX - 10), 24);
                if (rightLabel != null)
                    rightLabel.Location = new Point(rightX, 28);
            }

            if (points != null)
            {
                points.Location = new Point(Math.Max(180, width - points.Width - 10), 79);
                if (pointsLabel != null)
                    pointsLabel.Location = new Point(Math.Max(10, points.Left - pointsLabel.Width - 6), 82);
            }
        }

        private void OnLoadTaskbook()
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Задачник PVZ (*.pvz)|*.pvz",
                DefaultExt = "pvz",
                CheckFileExists = true,
                Title = "Открыть задачник для редактирования",
                InitialDirectory = TaskbookUserFolders.ProjectsPath,
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var document = TaskbookPackageIO.Load(dialog.FileName);
                LoadFromDocument(document);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException or NotSupportedException)
            {
                MessageBox.Show(this, $"Не удалось открыть задачник:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFromDocument(TaskbookDocument document)
        {
            if (document.Tasks.Count == 0)
            {
                MessageBox.Show(this, "В файле нет задач.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveCurrentTaskFromUi();
            _tasks.Clear();
            foreach (var task in document.Tasks)
            {
                var copy = CloneTask(task);
                if (copy.Kind == TaskbookTaskKind.ShortAnswer && copy.Blanks.Count > 1)
                    copy.Blanks.RemoveRange(1, copy.Blanks.Count - 1);
                EnsureKindItems(copy);
                _tasks.Add(copy);
            }

            checkBox1.Checked = document.TopMost;
            checkBox2.Checked = document.FullScreen;
            checkBox3.Checked = document.SequentialUnlock;
            checkBox5.Checked = document.KillExplorer;
            _allowedCompilers = document.AllowedCompilers;
            UpdateAllowedCompilersButtonText();
            textBox4.Clear();
            textBox4.PlaceholderText = "задайте заново";
            _currentTaskIndex = 0;
            RebuildTaskTabs();
            LoadTaskToUi(0);
            MessageBox.Show(
                this,
                "Задачник загружен. Пароль преподавателя в .pvz не хранится в открытом виде, укажите его снова перед сохранением.",
                Text,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private async void OnCreateTaskbook()
        {
            SaveCurrentTaskFromUi();

            if (_tasks.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну задачу.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (var i = 0; i < _tasks.Count; i++)
            {
                var problem = TaskProblem(_tasks[i]);
                if (problem == null)
                    continue;

                _currentTaskIndex = i;
                RebuildTaskTabs();
                LoadTaskToUi(i);
                MessageBox.Show($"Задача {i + 1}: {problem}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Укажите пароль учителя, без него задачник нельзя править.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            var firstKind = _tasks[0].Kind;
            var subject = firstKind is TaskbookTaskKind.FillInBlanks or TaskbookTaskKind.Matching
                ? TaskbookCatalogSubjects.English
                : firstKind == TaskbookTaskKind.ShortAnswer
                    ? TaskbookCatalogSubjects.Math
                    : TaskbookCatalogSubjects.Informatics;
            var classNumber = subject == TaskbookCatalogSubjects.Informatics ? 6 : 5;
            if (!TaskbookDetailsDialog.TryChoose(this, subject, classNumber, out subject, out classNumber))
                return;

            if (!BuilderSettingsDialogs.TryPickDeliveryMode(this, out var mode))
                return;

            var document = TaskbookPublisher.CreateDocument(
                _tasks,
                textBox4.Text,
                checkBox3.Checked,
                checkBox1.Checked,
                checkBox2.Checked,
                checkBox5.Checked,
                _allowedCompilers);
            document.Subject = subject;
            document.ClassNumber = classNumber;

            if (mode == TaskbookDeliveryMode.Online)
            {
                TeacherOnlineCabinetForm.ShowForUpload(this, document);
                return;
            }

            bool buildExecutable = mode == TaskbookDeliveryMode.OfflineExecutable;
            using var dlg = new SaveFileDialog
            {
                Filter = buildExecutable
                    ? "Исполняемый файл PVZ (*.exe)|*.exe"
                    : "Задачник PVZ (*.pvz)|*.pvz",
                DefaultExt = buildExecutable ? "exe" : "pvz",
                AddExtension = true,
                FileName = buildExecutable ? "Задачник.exe" : "Задачник.pvz",
                InitialDirectory = TaskbookUserFolders.ProjectsPath,
                Title = buildExecutable
                    ? "Собрать задачник одним .exe в Документы\\PVZ\\projects"
                    : "Сохранить оффлайн-задачник в Документы\\PVZ\\projects",
            };
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            UseWaitCursor = true;
            Enabled = false;
            try
            {
                var result = buildExecutable
                    ? await TaskbookPublisher.PublishExeAsync(dlg.FileName, document)
                    : await Task.Run(() => TaskbookPublisher.PublishPackage(dlg.FileName, document));
                if (!result.Success)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Не удалось подготовить задачник.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    (buildExecutable
                        ? "Задачник собран одним файлом: ученику достаточно запустить его, PVZP ему не нужен. Внутри задачник не зашифрован, а Python и PascalABC.NET должны стоять на компьютере ученика."
                        : "Файл .pvz сжат и снабжён контрольной суммой, но не зашифрован. Передайте файл ученику для оффлайн-открытия; пароль преподавателя не нужен ученику и остаётся только у вас.")
                    + $"\n\n{result.OutputExePath ?? result.OutputPath}",
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                MessageBox.Show(this, $"Не удалось подготовить задачник:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }

        private static int ParseIntOrDefault(string? text, int defaultValue)
        {
            return int.TryParse(text, out var value) ? value : defaultValue;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
