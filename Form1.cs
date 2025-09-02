using System.Xml.Linq;

namespace catatan_kontak
{
    public partial class Form1 : Form
    {
        private List<Contact> contacts = new List<Contact>();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_tambah_Click(object sender, EventArgs e)
        {
            string name = inpt_name.Text.Trim();
            string phone = inpt_noHp.Text.Trim();
            string email = inpt_email.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Nama dan Nomor wajib diisi!");
                return;
            }

            Contact newContact = new Contact
            {
                Name = name,
                Phone = phone,
                Email = email
            };

            contacts.Add(newContact);

            list_kontak.Items.Add(newContact);

            inpt_name.Clear();
            inpt_noHp.Clear();
            inpt_email.Clear();
        }

        private void btn_hapus_Click(object sender, EventArgs e)
        {
            if (list_kontak.SelectedIndex >= 0)
            {
                Contact selectedContact = (Contact)list_kontak.SelectedItem;

                contacts.Remove(selectedContact);

                list_kontak.Items.Remove(selectedContact);
            }
            else
            {
                MessageBox.Show("Pilih kontak yang ingin dihapus!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



public class Contact
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public override string ToString()
    {
        return $"{Name} | {Phone} | {Email}";
    }
}
