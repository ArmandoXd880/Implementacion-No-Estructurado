namespace Implementacion_No_Estructurado
{
    partial class Form1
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
            btnAbrir = new Button();
            btnGuardar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            btnEliminar = new Button();
            rtbContenido = new RichTextBox();
            SuspendLayout();
            // 
            // btnAbrir
            // 
            btnAbrir.BackColor = SystemColors.ControlLightLight;
            btnAbrir.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnAbrir.Location = new Point(97, 489);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(96, 31);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = false;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ControlLightLight;
            btnGuardar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnGuardar.Location = new Point(215, 489);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(141, 31);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar/Modificar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.BackColor = SystemColors.ControlLightLight;
            btnCopiar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnCopiar.Location = new Point(373, 489);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(96, 31);
            btnCopiar.TabIndex = 3;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = false;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
            btnMover.BackColor = SystemColors.ControlLightLight;
            btnMover.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnMover.Location = new Point(491, 489);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(96, 31);
            btnMover.TabIndex = 4;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = false;
            btnMover.Click += btnMover_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ControlLightLight;
            btnEliminar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnEliminar.Location = new Point(603, 489);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(96, 31);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // rtbContenido
            // 
            rtbContenido.BackColor = Color.FromArgb(255, 192, 192);
            rtbContenido.Location = new Point(23, 35);
            rtbContenido.Name = "rtbContenido";
            rtbContenido.Size = new Size(913, 431);
            rtbContenido.TabIndex = 6;
            rtbContenido.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(987, 597);
            Controls.Add(rtbContenido);
            Controls.Add(btnEliminar);
            Controls.Add(btnMover);
            Controls.Add(btnCopiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnAbrir);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion
        private Button btnAbrir;
        private Button btnGuardar;
        private Button btnCopiar;
        private Button btnMover;
        private Button btnEliminar;
        private RichTextBox rtbContenido;
    }
}
