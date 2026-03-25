namespace topic__9_good_bad
{
    partial class Form1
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
            this.btnGood = new System.Windows.Forms.Button();
            this.btnBad = new System.Windows.Forms.Button();
            this.imgBad = new System.Windows.Forms.PictureBox();
            this.imgGood = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgBad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgGood)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGood
            // 
            this.btnGood.Location = new System.Drawing.Point(182, 51);
            this.btnGood.Name = "btnGood";
            this.btnGood.Size = new System.Drawing.Size(158, 38);
            this.btnGood.TabIndex = 0;
            this.btnGood.Text = "Good";
            this.btnGood.UseVisualStyleBackColor = true;
            this.btnGood.Click += new System.EventHandler(this.btnGood_Click);
            // 
            // btnBad
            // 
            this.btnBad.Location = new System.Drawing.Point(466, 51);
            this.btnBad.Name = "btnBad";
            this.btnBad.Size = new System.Drawing.Size(158, 38);
            this.btnBad.TabIndex = 1;
            this.btnBad.Text = "Bad";
            this.btnBad.UseVisualStyleBackColor = true;
            this.btnBad.Click += new System.EventHandler(this.btnBad_Click);
            // 
            // imgBad
            // 
            this.imgBad.Image = global::topic__9_good_bad.Properties.Resources._1bf8561e8a8f0f5d1fc1c0f5d1854fe6_t;
            this.imgBad.Location = new System.Drawing.Point(182, 104);
            this.imgBad.Name = "imgBad";
            this.imgBad.Size = new System.Drawing.Size(441, 319);
            this.imgBad.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgBad.TabIndex = 3;
            this.imgBad.TabStop = false;
            this.imgBad.Visible = false;
            // 
            // imgGood
            // 
            this.imgGood.Image = global::topic__9_good_bad.Properties.Resources.good_image;
            this.imgGood.Location = new System.Drawing.Point(182, 104);
            this.imgGood.Name = "imgGood";
            this.imgGood.Size = new System.Drawing.Size(442, 320);
            this.imgGood.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgGood.TabIndex = 2;
            this.imgGood.TabStop = false;
            this.imgGood.Visible = false;
            this.imgGood.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.imgBad);
            this.Controls.Add(this.imgGood);
            this.Controls.Add(this.btnBad);
            this.Controls.Add(this.btnGood);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.imgBad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgGood)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnGood;
        private System.Windows.Forms.Button btnBad;
        private System.Windows.Forms.PictureBox imgGood;
        private System.Windows.Forms.PictureBox imgBad;
    }
}

