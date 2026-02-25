namespace L4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;

        private System.Windows.Forms.Button btnReverseCreateNew;
        private System.Windows.Forms.Button btnReverseInPlace;

        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblReversed;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.btnReverseCreateNew = new System.Windows.Forms.Button();
            this.btnReverseInPlace = new System.Windows.Forms.Button();
            this.lblOriginal = new System.Windows.Forms.Label();
            this.lblReversed = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 20);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(40, 27);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(70, 20);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(40, 27);
            this.textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(120, 20);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(40, 27);
            this.textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(170, 20);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(40, 27);
            this.textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(220, 20);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(40, 27);
            this.textBox5.TabIndex = 4;
            // 
            // btnReverseCreateNew
            // 
            this.btnReverseCreateNew.Location = new System.Drawing.Point(20, 60);
            this.btnReverseCreateNew.Name = "btnReverseCreateNew";
            this.btnReverseCreateNew.Size = new System.Drawing.Size(130, 30);
            this.btnReverseCreateNew.TabIndex = 5;
            this.btnReverseCreateNew.Text = "Реверс (новый массив)";
            this.btnReverseCreateNew.UseVisualStyleBackColor = true;
            this.btnReverseCreateNew.Click += new System.EventHandler(this.btnReverseCreateNew_Click);
            // 
            // btnReverseInPlace
            // 
            this.btnReverseInPlace.Location = new System.Drawing.Point(170, 60);
            this.btnReverseInPlace.Name = "btnReverseInPlace";
            this.btnReverseInPlace.Size = new System.Drawing.Size(130, 30);
            this.btnReverseInPlace.TabIndex = 6;
            this.btnReverseInPlace.Text = "Реверс (in-place)";
            this.btnReverseInPlace.UseVisualStyleBackColor = true;
            this.btnReverseInPlace.Click += new System.EventHandler(this.btnReverseInPlace_Click);
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Location = new System.Drawing.Point(20, 110);
            this.lblOriginal.Name = "lblOriginal";
            this.lblOriginal.Size = new System.Drawing.Size(161, 20);
            this.lblOriginal.TabIndex = 7;
            this.lblOriginal.Text = "Исходный массив:";
            // 
            // lblReversed
            // 
            this.lblReversed.AutoSize = true;
            this.lblReversed.Location = new System.Drawing.Point(20, 140);
            this.lblReversed.Name = "lblReversed";
            this.lblReversed.Size = new System.Drawing.Size(74, 20);
            this.lblReversed.TabIndex = 8;
            this.lblReversed.Text = "Реверс:";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(320, 170);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.btnReverseCreateNew);
            this.Controls.Add(this.btnReverseInPlace);
            this.Controls.Add(this.lblOriginal);
            this.Controls.Add(this.lblReversed);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Реверс массива";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
