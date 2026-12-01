namespace BandForms
{
    partial class FormAddBand
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textBoxName = new TextBox();
            textBoxGenre = new TextBox();
            textBoxCountry = new TextBox();
            textBoxYear = new TextBox();
            checkBoxActive = new CheckBox();
            buttonCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            buttonOk = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.Location = new Point(126, 118);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(450, 31);
            textBoxName.TabIndex = 0;
            textBoxName.TextChanged += textBoxName_TextChanged;
            // 
            // textBoxGenre
            // 
            textBoxGenre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxGenre.Location = new Point(126, 207);
            textBoxGenre.Name = "textBoxGenre";
            textBoxGenre.Size = new Size(450, 31);
            textBoxGenre.TabIndex = 1;
            textBoxGenre.TextChanged += textBoxGenre_TextChanged;
            // 
            // textBoxCountry
            // 
            textBoxCountry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxCountry.Location = new Point(126, 308);
            textBoxCountry.Name = "textBoxCountry";
            textBoxCountry.Size = new Size(450, 31);
            textBoxCountry.TabIndex = 2;
            textBoxCountry.TextChanged += textBoxCountry_TextChanged;
            // 
            // textBoxYear
            // 
            textBoxYear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxYear.Location = new Point(126, 397);
            textBoxYear.Name = "textBoxYear";
            textBoxYear.Size = new Size(450, 31);
            textBoxYear.TabIndex = 3;
            textBoxYear.TextChanged += textBoxYear_TextChanged;
            // 
            // checkBoxActive
            // 
            checkBoxActive.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            checkBoxActive.AutoSize = true;
            checkBoxActive.Checked = true;
            checkBoxActive.CheckState = CheckState.Checked;
            checkBoxActive.Location = new Point(126, 444);
            checkBoxActive.Name = "checkBoxActive";
            checkBoxActive.Size = new Size(78, 29);
            checkBoxActive.TabIndex = 4;
            checkBoxActive.Text = "Aktív";
            checkBoxActive.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(491, 503);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(112, 34);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // buttonOk
            // 
            buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(373, 503);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(112, 34);
            buttonOk.TabIndex = 7;
            buttonOk.Text = "Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(50, 21);
            label1.Name = "label1";
            label1.Size = new Size(256, 41);
            label1.TabIndex = 8;
            label1.Text = "Új banda felvétele";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(126, 78);
            label2.Name = "label2";
            label2.Size = new Size(43, 25);
            label2.TabIndex = 9;
            label2.Text = "Név";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(126, 164);
            label3.Name = "label3";
            label3.Size = new Size(57, 25);
            label3.TabIndex = 10;
            label3.Text = "Műfaj";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(126, 261);
            label4.Name = "label4";
            label4.Size = new Size(68, 25);
            label4.TabIndex = 11;
            label4.Text = "Ország";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(126, 369);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 12;
            label5.Text = "Alapítás éve";
            // 
            // FormAddBand
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(873, 562);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonOk);
            Controls.Add(buttonCancel);
            Controls.Add(checkBoxActive);
            Controls.Add(textBoxYear);
            Controls.Add(textBoxCountry);
            Controls.Add(textBoxGenre);
            Controls.Add(textBoxName);
            Name = "FormAddBand";
            Text = "FormAddBand";
            Load += FormAddBand_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxGenre;
        private TextBox textBoxCountry;
        private TextBox textBoxYear;
        private CheckBox checkBoxActive;
        private Button button1;
        private Button buttonCancel;
        private ErrorProvider errorProvider1;
        private Button buttonOk;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}