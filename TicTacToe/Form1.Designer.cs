namespace TicTacToe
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
            this.label1 = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.playerXcounter = new System.Windows.Forms.Label();
            this.playerOcounter = new System.Windows.Forms.Label();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label1.Location = new System.Drawing.Point(129, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(280, 60);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tic Tac Toe";
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.button9);
            this.mainPanel.Controls.Add(this.button8);
            this.mainPanel.Controls.Add(this.button7);
            this.mainPanel.Controls.Add(this.button6);
            this.mainPanel.Controls.Add(this.button5);
            this.mainPanel.Controls.Add(this.button4);
            this.mainPanel.Controls.Add(this.button3);
            this.mainPanel.Controls.Add(this.button2);
            this.mainPanel.Controls.Add(this.button1);
            this.mainPanel.Location = new System.Drawing.Point(12, 86);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(523, 350);
            this.mainPanel.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 104);
            this.button1.TabIndex = 0;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.ButtonClicked);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button2.Location = new System.Drawing.Point(171, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(134, 104);
            this.button2.TabIndex = 1;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button3.Location = new System.Drawing.Point(343, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(134, 104);
            this.button3.TabIndex = 2;
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button4.Location = new System.Drawing.Point(3, 113);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(134, 104);
            this.button4.TabIndex = 3;
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button5.Location = new System.Drawing.Point(171, 113);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(134, 104);
            this.button5.TabIndex = 4;
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button6.Location = new System.Drawing.Point(343, 122);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(134, 104);
            this.button6.TabIndex = 5;
            this.button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button7.Location = new System.Drawing.Point(3, 232);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(134, 104);
            this.button7.TabIndex = 6;
            this.button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button8.Location = new System.Drawing.Point(171, 232);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(134, 104);
            this.button8.TabIndex = 7;
            this.button8.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Tahoma", 20F);
            this.button9.Location = new System.Drawing.Point(343, 232);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(134, 104);
            this.button9.TabIndex = 8;
            this.button9.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label2.Location = new System.Drawing.Point(28, 453);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 48);
            this.label2.TabIndex = 2;
            this.label2.Text = "Player X:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label3.Location = new System.Drawing.Point(28, 519);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 48);
            this.label3.TabIndex = 3;
            this.label3.Text = "Player O:";
            // 
            // playerXcounter
            // 
            this.playerXcounter.AutoSize = true;
            this.playerXcounter.Font = new System.Drawing.Font("Tahoma", 20F);
            this.playerXcounter.Location = new System.Drawing.Point(211, 453);
            this.playerXcounter.Name = "playerXcounter";
            this.playerXcounter.Size = new System.Drawing.Size(42, 48);
            this.playerXcounter.TabIndex = 4;
            this.playerXcounter.Text = "0";
            // 
            // playerOcounter
            // 
            this.playerOcounter.AutoSize = true;
            this.playerOcounter.Font = new System.Drawing.Font("Tahoma", 20F);
            this.playerOcounter.Location = new System.Drawing.Point(211, 519);
            this.playerOcounter.Name = "playerOcounter";
            this.playerOcounter.Size = new System.Drawing.Size(42, 48);
            this.playerOcounter.TabIndex = 5;
            this.playerOcounter.Text = "0";
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(302, 442);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(215, 66);
            this.button10.TabIndex = 6;
            this.button10.Text = "New Game";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.newGameIsClicked);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(302, 514);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(215, 66);
            this.button11.TabIndex = 7;
            this.button11.Text = "Exit";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.ExitIsClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 603);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.playerOcounter);
            this.Controls.Add(this.playerXcounter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Tic Tac Toe";
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label playerXcounter;
        private System.Windows.Forms.Label playerOcounter;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
    }
}

