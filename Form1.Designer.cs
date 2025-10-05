namespace ConsultarEstadoDeLaEncomienda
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
            label1 = new Label();
            button1 = new Button();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            textBox2 = new TextBox();
            Fecha = new DataGridViewTextBoxColumn();
            Evento = new DataGridViewTextBoxColumn();
            Ubicación = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(14, 27);
            label1.Name = "label1";
            label1.Size = new Size(135, 25);
            label1.TabIndex = 0;
            label1.Text = "Numero de Guía";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(385, 24);
            button1.Name = "button1";
            button1.Size = new Size(131, 29);
            button1.TabIndex = 2;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(504, 173);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Resultado";
            // 
            // label3
            // 
            label3.Location = new Point(6, 33);
            label3.Name = "label3";
            label3.Size = new Size(148, 25);
            label3.TabIndex = 5;
            label3.Text = "Estado actual";
            // 
            // label4
            // 
            label4.Location = new Point(6, 77);
            label4.Name = "label4";
            label4.Size = new Size(135, 25);
            label4.TabIndex = 6;
            label4.Text = "Ubicación actual";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.Location = new Point(6, 123);
            label5.Name = "label5";
            label5.Size = new Size(148, 25);
            label5.TabIndex = 7;
            label5.Text = "Última actualización";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(261, 33);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 27);
            textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(261, 77);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(206, 27);
            textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(261, 123);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(206, 27);
            textBox5.TabIndex = 10;
            // 
            // button2
            // 
            button2.Location = new Point(579, 455);
            button2.Name = "button2";
            button2.Size = new Size(136, 29);
            button2.TabIndex = 4;
            button2.Text = "Volver";
            button2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Fecha, Evento, Ubicación });
            dataGridView1.Location = new Point(12, 272);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(504, 177);
            dataGridView1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(155, 24);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(206, 27);
            textBox2.TabIndex = 11;
            // 
            // Fecha
            // 
            Fecha.HeaderText = "Fecha";
            Fecha.MinimumWidth = 6;
            Fecha.Name = "Fecha";
            Fecha.Width = 150;
            // 
            // Evento
            // 
            Evento.HeaderText = "Evento";
            Evento.MinimumWidth = 6;
            Evento.Name = "Evento";
            Evento.Width = 150;
            // 
            // Ubicación
            // 
            Ubicación.HeaderText = "Ubicación";
            Ubicación.MinimumWidth = 6;
            Ubicación.Name = "Ubicación";
            Ubicación.Width = 150;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(726, 496);
            Controls.Add(textBox2);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(groupBox1);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Seguimiento de Encomiendas ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private Button button2;
        private DataGridView dataGridView1;
        private TextBox textBox2;
        private DataGridViewTextBoxColumn Fecha;
        private DataGridViewTextBoxColumn Evento;
        private DataGridViewTextBoxColumn Ubicación;
    }
}
