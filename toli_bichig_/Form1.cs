using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace toli_bichig_
{
    public partial class Form1 : Form
    {
        // Өгөгдлийн сангийн зам
        string toliDB = @"C:\toli-db\toli.db";
        string savedDB = @"C:\toli-db\saved.db";

        // Интерфейсийн элементүүд
        DataGridView gridWords;
        DataGridView gridSaved;

        TextBox txtSearch;
        TextBox txtEng;
        TextBox txtMon;
        TextBox txtRus;

        ComboBox cmbLang;

        Label lblStatus;

        Button btnAdd;
        Button btnEdit;
        Button btnDelete;
        Button btnClear;
        Button btnSave; 
        Button btnAbout;

        int? selectedWordId = null;

        public Form1()
        {
            InitializeComponent();

            Controls.Clear();

            CreateInterface();
            CreateDatabase();
            LoadWords();
            LoadSavedWords();
        }

        // Form Load event
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Өгөгдлийн сантай холбогдох
        SqliteConnection GetConnection(string path)
        {
            return new SqliteConnection(
                "Data Source=" + path
            );
        }

        // Өгөгдлийн сан үүсгэх
        void CreateDatabase()
        {
            using (var con = GetConnection(toliDB))
            {
                con.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS words (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,   
                    eng TEXT NOT NULL,
                    mon TEXT NOT NULL,
                    rus TEXT NOT NULL
                );";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }

                // Анхны 10 үг оруулах
                string check = "SELECT COUNT(*) FROM words";

                using (var cmd = new SqliteCommand(check, con))
                {
                    long count = (long)cmd.ExecuteScalar();

                    if (count == 0)
                    {
                        string insert = @"
                        INSERT INTO words (eng, mon, rus) VALUES
                        ('one', 'нэг', 'один'),
                        ('two', 'хоёр', 'два'),
                        ('three', 'гурав', 'три'),
                        ('four', 'дөрөв', 'четыре'),
                        ('five', 'тав', 'пять'),
                        ('six', 'зургаа', 'шесть'),
                        ('seven', 'долоо', 'семь'),
                        ('eight', 'найм', 'восемь'),
                        ('nine', 'ес', 'девять'),
                        ('ten', 'арав', 'десять');";

                        using (var cmd2 =
                            new SqliteCommand(insert, con))
                        {
                            cmd2.ExecuteNonQuery();
                        }
                    }
                }
            }

            using (var con = GetConnection(savedDB))
            {
                con.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS saved_words (
                    id INTEGER PRIMARY KEY,
                    eng TEXT NOT NULL,
                    mon TEXT NOT NULL,
                    rus TEXT NOT NULL,
                    saved_at TEXT DEFAULT CURRENT_TIMESTAMP
                );";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Дизайн үүсгэх
        void CreateInterface()
        {
            this.Text = "Гурван хэлний толь бичиг";
            this.Size = new Size(950, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Arial", 10);

            // Гарчиг
            Label title = new Label();

            title.Text = "ГУРВАН ХЭЛНИЙ ТОЛЬ БИЧИГ";
            title.Font = new Font("Arial", 17, FontStyle.Bold);
            title.Location = new Point(25, 15);
            title.Size = new Size(500, 35);

            Controls.Add(title);

            // Хайх
            Label searchLabel = new Label();

            searchLabel.Text = "Хайх:";
            searchLabel.Location = new Point(25, 70);
            searchLabel.Size = new Size(50, 25);

            Controls.Add(searchLabel);

            txtSearch = new TextBox();

            txtSearch.Location = new Point(80, 67);
            txtSearch.Size = new Size(300, 28);

            txtSearch.TextChanged += (s, e) =>
            {
                LoadWords();
            };

            Controls.Add(txtSearch);

            // Хэл сонгох
            Label langLabel = new Label();

            langLabel.Text = "Хэл:";
            langLabel.Location = new Point(580, 70);
            langLabel.Size = new Size(40, 25);

            Controls.Add(langLabel);

            cmbLang = new ComboBox();

            cmbLang.Location = new Point(625, 67);
            cmbLang.Size = new Size(130, 28);

            cmbLang.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbLang.Items.AddRange(new string[]
            {
                "Бүгд",
                "Англи",
                "Монгол",
                "Орос"
            });

            cmbLang.SelectedIndex = 0;

            cmbLang.SelectedIndexChanged += (s, e) =>
            {
                LoadWords();
            };

            Controls.Add(cmbLang);

            // Үндсэн хүснэгтийн нэр
            Label mainLabel = new Label();

            mainLabel.Text = "toli.db - words";
            mainLabel.Location = new Point(25, 120);
            mainLabel.Size = new Size(300, 25);

            Controls.Add(mainLabel);

            // Үндсэн хүснэгт
            gridWords = new DataGridView();

            gridWords.Location = new Point(25, 150);
            gridWords.Size = new Size(550, 270);

            gridWords.ReadOnly = true;
            gridWords.AllowUserToAddRows = false;

            gridWords.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            gridWords.MultiSelect = false;

            gridWords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            gridWords.BackgroundColor = Color.White;

            gridWords.CellClick += GridWords_CellClick;

            Controls.Add(gridWords);

            // Хадгалсан үгсийн нэр
            Label savedLabel = new Label();

            savedLabel.Text = "saved.db - saved_words";
            savedLabel.Location = new Point(600, 120);
            savedLabel.Size = new Size(300, 25);

            Controls.Add(savedLabel);

            // Хадгалсан үгсийн хүснэгт
            gridSaved = new DataGridView();

            gridSaved.Location = new Point(600, 150);
            gridSaved.Size = new Size(300, 270);

            gridSaved.ReadOnly = true;
            gridSaved.AllowUserToAddRows = false;

            gridSaved.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            gridSaved.MultiSelect = false;

            gridSaved.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            gridSaved.BackgroundColor = Color.White;

            Controls.Add(gridSaved);

            // Англи үг
            Label engLabel = new Label();

            engLabel.Text = "Англи";
            engLabel.Location = new Point(25, 445);

            Controls.Add(engLabel);

            txtEng = new TextBox();

            txtEng.Location = new Point(25, 470);
            txtEng.Size = new Size(140, 28);

            Controls.Add(txtEng);

            // Монгол үг
            Label monLabel = new Label();

            monLabel.Text = "Монгол";
            monLabel.Location = new Point(185, 445);

            Controls.Add(monLabel);

            txtMon = new TextBox();

            txtMon.Location = new Point(185, 470);
            txtMon.Size = new Size(140, 28);

            Controls.Add(txtMon);

            // Орос үг
            Label rusLabel = new Label();

            rusLabel.Text = "Орос";
            rusLabel.Location = new Point(345, 445);

            Controls.Add(rusLabel);

            txtRus = new TextBox();

            txtRus.Location = new Point(345, 470);
            txtRus.Size = new Size(140, 28);

            Controls.Add(txtRus);

            // Нэмэх товч
            btnAdd = new Button();

            btnAdd.Text = "+ Нэмэх";
            btnAdd.Location = new Point(25, 520);
            btnAdd.Size = new Size(95, 35);

            btnAdd.Click += BtnAdd_Click;

            Controls.Add(btnAdd);

            // Засах товч
            btnEdit = new Button();

            btnEdit.Text = "✎ Засах";
            btnEdit.Location = new Point(130, 520);
            btnEdit.Size = new Size(95, 35);

            btnEdit.Click += BtnEdit_Click;

            Controls.Add(btnEdit);

            // Устгах товч
            btnDelete = new Button();

            btnDelete.Text = "Устгах";
            btnDelete.Location = new Point(235, 520);
            btnDelete.Size = new Size(95, 35);

            btnDelete.Click += BtnDelete_Click;

            Controls.Add(btnDelete);

            // Цэвэрлэх товч
            btnClear = new Button();

            btnClear.Text = "Цэвэрлэх";
            btnClear.Location = new Point(340, 520);
            btnClear.Size = new Size(95, 35);

            btnClear.Click += BtnClear_Click;

            Controls.Add(btnClear);

            // Санах товч
            btnSave = new Button();

            btnSave.Text = "Санах";
            btnSave.Location = new Point(445, 520);
            btnSave.Size = new Size(95, 35);

            btnSave.Click += BtnSave_Click;

            Controls.Add(btnSave);

            // Тайлбар товч
            btnAbout = new Button();

            btnAbout.Text = "Тайлбар";
            btnAbout.Location = new Point(600, 520);
            btnAbout.Size = new Size(120, 35);

            btnAbout.Click += BtnAbout_Click;

            Controls.Add(btnAbout);

            // Төлөв
            lblStatus = new Label();

            lblStatus.Location = new Point(25, 580);
            lblStatus.Size = new Size(850, 30);

            lblStatus.Font = new Font("Arial", 10);

            Controls.Add(lblStatus);
        }

        // Үгсийг харуулах
        void LoadWords()
        {
            if (gridWords == null)
                return;

            using (var con = GetConnection(toliDB))
            {
                con.Open();

                string sql =
                    "SELECT id, eng, mon, rus FROM words";

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    if (cmbLang.SelectedIndex == 1)
                        sql += " WHERE eng LIKE $search";

                    else if (cmbLang.SelectedIndex == 2)
                        sql += " WHERE mon LIKE $search";

                    else if (cmbLang.SelectedIndex == 3)
                        sql += " WHERE rus LIKE $search";

                    else
                        sql += @" WHERE eng LIKE $search
                                  OR mon LIKE $search
                                  OR rus LIKE $search";
                }

                using (var cmd = new SqliteCommand(sql, con))
                {
                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        cmd.Parameters.AddWithValue(
                            "$search",
                            "%" + txtSearch.Text + "%"
                        );
                    }

                    DataTable dt = new DataTable();

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    gridWords.DataSource = dt;

                    gridWords.Columns["id"].HeaderText = "№";
                    gridWords.Columns["eng"].HeaderText = "Англи";
                    gridWords.Columns["mon"].HeaderText = "Монгол";
                    gridWords.Columns["rus"].HeaderText = "Орос";

                    lblStatus.Text =
                        "Нийт: " + dt.Rows.Count + " үг";

                    selectedWordId = null;
                }
            }
        }

        // Хүснэгтээс үг сонгох
        void GridWords_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = gridWords.Rows[e.RowIndex];

            selectedWordId =
                Convert.ToInt32(row.Cells["id"].Value);

            txtEng.Text = row.Cells["eng"].Value.ToString();
            txtMon.Text = row.Cells["mon"].Value.ToString();
            txtRus.Text = row.Cells["rus"].Value.ToString();
        }

        // Үг нэмэх
        void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtEng.Text.Trim() == "" ||
                txtMon.Text.Trim() == "" ||
                txtRus.Text.Trim() == "")
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            using (var con = GetConnection(toliDB))
            {
                con.Open();

                string sql = @"
                INSERT INTO words (eng, mon, rus)
                VALUES ($eng, $mon, $rus)";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("$eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("$mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("$rus", txtRus.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            LoadWords();
            ClearFields();

            MessageBox.Show("Шинэ үг амжилттай нэмэгдлээ!");
        }

        // Үг засах
        void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Эхлээд засах үгээ сонгоно уу!");
                return;
            }

            using (var con = GetConnection(toliDB))
            {
                con.Open();

                string sql = @"
                UPDATE words
                SET eng=$eng, mon=$mon, rus=$rus
                WHERE id=$id";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("$eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("$mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("$rus", txtRus.Text.Trim());
                    cmd.Parameters.AddWithValue("$id", selectedWordId.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            LoadWords();
            ClearFields();

            MessageBox.Show("Үг амжилттай засагдлаа!");
        }

        // Үг устгах
        void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Эхлээд устгах үгээ сонгоно уу!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Сонгосон үгийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (var con = GetConnection(toliDB))
                {
                    con.Open();

                    string sql =
                        "DELETE FROM words WHERE id=$id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "$id", selectedWordId.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadWords();
                ClearFields();

                MessageBox.Show("Үг устгагдлаа!");
            }
        }

        // Талбар цэвэрлэх
        void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            txtEng.Clear();
            txtMon.Clear();
            txtRus.Clear();

            selectedWordId = null;

            gridWords.ClearSelection();
        }

        // Үг хадгалах
        void BtnSave_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Эхлээд хадгалах үгээ сонгоно уу!");
                return;
            }

            using (var con = GetConnection(savedDB))
            {
                con.Open();

                string sql = @"
                INSERT OR IGNORE INTO saved_words
                (id, eng, mon, rus)
                VALUES ($id, $eng, $mon, $rus)";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "$id", selectedWordId.Value);

                    cmd.Parameters.AddWithValue("$eng", txtEng.Text);
                    cmd.Parameters.AddWithValue("$mon", txtMon.Text);
                    cmd.Parameters.AddWithValue("$rus", txtRus.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result == 0)
                    {
                        MessageBox.Show("Энэ үг өмнө нь хадгалагдсан байна!");
                        return;
                    }
                }
            }

            LoadSavedWords();

            MessageBox.Show("Үг амжилттай хадгалагдлаа!");
        }

        // Хадгалсан үгсийг харуулах
        void LoadSavedWords()
        {
            using (var con = GetConnection(savedDB))
            {
                con.Open();

                string sql = @"
                SELECT id, eng, mon, rus
                FROM saved_words";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    DataTable dt = new DataTable();

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    gridSaved.DataSource = dt;

                    gridSaved.Columns["id"].HeaderText = "№";
                    gridSaved.Columns["eng"].HeaderText = "Англи";
                    gridSaved.Columns["mon"].HeaderText = "Монгол";
                    gridSaved.Columns["rus"].HeaderText = "Орос";

                    lblStatus.Text =
                        "Нийт: " + gridWords.Rows.Count +
                        " үг | Санасан үг: " + dt.Rows.Count;
                }
            }
        }

        // Тайлбар
        void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "ГУРВАН ХЭЛНИЙ ТОЛЬ БИЧИГ\n\n" +

                "Энэхүү программ нь англи, монгол, " +
                "орос хэлний үгсийг хайх, нэмэх, засах, " +
                "устгах болон хадгалах зориулалттай.\n\n" +

                "Ашигласан технологи: C# Windows Forms\n" +
                "Өгөгдлийн сан: SQLite\n\n" +

                "Зохиогч: Отгонбаатар Гэрэлбат\n\n" +

                "2026 он",

                "Программын тайлбар",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}