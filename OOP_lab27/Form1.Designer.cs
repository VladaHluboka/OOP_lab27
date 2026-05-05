namespace OOP_lab27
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
            this.treeView = new System.Windows.Forms.TreeView();
            this.listView = new System.Windows.Forms.ListView();
            this.richTxt = new System.Windows.Forms.RichTextBox();
            this.picture = new System.Windows.Forms.PictureBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.listBoxSecurity = new System.Windows.Forms.ListBox();
            this.txtSearchDirectory = new System.Windows.Forms.TextBox();
            this.txtSearchFile = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picture)).BeginInit();
            this.SuspendLayout();
            // 
            // treeView
            // 
            this.treeView.Location = new System.Drawing.Point(23, 34);
            this.treeView.Name = "treeView";
            this.treeView.Size = new System.Drawing.Size(328, 186);
            this.treeView.TabIndex = 0;
            this.treeView.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView_BeforeExpand);
            this.treeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_AfterSelect);
            // 
            // listView
            // 
            this.listView.HideSelection = false;
            this.listView.Location = new System.Drawing.Point(450, 34);
            this.listView.Name = "listView";
            this.listView.Size = new System.Drawing.Size(328, 186);
            this.listView.TabIndex = 1;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.SelectedIndexChanged += new System.EventHandler(this.listView_SelectedIndexChanged);
            this.listView.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listView_MouseDoubleClick);
            // 
            // richTxt
            // 
            this.richTxt.Location = new System.Drawing.Point(349, 238);
            this.richTxt.Name = "richTxt";
            this.richTxt.Size = new System.Drawing.Size(403, 200);
            this.richTxt.TabIndex = 2;
            this.richTxt.Text = "";
            // 
            // picture
            // 
            this.picture.Location = new System.Drawing.Point(349, 238);
            this.picture.Name = "picture";
            this.picture.Size = new System.Drawing.Size(403, 200);
            this.picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture.TabIndex = 3;
            this.picture.TabStop = false;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(72, 256);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(33, 16);
            this.lblSize.TabIndex = 4;
            this.lblSize.Text = "Size";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(72, 296);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(36, 16);
            this.lblDate.TabIndex = 5;
            this.lblDate.Text = "Date";
            // 
            // listBoxSecurity
            // 
            this.listBoxSecurity.FormattingEnabled = true;
            this.listBoxSecurity.ItemHeight = 16;
            this.listBoxSecurity.Location = new System.Drawing.Point(23, 338);
            this.listBoxSecurity.Name = "listBoxSecurity";
            this.listBoxSecurity.Size = new System.Drawing.Size(290, 100);
            this.listBoxSecurity.TabIndex = 6;
            // 
            // txtSearchDirectory
            // 
            this.txtSearchDirectory.Location = new System.Drawing.Point(23, 6);
            this.txtSearchDirectory.Name = "txtSearchDirectory";
            this.txtSearchDirectory.Size = new System.Drawing.Size(328, 22);
            this.txtSearchDirectory.TabIndex = 7;
            this.txtSearchDirectory.Text = "Пошук папок";
            this.txtSearchDirectory.Click += new System.EventHandler(this.txtSearchDirectory_Click);
            this.txtSearchDirectory.TextChanged += new System.EventHandler(this.txtSearchDirectory_TextChanged);
            // 
            // txtSearchFile
            // 
            this.txtSearchFile.Location = new System.Drawing.Point(450, 6);
            this.txtSearchFile.Name = "txtSearchFile";
            this.txtSearchFile.Size = new System.Drawing.Size(328, 22);
            this.txtSearchFile.TabIndex = 8;
            this.txtSearchFile.Text = " Пошук файлів";
            this.txtSearchFile.Click += new System.EventHandler(this.txtSearchFile_Click);
            this.txtSearchFile.TextChanged += new System.EventHandler(this.txtSearchFile_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSearchFile);
            this.Controls.Add(this.txtSearchDirectory);
            this.Controls.Add(this.listBoxSecurity);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.picture);
            this.Controls.Add(this.richTxt);
            this.Controls.Add(this.listView);
            this.Controls.Add(this.treeView);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.ListView listView;
        private System.Windows.Forms.RichTextBox richTxt;
        private System.Windows.Forms.PictureBox picture;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ListBox listBoxSecurity;
        private System.Windows.Forms.TextBox txtSearchDirectory;
        private System.Windows.Forms.TextBox txtSearchFile;
    }
}

