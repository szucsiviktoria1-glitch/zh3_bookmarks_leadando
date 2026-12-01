using System.Text.RegularExpressions;
using ZH3_Gtvmk5.Forms.JokeModels;

namespace ZH3_Gtvmk5.Forms
{
    public partial class UjBookmarkForm : Form
    {
        public Bookmark UjBookmark = new Bookmark();

        public UjBookmarkForm()
        {
            InitializeComponent();
        }

        // Validáció: IsNullOrEmpty (cím), Regex (webcím), ErrorProvider, Ok tiltás
        private void ellenorzes(object sender, EventArgs e)
        {
            bool jo = true;

            if (string.IsNullOrEmpty(txtCim.Text))
            {
                errorProvider1.SetError(txtCim, "A cím kitöltése kötelező!");
                jo = false;
            }
            else
            {
                errorProvider1.SetError(txtCim, "");
            }

            if (!Regex.IsMatch(txtUrl.Text, @"^https?://\S+$"))
            {
                errorProvider1.SetError(txtUrl, "A webcím http:// vagy https:// kezdetű legyen!");
                jo = false;
            }
            else
            {
                errorProvider1.SetError(txtUrl, "");
            }

            btnOk.Enabled = jo;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            UjBookmark.Title = txtCim.Text;
            UjBookmark.Url = txtUrl.Text;

            if (string.IsNullOrEmpty(txtKategoria.Text))
            {
                UjBookmark.Category = null;
            }
            else
            {
                UjBookmark.Category = txtKategoria.Text;
            }

            UjBookmark.CreatedAt = DateTime.Now;
        }
    }
}
