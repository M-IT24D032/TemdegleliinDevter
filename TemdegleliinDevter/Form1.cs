using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TemdegleliinDevter
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip = null!;
        private ToolStrip toolStrip = null!;
        private TabControl tabControl = null!;
        private StatusStrip statusStrip = null!;

        private ToolStripStatusLabel lblReady = null!;
        private ToolStripStatusLabel lblRow = null!;
        private ToolStripStatusLabel lblCol = null!;
        private ToolStripStatusLabel lblLineRight = null!;

        private int noteCounter = 1;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            AddNewTab($"Тэмдэглэл{noteCounter}", "");
        }

        private void CreateNextNoteTab()
        {
            noteCounter++;
            AddNewTab($"Тэмдэглэл{noteCounter}", "");
        }

        private void SetupUI()
        {
            this.Text = "Тэмдэглэлийн дэвтэр";
            this.Size = new Size(920, 540);
            this.StartPosition = FormStartPosition.CenterScreen;

            menuStrip = new MenuStrip();

            var mnuFile = new ToolStripMenuItem("Файл");
            mnuFile.DropDownItems.Add("Шинэ", null, (s, e) => CreateNextNoteTab());
            mnuFile.DropDownItems.Add("Нээх...", null, OpenFile_Click);
            mnuFile.DropDownItems.Add("Хадгалах", null, SaveFile_Click);
            mnuFile.DropDownItems.Add(new ToolStripSeparator());
            mnuFile.DropDownItems.Add("Гарах", null, (s, e) => this.Close());

            var mnuEdit = new ToolStripMenuItem("Засвар");
            mnuEdit.DropDownItems.Add("Буцаах", null, (s, e) => GetCurrentRichTextBox()?.Undo());
            mnuEdit.DropDownItems.Add("Дахих", null, (s, e) => GetCurrentRichTextBox()?.Redo());
            mnuEdit.DropDownItems.Add(new ToolStripSeparator());
            mnuEdit.DropDownItems.Add("Хайчлах", null, (s, e) => GetCurrentRichTextBox()?.Cut());
            mnuEdit.DropDownItems.Add("Хуулах", null, (s, e) => GetCurrentRichTextBox()?.Copy());
            mnuEdit.DropDownItems.Add("Буулгах", null, (s, e) => GetCurrentRichTextBox()?.Paste());

            var mnuView = new ToolStripMenuItem("Үзэх");
            mnuView.DropDownItems.Add("Фонт солих...", null, ChangeFont_Click);

            var mnuWeb = new ToolStripMenuItem("Вэб Апп");
            var mnuWindow = new ToolStripMenuItem("Цонх");
            mnuWindow.DropDownItems.Add("Одоогийн табыг хаах", null, (s, e) =>
            {
                if (tabControl.TabPages.Count > 1 && tabControl.SelectedTab != null)
                    tabControl.TabPages.Remove(tabControl.SelectedTab);
            });

            var mnuHelp = new ToolStripMenuItem("Тусламж");
            mnuHelp.DropDownItems.Add("About", null, (s, e) => OpenAboutForm());

            var mnuOther = new ToolStripMenuItem("Бусад");

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                mnuFile, mnuEdit, mnuView, mnuWeb, mnuWindow, mnuHelp, mnuOther
            });

            toolStrip = new ToolStrip
            {
                GripStyle = ToolStripGripStyle.Hidden
            };

            var btnNew = new ToolStripButton("📄", null, (s, e) => CreateNextNoteTab()) { ToolTipText = "Шинэ" };
            var btnOpen = new ToolStripButton("📂", null, OpenFile_Click) { ToolTipText = "Нээх" };
            var btnSave = new ToolStripButton("💾", null, SaveFile_Click) { ToolTipText = "Хадгалах" };
            var btnSaveAll = new ToolStripButton("🖫", null, SaveFile_Click) { ToolTipText = "Хадгалах" };
            var btnPrint = new ToolStripButton("🖨", null, (s, e) => MessageBox.Show("Хэвлэх цонх бэлэн.", "Хэвлэх")) { ToolTipText = "Хэвлэх" };

            var btnCut = new ToolStripButton("✂", null, (s, e) => GetCurrentRichTextBox()?.Cut()) { ToolTipText = "Хайчлах" };
            var btnCopy = new ToolStripButton("📄", null, (s, e) => GetCurrentRichTextBox()?.Copy()) { ToolTipText = "Хуулах" };
            var btnPaste = new ToolStripButton("📋", null, (s, e) => GetCurrentRichTextBox()?.Paste()) { ToolTipText = "Буулгах" };

            var btnUndo = new ToolStripButton("↺", null, (s, e) => GetCurrentRichTextBox()?.Undo()) { ToolTipText = "Буцаах" };
            var btnRedo = new ToolStripButton("↻", null, (s, e) => GetCurrentRichTextBox()?.Redo()) { ToolTipText = "Дахих" };
            var btnFind = new ToolStripButton("🔍", null, (s, e) => MessageBox.Show("Хайлтын цонх.", "Хайх")) { ToolTipText = "Хайх" };
            var btnInfoIcon = new ToolStripButton("ⓘ", null, (s, e) => OpenAboutForm()) { ToolTipText = "Мэдээлэл" };
            var btnImage = new ToolStripButton("🖼", null, (s, e) => ChangeFont_Click(s, e)) { ToolTipText = "Фонт" };

            var lblMyInfo = new ToolStripLabel("Миний мэдээлэл")
            {
                Alignment = ToolStripItemAlignment.Right,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                IsLink = true
            };
            lblMyInfo.Click += (s, e) => OpenAboutForm();

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnNew, btnOpen, btnSave, btnSaveAll, btnPrint,
                new ToolStripSeparator(),
                btnCut, btnCopy, btnPaste,
                new ToolStripSeparator(),
                btnUndo, btnRedo, btnFind, btnInfoIcon, btnImage,
                lblMyInfo
            });

            statusStrip = new StatusStrip();
            lblReady = new ToolStripStatusLabel("Ready")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblRow = new ToolStripStatusLabel("Мөр: 1")
            {
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblCol = new ToolStripStatusLabel("Багана: 1")
            {
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblLineRight = new ToolStripStatusLabel("Line : 1")
            {
                AutoSize = true,
                Margin = new Padding(15, 0, 10, 0),
                TextAlign = ContentAlignment.MiddleRight
            };

            statusStrip.Items.AddRange(new ToolStripItem[] { lblReady, lblRow, lblCol, lblLineRight });

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };
            tabControl.SelectedIndexChanged += (s, e) => UpdateStatus();

            this.Controls.Add(tabControl);
            this.Controls.Add(toolStrip);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void OpenAboutForm()
        {
            using (AboutForm about = new AboutForm())
            {
                about.ShowDialog(this);
            }
        }

        private void AddNewTab(string title, string content)
        {
            TabPage tabPage = new TabPage(title)
            {
                Tag = true
            };

            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11F),
                Text = content,
                WordWrap = false
            };

            tabPage.Tag = false;

            rtb.TextChanged += (s, e) =>
            {
                if (tabPage.Tag is bool isModified && !isModified)
                {
                    tabPage.Tag = true;
                    if (!tabPage.Text.EndsWith("*"))
                        tabPage.Text += "*";
                }
                UpdateStatus();
            };

            rtb.SelectionChanged += (s, e) => UpdateStatus();
            rtb.KeyUp += (s, e) => UpdateStatus();
            rtb.MouseUp += (s, e) => UpdateStatus();

            tabPage.Controls.Add(rtb);
            tabControl.TabPages.Add(tabPage);
            tabControl.SelectedTab = tabPage;
            UpdateStatus();
        }

        private RichTextBox? GetCurrentRichTextBox()
        {
            if (tabControl.SelectedTab == null) return null;
            foreach (Control c in tabControl.SelectedTab.Controls)
            {
                if (c is RichTextBox rtb) return rtb;
            }
            return null;
        }

        private void UpdateStatus()
        {
            RichTextBox? rtb = GetCurrentRichTextBox();
            if (rtb == null) return;

            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index) + 1;
            int firstChar = rtb.GetFirstCharIndexOfCurrentLine();
            int col = (index - firstChar) + 1;

            lblRow.Text = $"Мөр: {line}";
            lblCol.Text = $"Багана: {col}";
            lblLineRight.Text = $"Line : {line}";
        }

        private void OpenFile_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string text = File.ReadAllText(ofd.FileName);
                    string fileName = Path.GetFileName(ofd.FileName);
                    AddNewTab(fileName, text);
                    if (tabControl.SelectedTab != null)
                    {
                        tabControl.SelectedTab.Tag = false;
                        tabControl.SelectedTab.Text = fileName;
                    }
                }
            }
        }

        private void SaveFile_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = GetCurrentRichTextBox();
            if (rtb == null || tabControl.SelectedTab == null) return;

            string defaultName = tabControl.SelectedTab.Text.TrimEnd('*');
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*", FileName = defaultName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, rtb.Text);
                    tabControl.SelectedTab.Tag = false;
                    tabControl.SelectedTab.Text = Path.GetFileName(sfd.FileName);
                }
            }
        }

        private void ChangeFont_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = GetCurrentRichTextBox();
            if (rtb == null) return;

            using (FontDialog fd = new FontDialog { Font = rtb.Font })
            {
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    rtb.Font = fd.Font;
                }
            }
        }
    }
}