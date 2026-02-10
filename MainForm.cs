using System.Drawing;
using System.Windows.Forms;

namespace HangulBlockSplitter.WinForms;

internal sealed class MainForm : Form
{
    private TextBox _inputTextBox = null!;
    private TextBox _outputTextBox = null!;
    private CheckBox _splitComplexCheckBox = null!;
    private CheckBox _insertSpacesCheckBox = null!;
    private CheckBox _liveUpdateCheckBox = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    public MainForm()
    {
        Text = "Hangul Block Splitter";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(720, 520);
        AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(12),
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var inputGroup = BuildTextAreaGroup(
            title: "Input",
            labelText: "&Input text",
            accessibleName: "Input text",
            accessibleDescription: "Type or paste text to split.",
            readOnly: false,
            out _inputTextBox
        );
        inputGroup.TabIndex = 0;

        var optionsGroup = BuildOptionsGroup();
        optionsGroup.TabIndex = 1;

        var buttonsFlow = BuildButtonsFlow();
        buttonsFlow.TabIndex = 2;

        var outputGroup = BuildTextAreaGroup(
            title: "Output",
            labelText: "&Output text (read-only)",
            accessibleName: "Output text",
            accessibleDescription: "Read-only output field with the split result.",
            readOnly: true,
            out _outputTextBox
        );
        outputGroup.TabIndex = 3;

        var statusStrip = BuildStatusStrip();
        statusStrip.TabIndex = 4;

        root.Controls.Add(inputGroup, 0, 0);
        root.Controls.Add(optionsGroup, 0, 1);
        root.Controls.Add(buttonsFlow, 0, 2);
        root.Controls.Add(outputGroup, 0, 3);
        root.Controls.Add(statusStrip, 0, 4);

        Controls.Add(root);

        WireEvents();
        Shown += (_, _) => _inputTextBox.Focus();
        UpdateOutput(announce: false);
    }

    private StatusStrip BuildStatusStrip()
    {
        var statusStrip = new StatusStrip { SizingGrip = false, TabStop = false };
        _statusLabel = new ToolStripStatusLabel { Text = "Ready." };
        statusStrip.Items.Add(_statusLabel);
        return statusStrip;
    }

    private Control BuildOptionsGroup()
    {
        var optionsGroup = new GroupBox
        {
            Text = "Options",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            TabStop = false,
        };

        var optionsFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(10, 8, 10, 10),
        };

        _splitComplexCheckBox = new CheckBox
        {
            Text = "Split complex letters (ㅘ → ㅗㅏ, ㄳ → ㄱㅅ, ㅄ → ㅂㅅ)",
            AutoSize = true,
            Checked = true,
            TabIndex = 0,
            AccessibleName = "Split complex letters",
            AccessibleDescription = "When enabled, complex vowels and final consonant clusters are split into smaller letters.",
        };

        _insertSpacesCheckBox = new CheckBox
        {
            Text = "Insert spaces between letters",
            AutoSize = true,
            Checked = false,
            TabIndex = 1,
            AccessibleName = "Insert spaces between letters",
            AccessibleDescription = "When enabled, spaces are inserted between output Hangul letters.",
        };

        _liveUpdateCheckBox = new CheckBox
        {
            Text = "Update output as you type",
            AutoSize = true,
            Checked = true,
            TabIndex = 2,
            AccessibleName = "Update output as you type",
            AccessibleDescription = "When disabled, press Split to update the output.",
        };

        optionsFlow.Controls.Add(_splitComplexCheckBox);
        optionsFlow.Controls.Add(_insertSpacesCheckBox);
        optionsFlow.Controls.Add(_liveUpdateCheckBox);

        optionsGroup.Controls.Add(optionsFlow);
        return optionsGroup;
    }

    private Control BuildButtonsFlow()
    {
        var buttonsFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 8),
        };

        var splitButton = new Button
        {
            Text = "&Split",
            AutoSize = true,
            TabIndex = 0,
            AccessibleName = "Split",
            AccessibleDescription = "Splits the input text into Hangul letters and updates the output field.",
        };

        var copyButton = new Button
        {
            Text = "&Copy output",
            AutoSize = true,
            TabIndex = 1,
            AccessibleName = "Copy output",
            AccessibleDescription = "Copies the output text to the clipboard.",
        };

        var clearButton = new Button
        {
            Text = "C&lear",
            AutoSize = true,
            TabIndex = 2,
            AccessibleName = "Clear",
            AccessibleDescription = "Clears both input and output fields.",
        };

        splitButton.Click += (_, _) => UpdateOutput(announce: true);
        copyButton.Click += (_, _) => CopyOutput();
        clearButton.Click += (_, _) => ClearAll();

        buttonsFlow.Controls.Add(splitButton);
        buttonsFlow.Controls.Add(copyButton);
        buttonsFlow.Controls.Add(clearButton);

        AcceptButton = splitButton;

        return buttonsFlow;
    }

    private static Control BuildTextAreaGroup(
        string title,
        string labelText,
        string accessibleName,
        string accessibleDescription,
        bool readOnly,
        out TextBox textBox
    )
    {
        var group = new GroupBox { Text = title, Dock = DockStyle.Fill, TabStop = false };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(10, 8, 10, 10),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var label = new Label
        {
            Text = labelText,
            AutoSize = true,
            UseMnemonic = true,
            TabStop = false,
            TabIndex = 0,
        };

        textBox = new TextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = readOnly,
            AcceptsReturn = true,
            AcceptsTab = false,
            WordWrap = true,
            TabIndex = 1,
            AccessibleName = accessibleName,
            AccessibleDescription = accessibleDescription,
        };

        if (readOnly)
        {
            // Keep the default text background (unlike disabling the control).
            textBox.BackColor = SystemColors.Window;
        }

        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(textBox, 0, 1);

        group.Controls.Add(layout);
        return group;
    }

    private void WireEvents()
    {
        _inputTextBox.TextChanged += (_, _) =>
        {
            if (_liveUpdateCheckBox.Checked) UpdateOutput(announce: false);
        };

        _splitComplexCheckBox.CheckedChanged += (_, _) =>
        {
            if (_liveUpdateCheckBox.Checked) UpdateOutput(announce: false);
        };

        _insertSpacesCheckBox.CheckedChanged += (_, _) =>
        {
            if (_liveUpdateCheckBox.Checked) UpdateOutput(announce: false);
        };

        _liveUpdateCheckBox.CheckedChanged += (_, _) =>
        {
            if (_liveUpdateCheckBox.Checked)
            {
                UpdateOutput(announce: false);
                SetStatus("Live update is on.");
                return;
            }

            SetStatus("Live update is off. Press Split to update the output.");
        };
    }

    private void UpdateOutput(bool announce)
    {
        var output = HangulSplitter.Split(
            _inputTextBox.Text,
            new SplitOptions(
                SplitComplexLetters: _splitComplexCheckBox.Checked,
                InsertSpacesBetweenLetters: _insertSpacesCheckBox.Checked
            )
        );

        _outputTextBox.Text = output;
        if (announce) SetStatus("Output updated.");
    }

    private void CopyOutput()
    {
        var text = _outputTextBox.Text;
        if (string.IsNullOrEmpty(text))
        {
            SetStatus("Nothing to copy.");
            return;
        }

        try
        {
            Clipboard.SetText(text);
            SetStatus("Output copied to clipboard.");
        }
        catch
        {
            SetStatus("Copy failed. Select the output field and copy manually.");
        }
    }

    private void ClearAll()
    {
        _inputTextBox.Clear();
        _outputTextBox.Clear();
        _inputTextBox.Focus();
        SetStatus("Cleared.");
    }

    private void SetStatus(string message)
    {
        _statusLabel.Text = message;
    }
}
