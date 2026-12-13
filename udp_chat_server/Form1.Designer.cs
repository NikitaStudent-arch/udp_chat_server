namespace udp_chat_server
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
            this.picture_box = new System.Windows.Forms.PictureBox();
            this.btn_get_picture = new System.Windows.Forms.Button();
            this.tb_print_message = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picture_box)).BeginInit();
            this.SuspendLayout();
            // 
            // picture_box
            // 
            this.picture_box.Location = new System.Drawing.Point(207, 12);
            this.picture_box.Name = "picture_box";
            this.picture_box.Size = new System.Drawing.Size(581, 319);
            this.picture_box.TabIndex = 0;
            this.picture_box.TabStop = false;
            // 
            // btn_get_picture
            // 
            this.btn_get_picture.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_get_picture.Location = new System.Drawing.Point(207, 337);
            this.btn_get_picture.Name = "btn_get_picture";
            this.btn_get_picture.Size = new System.Drawing.Size(581, 101);
            this.btn_get_picture.TabIndex = 1;
            this.btn_get_picture.Text = "Get picture";
            this.btn_get_picture.UseVisualStyleBackColor = true;
            this.btn_get_picture.Click += new System.EventHandler(this.btn_get_picture_Click);
            // 
            // tb_print_message
            // 
            this.tb_print_message.Location = new System.Drawing.Point(12, 12);
            this.tb_print_message.Multiline = true;
            this.tb_print_message.Name = "tb_print_message";
            this.tb_print_message.Size = new System.Drawing.Size(189, 426);
            this.tb_print_message.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tb_print_message);
            this.Controls.Add(this.btn_get_picture);
            this.Controls.Add(this.picture_box);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picture_box)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picture_box;
        private System.Windows.Forms.Button btn_get_picture;
        private System.Windows.Forms.TextBox tb_print_message;
    }
}

