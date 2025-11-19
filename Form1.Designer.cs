namespace SortingVisualizer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miFile;
        private System.Windows.Forms.ToolStripMenuItem miLoadCsv;
        private System.Windows.Forms.ToolStripMenuItem miGenerateData;
        private System.Windows.Forms.ToolStripMenuItem miClear;
        private System.Windows.Forms.ToolStripMenuItem miSort;
        private System.Windows.Forms.ToolStripMenuItem miRunSort;
        private System.Windows.Forms.CheckBox cbBubble;
        private System.Windows.Forms.CheckBox cbInsertion;
        private System.Windows.Forms.CheckBox cbShaker;
        private System.Windows.Forms.CheckBox cbQuick;
        private System.Windows.Forms.CheckBox cbBogo;
        private System.Windows.Forms.GroupBox gbDirection;
        private System.Windows.Forms.RadioButton rbAscending;
        private System.Windows.Forms.RadioButton rbDescending;
        private System.Windows.Forms.PictureBox pbBubble;
        private System.Windows.Forms.PictureBox pbInsertion;
        private System.Windows.Forms.PictureBox pbShaker;
        private System.Windows.Forms.PictureBox pbQuick;
        private System.Windows.Forms.PictureBox pbBogo;
        private System.Windows.Forms.Label lblBubble;
        private System.Windows.Forms.Label lblInsertion;
        private System.Windows.Forms.Label lblShaker;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.Label lblBogo;
        private System.Windows.Forms.Label lblBubbleTime;
        private System.Windows.Forms.Label lblInsertionTime;
        private System.Windows.Forms.Label lblShakerTime;
        private System.Windows.Forms.Label lblQuickTime;
        private System.Windows.Forms.Label lblBogoTime;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name=\"disposing\">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miLoadCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.miGenerateData = new System.Windows.Forms.ToolStripMenuItem();
            this.miClear = new System.Windows.Forms.ToolStripMenuItem();
            this.miSort = new System.Windows.Forms.ToolStripMenuItem();
            this.miRunSort = new System.Windows.Forms.ToolStripMenuItem();
            this.cbBubble = new System.Windows.Forms.CheckBox();
            this.cbInsertion = new System.Windows.Forms.CheckBox();
            this.cbShaker = new System.Windows.Forms.CheckBox();
            this.cbQuick = new System.Windows.Forms.CheckBox();
            this.cbBogo = new System.Windows.Forms.CheckBox();
            this.gbDirection = new System.Windows.Forms.GroupBox();
            this.rbDescending = new System.Windows.Forms.RadioButton();
            this.rbAscending = new System.Windows.Forms.RadioButton();
            this.pbBubble = new System.Windows.Forms.PictureBox();
            this.pbInsertion = new System.Windows.Forms.PictureBox();
            this.pbShaker = new System.Windows.Forms.PictureBox();
            this.pbQuick = new System.Windows.Forms.PictureBox();
            this.pbBogo = new System.Windows.Forms.PictureBox();
            this.lblBubble = new System.Windows.Forms.Label();
            this.lblInsertion = new System.Windows.Forms.Label();
            this.lblShaker = new System.Windows.Forms.Label();
            this.lblQuick = new System.Windows.Forms.Label();
            this.lblBogo = new System.Windows.Forms.Label();
            this.lblBubbleTime = new System.Windows.Forms.Label();
            this.lblInsertionTime = new System.Windows.Forms.Label();
            this.lblShakerTime = new System.Windows.Forms.Label();
            this.lblQuickTime = new System.Windows.Forms.Label();
            this.lblBogoTime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.gbDirection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbBubble)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbInsertion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShaker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbQuick)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBogo)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvData
            // 
            this.dgvData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Location = new System.Drawing.Point(12, 52);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowTemplate.Height = 25;
            this.dgvData.Size = new System.Drawing.Size(160, 386);
            this.dgvData.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miSort});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(984, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // miFile
            // 
            this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLoadCsv,
            this.miGenerateData,
            this.miClear});
            this.miFile.Name = "miFile";
            this.miFile.Size = new System.Drawing.Size(48, 20);
            this.miFile.Text = "Файл";
            // 
            // miLoadCsv
            // 
            this.miLoadCsv.Name = "miLoadCsv";
            this.miLoadCsv.Size = new System.Drawing.Size(229, 22);
            this.miLoadCsv.Text = "Загрузить из CSV";
            this.miLoadCsv.Click += new System.EventHandler(this.miLoadCsv_Click);
            // 
            // miGenerateData
            // 
            this.miGenerateData.Name = "miGenerateData";
            this.miGenerateData.Size = new System.Drawing.Size(229, 22);
            this.miGenerateData.Text = "Сгенерировать данные";
            this.miGenerateData.Click += new System.EventHandler(this.miGenerateData_Click);
            // 
            // miClear
            // 
            this.miClear.Name = "miClear";
            this.miClear.Size = new System.Drawing.Size(229, 22);
            this.miClear.Text = "Очистить данные";
            this.miClear.Click += new System.EventHandler(this.miClear_Click);
            // 
            // miSort
            // 
            this.miSort.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miRunSort});
            this.miSort.Name = "miSort";
            this.miSort.Size = new System.Drawing.Size(76, 20);
            this.miSort.Text = "Сортировка";
            // 
            // miRunSort
            // 
            this.miRunSort.Name = "miRunSort";
            this.miRunSort.Size = new System.Drawing.Size(198, 22);
            this.miRunSort.Text = "Выполнить сортировку";
            this.miRunSort.Click += new System.EventHandler(this.miRunSort_Click);
            // 
            // cbBubble
            // 
            this.cbBubble.AutoSize = true;
            this.cbBubble.Location = new System.Drawing.Point(190, 52);
            this.cbBubble.Name = "cbBubble";
            this.cbBubble.Size = new System.Drawing.Size(104, 19);
            this.cbBubble.TabIndex = 2;
            this.cbBubble.Text = "Пузырьковая";
            this.cbBubble.UseVisualStyleBackColor = true;
            // 
            // cbInsertion
            // 
            this.cbInsertion.AutoSize = true;
            this.cbInsertion.Location = new System.Drawing.Point(190, 77);
            this.cbInsertion.Name = "cbInsertion";
            this.cbInsertion.Size = new System.Drawing.Size(88, 19);
            this.cbInsertion.TabIndex = 3;
            this.cbInsertion.Text = "Вставками";
            this.cbInsertion.UseVisualStyleBackColor = true;
            // 
            // cbShaker
            // 
            this.cbShaker.AutoSize = true;
            this.cbShaker.Location = new System.Drawing.Point(190, 102);
            this.cbShaker.Name = "cbShaker";
            this.cbShaker.Size = new System.Drawing.Size(90, 19);
            this.cbShaker.TabIndex = 4;
            this.cbShaker.Text = "Шейкерная";
            this.cbShaker.UseVisualStyleBackColor = true;
            // 
            // cbQuick
            // 
            this.cbQuick.AutoSize = true;
            this.cbQuick.Location = new System.Drawing.Point(190, 127);
            this.cbQuick.Name = "cbQuick";
            this.cbQuick.Size = new System.Drawing.Size(78, 19);
            this.cbQuick.TabIndex = 5;
            this.cbQuick.Text = "Быстрая";
            this.cbQuick.UseVisualStyleBackColor = true;
            // 
            // cbBogo
            // 
            this.cbBogo.AutoSize = true;
            this.cbBogo.Location = new System.Drawing.Point(190, 152);
            this.cbBogo.Name = "cbBogo";
            this.cbBogo.Size = new System.Drawing.Size(59, 19);
            this.cbBogo.TabIndex = 6;
            this.cbBogo.Text = "Bogo";
            this.cbBogo.UseVisualStyleBackColor = true;
            // 
            // gbDirection
            // 
            this.gbDirection.Controls.Add(this.rbDescending);
            this.gbDirection.Controls.Add(this.rbAscending);
            this.gbDirection.Location = new System.Drawing.Point(190, 190);
            this.gbDirection.Name = "gbDirection";
            this.gbDirection.Size = new System.Drawing.Size(200, 80);
            this.gbDirection.TabIndex = 7;
            this.gbDirection.TabStop = false;
            this.gbDirection.Text = "Направление сортировки";
            // 
            // rbDescending
            // 
            this.rbDescending.AutoSize = true;
            this.rbDescending.Location = new System.Drawing.Point(16, 48);
            this.rbDescending.Name = "rbDescending";
            this.rbDescending.Size = new System.Drawing.Size(88, 19);
            this.rbDescending.TabIndex = 1;
            this.rbDescending.Text = "По убыванию";
            this.rbDescending.UseVisualStyleBackColor = true;
            // 
            // rbAscending
            // 
            this.rbAscending.AutoSize = true;
            this.rbAscending.Checked = true;
            this.rbAscending.Location = new System.Drawing.Point(16, 23);
            this.rbAscending.Name = "rbAscending";
            this.rbAscending.Size = new System.Drawing.Size(105, 19);
            this.rbAscending.TabIndex = 0;
            this.rbAscending.TabStop = true;
            this.rbAscending.Text = "По возрастанию";
            this.rbAscending.UseVisualStyleBackColor = true;
            // 
            // pbBubble
            // 
            this.pbBubble.BackColor = System.Drawing.Color.White;
            this.pbBubble.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbBubble.Location = new System.Drawing.Point(410, 52);
            this.pbBubble.Name = "pbBubble";
            this.pbBubble.Size = new System.Drawing.Size(160, 140);
            this.pbBubble.TabIndex = 8;
            this.pbBubble.TabStop = false;
            // 
            // pbInsertion
            // 
            this.pbInsertion.BackColor = System.Drawing.Color.White;
            this.pbInsertion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbInsertion.Location = new System.Drawing.Point(600, 52);
            this.pbInsertion.Name = "pbInsertion";
            this.pbInsertion.Size = new System.Drawing.Size(160, 140);
            this.pbInsertion.TabIndex = 9;
            this.pbInsertion.TabStop = false;
            // 
            // pbShaker
            // 
            this.pbShaker.BackColor = System.Drawing.Color.White;
            this.pbShaker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbShaker.Location = new System.Drawing.Point(790, 52);
            this.pbShaker.Name = "pbShaker";
            this.pbShaker.Size = new System.Drawing.Size(160, 140);
            this.pbShaker.TabIndex = 10;
            this.pbShaker.TabStop = false;
            // 
            // pbQuick
            // 
            this.pbQuick.BackColor = System.Drawing.Color.White;
            this.pbQuick.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbQuick.Location = new System.Drawing.Point(410, 250);
            this.pbQuick.Name = "pbQuick";
            this.pbQuick.Size = new System.Drawing.Size(160, 140);
            this.pbQuick.TabIndex = 11;
            this.pbQuick.TabStop = false;
            // 
            // pbBogo
            // 
            this.pbBogo.BackColor = System.Drawing.Color.White;
            this.pbBogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbBogo.Location = new System.Drawing.Point(600, 250);
            this.pbBogo.Name = "pbBogo";
            this.pbBogo.Size = new System.Drawing.Size(160, 140);
            this.pbBogo.TabIndex = 12;
            this.pbBogo.TabStop = false;
            // 
            // lblBubble
            // 
            this.lblBubble.AutoSize = true;
            this.lblBubble.Location = new System.Drawing.Point(410, 35);
            this.lblBubble.Name = "lblBubble";
            this.lblBubble.Size = new System.Drawing.Size(104, 15);
            this.lblBubble.TabIndex = 13;
            this.lblBubble.Text = "Пузырьковая";
            // 
            // lblInsertion
            // 
            this.lblInsertion.AutoSize = true;
            this.lblInsertion.Location = new System.Drawing.Point(600, 35);
            this.lblInsertion.Name = "lblInsertion";
            this.lblInsertion.Size = new System.Drawing.Size(74, 15);
            this.lblInsertion.TabIndex = 14;
            this.lblInsertion.Text = "Вставками";
            // 
            // lblShaker
            // 
            this.lblShaker.AutoSize = true;
            this.lblShaker.Location = new System.Drawing.Point(790, 35);
            this.lblShaker.Name = "lblShaker";
            this.lblShaker.Size = new System.Drawing.Size(78, 15);
            this.lblShaker.TabIndex = 15;
            this.lblShaker.Text = "Шейкерная";
            // 
            // lblQuick
            // 
            this.lblQuick.AutoSize = true;
            this.lblQuick.Location = new System.Drawing.Point(410, 232);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(61, 15);
            this.lblQuick.TabIndex = 16;
            this.lblQuick.Text = "Быстрая";
            // 
            // lblBogo
            // 
            this.lblBogo.AutoSize = true;
            this.lblBogo.Location = new System.Drawing.Point(600, 232);
            this.lblBogo.Name = "lblBogo";
            this.lblBogo.Size = new System.Drawing.Size(34, 15);
            this.lblBogo.TabIndex = 17;
            this.lblBogo.Text = "Bogo";
            // 
            // lblBubbleTime
            // 
            this.lblBubbleTime.AutoSize = true;
            this.lblBubbleTime.Location = new System.Drawing.Point(410, 195);
            this.lblBubbleTime.Name = "lblBubbleTime";
            this.lblBubbleTime.Size = new System.Drawing.Size(12, 15);
            this.lblBubbleTime.TabIndex = 18;
            this.lblBubbleTime.Text = "-";
            // 
            // lblInsertionTime
            // 
            this.lblInsertionTime.AutoSize = true;
            this.lblInsertionTime.Location = new System.Drawing.Point(600, 195);
            this.lblInsertionTime.Name = "lblInsertionTime";
            this.lblInsertionTime.Size = new System.Drawing.Size(12, 15);
            this.lblInsertionTime.TabIndex = 19;
            this.lblInsertionTime.Text = "-";
            // 
            // lblShakerTime
            // 
            this.lblShakerTime.AutoSize = true;
            this.lblShakerTime.Location = new System.Drawing.Point(790, 195);
            this.lblShakerTime.Name = "lblShakerTime";
            this.lblShakerTime.Size = new System.Drawing.Size(12, 15);
            this.lblShakerTime.TabIndex = 20;
            this.lblShakerTime.Text = "-";
            // 
            // lblQuickTime
            // 
            this.lblQuickTime.AutoSize = true;
            this.lblQuickTime.Location = new System.Drawing.Point(410, 393);
            this.lblQuickTime.Name = "lblQuickTime";
            this.lblQuickTime.Size = new System.Drawing.Size(12, 15);
            this.lblQuickTime.TabIndex = 21;
            this.lblQuickTime.Text = "-";
            // 
            // lblBogoTime
            // 
            this.lblBogoTime.AutoSize = true;
            this.lblBogoTime.Location = new System.Drawing.Point(600, 393);
            this.lblBogoTime.Name = "lblBogoTime";
            this.lblBogoTime.Size = new System.Drawing.Size(12, 15);
            this.lblBogoTime.TabIndex = 22;
            this.lblBogoTime.Text = "-";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(984, 461);
            this.Controls.Add(this.lblBogoTime);
            this.Controls.Add(this.lblQuickTime);
            this.Controls.Add(this.lblShakerTime);
            this.Controls.Add(this.lblInsertionTime);
            this.Controls.Add(this.lblBubbleTime);
            this.Controls.Add(this.lblBogo);
            this.Controls.Add(this.lblQuick);
            this.Controls.Add(this.lblShaker);
            this.Controls.Add(this.lblInsertion);
            this.Controls.Add(this.lblBubble);
            this.Controls.Add(this.pbBogo);
            this.Controls.Add(this.pbQuick);
            this.Controls.Add(this.pbShaker);
            this.Controls.Add(this.pbInsertion);
            this.Controls.Add(this.pbBubble);
            this.Controls.Add(this.gbDirection);
            this.Controls.Add(this.cbBogo);
            this.Controls.Add(this.cbQuick);
            this.Controls.Add(this.cbShaker);
            this.Controls.Add(this.cbInsertion);
            this.Controls.Add(this.cbBubble);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Сравнение алгоритмов сортировки";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.gbDirection.ResumeLayout(false);
            this.gbDirection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbBubble)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbInsertion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShaker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbQuick)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
