using LoteriaMexicana.Domain;

namespace LoteriaMexicana.Forms;

public class FormGanador : Form
{
    public bool JugarOtraVez { get; private set; }

    private readonly Button _btnOtraVez = new();
    private readonly Button _btnSalir = new();

    // Paleta cartel feria
    private static readonly Color Fondo = Color.FromArgb(245, 235, 215);
    private static readonly Color FondoOscuro = Color.FromArgb(38, 28, 18);
    private static readonly Color Rojo = Color.FromArgb(192, 40, 27);
    private static readonly Color Dorado = Color.FromArgb(201, 152, 40);
    private static readonly Color Verde = Color.FromArgb(44, 120, 52);
    private static readonly Color Cafe = Color.FromArgb(110, 65, 30);
    private static readonly Color TextoOscuro = Color.FromArgb(30, 20, 10);
    private static readonly Color TextoClaro = Color.FromArgb(245, 235, 215);
    private static readonly Color TextoCafe = Color.FromArgb(120, 80, 40);

    public FormGanador(Jugador ganador, IReadOnlyList<Jugador> todosLosJugadores)
    {
        ConfigurarVentana();
        ConstruirUI(ganador, todosLosJugadores);
        BindearEventos();
    }

    private void ConfigurarVentana()
    {
        Text = "¡Lotería!";
        Size = new Size(400, 480);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Fondo;
        Font = new Font("Georgia", 10f);
    }

    private void ConstruirUI(Jugador ganador, IReadOnlyList<Jugador> todos)
    {
        // ── Franja superior oscura (cabecera completa) ────────────────────
        var cabecera = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(400, 100),
            BackColor = FondoOscuro
        };
        Controls.Add(cabecera);

        var lblTrofeo = new Label
        {
            Text = "🏆",
            Font = new Font("Segoe UI Emoji", 24f),
            AutoSize = true,
            Location = new Point(20, 28),
            BackColor = Color.Transparent
        };
        cabecera.Controls.Add(lblTrofeo);

        var lblGrande = new Label
        {
            Text = "¡LOTERÍA!",
            Font = new Font("Georgia", 22f, FontStyle.Bold),
            ForeColor = Dorado,
            AutoSize = true,
            Location = new Point(76, 20),
            BackColor = Color.Transparent
        };
        cabecera.Controls.Add(lblGrande);

        var lblSub = new Label
        {
            Text = "¡Tenemos un ganador!",
            Font = new Font("Georgia", 9f, FontStyle.Italic),
            ForeColor = Color.FromArgb(170, 145, 95),
            AutoSize = true,
            Location = new Point(78, 64),
            BackColor = Color.Transparent
        };
        cabecera.Controls.Add(lblSub);

        // Franjas de color bajo cabecera
        Controls.Add(Franja(0, 100, 400, 4, Dorado));
        Controls.Add(Franja(0, 104, 400, 3, Rojo));

        // ── Nombre ganador ────────────────────────────────────────────────
        int y = 120;
        int margen = 28;
        int ancho = 344;

        var lblNombre = new Label
        {
            Text = ganador.Nombre.ToUpper(),
            Font = new Font("Georgia", 17f, FontStyle.Bold),
            ForeColor = Rojo,
            AutoSize = false,
            Size = new Size(ancho, 34),
            Location = new Point(margen, y),
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(lblNombre);
        y += 38;

        var lblVictoria = new Label
        {
            Text = $"ganó la partida con {ganador.Victorias} victoria(s)",
            Font = new Font("Georgia", 9.5f),
            ForeColor = TextoCafe,
            AutoSize = true,
            Location = new Point(margen, y)
        };
        Controls.Add(lblVictoria);
        y += 30;

        // ── Separador ─────────────────────────────────────────────────────
        Controls.Add(Franja(margen, y, ancho, 1, Color.FromArgb(200, 180, 140)));
        y += 14;

        // ── Marcador ──────────────────────────────────────────────────────
        var lblTitMarcador = new Label
        {
            Text = "TABLA DE POSICIONES",
            Font = new Font("Georgia", 8f, FontStyle.Bold),
            ForeColor = Cafe,
            AutoSize = true,
            Location = new Point(margen, y)
        };
        Controls.Add(lblTitMarcador);
        y += 22;

        foreach (var jugador in todos.OrderByDescending(j => j.Victorias))
        {
            bool esGanador = jugador == ganador;
            var bg = new Panel
            {
                Location = new Point(margen, y),
                Size = new Size(ancho, 26),
                BackColor = esGanador ? Color.FromArgb(235, 215, 165) : Color.Transparent
            };
            var fila = new Label
            {
                Text = $"{(esGanador ? "▸ " : "  ")}{jugador.Nombre}   {jugador.Victorias} vic.",
                Font = new Font("Courier New", 9.5f, esGanador ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = esGanador ? TextoOscuro : TextoCafe,
                AutoSize = false,
                Size = new Size(ancho, 26),
                Location = new Point(0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0),
                BackColor = Color.Transparent
            };
            bg.Controls.Add(fila);
            Controls.Add(bg);
            y += 28;
        }

        y += 18;

        // ── Botones lado a lado ───────────────────────────────────────────
        _btnOtraVez.Text = "▶  Jugar otra vez";
        _btnOtraVez.Location = new Point(margen, y);
        _btnOtraVez.Size = new Size(164, 42);
        _btnOtraVez.Font = new Font("Georgia", 10f, FontStyle.Bold);
        _btnOtraVez.BackColor = Verde;
        _btnOtraVez.ForeColor = TextoClaro;
        _btnOtraVez.FlatStyle = FlatStyle.Flat;
        _btnOtraVez.FlatAppearance.BorderSize = 0;
        _btnOtraVez.Cursor = Cursors.Hand;
        Controls.Add(_btnOtraVez);

        _btnSalir.Text = "Salir al menú";
        _btnSalir.Location = new Point(margen + 172, y);
        _btnSalir.Size = new Size(164, 42);
        _btnSalir.Font = new Font("Georgia", 10f);
        _btnSalir.BackColor = Fondo;
        _btnSalir.ForeColor = TextoCafe;
        _btnSalir.FlatStyle = FlatStyle.Flat;
        _btnSalir.FlatAppearance.BorderSize = 1;
        _btnSalir.FlatAppearance.BorderColor = Color.FromArgb(180, 155, 110);
        _btnSalir.Cursor = Cursors.Hand;
        Controls.Add(_btnSalir);
    }

    private static Label Franja(int x, int y, int w, int h, Color c) =>
        new() { BackColor = c, Location = new Point(x, y), Size = new Size(w, h), Text = "" };

    private void BindearEventos()
    {
        _btnOtraVez.Click += (_, _) => { JugarOtraVez = true; Close(); };
        _btnSalir.Click += (_, _) => { JugarOtraVez = false; Close(); };
    }
}