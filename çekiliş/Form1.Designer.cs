namespace çekiliş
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
            buttonKatil = new Button();
            buttonCek = new Button();
            listBoxhediyeler = new ListBox();
            listBoxkatilanlar = new ListBox();
            labelkatilanlar = new Label();
            labelhediyeler = new Label();
            textBoxkatililanlar = new TextBox();
            SuspendLayout();
            // 
            // buttonKatil
            // 
            buttonKatil.Location = new Point(245, 34);
            buttonKatil.Name = "buttonKatil";
            buttonKatil.Size = new Size(75, 23);
            buttonKatil.TabIndex = 0;
            buttonKatil.Text = "KATIL";
            buttonKatil.UseVisualStyleBackColor = true;
            buttonKatil.Click += buttonKatil_Click;
            // 
            // buttonCek
            // 
            buttonCek.Location = new Point(507, 34);
            buttonCek.Name = "buttonCek";
            buttonCek.Size = new Size(75, 23);
            buttonCek.TabIndex = 0;
            buttonCek.Text = "ÇEK";
            buttonCek.UseVisualStyleBackColor = true;
            buttonCek.Click += buttonCek_Click;
            // 
            // listBoxhediyeler
            // 
            listBoxhediyeler.FormattingEnabled = true;
            listBoxhediyeler.ItemHeight = 15;
            listBoxhediyeler.Location = new Point(384, 88);
            listBoxhediyeler.Name = "listBoxhediyeler";
            listBoxhediyeler.Size = new Size(159, 274);
            listBoxhediyeler.TabIndex = 1;
            // 
            // listBoxkatilanlar
            // 
            listBoxkatilanlar.FormattingEnabled = true;
            listBoxkatilanlar.ItemHeight = 15;
            listBoxkatilanlar.Location = new Point(92, 88);
            listBoxkatilanlar.Name = "listBoxkatilanlar";
            listBoxkatilanlar.Size = new Size(159, 274);
            listBoxkatilanlar.TabIndex = 1;
            // 
            // labelkatilanlar
            // 
            labelkatilanlar.AutoSize = true;
            labelkatilanlar.Location = new Point(12, 37);
            labelkatilanlar.Name = "labelkatilanlar";
            labelkatilanlar.Size = new Size(106, 15);
            labelkatilanlar.TabIndex = 2;
            labelkatilanlar.Text = "Katılan kullanıcılar:";
            // 
            // labelhediyeler
            // 
            labelhediyeler.AutoSize = true;
            labelhediyeler.Location = new Point(411, 37);
            labelhediyeler.Name = "labelhediyeler";
            labelhediyeler.Size = new Size(90, 15);
            labelhediyeler.TabIndex = 2;
            labelhediyeler.Text = "Çıkan Hediyeler";
            // 
            // textBoxkatililanlar
            // 
            textBoxkatililanlar.Location = new Point(124, 34);
            textBoxkatililanlar.Name = "textBoxkatililanlar";
            textBoxkatililanlar.Size = new Size(100, 23);
            textBoxkatililanlar.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxkatililanlar);
            Controls.Add(labelhediyeler);
            Controls.Add(labelkatilanlar);
            Controls.Add(listBoxkatilanlar);
            Controls.Add(listBoxhediyeler);
            Controls.Add(buttonCek);
            Controls.Add(buttonKatil);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonKatil;
        private Button buttonCek;
        private ListBox listBoxhediyeler;
        private ListBox listBoxkatilanlar;
        private Label labelkatilanlar;
        private Label labelhediyeler;
        private TextBox textBoxkatililanlar;
    }
}
