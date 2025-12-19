namespace Virüs_Antivirüs
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblDurum1 = new System.Windows.Forms.Label();
            this.btnVirusUret = new System.Windows.Forms.Button();
            this.btnKlasorSec = new System.Windows.Forms.Button();
            this.txtHedefKlasor = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblDurum2 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lstTespitEdilenler = new System.Windows.Forms.ListBox();
            this.btnTara = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Tomato;
            this.tabPage1.Controls.Add(this.lblDurum1);
            this.tabPage1.Controls.Add(this.btnVirusUret);
            this.tabPage1.Controls.Add(this.btnKlasorSec);
            this.tabPage1.Controls.Add(this.txtHedefKlasor);
            this.tabPage1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage1.Location = new System.Drawing.Point(4, 37);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 409);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Virüs Simülatörü";
            // 
            // lblDurum1
            // 
            this.lblDurum1.AutoSize = true;
            this.lblDurum1.BackColor = System.Drawing.Color.Transparent;
            this.lblDurum1.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurum1.Location = new System.Drawing.Point(29, 231);
            this.lblDurum1.Name = "lblDurum1";
            this.lblDurum1.Size = new System.Drawing.Size(119, 38);
            this.lblDurum1.TabIndex = 3;
            this.lblDurum1.Text = "Durum: ";
            // 
            // btnVirusUret
            // 
            this.btnVirusUret.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVirusUret.Location = new System.Drawing.Point(25, 156);
            this.btnVirusUret.Name = "btnVirusUret";
            this.btnVirusUret.Size = new System.Drawing.Size(121, 47);
            this.btnVirusUret.TabIndex = 2;
            this.btnVirusUret.Text = "Virüs Üret";
            this.btnVirusUret.UseVisualStyleBackColor = true;
            this.btnVirusUret.Click += new System.EventHandler(this.btnVirusUret_Click);
            // 
            // btnKlasorSec
            // 
            this.btnKlasorSec.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKlasorSec.Location = new System.Drawing.Point(25, 84);
            this.btnKlasorSec.Name = "btnKlasorSec";
            this.btnKlasorSec.Size = new System.Drawing.Size(145, 47);
            this.btnKlasorSec.TabIndex = 1;
            this.btnKlasorSec.Text = "Klasör Seç";
            this.btnKlasorSec.UseVisualStyleBackColor = true;
            this.btnKlasorSec.Click += new System.EventHandler(this.btnKlasorSec_Click);
            // 
            // txtHedefKlasor
            // 
            this.txtHedefKlasor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHedefKlasor.Location = new System.Drawing.Point(25, 19);
            this.txtHedefKlasor.Name = "txtHedefKlasor";
            this.txtHedefKlasor.Size = new System.Drawing.Size(741, 34);
            this.txtHedefKlasor.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.LightSkyBlue;
            this.tabPage2.Controls.Add(this.lblDurum2);
            this.tabPage2.Controls.Add(this.progressBar1);
            this.tabPage2.Controls.Add(this.btnTemizle);
            this.tabPage2.Controls.Add(this.lstTespitEdilenler);
            this.tabPage2.Controls.Add(this.btnTara);
            this.tabPage2.Location = new System.Drawing.Point(4, 37);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 409);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Antivirüs Tarayıcı";
            // 
            // lblDurum2
            // 
            this.lblDurum2.AutoSize = true;
            this.lblDurum2.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurum2.Location = new System.Drawing.Point(20, 343);
            this.lblDurum2.Name = "lblDurum2";
            this.lblDurum2.Size = new System.Drawing.Size(119, 38);
            this.lblDurum2.TabIndex = 4;
            this.lblDurum2.Text = "Durum: ";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(611, 20);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(164, 144);
            this.progressBar1.TabIndex = 3;
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(29, 273);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(145, 47);
            this.btnTemizle.TabIndex = 2;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lstTespitEdilenler
            // 
            this.lstTespitEdilenler.FormattingEnabled = true;
            this.lstTespitEdilenler.ItemHeight = 28;
            this.lstTespitEdilenler.Location = new System.Drawing.Point(27, 20);
            this.lstTespitEdilenler.Name = "lstTespitEdilenler";
            this.lstTespitEdilenler.Size = new System.Drawing.Size(578, 172);
            this.lstTespitEdilenler.TabIndex = 1;
            // 
            // btnTara
            // 
            this.btnTara.Location = new System.Drawing.Point(29, 210);
            this.btnTara.Name = "btnTara";
            this.btnTara.Size = new System.Drawing.Size(145, 47);
            this.btnTara.TabIndex = 0;
            this.btnTara.Text = "Tara";
            this.btnTara.UseVisualStyleBackColor = true;
            this.btnTara.Click += new System.EventHandler(this.btnTara_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnKlasorSec;
        private System.Windows.Forms.TextBox txtHedefKlasor;
        private System.Windows.Forms.Label lblDurum1;
        private System.Windows.Forms.Button btnVirusUret;
        private System.Windows.Forms.Label lblDurum2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.ListBox lstTespitEdilenler;
        private System.Windows.Forms.Button btnTara;
    }
}

