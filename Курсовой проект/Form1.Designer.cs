namespace Курсовой_проект
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbOutPut = new System.Windows.Forms.TextBox();
            this.bFreq = new System.Windows.Forms.Button();
            this.tbInput = new System.Windows.Forms.TextBox();
            this.bStat = new System.Windows.Forms.Button();
            this.tbStatistic = new System.Windows.Forms.TextBox();
            this.tbSearchingResults = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.bSearch = new System.Windows.Forms.Button();
            this.загрузитьФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tbNumberOfUnicWords = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNumberOfPronouns = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbOutPut
            // 
            this.tbOutPut.Location = new System.Drawing.Point(537, 62);
            this.tbOutPut.Multiline = true;
            this.tbOutPut.Name = "tbOutPut";
            this.tbOutPut.ReadOnly = true;
            this.tbOutPut.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbOutPut.Size = new System.Drawing.Size(342, 376);
            this.tbOutPut.TabIndex = 1;
            // 
            // bFreq
            // 
            this.bFreq.BackColor = System.Drawing.Color.MistyRose;
            this.bFreq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bFreq.Location = new System.Drawing.Point(623, 444);
            this.bFreq.Name = "bFreq";
            this.bFreq.Size = new System.Drawing.Size(150, 71);
            this.bFreq.TabIndex = 2;
            this.bFreq.Text = "Уникальные слова";
            this.bFreq.UseVisualStyleBackColor = false;
            this.bFreq.Click += new System.EventHandler(this.bFreq_Click);
            // 
            // tbInput
            // 
            this.tbInput.Location = new System.Drawing.Point(15, 62);
            this.tbInput.Multiline = true;
            this.tbInput.Name = "tbInput";
            this.tbInput.ReadOnly = true;
            this.tbInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbInput.Size = new System.Drawing.Size(510, 376);
            this.tbInput.TabIndex = 3;
            // 
            // bStat
            // 
            this.bStat.BackColor = System.Drawing.Color.PowderBlue;
            this.bStat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bStat.Location = new System.Drawing.Point(177, 599);
            this.bStat.Name = "bStat";
            this.bStat.Size = new System.Drawing.Size(160, 45);
            this.bStat.TabIndex = 9;
            this.bStat.Text = "Статистика";
            this.bStat.UseVisualStyleBackColor = false;
            this.bStat.Click += new System.EventHandler(this.bStat_Click);
            // 
            // tbStatistic
            // 
            this.tbStatistic.Location = new System.Drawing.Point(64, 446);
            this.tbStatistic.Multiline = true;
            this.tbStatistic.Name = "tbStatistic";
            this.tbStatistic.ReadOnly = true;
            this.tbStatistic.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbStatistic.Size = new System.Drawing.Size(394, 142);
            this.tbStatistic.TabIndex = 10;
            // 
            // tbSearchingResults
            // 
            this.tbSearchingResults.Location = new System.Drawing.Point(885, 162);
            this.tbSearchingResults.Multiline = true;
            this.tbSearchingResults.Name = "tbSearchingResults";
            this.tbSearchingResults.ReadOnly = true;
            this.tbSearchingResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbSearchingResults.Size = new System.Drawing.Size(394, 142);
            this.tbSearchingResults.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(1031, 315);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(219, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "Введите слово для поиска:";
            // 
            // tbSearch
            // 
            this.tbSearch.Location = new System.Drawing.Point(1030, 341);
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Size = new System.Drawing.Size(244, 26);
            this.tbSearch.TabIndex = 15;
            // 
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.LightSteelBlue;
            this.bSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bSearch.Location = new System.Drawing.Point(916, 310);
            this.bSearch.Name = "bSearch";
            this.bSearch.Size = new System.Drawing.Size(106, 70);
            this.bSearch.TabIndex = 17;
            this.bSearch.Text = "Поиск";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // загрузитьФайлToolStripMenuItem
            // 
            this.загрузитьФайлToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.загрузитьФайлToolStripMenuItem.Name = "загрузитьФайлToolStripMenuItem";
            this.загрузитьФайлToolStripMenuItem.Size = new System.Drawing.Size(169, 29);
            this.загрузитьФайлToolStripMenuItem.Text = "Загрузить файл";
            this.загрузитьФайлToolStripMenuItem.Click += new System.EventHandler(this.загрузитьФайлToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.загрузитьФайлToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1301, 35);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // tbNumberOfUnicWords
            // 
            this.tbNumberOfUnicWords.Location = new System.Drawing.Point(870, 467);
            this.tbNumberOfUnicWords.Multiline = true;
            this.tbNumberOfUnicWords.Name = "tbNumberOfUnicWords";
            this.tbNumberOfUnicWords.Size = new System.Drawing.Size(53, 41);
            this.tbNumberOfUnicWords.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(779, 449);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Число уникальных слов в тексте:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(779, 527);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 20);
            this.label2.TabIndex = 20;
            this.label2.Text = "Число местоимений в тексте:";
            // 
            // tbNumberOfPronouns
            // 
            this.tbNumberOfPronouns.Location = new System.Drawing.Point(870, 547);
            this.tbNumberOfPronouns.Multiline = true;
            this.tbNumberOfPronouns.Name = "tbNumberOfPronouns";
            this.tbNumberOfPronouns.Size = new System.Drawing.Size(53, 41);
            this.tbNumberOfPronouns.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(1301, 784);
            this.Controls.Add(this.tbNumberOfPronouns);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbNumberOfUnicWords);
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbSearch);
            this.Controls.Add(this.tbSearchingResults);
            this.Controls.Add(this.tbStatistic);
            this.Controls.Add(this.bStat);
            this.Controls.Add(this.tbInput);
            this.Controls.Add(this.bFreq);
            this.Controls.Add(this.tbOutPut);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Анализ текстов";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox tbOutPut;
        private System.Windows.Forms.Button bFreq;
        private System.Windows.Forms.TextBox tbInput;
        private System.Windows.Forms.Button bStat;
        private System.Windows.Forms.TextBox tbStatistic;
        private System.Windows.Forms.TextBox tbSearchingResults;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbSearch;
        private System.Windows.Forms.Button bSearch;
        private System.Windows.Forms.ToolStripMenuItem загрузитьФайлToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.TextBox tbNumberOfUnicWords;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNumberOfPronouns;
    }
}

