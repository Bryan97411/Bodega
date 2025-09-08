namespace WinFormsEF6Demo.Forms
{
    partial class Producto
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvProducto1 = new System.Windows.Forms.DataGridView();
            this.txtDescripcionp = new System.Windows.Forms.TextBox();
            this.txtEstadop = new System.Windows.Forms.TextBox();
            this.numPvp = new System.Windows.Forms.TextBox();
            this.numIva = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnGuardarP = new System.Windows.Forms.Button();
            this.btnEditarP = new System.Windows.Forms.Button();
            this.btnEliminarP = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducto1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Descripción";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Estado";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "PVP";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "IVA";
            // 
            // dgvProducto1
            // 
            this.dgvProducto1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducto1.Location = new System.Drawing.Point(12, 205);
            this.dgvProducto1.Name = "dgvProducto1";
            this.dgvProducto1.RowHeadersWidth = 51;
            this.dgvProducto1.RowTemplate.Height = 24;
            this.dgvProducto1.Size = new System.Drawing.Size(744, 189);
            this.dgvProducto1.TabIndex = 4;
            this.dgvProducto1.SelectionChanged += new System.EventHandler(this.dgvProducto1_SelectionChanged);
            // 
            // txtDescripcionp
            // 
            this.txtDescripcionp.Location = new System.Drawing.Point(155, 34);
            this.txtDescripcionp.Name = "txtDescripcionp";
            this.txtDescripcionp.Size = new System.Drawing.Size(100, 22);
            this.txtDescripcionp.TabIndex = 5;
            // 
            // txtEstadop
            // 
            this.txtEstadop.Location = new System.Drawing.Point(153, 77);
            this.txtEstadop.Name = "txtEstadop";
            this.txtEstadop.Size = new System.Drawing.Size(100, 22);
            this.txtEstadop.TabIndex = 6;
            // 
            // numPvp
            // 
            this.numPvp.Location = new System.Drawing.Point(153, 117);
            this.numPvp.Name = "numPvp";
            this.numPvp.Size = new System.Drawing.Size(100, 22);
            this.numPvp.TabIndex = 7;
            // 
            // numIva
            // 
            this.numIva.Location = new System.Drawing.Point(155, 166);
            this.numIva.Name = "numIva";
            this.numIva.Size = new System.Drawing.Size(100, 22);
            this.numIva.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(343, 44);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Nuevo";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGuardarP
            // 
            this.btnGuardarP.Location = new System.Drawing.Point(468, 44);
            this.btnGuardarP.Name = "btnGuardarP";
            this.btnGuardarP.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarP.TabIndex = 10;
            this.btnGuardarP.Text = "Guardar";
            this.btnGuardarP.UseVisualStyleBackColor = true;
            this.btnGuardarP.Click += new System.EventHandler(this.btnGuardarP_Click);
            // 
            // btnEditarP
            // 
            this.btnEditarP.Location = new System.Drawing.Point(343, 134);
            this.btnEditarP.Name = "btnEditarP";
            this.btnEditarP.Size = new System.Drawing.Size(75, 23);
            this.btnEditarP.TabIndex = 11;
            this.btnEditarP.Text = "Editar";
            this.btnEditarP.UseVisualStyleBackColor = true;
            this.btnEditarP.Click += new System.EventHandler(this.btnEditarP_Click);
            // 
            // btnEliminarP
            // 
            this.btnEliminarP.Location = new System.Drawing.Point(468, 134);
            this.btnEliminarP.Name = "btnEliminarP";
            this.btnEliminarP.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarP.TabIndex = 12;
            this.btnEliminarP.Text = "Eliminar";
            this.btnEliminarP.UseVisualStyleBackColor = true;
            this.btnEliminarP.Click += new System.EventHandler(this.btnEliminarP_Click);
            // 
            // Producto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEliminarP);
            this.Controls.Add(this.btnEditarP);
            this.Controls.Add(this.btnGuardarP);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.numIva);
            this.Controls.Add(this.numPvp);
            this.Controls.Add(this.txtEstadop);
            this.Controls.Add(this.txtDescripcionp);
            this.Controls.Add(this.dgvProducto1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Producto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Producto";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducto1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvProducto1;
        private System.Windows.Forms.TextBox txtDescripcionp;
        private System.Windows.Forms.TextBox txtEstadop;
        private System.Windows.Forms.TextBox numPvp;
        private System.Windows.Forms.TextBox numIva;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnGuardarP;
        private System.Windows.Forms.Button btnEditarP;
        private System.Windows.Forms.Button btnEliminarP;
    }
}