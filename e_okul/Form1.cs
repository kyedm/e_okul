/*using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace e_okul
{
    public partial class eokulFrom : Form
    {
        public eokulFrom()
        {
            InitializeComponent();
        }
        string connectionString = "Server=EDMKY25\\ERDEMKAYA;Database=eeeokul;Trusted_Connection=True;";

        private void eokulFrom_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'eeeokulDataSet.ogrencibilgi' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.ogrencibilgiTableAdapter.Fill(this.eeeokulDataSet.ogrencibilgi);

        } // Eğer SQL Server Authentication kullanıyorsan:
// string connectionString = "Server=SUNUCU_ADI;Database=VERITABANI_ADI;User Id=KULLANICI_ADI;Password=ŞİFRE;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    try
    {
        connection.Open();
        MessageBox.Show("Bağlantı başarılı!");

        // Burada sorgularını çalıştırabilirsin
        string query = "SELECT * FROM Ogrenciler";
    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
    DataTable dt = new DataTable();
    adapter.Fill(dt);

        // Örnek: datagrid'e bağlamak istersen
        dataGridView1.DataSource = dt;
    }
    catch (Exception ex)
    {
        MessageBox.Show("Hata: " + ex.Message);
    }
}

    }
}*/
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace e_okul
{
    public partial class eokulFrom : Form
    {
        public eokulFrom()
        {
            InitializeComponent();
        }
         string connectionString = "Server=EDMKY25\\ERDEMKAYA;Database=eeeokul;Trusted_Connection=True;";
       // string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\EokulDB.mdf;Integrated Security=True";


        //string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Projeler\e_okul\eeeokul.mdf;Integrated Security=True";
        // string connectionString = ConfigurationManager.ConnectionStrings["eokulDB"].ConnectionString;



        // Bağlantı cümlesi

        private object ogrenciNoId;

        private void eokulFrom_Load(object sender, EventArgs e)

        {
            // Form yüklendiğinde verileri çek
            VerileriGetir();
        }


        private void VerileriGetir()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                 try
                 {
                     connection.Open();


                     string query = "SELECT * FROM ogrencibilgi"; // Tablo adını buraya dikkatli yaz

                     SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                     DataTable dt = new DataTable();
                     adapter.Fill(dt);

                     dataGridView4.DataSource = dt;
                     connection.Close(); // dataGridView1'in formda tanımlı olması gerekiyor
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show("Hata: " + ex.Message);
                 }

                try
                {
                    connection.Open();

                    string query = "SELECT * FROM dersler"; // Tablo adını buraya dikkatli yaz

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dtgvwders.DataSource = dt;
                    connection.Close(); // dataGridView1'in formda tanımlı olması gerekiyor
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            {
                dtgvwana.Visible = false;
                dataGridView1.Visible = false;
                
            }
        }

        private void dtgvwders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ogrencino = textBox1.Text.Trim();
            if (!string.IsNullOrEmpty(ogrencino))
            {
                dataGridView1.Visible = true;
                dtgvwana.Visible = true;
            }
            else
            {
                MessageBox.Show("Lütfen bir oğrenci numarası girin");
            }

            string ogrenciNo = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(ogrenciNo))
            {
                MessageBox.Show("Lütfen bir öğrenci numarası giriniz.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM ogrencibilgi WHERE ogrenciNo = @ogrno";


                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ogrno", ogrenciNo); // PARAMETREYİ EKLİYORUZ

                    SqlDataAdapter adapter = new SqlDataAdapter(command); // DİKKAT: SqlDataAdapter'e direkt komutu veriyoruz!
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu numaraya sahip öğrenci bulunamadı.");
                    }

                    dtgvwana.DataSource = dt;
                }
                /*using (SqlCommand command = new SqlCommand(queryOgrenci, connection))
                {
                    command.Parameters.AddWithValue("@ogrno", ogrenciNo);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu numaraya sahip öğrenci bulunamadı.");
                    }

                    dtgvwana.DataSource = dt;
                }*/

                // --- 2. Öğrenci Notları ---
                // --- 2. Öğrenci Notları ---
                string queryNot = "SELECT * FROM ogrencinot WHERE ogrenciNoId = @ogrno";

                using (SqlCommand commandNot = new SqlCommand(queryNot, connection))
                {
                    commandNot.Parameters.AddWithValue("@ogrno", ogrenciNo);

                    SqlDataAdapter adapterNot = new SqlDataAdapter(commandNot);
                    DataTable dtNot = new DataTable();
                    adapterNot.Fill(dtNot);

                    dataGridView1.DataSource = dtNot; // notları gösterdiğin DataGridView
                }
                connection.Close();


            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            

            string ogrenciNo = textogrno.Text.Trim();
            string ogrenciAdi = textadi.Text.Trim();
            string ogrenciSoyadi = textsoyadi.Text.Trim();
            string ogrenciBolumu = textbolümü.Text.Trim();
            string ogrenciSinifi = textsinifi.Text.Trim();
            string ogrenciDogumTarihi = textdt.Text.Trim();



            if (string.IsNullOrEmpty(ogrenciNo) || string.IsNullOrEmpty(ogrenciAdi) || string.IsNullOrEmpty(ogrenciSoyadi) || string.IsNullOrEmpty(ogrenciBolumu) || string.IsNullOrEmpty(ogrenciSinifi) || string.IsNullOrEmpty(ogrenciDogumTarihi))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO ogrencibilgi (ogrenciNo, ogrenciAdi,ogrenciSoyadi,ogrenciBolumu, ogrenciSinifi,ogrenciDogumTarihi) VALUES (@ogrno, @ad, @soyad,@bolum,@sinif,@dogumtarih)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ogrno", ogrenciNo);
                    command.Parameters.AddWithValue("@ad", ogrenciAdi);
                    command.Parameters.AddWithValue("@soyad", ogrenciSoyadi);
                    command.Parameters.AddWithValue("@bolum", ogrenciBolumu);
                    command.Parameters.AddWithValue("@sinif", ogrenciSinifi);
                    command.Parameters.AddWithValue("@dogumtarih", ogrenciDogumTarihi);



                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Öğrenci başarıyla eklendi.");
                    }
                    else
                    {
                        MessageBox.Show("Öğrenci eklenemedi.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                connection.Close();
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM ogrencibilgi WHERE ogrenciNo = @ogrno";


                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ogrno", ogrenciNo); // PARAMETREYİ EKLİYORUZ

                    SqlDataAdapter adapter = new SqlDataAdapter(command); // DİKKAT: SqlDataAdapter'e direkt komutu veriyoruz!
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu numaraya sahip öğrenci bulunamadı.");
                    }

                    dataGridView2.DataSource = dt;
                    
                }
                

                    // Güncelleme sonrası tabloyu yenileyebilirsin
                    VerileriGetir();
                connection.Close();
            }    

        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            
        
            string ogrNo = textogrno.Text.Trim();

            if (string.IsNullOrEmpty(ogrNo))
            {
                MessageBox.Show("Lütfen silinecek öğrenci numarasını girin.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                     connection.Open();
                    string query = "DELETE FROM ogrencibilgi WHERE ogrenciNo = @ogrno";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ogrno", ogrNo);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Öğrenci başarıyla silindi.");
                    }
                    else
                    {
                        MessageBox.Show("Belirtilen öğrenci bulunamadı.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                connection.Close();
            }

            // Silme sonrası tabloyu yenileyebilirsin
            VerileriGetir();
            
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {




            // SqlConnection baglanti = new SqlConnection("Data Source=EDMKY25\\ERDEMKAYA;Initial Catalog=eeeokul;Integrated Security=True");
            SqlConnection baglanti = new SqlConnection (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\eeeokul.mdf;Integrated Security=True");


            string sorgu = "INSERT INTO ogrencinot (ogrenciNoId, yazili1, yazili2, yazili3, uygulama1, uygulama2, sozlu1, sozlu2) " +
                           "VALUES (@ogrenciNoId, @yazili1, @yazili2, @yazili3, @uygulama1, @uygulama2, @sozlu1, @sozlu2)";

            SqlCommand komut = new SqlCommand(sorgu, baglanti);

            int ogrenciNoId = int.Parse(textBox2.Text);

            komut.Parameters.AddWithValue("@ogrenciNoId", ogrenciNoId);
            komut.Parameters.AddWithValue("@yazili1", int.Parse(textBoxyazili1.Text));
            komut.Parameters.AddWithValue("@yazili2", int.Parse(textBoxyazili2.Text));
            komut.Parameters.AddWithValue("@yazili3", int.Parse(textBoxyazili3.Text));
            komut.Parameters.AddWithValue("@uygulama1", int.Parse(textBoxuygulama1.Text));
            komut.Parameters.AddWithValue("@uygulama2", int.Parse(textBoxuygulama2.Text));
            komut.Parameters.AddWithValue("@sozlu1", int.Parse(textBoxsozlu1.Text));
            komut.Parameters.AddWithValue("@sozlu2", int.Parse(textBoxsozlu2.Text)); // Burada dikkat!

            try
            {
                baglanti.Open();
                komut.ExecuteNonQuery();
                MessageBox.Show("Not kaydı eklendi.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            // Notları listelemek için:
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM ogrencinot WHERE ogrenciNoId = @ogrnoıd";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ogrnoıd", ogrenciNoId);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu numaraya sahip öğrenci notu bulunamadı.");
                    }

                    dataGridView3.DataSource = dt;
                }
                connection.Close();

                VerileriGetir();
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            
            SqlConnection baglanti = new SqlConnection("Data Source=EDMKY25\\ERDEMKAYA;Initial Catalog=eeeokul;Integrated Security=True");

            string sorgu = "DELETE FROM ogrencinot WHERE ogrenciNoId = @ogrenciNoId";

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@ogrenciNoId", int.Parse(textBox2.Text));

            try
            {
                baglanti.Open();
                komut.ExecuteNonQuery();
                MessageBox.Show("Not kaydı silindi.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
    }
}








