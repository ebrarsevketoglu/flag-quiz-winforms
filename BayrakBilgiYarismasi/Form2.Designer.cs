namespace BayrakBilgiYarismasi
{
    partial class Form2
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_selectCountry = new System.Windows.Forms.Label();
            this.lbl_trueCountry = new System.Windows.Forms.Label();
            this.lbl_point = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.btn_nextFlag = new System.Windows.Forms.Button();
            this.lbl_score = new System.Windows.Forms.Label();
            this.lbl_trueAnswer = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.SteelBlue;
            this.pictureBox1.Location = new System.Drawing.Point(33, 90);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(310, 204);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_title.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_title.Location = new System.Drawing.Point(214, 21);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(296, 40);
            this.lbl_title.TabIndex = 1;
            this.lbl_title.Text = "- BAYRAK QUİZİ -";
            // 
            // lbl_selectCountry
            // 
            this.lbl_selectCountry.AutoSize = true;
            this.lbl_selectCountry.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_selectCountry.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_selectCountry.Location = new System.Drawing.Point(349, 112);
            this.lbl_selectCountry.Name = "lbl_selectCountry";
            this.lbl_selectCountry.Size = new System.Drawing.Size(181, 27);
            this.lbl_selectCountry.TabIndex = 2;
            this.lbl_selectCountry.Text = "Ülkeyi Seçiniz :";
            // 
            // lbl_trueCountry
            // 
            this.lbl_trueCountry.AutoSize = true;
            this.lbl_trueCountry.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_trueCountry.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_trueCountry.Location = new System.Drawing.Point(236, 341);
            this.lbl_trueCountry.Name = "lbl_trueCountry";
            this.lbl_trueCountry.Size = new System.Drawing.Size(150, 27);
            this.lbl_trueCountry.TabIndex = 3;
            this.lbl_trueCountry.Text = "Doğru Ülke :";
            // 
            // lbl_point
            // 
            this.lbl_point.AutoSize = true;
            this.lbl_point.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_point.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_point.Location = new System.Drawing.Point(256, 384);
            this.lbl_point.Name = "lbl_point";
            this.lbl_point.Size = new System.Drawing.Size(130, 27);
            this.lbl_point.TabIndex = 4;
            this.lbl_point.Text = "Puanınız : ";
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ABD",
            "Almanya",
            "Arjantin",
            "Avustralya",
            "Azerbaycan",
            "Belçika",
            "Birleşik Krallık",
            "Brezilya",
            "Bulgaristan",
            "Çin",
            "Fransa",
            "Güney Kore",
            "İspanya",
            "İtalya",
            "Japonya",
            "Kanada",
            "Rusya",
            "Türkiye",
            "Ukrayna",
            "Yunanistan"});
            this.comboBox1.Location = new System.Drawing.Point(548, 104);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(181, 35);
            this.comboBox1.TabIndex = 5;
            // 
            // btn_send
            // 
            this.btn_send.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_send.FlatAppearance.BorderSize = 0;
            this.btn_send.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_send.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_send.Location = new System.Drawing.Point(354, 160);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(375, 57);
            this.btn_send.TabIndex = 6;
            this.btn_send.Text = "GÖNDER";
            this.btn_send.UseVisualStyleBackColor = false;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // btn_nextFlag
            // 
            this.btn_nextFlag.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_nextFlag.FlatAppearance.BorderSize = 0;
            this.btn_nextFlag.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_nextFlag.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_nextFlag.Location = new System.Drawing.Point(354, 237);
            this.btn_nextFlag.Name = "btn_nextFlag";
            this.btn_nextFlag.Size = new System.Drawing.Size(375, 57);
            this.btn_nextFlag.TabIndex = 7;
            this.btn_nextFlag.Text = "SONRAKİ BAYRAK";
            this.btn_nextFlag.UseVisualStyleBackColor = false;
            this.btn_nextFlag.Click += new System.EventHandler(this.btn_nextFlag_Click);
            // 
            // lbl_score
            // 
            this.lbl_score.AutoSize = true;
            this.lbl_score.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_score.Location = new System.Drawing.Point(409, 384);
            this.lbl_score.Name = "lbl_score";
            this.lbl_score.Size = new System.Drawing.Size(60, 27);
            this.lbl_score.TabIndex = 8;
            this.lbl_score.Text = "[0/5]";
            // 
            // lbl_trueAnswer
            // 
            this.lbl_trueAnswer.AutoSize = true;
            this.lbl_trueAnswer.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_trueAnswer.Location = new System.Drawing.Point(409, 341);
            this.lbl_trueAnswer.Name = "lbl_trueAnswer";
            this.lbl_trueAnswer.Size = new System.Drawing.Size(79, 27);
            this.lbl_trueAnswer.TabIndex = 9;
            this.lbl_trueAnswer.Text = "label6";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(758, 450);
            this.Controls.Add(this.lbl_trueAnswer);
            this.Controls.Add(this.lbl_score);
            this.Controls.Add(this.btn_nextFlag);
            this.Controls.Add(this.btn_send);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lbl_point);
            this.Controls.Add(this.lbl_trueCountry);
            this.Controls.Add(this.lbl_selectCountry);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form2";
            this.Text = "Bayrak Bilgi Yarışması";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_selectCountry;
        private System.Windows.Forms.Label lbl_trueCountry;
        private System.Windows.Forms.Label lbl_point;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Button btn_nextFlag;
        private System.Windows.Forms.Label lbl_score;
        private System.Windows.Forms.Label lbl_trueAnswer;
    }
}