namespace GestorAutoMarket_v2.Servidor
{
    partial class FrmServidor
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            tBxBitacora = new TextBox();
            lvUsuariosConectados = new ListView();
            btnConectar = new Button();
            btnDesconectar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 64);
            label1.Name = "label1";
            label1.Size = new Size(176, 25);
            label1.TabIndex = 0;
            label1.Text = "Usuarios conectados";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(310, 64);
            label2.Name = "label2";
            label2.Size = new Size(75, 25);
            label2.TabIndex = 1;
            label2.Text = "Bitácora";
            // 
            // tBxBitacora
            // 
            tBxBitacora.Location = new Point(310, 133);
            tBxBitacora.Multiline = true;
            tBxBitacora.Name = "tBxBitacora";
            tBxBitacora.Size = new Size(292, 269);
            tBxBitacora.TabIndex = 2;
            // 
            // lvUsuariosConectados
            // 
            lvUsuariosConectados.Location = new Point(28, 133);
            lvUsuariosConectados.Name = "lvUsuariosConectados";
            lvUsuariosConectados.Size = new Size(225, 269);
            lvUsuariosConectados.TabIndex = 3;
            lvUsuariosConectados.UseCompatibleStateImageBehavior = false;
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(653, 133);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(112, 34);
            btnConectar.TabIndex = 4;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            // 
            // btnDesconectar
            // 
            btnDesconectar.Location = new Point(653, 193);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(112, 34);
            btnDesconectar.TabIndex = 5;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            // 
            // FrmServidor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDesconectar);
            Controls.Add(btnConectar);
            Controls.Add(lvUsuariosConectados);
            Controls.Add(tBxBitacora);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmServidor";
            Text = "Servidor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tBxBitacora;
        private ListView lvUsuariosConectados;
        private Button btnConectar;
        private Button btnDesconectar;
    }
}
