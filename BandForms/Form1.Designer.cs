namespace BandForms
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
            textBoxNameFilter = new TextBox();
            textBoxGenreFilter = new TextBox();
            listBoxBands = new ListBox();
            bandBindingSource = new BindingSource(components);
            buttonAdd = new Button();
            buttonDelete = new Button();
            textBoxSelectedName = new TextBox();
            textBoxSelectedCountry = new TextBox();
            buttonSave = new Button();
            checkBoxSelectedActive = new CheckBox();
            dataGridView1 = new DataGridView();
            azonositoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            zenekarDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mufajDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            orszagDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            alakulasEveDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            statuszDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bandSummaryBindingSource = new BindingSource(components);
            buttonExit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)bandBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bandSummaryBindingSource).BeginInit();
            SuspendLayout();
            // 
            // textBoxNameFilter
            // 
            textBoxNameFilter.Location = new Point(25, 118);
            textBoxNameFilter.Name = "textBoxNameFilter";
            textBoxNameFilter.PlaceholderText = "Szűrés névre...";
            textBoxNameFilter.Size = new Size(364, 31);
            textBoxNameFilter.TabIndex = 0;
            textBoxNameFilter.TextChanged += textBoxNameFilter_TextChanged;
            // 
            // textBoxGenreFilter
            // 
            textBoxGenreFilter.Location = new Point(25, 185);
            textBoxGenreFilter.Name = "textBoxGenreFilter";
            textBoxGenreFilter.PlaceholderText = "Szűrés műfajra...";
            textBoxGenreFilter.Size = new Size(364, 31);
            textBoxGenreFilter.TabIndex = 1;
            textBoxGenreFilter.TextChanged += textBoxGenreFilter_TextChanged;
            // 
            // listBoxBands
            // 
            listBoxBands.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxBands.DataSource = bandBindingSource;
            listBoxBands.DisplayMember = "Name";
            listBoxBands.FormattingEnabled = true;
            listBoxBands.ItemHeight = 25;
            listBoxBands.Location = new Point(25, 262);
            listBoxBands.Name = "listBoxBands";
            listBoxBands.Size = new Size(364, 654);
            listBoxBands.TabIndex = 2;
            // 
            // bandBindingSource
            // 
            bandBindingSource.DataSource = typeof(BookModels.Band);
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAdd.Location = new Point(25, 954);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(112, 34);
            buttonAdd.TabIndex = 3;
            buttonAdd.Text = "Új zenekar";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDelete.Location = new Point(277, 954);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(112, 34);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Törlés";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // textBoxSelectedName
            // 
            textBoxSelectedName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSelectedName.DataBindings.Add(new Binding("Text", bandBindingSource, "Name", true));
            textBoxSelectedName.Location = new Point(572, 180);
            textBoxSelectedName.Name = "textBoxSelectedName";
            textBoxSelectedName.Size = new Size(379, 31);
            textBoxSelectedName.TabIndex = 5;
            // 
            // textBoxSelectedCountry
            // 
            textBoxSelectedCountry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSelectedCountry.DataBindings.Add(new Binding("Text", bandBindingSource, "Country", true));
            textBoxSelectedCountry.Location = new Point(1042, 180);
            textBoxSelectedCountry.Name = "textBoxSelectedCountry";
            textBoxSelectedCountry.Size = new Size(316, 31);
            textBoxSelectedCountry.TabIndex = 6;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave.Location = new Point(1537, 177);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 7;
            buttonSave.Text = "Módosítás mentése";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // checkBoxSelectedActive
            // 
            checkBoxSelectedActive.AutoSize = true;
            checkBoxSelectedActive.DataBindings.Add(new Binding("Checked", bandBindingSource, "IsActive", true));
            checkBoxSelectedActive.Location = new Point(1427, 182);
            checkBoxSelectedActive.Name = "checkBoxSelectedActive";
            checkBoxSelectedActive.Size = new Size(78, 29);
            checkBoxSelectedActive.TabIndex = 9;
            checkBoxSelectedActive.Text = "Aktív";
            checkBoxSelectedActive.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { azonositoDataGridViewTextBoxColumn, zenekarDataGridViewTextBoxColumn, mufajDataGridViewTextBoxColumn, orszagDataGridViewTextBoxColumn, alakulasEveDataGridViewTextBoxColumn, statuszDataGridViewTextBoxColumn });
            dataGridView1.DataSource = bandSummaryBindingSource;
            dataGridView1.Location = new Point(572, 262);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1077, 670);
            dataGridView1.TabIndex = 10;
            // 
            // azonositoDataGridViewTextBoxColumn
            // 
            azonositoDataGridViewTextBoxColumn.DataPropertyName = "Azonosito";
            azonositoDataGridViewTextBoxColumn.HeaderText = "Azonosito";
            azonositoDataGridViewTextBoxColumn.MinimumWidth = 8;
            azonositoDataGridViewTextBoxColumn.Name = "azonositoDataGridViewTextBoxColumn";
            azonositoDataGridViewTextBoxColumn.Width = 150;
            // 
            // zenekarDataGridViewTextBoxColumn
            // 
            zenekarDataGridViewTextBoxColumn.DataPropertyName = "Zenekar";
            zenekarDataGridViewTextBoxColumn.HeaderText = "Zenekar";
            zenekarDataGridViewTextBoxColumn.MinimumWidth = 8;
            zenekarDataGridViewTextBoxColumn.Name = "zenekarDataGridViewTextBoxColumn";
            zenekarDataGridViewTextBoxColumn.Width = 150;
            // 
            // mufajDataGridViewTextBoxColumn
            // 
            mufajDataGridViewTextBoxColumn.DataPropertyName = "Mufaj";
            mufajDataGridViewTextBoxColumn.HeaderText = "Mufaj";
            mufajDataGridViewTextBoxColumn.MinimumWidth = 8;
            mufajDataGridViewTextBoxColumn.Name = "mufajDataGridViewTextBoxColumn";
            mufajDataGridViewTextBoxColumn.Width = 150;
            // 
            // orszagDataGridViewTextBoxColumn
            // 
            orszagDataGridViewTextBoxColumn.DataPropertyName = "Orszag";
            orszagDataGridViewTextBoxColumn.HeaderText = "Orszag";
            orszagDataGridViewTextBoxColumn.MinimumWidth = 8;
            orszagDataGridViewTextBoxColumn.Name = "orszagDataGridViewTextBoxColumn";
            orszagDataGridViewTextBoxColumn.Width = 150;
            // 
            // alakulasEveDataGridViewTextBoxColumn
            // 
            alakulasEveDataGridViewTextBoxColumn.DataPropertyName = "AlakulasEve";
            alakulasEveDataGridViewTextBoxColumn.HeaderText = "AlakulasEve";
            alakulasEveDataGridViewTextBoxColumn.MinimumWidth = 8;
            alakulasEveDataGridViewTextBoxColumn.Name = "alakulasEveDataGridViewTextBoxColumn";
            alakulasEveDataGridViewTextBoxColumn.Width = 150;
            // 
            // statuszDataGridViewTextBoxColumn
            // 
            statuszDataGridViewTextBoxColumn.DataPropertyName = "Statusz";
            statuszDataGridViewTextBoxColumn.HeaderText = "Statusz";
            statuszDataGridViewTextBoxColumn.MinimumWidth = 8;
            statuszDataGridViewTextBoxColumn.Name = "statuszDataGridViewTextBoxColumn";
            statuszDataGridViewTextBoxColumn.Width = 150;
            // 
            // bandSummaryBindingSource
            // 
            bandSummaryBindingSource.DataSource = typeof(BandSummary);
            // 
            // buttonExit
            // 
            buttonExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonExit.Location = new Point(1673, 954);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(112, 34);
            buttonExit.TabIndex = 11;
            buttonExit.Text = "Kilépés";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(25, 47);
            label1.Name = "label1";
            label1.Size = new Size(207, 41);
            label1.TabIndex = 12;
            label1.Text = "Banda szűrése";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1042, 124);
            label2.Name = "label2";
            label2.Size = new Size(128, 25);
            label2.TabIndex = 13;
            label2.Text = "Banda országa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(572, 124);
            label3.Name = "label3";
            label3.Size = new Size(103, 25);
            label3.TabIndex = 14;
            label3.Text = "Banda neve";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F);
            label4.Location = new Point(572, 47);
            label4.Name = "label4";
            label4.Size = new Size(261, 41);
            label4.TabIndex = 15;
            label4.Text = "Banda módosítása";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1812, 1015);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonExit);
            Controls.Add(dataGridView1);
            Controls.Add(checkBoxSelectedActive);
            Controls.Add(buttonSave);
            Controls.Add(textBoxSelectedCountry);
            Controls.Add(textBoxSelectedName);
            Controls.Add(buttonDelete);
            Controls.Add(buttonAdd);
            Controls.Add(listBoxBands);
            Controls.Add(textBoxGenreFilter);
            Controls.Add(textBoxNameFilter);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bandBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bandSummaryBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNameFilter;
        private TextBox textBoxGenreFilter;
        private ListBox listBoxBands;
        private Button buttonAdd;
        private Button buttonDelete;
        private TextBox textBoxSelectedName;
        private TextBox textBoxSelectedCountry;
        private Button buttonSave;
        private CheckBox checkBoxSelectedActive;
        private DataGridView dataGridView1;
        private Button buttonExit;
        private BindingSource bandBindingSource;
        private BindingSource bandSummaryBindingSource;
        private DataGridViewTextBoxColumn azonositoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn zenekarDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mufajDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orszagDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn alakulasEveDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn statuszDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
