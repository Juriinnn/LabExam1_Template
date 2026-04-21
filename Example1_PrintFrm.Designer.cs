namespace Timajo_IT202NS_LabExam1_Midterm
{
    partial class Example1_PrintFrm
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
            this.label1 = new System.Windows.Forms.Label();
            this.printdisplaylistbox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(49, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(312, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "4JEE ORDERING APPLICATION";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // printdisplaylistbox
            // 
            this.printdisplaylistbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.printdisplaylistbox.FormattingEnabled = true;
            this.printdisplaylistbox.ItemHeight = 16;
            this.printdisplaylistbox.Location = new System.Drawing.Point(15, 49);
            this.printdisplaylistbox.Margin = new System.Windows.Forms.Padding(4);
            this.printdisplaylistbox.Name = "printdisplaylistbox";
            this.printdisplaylistbox.Size = new System.Drawing.Size(380, 466);
            this.printdisplaylistbox.TabIndex = 4;
            // 
            // Example1_PrintFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 529);
            this.Controls.Add(this.printdisplaylistbox);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Example1_PrintFrm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Example1_PrintFrm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        internal System.Windows.Forms.ListBox printdisplaylistbox;
    }
}