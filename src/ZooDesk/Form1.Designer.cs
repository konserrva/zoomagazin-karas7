namespace ZooDesk
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            loadButton = new Button();
            cancelButton = new Button();
            syncLoadButton = new Button();
            deleteButton = new Button();
            progressBar = new ProgressBar();
            statusLabel = new Label();
            productsGrid = new DataGridView();
            groupBox1 = new GroupBox();
            addButton = new Button();
            stockNumeric = new NumericUpDown();
            priceNumeric = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            categoryTextBox = new TextBox();
            label2 = new Label();
            nameTextBox = new TextBox();
            label1 = new Label();
            prevButton = new Button();
            nextButton = new Button();
            pageLabel = new Label();
            toolTip = new ToolTip(components);
            errorProvider = new ErrorProvider(components);
            helpProvider = new HelpProvider();
            menuStrip = new MenuStrip();
            helpMenuItem = new ToolStripMenuItem();
            userGuideMenuItem = new ToolStripMenuItem();
            aboutMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stockNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)priceNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // loadButton
            // 
            loadButton.Location = new Point(12, 36);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(75, 23);
            loadButton.TabIndex = 0;
            loadButton.Text = "Загрузить";
            loadButton.UseVisualStyleBackColor = true;
            loadButton.Click += loadButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(93, 36);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 23);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // syncLoadButton
            // 
            syncLoadButton.ForeColor = Color.Red;
            syncLoadButton.Location = new Point(174, 36);
            syncLoadButton.Name = "syncLoadButton";
            syncLoadButton.Size = new Size(135, 23);
            syncLoadButton.TabIndex = 2;
            syncLoadButton.Text = "Эксперимент: .Result";
            syncLoadButton.UseVisualStyleBackColor = true;
            syncLoadButton.Click += syncLoadButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteButton.Location = new Point(737, 36);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(135, 23);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Удалить выбранное";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(315, 36);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(100, 23);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 4;
            progressBar.Visible = false;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(300, 70);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(45, 15);
            statusLabel.TabIndex = 5;
            statusLabel.Text = "Готово";
            // 
            // productsGrid
            // 
            productsGrid.AllowUserToAddRows = false;
            productsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            productsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsGrid.Location = new Point(12, 95);
            productsGrid.Name = "productsGrid";
            productsGrid.ReadOnly = true;
            productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsGrid.Size = new Size(860, 270);
            productsGrid.TabIndex = 6;
            productsGrid.CellDoubleClick += productsGrid_CellDoubleClick;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(addButton);
            groupBox1.Controls.Add(stockNumeric);
            groupBox1.Controls.Add(priceNumeric);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(categoryTextBox);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(nameTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 374);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(860, 138);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Новый товар";
            // 
            // addButton
            // 
            addButton.Location = new Point(385, 97);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 8;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // stockNumeric
            // 
            stockNumeric.Location = new Point(507, 53);
            stockNumeric.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            stockNumeric.Name = "stockNumeric";
            stockNumeric.Size = new Size(347, 23);
            stockNumeric.TabIndex = 7;
            // 
            // priceNumeric
            // 
            priceNumeric.DecimalPlaces = 2;
            priceNumeric.Location = new Point(105, 53);
            priceNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            priceNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            priceNumeric.Name = "priceNumeric";
            priceNumeric.Size = new Size(311, 23);
            priceNumeric.TabIndex = 6;
            priceNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(438, 61);
            label4.Name = "label4";
            label4.Size = new Size(77, 15);
            label4.TabIndex = 8;
            label4.Text = "Остаток, шт.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 61);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 9;
            label3.Text = "Цена, руб.";
            // 
            // categoryTextBox
            // 
            categoryTextBox.Location = new Point(507, 16);
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.Size = new Size(347, 23);
            categoryTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(438, 24);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 10;
            label2.Text = "Категория";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(105, 16);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(311, 23);
            nameTextBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 11;
            label1.Text = "Название";
            // 
            // prevButton
            // 
            prevButton.Location = new Point(12, 66);
            prevButton.Name = "prevButton";
            prevButton.Size = new Size(75, 23);
            prevButton.TabIndex = 9;
            prevButton.Text = "◄ Назад";
            prevButton.UseVisualStyleBackColor = true;
            prevButton.Click += prevButton_Click;
            // 
            // nextButton
            // 
            nextButton.Location = new Point(190, 66);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(75, 23);
            nextButton.TabIndex = 10;
            nextButton.Text = "Вперёд ►";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
            // 
            // pageLabel
            // 
            pageLabel.AutoSize = true;
            pageLabel.Location = new Point(93, 70);
            pageLabel.Name = "pageLabel";
            pageLabel.Size = new Size(95, 15);
            pageLabel.TabIndex = 11;
            pageLabel.Text = "Страница 1 из 1";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { helpMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(884, 24);
            menuStrip.TabIndex = 8;
            // 
            // helpMenuItem
            // 
            helpMenuItem.DropDownItems.AddRange(new ToolStripItem[] { userGuideMenuItem, aboutMenuItem });
            helpMenuItem.Name = "helpMenuItem";
            helpMenuItem.Size = new Size(62, 20);
            helpMenuItem.Text = "Справка";
            // 
            // userGuideMenuItem
            // 
            userGuideMenuItem.Name = "userGuideMenuItem";
            userGuideMenuItem.Size = new Size(196, 22);
            userGuideMenuItem.Text = "Руководство пользователя";
            userGuideMenuItem.Click += userGuideMenuItem_Click;
            // 
            // aboutMenuItem
            // 
            aboutMenuItem.Name = "aboutMenuItem";
            aboutMenuItem.Size = new Size(196, 22);
            aboutMenuItem.Text = "О программе";
            aboutMenuItem.Click += aboutMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 524);
            Controls.Add(menuStrip);
            Controls.Add(pageLabel);
            Controls.Add(nextButton);
            Controls.Add(prevButton);
            Controls.Add(groupBox1);
            Controls.Add(productsGrid);
            Controls.Add(statusLabel);
            Controls.Add(progressBar);
            Controls.Add(deleteButton);
            Controls.Add(syncLoadButton);
            Controls.Add(cancelButton);
            Controls.Add(loadButton);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            Text = "Зоомагазин «Карась» — товары";
            ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stockNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)priceNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loadButton;
        private Button cancelButton;
        private Button syncLoadButton;
        private Button deleteButton;
        private ProgressBar progressBar;
        private Label statusLabel;
        private DataGridView productsGrid;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox nameTextBox;
        private Label label1;
        private Label label4;
        private Label label3;
        private TextBox categoryTextBox;
        private Button addButton;
        private NumericUpDown stockNumeric;
        private NumericUpDown priceNumeric;
        private Button prevButton;
        private Button nextButton;
        private Label pageLabel;
        private ToolTip toolTip;
        private ErrorProvider errorProvider;
        private HelpProvider helpProvider;
        private MenuStrip menuStrip;
        private ToolStripMenuItem helpMenuItem;
        private ToolStripMenuItem userGuideMenuItem;
        private ToolStripMenuItem aboutMenuItem;
    }
}
