namespace ZH3_Gtvmk5.Forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            bindingSource1 = new BindingSource(components);
            dataGridView1 = new DataGridView();
            listBox1 = new ListBox();
            lblSzures = new Label();
            txtSzures = new TextBox();
            lblKategoria = new Label();
            cmbKategoria = new ComboBox();
            lblCim = new Label();
            lblUrl = new Label();
            lblKat = new Label();
            txtCim = new TextBox();
            txtUrl = new TextBox();
            txtKategoria = new TextBox();
            btnUj = new Button();
            btnTorles = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // lblSzures
            lblSzures.AutoSize = true;
            lblSzures.Location = new Point(12, 15);
            lblSzures.Name = "lblSzures";
            lblSzures.Text = "Szűrés címre:";
            // txtSzures
            txtSzures.Location = new Point(105, 12);
            txtSzures.Name = "txtSzures";
            txtSzures.Size = new Size(200, 23);
            txtSzures.TextChanged += txtSzures_TextChanged;
            // lblKategoria
            lblKategoria.AutoSize = true;
            lblKategoria.Location = new Point(330, 15);
            lblKategoria.Name = "lblKategoria";
            lblKategoria.Text = "Kategória:";
            // cmbKategoria
            cmbKategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoria.Location = new Point(400, 12);
            cmbKategoria.Name = "cmbKategoria";
            cmbKategoria.Size = new Size(180, 23);
            cmbKategoria.SelectedIndexChanged += cmbKategoria_SelectedIndexChanged;
            // dataGridView1
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.Location = new Point(12, 50);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(640, 330);
            // listBox1
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(665, 50);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(307, 334);
            // lblCim
            lblCim.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCim.AutoSize = true;
            lblCim.Location = new Point(12, 405);
            lblCim.Name = "lblCim";
            lblCim.Text = "Cím:";
            // lblUrl
            lblUrl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblUrl.AutoSize = true;
            lblUrl.Location = new Point(12, 440);
            lblUrl.Name = "lblUrl";
            lblUrl.Text = "Webcím:";
            // lblKat
            lblKat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblKat.AutoSize = true;
            lblKat.Location = new Point(12, 475);
            lblKat.Name = "lblKat";
            lblKat.Text = "Kategória:";
            // txtCim
            txtCim.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtCim.Location = new Point(90, 402);
            txtCim.Name = "txtCim";
            txtCim.ReadOnly = true;
            txtCim.Size = new Size(330, 23);
            // txtUrl
            txtUrl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtUrl.Location = new Point(90, 437);
            txtUrl.Name = "txtUrl";
            txtUrl.ReadOnly = true;
            txtUrl.Size = new Size(330, 23);
            // txtKategoria
            txtKategoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtKategoria.Location = new Point(90, 472);
            txtKategoria.Name = "txtKategoria";
            txtKategoria.ReadOnly = true;
            txtKategoria.Size = new Size(330, 23);
            // btnUj
            btnUj.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUj.Location = new Point(700, 402);
            btnUj.Name = "btnUj";
            btnUj.Size = new Size(130, 35);
            btnUj.Text = "Új könyvjelző";
            btnUj.UseVisualStyleBackColor = true;
            btnUj.Click += btnUj_Click;
            // btnTorles
            btnTorles.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTorles.Location = new Point(842, 402);
            btnTorles.Name = "btnTorles";
            btnTorles.Size = new Size(130, 35);
            btnTorles.Text = "Törlés";
            btnTorles.UseVisualStyleBackColor = true;
            btnTorles.Click += btnTorles_Click;
            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 511);
            MinimumSize = new Size(800, 450);
            Controls.Add(lblSzures);
            Controls.Add(txtSzures);
            Controls.Add(lblKategoria);
            Controls.Add(cmbKategoria);
            Controls.Add(dataGridView1);
            Controls.Add(listBox1);
            Controls.Add(lblCim);
            Controls.Add(lblUrl);
            Controls.Add(lblKat);
            Controls.Add(txtCim);
            Controls.Add(txtUrl);
            Controls.Add(txtKategoria);
            Controls.Add(btnUj);
            Controls.Add(btnTorles);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Könyvjelzők";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private BindingSource bindingSource1;
        private DataGridView dataGridView1;
        private ListBox listBox1;
        private Label lblSzures;
        private TextBox txtSzures;
        private Label lblKategoria;
        private ComboBox cmbKategoria;
        private Label lblCim;
        private Label lblUrl;
        private Label lblKat;
        private TextBox txtCim;
        private TextBox txtUrl;
        private TextBox txtKategoria;
        private Button btnUj;
        private Button btnTorles;
    }
}
