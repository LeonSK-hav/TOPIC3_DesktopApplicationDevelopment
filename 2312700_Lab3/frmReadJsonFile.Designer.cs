namespace _2312700_Lab3
{
    partial class frmReadJsonFile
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
            this.btnDocFile = new System.Windows.Forms.Button();
            this.btnDocXML = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDocFile
            // 
            this.btnDocFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDocFile.Location = new System.Drawing.Point(37, 108);
            this.btnDocFile.Name = "btnDocFile";
            this.btnDocFile.Size = new System.Drawing.Size(210, 49);
            this.btnDocFile.TabIndex = 0;
            this.btnDocFile.Text = "Đọc file JSON";
            this.btnDocFile.UseVisualStyleBackColor = true;
            this.btnDocFile.Click += new System.EventHandler(this.btnDocFile_Click);
            // 
            // btnDocXML
            // 
            this.btnDocXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDocXML.Location = new System.Drawing.Point(279, 108);
            this.btnDocXML.Name = "btnDocXML";
            this.btnDocXML.Size = new System.Drawing.Size(210, 49);
            this.btnDocXML.TabIndex = 1;
            this.btnDocXML.Text = "Đọc file XML";
            this.btnDocXML.UseVisualStyleBackColor = true;
            this.btnDocXML.Click += new System.EventHandler(this.btnDocXML_Click);
            // 
            // frmReadJsonFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(765, 287);
            this.Controls.Add(this.btnDocXML);
            this.Controls.Add(this.btnDocFile);
            this.Name = "frmReadJsonFile";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmReadJsonFile_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDocFile;
        private System.Windows.Forms.Button btnDocXML;
    }
}

