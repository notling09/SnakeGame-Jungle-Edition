using System;

namespace SnakeGame_JungleEdition_
{
    partial class StartMenuForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnReady = new System.Windows.Forms.Button();
            this.lbltitel = new System.Windows.Forms.Label();
            this.btnHilfe = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.beenden_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnReady
            // 
            this.btnReady.BackColor = System.Drawing.Color.LightGreen;
            this.btnReady.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnReady.Font = new System.Drawing.Font("Sitka Small Semibold", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReady.ForeColor = System.Drawing.Color.Black;
            this.btnReady.Location = new System.Drawing.Point(300, 200);
            this.btnReady.Name = "btnReady";
            this.btnReady.Size = new System.Drawing.Size(170, 72);
            this.btnReady.TabIndex = 0;
            this.btnReady.Text = "Ready?";
            this.btnReady.UseVisualStyleBackColor = false;
            this.btnReady.Click += new System.EventHandler(this.btnReady_Click);
            // 
            // lbltitel
            // 
            this.lbltitel.AutoSize = true;
            this.lbltitel.BackColor = System.Drawing.Color.Green;
            this.lbltitel.Font = new System.Drawing.Font("Onyx", 35F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitel.ForeColor = System.Drawing.Color.GreenYellow;
            this.lbltitel.Location = new System.Drawing.Point(133, 12);
            this.lbltitel.Name = "lbltitel";
            this.lbltitel.Size = new System.Drawing.Size(445, 66);
            this.lbltitel.TabIndex = 2;
            this.lbltitel.Text = "Snake Game - Jungle Edition";
            // 
            // btnHilfe
            // 
            this.btnHilfe.Location = new System.Drawing.Point(641, 9);
            this.btnHilfe.Name = "btnHilfe";
            this.btnHilfe.Size = new System.Drawing.Size(156, 24);
            this.btnHilfe.TabIndex = 3;
            this.btnHilfe.Text = "Einstellungen / Hilfe?";
            this.btnHilfe.UseVisualStyleBackColor = true;
            this.btnHilfe.Click += new System.EventHandler(this.btnHilfe_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.YellowGreen;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "by Nilton Barroso Carvalho";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // beenden_btn
            // 
            this.beenden_btn.BackColor = System.Drawing.Color.Red;
            this.beenden_btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.beenden_btn.Font = new System.Drawing.Font("Sitka Small Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.beenden_btn.ForeColor = System.Drawing.Color.White;
            this.beenden_btn.Location = new System.Drawing.Point(341, 278);
            this.beenden_btn.Name = "beenden_btn";
            this.beenden_btn.Size = new System.Drawing.Size(87, 33);
            this.beenden_btn.TabIndex = 5;
            this.beenden_btn.Text = "Beenden";
            this.beenden_btn.UseVisualStyleBackColor = false;
            this.beenden_btn.Click += new System.EventHandler(this.beenden_btn_Click);
            // 
            // StartMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImage = global::SnakeGame_JungleEdition_.Properties.Resources.Screenshot_2025_02_28_135346;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.beenden_btn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnHilfe);
            this.Controls.Add(this.lbltitel);
            this.Controls.Add(this.btnReady);
            this.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.DoubleBuffered = true;
            this.Name = "StartMenuForm";
            this.Text = "Snake-Game Startmenü";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReady;
        private System.Windows.Forms.Label lbltitel;
        private System.Windows.Forms.Button btnHilfe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button beenden_btn;
    }
}

