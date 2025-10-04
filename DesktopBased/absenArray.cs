using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DesktopBased
{

    public partial class absenArray : Form
    {
        List<string> dataAbsensi = new List<string>();
        public absenArray()
        {
            InitializeComponent();

            // Isi combobox status sekali aja
            cmbStatus.Items.Add("Hadir");
            cmbStatus.Items.Add("Tidak Hadir");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string status = cmbStatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nama) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Isi dulu nama dan pilih status!");
                return;
            }

            // Simpan ke list data
            string absensi = $"{nama} - {status}";
            dataAbsensi.Add(absensi);

            // Tampilkan di ListBox
            lstAbsensi.Items.Add(absensi);

            // Clear input
            txtNama.Clear();
            cmbStatus.SelectedIndex = -1;
        }

        private void lstAbsensi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
