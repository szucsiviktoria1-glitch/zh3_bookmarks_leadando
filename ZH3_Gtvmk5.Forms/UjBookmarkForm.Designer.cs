namespace ZH3_Gtvmk5.Forms
{
    partial class UjBookmarkForm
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
            errorProvider1 = new ErrorProvider(components);
            lblCim = new Label();
            lblUrl = new Label();
            lblKategoria = new Label();
            txtCim = new TextBox();
            txtUrl = new TextBox();
            txtKategoria = new TextBox();
            btnOk = new Button();
            btnMegse = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // lblCim
            lblCim.AutoSize = true;
            lblCim.Location = new Point(12, 20);
            lblCim.Name = "lblCim";
            lblCim.Text = "Cím:";
            // lblUrl
            lblUrl.AutoSize = true;
            lblUrl.Location = new Point(12, 55);
            lblUrl.Name = "lblUrl";
            lblUrl.Text = "Webcím:";
            // lblKategoria
            lblKategoria.AutoSize = true;
            lblKategoria.Location = new Point(12, 90);
            lblKategoria.Name = "lblKategoria";
            lblKategoria.Text = "Kategória:";
            // txtCim
            txtCim.Location = new Point(95, 17);
            txtCim.Name = "txtCim";
            txtCim.Size = new Size(260, 23);
            txtCim.TextChanged += ellenorzes;
            // txtUrl
            txtUrl.Location = new Point(95, 52);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(260, 23);
            txtUrl.TextChanged += ellenorzes;
            // txtKategoria
            txtKategoria.Location = new Point(95, 87);
            txtKategoria.Name = "txtKategoria";
            txtKategoria.Size = new Size(260, 23);
            // btnOk
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Enabled = false;
            btnOk.Location = new Point(95, 135);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(120, 32);
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // btnMegse
            btnMegse.DialogResult = DialogResult.Cancel;
            btnMegse.Location = new Point(235, 135);
            btnMegse.Name = "btnMegse";
            btnMegse.Size = new Size(120, 32);
            btnMegse.Text = "Mégse";
            btnMegse.UseVisualStyleBackColor = true;
            // errorProvider1
            errorProvider1.ContainerControl = this;
            // UjBookmarkForm
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnMegse;
            ClientSize = new Size(380, 190);
            Controls.Add(lblCim);
            Controls.Add(lblUrl);
            Controls.Add(lblKategoria);
            Controls.Add(txtCim);
            Controls.Add(txtUrl);
            Controls.Add(txtKategoria);
            Controls.Add(btnOk);
            Controls.Add(btnMegse);
            Name = "UjBookmarkForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Új könyvjelző";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private ErrorProvider errorProvider1;
        private Label lblCim;
        private Label lblUrl;
        private Label lblKategoria;
        private TextBox txtCim;
        private TextBox txtUrl;
        private TextBox txtKategoria;
        private Button btnOk;
        private Button btnMegse;
    }
}
