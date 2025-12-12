using System.Data;

namespace responsi
{
    public partial class Form1 : Form
    {
        private string? selectedDeveloperId = null;

        // Modern Color Scheme
        private readonly Color PrimaryColor = Color.FromArgb(0, 123, 255);
        private readonly Color PrimaryHover = Color.FromArgb(0, 105, 217);
        private readonly Color SuccessColor = Color.FromArgb(40, 167, 69);
        private readonly Color SuccessHover = Color.FromArgb(34, 139, 58);
        private readonly Color DangerColor = Color.FromArgb(220, 53, 69);
        private readonly Color DangerHover = Color.FromArgb(187, 45, 59);
        private readonly Color HeaderColor = Color.FromArgb(52, 58, 64);
        private readonly Color BackgroundColor = Color.FromArgb(233, 236, 239);

        public Form1()
        {
            InitializeComponent();
            CustomizeDataGridView();
            ApplyModernStyling();
        }

        private void ApplyModernStyling()
        {
            // Add subtle shadow effect to panels
            groupBox1.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(222, 226, 230)), 
                    0, 0, groupBox1.Width - 1, groupBox1.Height - 1);
            };

            panel3.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(222, 226, 230)), 
                    0, 0, panel3.Width - 1, panel3.Height - 1);
            };
        }

        private void CustomizeDataGridView()
        {
            // Modern DataGridView styling
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dataGridView1.ColumnHeadersHeight = 45;
            
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridView1.DefaultCellStyle.Padding = new Padding(5);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridView1.RowTemplate.Height = 38;
            
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(222, 226, 230);
            dataGridView1.BackgroundColor = Color.FromArgb(248, 249, 250);
            dataGridView1.RowHeadersVisible = false;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadProjects();
            LoadDevelopers();
            InitializeControls();
        }

        private void InitializeControls()
        {
            // Setup ComboBox for Status Kontrak
            comboBox3.Items.Clear();
            comboBox3.Items.Add("fulltime");
            comboBox3.Items.Add("freelance");

            // Setup Buttons with modern hover effects
            button1.Click += button1_Click;
            button1.MouseEnter += (s, e) => button1.BackColor = PrimaryHover;
            button1.MouseLeave += (s, e) => button1.BackColor = PrimaryColor;
            
            button2.Click += button2_Click;
            button2.MouseEnter += (s, e) => button2.BackColor = SuccessHover;
            button2.MouseLeave += (s, e) => button2.BackColor = SuccessColor;
            
            button3.Click += button3_Click;
            button3.MouseEnter += (s, e) => button3.BackColor = DangerHover;
            button3.MouseLeave += (s, e) => button3.BackColor = DangerColor;

            // Setup DataGridView
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void LoadProjects()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetProjects();
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "nama_proyek";
                comboBox2.ValueMember = "id_proyek";
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading projects: " + ex.Message);
            }
        }

        private void LoadDevelopers()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDevelopers();
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading developers: " + ex.Message);
            }
        }

        private void DataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedDeveloperId = row.Cells["id_dev"].Value.ToString();

                // Populate fields
                textBox1.Text = row.Cells["nama_dev"].Value.ToString();
                comboBox2.SelectedValue = row.Cells["id_proyek"].Value.ToString();
                comboBox3.Text = row.Cells["status_kontrak"].Value.ToString();
                textBox3.Text = row.Cells["fitur_selesai"].Value.ToString();
                textBox2.Text = row.Cells["jumlah_bug"].Value.ToString();
            }
        }

        // INSERT Button
        private void button1_Click(object? sender, EventArgs e)
        {
            try
            {
                Developer dev = new Developer
                {
                    Name = textBox1.Text,
                    IdProyek = comboBox2.SelectedValue?.ToString() ?? "",
                    StatusKontrak = comboBox3.Text,
                    FiturSelesai = int.Parse(textBox3.Text),
                    JumlahBug = int.Parse(textBox2.Text)
                };
                DatabaseHelper.AddDeveloper(dev);
                LoadDevelopers();
                ClearInputs();
                ShowSuccessMessage("Developer berhasil ditambahkan!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error adding developer: " + ex.Message);
            }
        }

        // UPDATE Button
        private void button2_Click(object? sender, EventArgs e)
        {
            if (selectedDeveloperId == null)
            {
                ShowWarningMessage("Pilih developer terlebih dahulu!");
                return;
            }
            
            try
            {
                Developer dev = new Developer
                {
                    Id = selectedDeveloperId,
                    Name = textBox1.Text,
                    IdProyek = comboBox2.SelectedValue?.ToString() ?? "",
                    StatusKontrak = comboBox3.Text,
                    FiturSelesai = int.Parse(textBox3.Text),
                    JumlahBug = int.Parse(textBox2.Text)
                };
                DatabaseHelper.UpdateDeveloper(dev);
                LoadDevelopers();
                ClearInputs();
                ShowSuccessMessage("Developer berhasil diupdate!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error updating developer: " + ex.Message);
            }
        }

        // DELETE Button
        private void button3_Click(object? sender, EventArgs e)
        {
            if (selectedDeveloperId == null)
            {
                ShowWarningMessage("Pilih developer terlebih dahulu!");
                return;
            }
            
            var result = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus developer ini?", 
                "Konfirmasi Hapus", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            
            if (result == DialogResult.No) return;
            
            try
            {
                DatabaseHelper.DeleteDeveloper(selectedDeveloperId);
                LoadDevelopers();
                ClearInputs();
                ShowSuccessMessage("Developer berhasil dihapus!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error deleting developer: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            selectedDeveloperId = null;
            textBox1.Text = "";
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox3.Text = "";
            textBox2.Text = "";
        }

        // Modern MessageBox wrappers
        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Stub handlers to satisfy Designer
        private void label1_Click(object? sender, EventArgs e) { }
        private void label3_Click(object? sender, EventArgs e) { }
        private void label4_Click(object? sender, EventArgs e) { }
        private void label5_Click(object? sender, EventArgs e) { }
        private void label8_Click(object? sender, EventArgs e) { }
        private void label10_Click(object? sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}
