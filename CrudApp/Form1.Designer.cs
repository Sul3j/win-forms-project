namespace CrudApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(750, 520);
        Text = "CRUD — Lista uczniów";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(750, 520);

        // === Etykiety ===
        lblImie = new Label { Text = "Imię:", Location = new Point(20, 20), AutoSize = true };
        lblNazwisko = new Label { Text = "Nazwisko:", Location = new Point(20, 55), AutoSize = true };
        lblPrzedmiot = new Label { Text = "Przedmiot:", Location = new Point(20, 90), AutoSize = true };
        lblOcena = new Label { Text = "Ocena:", Location = new Point(20, 125), AutoSize = true };

        // === Pola tekstowe ===
        txtImie = new TextBox { Location = new Point(110, 17), Width = 200 };
        txtNazwisko = new TextBox { Location = new Point(110, 52), Width = 200 };
        txtPrzedmiot = new TextBox { Location = new Point(110, 87), Width = 200 };

        // === NumericUpDown dla oceny (1-6) ===
        nudOcena = new NumericUpDown
        {
            Location = new Point(110, 122),
            Width = 80,
            Minimum = 1,
            Maximum = 6,
            Value = 3
        };

        // === Przyciski CRUD ===
        btnDodaj = new Button { Text = "Dodaj", Location = new Point(340, 15), Width = 100, Height = 30 };
        btnEdytuj = new Button { Text = "Zapisz zmiany", Location = new Point(340, 52), Width = 100, Height = 30, Enabled = false };
        btnUsun = new Button { Text = "Usuń", Location = new Point(340, 89), Width = 100, Height = 30, Enabled = false };
        btnAnuluj = new Button { Text = "Anuluj", Location = new Point(340, 126), Width = 100, Height = 30, Enabled = false };

        // === Pole wyszukiwania ===
        lblSzukaj = new Label { Text = "Szukaj:", Location = new Point(480, 20), AutoSize = true };
        txtSzukaj = new TextBox { Location = new Point(535, 17), Width = 190 };

        // === DataGridView — tabela z uczniami ===
        dgvUczniowie = new DataGridView
        {
            Location = new Point(20, 170),
            Size = new Size(705, 300),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            RowHeadersVisible = false
        };

        // === Pasek statusu ===
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel { Text = "Gotowy. Liczba uczniów: 0" };
        statusStrip.Items.Add(lblStatus);

        // === Dodawanie kontrolek do formularza ===
        Controls.AddRange(new Control[]
        {
            lblImie, lblNazwisko, lblPrzedmiot, lblOcena,
            txtImie, txtNazwisko, txtPrzedmiot, nudOcena,
            btnDodaj, btnEdytuj, btnUsun, btnAnuluj,
            lblSzukaj, txtSzukaj,
            dgvUczniowie, statusStrip
        });
    }

    #endregion

    // Etykiety
    private Label lblImie;
    private Label lblNazwisko;
    private Label lblPrzedmiot;
    private Label lblOcena;
    private Label lblSzukaj;

    // Pola tekstowe
    private TextBox txtImie;
    private TextBox txtNazwisko;
    private TextBox txtPrzedmiot;
    private NumericUpDown nudOcena;
    private TextBox txtSzukaj;

    // Przyciski
    private Button btnDodaj;
    private Button btnEdytuj;
    private Button btnUsun;
    private Button btnAnuluj;

    // Tabela
    private DataGridView dgvUczniowie;

    // Pasek statusu
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
}
