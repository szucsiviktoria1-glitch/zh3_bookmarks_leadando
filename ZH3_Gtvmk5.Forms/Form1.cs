using ZH3_Gtvmk5.Forms.JokeModels;

namespace ZH3_Gtvmk5.Forms
{
    public partial class Form1 : Form
    {
        FunnyDatabaseContext context = new FunnyDatabaseContext();
        List<Bookmark> konyvjelzok = new List<Bookmark>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bindingSource1.DataSource = konyvjelzok;
            dataGridView1.DataSource = bindingSource1;
            listBox1.DataSource = bindingSource1;
            listBox1.DisplayMember = "Title";

            txtCim.DataBindings.Add("Text", bindingSource1, "Title");
            txtUrl.DataBindings.Add("Text", bindingSource1, "Url");
            txtKategoria.DataBindings.Add("Text", bindingSource1, "Category");

            cmbKategoria.Items.Add("(mind)");
            cmbKategoria.SelectedIndex = 0;

            betoltes();
        }

        private void betoltes()
        {
            try
            {
                konyvjelzok = context.Bookmarks.ToList();

                for (int i = 0; i < konyvjelzok.Count; i++)
                {
                    string kat = konyvjelzok[i].Category;
                    if (!string.IsNullOrEmpty(kat) && !cmbKategoria.Items.Contains(kat))
                    {
                        cmbKategoria.Items.Add(kat);
                    }
                }

                szures();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt: " + ex.Message);
            }
        }

        // Szűrés cím szerint (TextBox) és kategória szerint (ComboBox)
        private void szures()
        {
            List<Bookmark> lista = konyvjelzok
                .Where(k => k.Title.ToLower().Contains(txtSzures.Text.ToLower()))
                .ToList();

            if (cmbKategoria.Text != "(mind)")
            {
                lista = lista.Where(k => k.Category == cmbKategoria.Text).ToList();
            }

            bindingSource1.DataSource = lista;
        }

        private void txtSzures_TextChanged(object sender, EventArgs e)
        {
            szures();
        }

        private void cmbKategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            szures();
        }

        private void btnUj_Click(object sender, EventArgs e)
        {
            UjBookmarkForm ablak = new UjBookmarkForm();
            if (ablak.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    context.Bookmarks.Add(ablak.UjBookmark);
                    context.SaveChanges();
                    betoltes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba történt: " + ex.Message);
                }
            }
        }

        private void btnTorles_Click(object sender, EventArgs e)
        {
            try
            {
                Bookmark kijelolt = (Bookmark)bindingSource1.Current;
                if (kijelolt == null)
                {
                    return;
                }

                DialogResult valasz = MessageBox.Show("Biztosan törlöd?", "Törlés", MessageBoxButtons.YesNo);
                if (valasz == DialogResult.Yes)
                {
                    context.Bookmarks.Remove(kijelolt);
                    context.SaveChanges();
                    betoltes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt: " + ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult valasz = MessageBox.Show("Biztosan kilépsz?", "Kilépés", MessageBoxButtons.YesNo);
            if (valasz == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
