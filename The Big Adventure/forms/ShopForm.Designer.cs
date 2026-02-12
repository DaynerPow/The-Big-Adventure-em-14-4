namespace The_Big_Adventure
{
    partial class ShopForm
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
            this.listBoxItems = new System.Windows.Forms.ListBox();
            this.btnBuy = new System.Windows.Forms.Button();
            this.lblShopType = new System.Windows.Forms.Label();
            this.lblMoney = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxItems
            // 
            this.listBoxItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(47)))), ((int)(((byte)(46)))));
            this.listBoxItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxItems.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxItems.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.listBoxItems.FormattingEnabled = true;
            this.listBoxItems.ItemHeight = 38;
            this.listBoxItems.Location = new System.Drawing.Point(12, 108);
            this.listBoxItems.Name = "listBoxItems";
            this.listBoxItems.Size = new System.Drawing.Size(776, 154);
            this.listBoxItems.TabIndex = 0;
            // 
            // btnBuy
            // 
            this.btnBuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(39)))));
            this.btnBuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuy.Font = new System.Drawing.Font("v_CCMeanwhileDoubled", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBuy.Location = new System.Drawing.Point(513, 296);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(235, 88);
            this.btnBuy.TabIndex = 1;
            this.btnBuy.Text = "Buy";
            this.btnBuy.UseVisualStyleBackColor = false;
            this.btnBuy.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblShopType
            // 
            this.lblShopType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(47)))), ((int)(((byte)(46)))));
            this.lblShopType.Font = new System.Drawing.Font("v_CCMeanwhileDoubled", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShopType.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblShopType.Location = new System.Drawing.Point(269, 22);
            this.lblShopType.Name = "lblShopType";
            this.lblShopType.Size = new System.Drawing.Size(263, 47);
            this.lblShopType.TabIndex = 2;
            this.lblShopType.Text = "ShopType";
            this.lblShopType.Click += new System.EventHandler(this.lblShopType_Click);
            // 
            // lblMoney
            // 
            this.lblMoney.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(47)))), ((int)(((byte)(46)))));
            this.lblMoney.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMoney.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblMoney.Location = new System.Drawing.Point(51, 331);
            this.lblMoney.Name = "lblMoney";
            this.lblMoney.Size = new System.Drawing.Size(171, 45);
            this.lblMoney.TabIndex = 3;
            this.lblMoney.Text = "Money";
            // 
            // ShopForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMoney);
            this.Controls.Add(this.lblShopType);
            this.Controls.Add(this.btnBuy);
            this.Controls.Add(this.listBoxItems);
            this.Name = "ShopForm";
            this.Text = "ShopForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxItems;
        private System.Windows.Forms.Button btnBuy;
        private System.Windows.Forms.Label lblShopType;
        private System.Windows.Forms.Label lblMoney;
    }
}