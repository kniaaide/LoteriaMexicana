using LoteriaMexicana.Domain;
using LoteriaMexicana.Domain.Enums;
using LoteriaMexicana.Services;

namespace LoteriaMexicana.Forms;

public class FormMenu : Form
{
    private readonly ListBox _lstJugadores = new();
    private readonly TextBox _txtNombreJugador = new();
    private readonly Button _btnAgregar = new();
    private readonly Button _btnEliminar = new();
    private readonly ComboBox _cmbGriton = new();
    private readonly ComboBox _cmbFormato = new();
    private readonly Button _btnIniciar = new();
    private readonly Label _lblTitulo = new();
    private readonly Label _lblJugadores = new();
    private readonly Label _lblGriton = new();
    private readonly Label _lblFormato = new();
    private readonly Label _lblInstruccion = new();

    private readonly List<string> _nombresJugadores = new();

    // Paleta cálida estilo cartel de feria
    private static readonly Color Fondo = Color.FromArgb(245, 235, 215);   // papel viejo
    private static readonly Color FondoOscuro = Color.FromArgb(38, 28, 18);   // casi negro cálido
    private static readonly Color Rojo = Color.FromArgb(192, 40, 27);   // rojo cartel
    private static readonly Color Dorado = Color.FromArgb(201, 152, 40);   // dorado feria
    private static readonly Color Cafe = Color.FromArgb(110, 65, 30);   // café medio
    private static readonly Color TextoOscuro = Color.FromArgb(30, 20, 10);
    private static readonly Color TextoClaro = Color.FromArgb(245, 235, 215);
    private static readonly Color BordeOscuro = Color.FromArgb(60, 40, 20);

    public FormMenu()
    {
        ConfigurarVentana();
        ConstruirUI();
        BindearEventos();
        CargarFormatos();
    }

    private void ConfigurarVentana()
    {
        Text = "Lotería Mexicana";
        Size = new Size(500, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Fondo;
        Font = new Font("Georgia", 10f);
    }

    private void ConstruirUI()
    {
        // ── Franja superior oscura con título ────────────────────────────────
        var franjaTop = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(500, 80),
            BackColor = FondoOscuro
        };
        Controls.Add(franjaTop);

        _lblTitulo.Text = "✦ LOTERÍA MEXICANA ✦";
        _lblTitulo.Font = new Font("Georgia", 18f, FontStyle.Bold);
        _lblTitulo.ForeColor = Dorado;
        _lblTitulo.AutoSize = false;
        _lblTitulo.Size = new Size(460, 44);
        _lblTitulo.Location = new Point(20, 18);
        _lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        franjaTop.Controls.Add(_lblTitulo);

        // ── Línea dorada bajo franja ─────────────────────────────────────────
        Controls.Add(Franja(0, 80, 500, 5, Dorado));
        Controls.Add(Franja(0, 85, 500, 3, Rojo));

        // ── Instrucción ──────────────────────────────────────────────────────
        _lblInstruccion.Text = "Configura la partida y ¡que empiece el juego!";
        _lblInstruccion.Font = new Font("Georgia", 9f, FontStyle.Italic);
        _lblInstruccion.ForeColor = Cafe;
        _lblInstruccion.AutoSize = true;
        _lblInstruccion.Location = new Point(24, 100);
        Controls.Add(_lblInstruccion);

        // ── Bloque JUGADORES ─────────────────────────────────────────────────
        int y = 128;
        EtiquetaSeccion(_lblJugadores, "JUGADORES", 24, y);
        Controls.Add(_lblJugadores);
        y += 26;

        // Input + botón agregar
        EstilizarTextBox(_txtNombreJugador, 24, y, 318);
        Controls.Add(_txtNombreJugador);

        BotonSolido(_btnAgregar, "AGREGAR", 350, y, 120, 32, Rojo, TextoClaro);
        Controls.Add(_btnAgregar);
        y += 40;

        // Lista + botón eliminar al lado
        _lstJugadores.Location = new Point(24, y);
        _lstJugadores.Size = new Size(318, 96);
        _lstJugadores.BorderStyle = BorderStyle.FixedSingle;
        _lstJugadores.BackColor = Color.FromArgb(255, 250, 238);
        _lstJugadores.ForeColor = TextoOscuro;
        _lstJugadores.Font = new Font("Courier New", 10f);
        Controls.Add(_lstJugadores);

        BotonSolido(_btnEliminar, "QUITAR", 350, y, 120, 32, Cafe, TextoClaro);
        Controls.Add(_btnEliminar);
        y += 108;

        // ── Divisor ──────────────────────────────────────────────────────────
        Controls.Add(Franja(24, y, 450, 1, BordeOscuro));
        y += 14;

        // ── GRITÓN ───────────────────────────────────────────────────────────
        EtiquetaSeccion(_lblGriton, "GRITÓN", 24, y);
        Controls.Add(_lblGriton);
        y += 26;

        EstilizarCombo(_cmbGriton, 24, y, 318);
        Controls.Add(_cmbGriton);
        y += 44;

        // ── FORMATO ──────────────────────────────────────────────────────────
        EtiquetaSeccion(_lblFormato, "FORMATO DE VICTORIA", 24, y);
        Controls.Add(_lblFormato);
        y += 26;

        EstilizarCombo(_cmbFormato, 24, y, 318);
        Controls.Add(_cmbFormato);
        y += 52;

        // ── Franja inferior con botón iniciar ────────────────────────────────
        Controls.Add(Franja(0, y, 500, 3, Rojo));
        Controls.Add(Franja(0, y + 3, 500, 3, Dorado));
        y += 14;

        BotonSolido(_btnIniciar, "▶  INICIAR PARTIDA", 24, y, 450, 50,
                    FondoOscuro, Dorado, 13f, FontStyle.Bold);
        Controls.Add(_btnIniciar);
    }

    private static Label Franja(int x, int y, int w, int h, Color c) =>
        new() { BackColor = c, Location = new Point(x, y), Size = new Size(w, h), Text = "" };

    private static void EtiquetaSeccion(Label lbl, string texto, int x, int y)
    {
        lbl.Text = texto;
        lbl.Font = new Font("Georgia", 8f, FontStyle.Bold);
        lbl.ForeColor = Rojo;
        lbl.AutoSize = true;
        lbl.Location = new Point(x, y);
    }

    private static void EstilizarTextBox(TextBox tb, int x, int y, int w)
    {
        tb.Location = new Point(x, y);
        tb.Size = new Size(w, 32);
        tb.Font = new Font("Courier New", 10f);
        tb.ForeColor = TextoOscuro;
        tb.BackColor = Color.FromArgb(255, 250, 238);
        tb.BorderStyle = BorderStyle.FixedSingle;
        tb.PlaceholderText = "Nombre del jugador...";
    }

    private static void EstilizarCombo(ComboBox cb, int x, int y, int w)
    {
        cb.Location = new Point(x, y);
        cb.Size = new Size(w, 32);
        cb.Font = new Font("Courier New", 10f);
        cb.ForeColor = TextoOscuro;
        cb.BackColor = Color.FromArgb(255, 250, 238);
        cb.DropDownStyle = ComboBoxStyle.DropDownList;
        cb.FlatStyle = FlatStyle.Flat;
    }

    private static void BotonSolido(Button btn, string txt, int x, int y, int w, int h,
                                     Color fondo, Color letra,
                                     float size = 10f, FontStyle estilo = FontStyle.Bold)
    {
        btn.Text = txt;
        btn.Location = new Point(x, y);
        btn.Size = new Size(w, h);
        btn.Font = new Font("Georgia", size, estilo);
        btn.BackColor = fondo;
        btn.ForeColor = letra;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
    }

    private void CargarFormatos()
    {
        var formatos = new Dictionary<string, FormatoGanador>
        {
            { "Línea Horizontal", FormatoGanador.LineaHorizontal },
            { "Línea Vertical",   FormatoGanador.LineaVertical   },
            { "Diagonal",         FormatoGanador.Diagonal        },
            { "Cruz",             FormatoGanador.Cruz            },
            { "Cruzita",          FormatoGanador.Cruzita         },
            { "Tabla Llena",      FormatoGanador.TablaLlena      },
        };
        foreach (var (texto, valor) in formatos)
            _cmbFormato.Items.Add(new FormatoItem(texto, valor));
        _cmbFormato.SelectedIndex = 0;
    }

    private void BindearEventos()
    {
        _btnAgregar.Click += OnAgregarJugador;
        _btnEliminar.Click += OnEliminarJugador;
        _btnIniciar.Click += OnIniciarPartida;
        _txtNombreJugador.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) OnAgregarJugador(null!, null!);
        };
    }

    private void OnAgregarJugador(object sender, EventArgs e)
    {
        var nombre = _txtNombreJugador.Text.Trim();
        if (string.IsNullOrEmpty(nombre)) return;
        if (_nombresJugadores.Contains(nombre, StringComparer.OrdinalIgnoreCase))
        {
            MessageBox.Show("Ya existe un jugador con ese nombre.", "Duplicado",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _nombresJugadores.Add(nombre);
        _lstJugadores.Items.Add(nombre);
        _cmbGriton.Items.Add(nombre);
        if (_cmbGriton.SelectedIndex == -1) _cmbGriton.SelectedIndex = 0;
        _txtNombreJugador.Clear();
        _txtNombreJugador.Focus();
    }

    private void OnEliminarJugador(object sender, EventArgs e)
    {
        if (_lstJugadores.SelectedIndex < 0) return;
        var nombre = _lstJugadores.SelectedItem!.ToString()!;
        _nombresJugadores.Remove(nombre);
        _lstJugadores.Items.Remove(nombre);
        _cmbGriton.Items.Remove(nombre);
        if (_cmbGriton.SelectedIndex == -1 && _cmbGriton.Items.Count > 0)
            _cmbGriton.SelectedIndex = 0;
    }

    private void OnIniciarPartida(object sender, EventArgs e)
    {
        if (_nombresJugadores.Count == 0)
        {
            MessageBox.Show("Agrega al menos un jugador.", "Sin jugadores",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cmbGriton.SelectedIndex < 0)
        {
            MessageBox.Show("Selecciona quién será el Gritón.", "Sin Gritón",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var servicio = new JuegoService();
        foreach (var nombre in _nombresJugadores)
            servicio.AgregarJugador(nombre);
        var nombreGriton = _cmbGriton.SelectedItem!.ToString()!;
        var griton = servicio.Jugadores.First(j => j.Nombre == nombreGriton);
        servicio.AsignarGriton(griton);
        var formatoItem = (FormatoItem)_cmbFormato.SelectedItem!;
        servicio.ConfigurarFormato(formatoItem.Valor);
        var formJuego = new FormJuego(servicio);
        formJuego.Show();
        Hide();
        formJuego.FormClosed += (_, _) =>
        {
            Show();
            _nombresJugadores.Clear();
            _lstJugadores.Items.Clear();
            _cmbGriton.Items.Clear();
        };
    }

    private record FormatoItem(string Etiqueta, FormatoGanador Valor)
    {
        public override string ToString() => Etiqueta;
    }
}