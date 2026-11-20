namespace Wordle_Solver
{
    partial class WordleSolverForm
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
            green1 = new TextBox();
            green2 = new TextBox();
            green3 = new TextBox();
            green4 = new TextBox();
            green5 = new TextBox();
            yellow5 = new TextBox();
            yellow4 = new TextBox();
            yellow3 = new TextBox();
            yellow2 = new TextBox();
            yellow1 = new TextBox();
            grey = new TextBox();
            btnFindWords = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lCount = new Label();
            btnClear = new Button();
            outputText = new RichTextBox();
            lSuggestion = new Label();
            SuspendLayout();
            // 
            // green1
            // 
            green1.BackColor = Color.FromArgb(108, 169, 101);
            green1.BorderStyle = BorderStyle.None;
            green1.CausesValidation = false;
            green1.CharacterCasing = CharacterCasing.Upper;
            green1.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            green1.ForeColor = Color.White;
            green1.Location = new Point(33, 55);
            green1.MaxLength = 1;
            green1.Name = "green1";
            green1.Size = new Size(54, 54);
            green1.TabIndex = 0;
            green1.TextAlign = HorizontalAlignment.Center;
            // 
            // green2
            // 
            green2.BackColor = Color.FromArgb(108, 169, 101);
            green2.BorderStyle = BorderStyle.None;
            green2.CausesValidation = false;
            green2.CharacterCasing = CharacterCasing.Upper;
            green2.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            green2.ForeColor = Color.White;
            green2.Location = new Point(93, 55);
            green2.MaxLength = 1;
            green2.Name = "green2";
            green2.Size = new Size(54, 54);
            green2.TabIndex = 1;
            green2.TextAlign = HorizontalAlignment.Center;
            // 
            // green3
            // 
            green3.BackColor = Color.FromArgb(108, 169, 101);
            green3.BorderStyle = BorderStyle.None;
            green3.CausesValidation = false;
            green3.CharacterCasing = CharacterCasing.Upper;
            green3.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            green3.ForeColor = Color.White;
            green3.Location = new Point(153, 55);
            green3.MaxLength = 1;
            green3.Name = "green3";
            green3.Size = new Size(54, 54);
            green3.TabIndex = 2;
            green3.TextAlign = HorizontalAlignment.Center;
            // 
            // green4
            // 
            green4.BackColor = Color.FromArgb(108, 169, 101);
            green4.BorderStyle = BorderStyle.None;
            green4.CausesValidation = false;
            green4.CharacterCasing = CharacterCasing.Upper;
            green4.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            green4.ForeColor = Color.White;
            green4.Location = new Point(213, 55);
            green4.MaxLength = 1;
            green4.Name = "green4";
            green4.Size = new Size(54, 54);
            green4.TabIndex = 3;
            green4.TextAlign = HorizontalAlignment.Center;
            // 
            // green5
            // 
            green5.BackColor = Color.FromArgb(108, 169, 101);
            green5.BorderStyle = BorderStyle.None;
            green5.CausesValidation = false;
            green5.CharacterCasing = CharacterCasing.Upper;
            green5.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            green5.ForeColor = Color.White;
            green5.Location = new Point(273, 55);
            green5.MaxLength = 1;
            green5.Name = "green5";
            green5.Size = new Size(54, 54);
            green5.TabIndex = 4;
            green5.TextAlign = HorizontalAlignment.Center;
            // 
            // yellow5
            // 
            yellow5.BackColor = Color.FromArgb(200, 182, 83);
            yellow5.BorderStyle = BorderStyle.None;
            yellow5.CausesValidation = false;
            yellow5.CharacterCasing = CharacterCasing.Upper;
            yellow5.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            yellow5.ForeColor = Color.White;
            yellow5.Location = new Point(273, 140);
            yellow5.MaxLength = 1;
            yellow5.Name = "yellow5";
            yellow5.Size = new Size(54, 54);
            yellow5.TabIndex = 9;
            yellow5.TextAlign = HorizontalAlignment.Center;
            // 
            // yellow4
            // 
            yellow4.BackColor = Color.FromArgb(200, 182, 83);
            yellow4.BorderStyle = BorderStyle.None;
            yellow4.CausesValidation = false;
            yellow4.CharacterCasing = CharacterCasing.Upper;
            yellow4.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            yellow4.ForeColor = Color.White;
            yellow4.Location = new Point(213, 140);
            yellow4.MaxLength = 1;
            yellow4.Name = "yellow4";
            yellow4.Size = new Size(54, 54);
            yellow4.TabIndex = 8;
            yellow4.TextAlign = HorizontalAlignment.Center;
            // 
            // yellow3
            // 
            yellow3.BackColor = Color.FromArgb(200, 182, 83);
            yellow3.BorderStyle = BorderStyle.None;
            yellow3.CausesValidation = false;
            yellow3.CharacterCasing = CharacterCasing.Upper;
            yellow3.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            yellow3.ForeColor = Color.White;
            yellow3.Location = new Point(153, 140);
            yellow3.MaxLength = 1;
            yellow3.Name = "yellow3";
            yellow3.Size = new Size(54, 54);
            yellow3.TabIndex = 7;
            yellow3.TextAlign = HorizontalAlignment.Center;
            // 
            // yellow2
            // 
            yellow2.BackColor = Color.FromArgb(200, 182, 83);
            yellow2.BorderStyle = BorderStyle.None;
            yellow2.CausesValidation = false;
            yellow2.CharacterCasing = CharacterCasing.Upper;
            yellow2.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            yellow2.ForeColor = Color.White;
            yellow2.Location = new Point(93, 140);
            yellow2.MaxLength = 1;
            yellow2.Name = "yellow2";
            yellow2.Size = new Size(54, 54);
            yellow2.TabIndex = 6;
            yellow2.TextAlign = HorizontalAlignment.Center;
            // 
            // yellow1
            // 
            yellow1.BackColor = Color.FromArgb(200, 182, 83);
            yellow1.BorderStyle = BorderStyle.None;
            yellow1.CausesValidation = false;
            yellow1.CharacterCasing = CharacterCasing.Upper;
            yellow1.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            yellow1.ForeColor = Color.White;
            yellow1.Location = new Point(33, 140);
            yellow1.MaxLength = 1;
            yellow1.Name = "yellow1";
            yellow1.Size = new Size(54, 54);
            yellow1.TabIndex = 5;
            yellow1.TextAlign = HorizontalAlignment.Center;
            // 
            // grey
            // 
            grey.BackColor = Color.FromArgb(120, 124, 127);
            grey.BorderStyle = BorderStyle.None;
            grey.CausesValidation = false;
            grey.CharacterCasing = CharacterCasing.Upper;
            grey.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point);
            grey.ForeColor = Color.White;
            grey.Location = new Point(33, 227);
            grey.MaxLength = 26;
            grey.Name = "grey";
            grey.Size = new Size(294, 54);
            grey.TabIndex = 10;
            grey.TextAlign = HorizontalAlignment.Center;
            // 
            // btnFindWords
            // 
            btnFindWords.BackColor = Color.FromArgb(120, 124, 127);
            btnFindWords.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            btnFindWords.ForeColor = Color.White;
            btnFindWords.Location = new Point(33, 323);
            btnFindWords.Name = "btnFindWords";
            btnFindWords.Size = new Size(114, 52);
            btnFindWords.TabIndex = 11;
            btnFindWords.Text = "Calculate";
            btnFindWords.UseVisualStyleBackColor = false;
            btnFindWords.Click += btnFindWords_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(33, 31);
            label1.Name = "label1";
            label1.Size = new Size(102, 21);
            label1.TabIndex = 13;
            label1.Text = "Placed letters";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(33, 116);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 14;
            label2.Text = "Valid letters";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(33, 203);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 15;
            label3.Text = "Bad leters";
            // 
            // lCount
            // 
            lCount.AutoSize = true;
            lCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lCount.Location = new Point(422, 31);
            lCount.Name = "lCount";
            lCount.Size = new Size(0, 21);
            lCount.TabIndex = 16;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(120, 124, 127);
            btnClear.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(213, 323);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(114, 52);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // outputText
            // 
            outputText.BackColor = SystemColors.Window;
            outputText.BorderStyle = BorderStyle.None;
            outputText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            outputText.Location = new Point(399, 55);
            outputText.Name = "outputText";
            outputText.ReadOnly = true;
            outputText.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            outputText.Size = new Size(358, 320);
            outputText.TabIndex = 18;
            outputText.Text = "";
            outputText.Visible = false;
            //
            // lSuggestion
            //
            lSuggestion.AutoSize = true;
            lSuggestion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lSuggestion.Location = new Point(33, 395);
            lSuggestion.Name = "lSuggestion";
            lSuggestion.Size = new Size(0, 21);
            lSuggestion.TabIndex = 19;
            //
            // WordleSolverForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(794, 450);
            Controls.Add(lSuggestion);
            Controls.Add(outputText);
            Controls.Add(btnClear);
            Controls.Add(lCount);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnFindWords);
            Controls.Add(grey);
            Controls.Add(yellow5);
            Controls.Add(yellow4);
            Controls.Add(yellow3);
            Controls.Add(yellow2);
            Controls.Add(yellow1);
            Controls.Add(green5);
            Controls.Add(green4);
            Controls.Add(green3);
            Controls.Add(green2);
            Controls.Add(green1);
            MaximizeBox = false;
            Name = "WordleSolverForm";
            Text = "Wordle Solver";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox green1;
        private TextBox green2;
        private TextBox green3;
        private TextBox green4;
        private TextBox green5;
        private TextBox yellow5;
        private TextBox yellow4;
        private TextBox yellow3;
        private TextBox yellow2;
        private TextBox yellow1;
        private TextBox grey;
        private Button btnFindWords;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lCount;
        private Button btnClear;
        private RichTextBox outputText;
        private Label lSuggestion;
    }
}