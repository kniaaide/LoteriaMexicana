using LoteriaMexicana.Domain;
using LoteriaMexicana.Domain.Enums;
using LoteriaMexicana.Services;

namespace LoteriaMexicana.Forms;

public class FormJuego : Form
{
    private readonly IJuegoService _juego;
    private readonly TtsService _tts;
    private readonly ImagenService _imagenes;

    private readonly PictureBox _picCartaActual = new();
    private readonly Label _lblCartaActual = new();
    private readonly Label _lblFrase = new();
    private readonly Button _btnCantarCarta = new();
    private readonly Label _lblCartasRestantes = new();
    private readonly FlowLayoutPanel _flpHistorial = new();
    private readonly CheckBox _chkTts = new();
    private readonly TabControl _tabJugadores = new();
    private readonly Button _btnLoteria = new();
    private readonly Label _lblMensaje = new();

    private const int TamCeldaTabla = 80;
    private const int TamHistorialCarta = 48;

    // Paleta cartel feria
    private static readonly Color Fondo = Color.FromArgb(245, 235, 215);
    private static readonly Color FondoOscuro = Color.FromArgb(38, 28, 18);
    private static readonly Color FondoPanel = Color.FromArgb(255, 248, 232);
    private static readonly Color FondoCelda = Color.FromArgb(240, 228, 196);
    private static readonly Color Rojo = Color.FromArgb(192, 40, 27);
    private static readonly Color Dorado = Color.FromArgb(201, 152, 40);
    private static readonly Color Verde = Color.FromArgb(44, 120, 52);
    private static readonly Color Cafe = Color.FromArgb(110, 65, 30);
    private static readonly Color Naranja = Color.FromArgb(210, 105, 30);
    private static readonly Color TextoOscuro = Color.FromArgb(30, 20, 10);
    private static readonly Color TextoClaro = Color.FromArgb(245, 235, 215);
    private static readonly Color TextoCafe = Color.FromArgb(120, 80, 40);

    public FormJuego(IJuegoService juego)
    {
        _juego = juego;
        _tts = new TtsService();
        _imagenes = new ImagenService(RutaCartas());
        ConfigurarVentana();
        ConstruirUI();
        BindearEventos();
        IniciarPartida();
    }

    private void ConfigurarVentana()
    {
        Text = "Lotería Mexicana";
        WindowState = FormWindowState.Maximized;
        BackColor = Fondo;
        Font = new Font("Georgia", 9f);
    }

    private static string RutaCartas()
    {
        var base_ = AppDomain.CurrentDomain.BaseDirectory;
        return Path.Combine(base_, "Resources", "Cartas");
    }

    private void ConstruirUI()
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0),
            BackColor = Color.Transparent
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tabla.Controls.Add(ConstruirPanelBaraja(), 0, 0);
        tabla.Controls.Add(ConstruirPanelJugadores(), 1, 0);
        Controls.Add(tabla);
    }

    private Panel ConstruirPanelBaraja()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = FondoOscuro, Padding = new Padding(0) };

        // Título panel lateral
        var lblBaraja = new Label
        {
            Text = "LA BARAJA",
            Font = new Font("Georgia", 13f, FontStyle.Bold),
            ForeColor = Dorado,
            AutoSize = false,
            Size = new Size(290, 40),
            Location = new Point(0, 12),
            TextAlign = ContentAlignment.MiddleCenter
        };
        panel.Controls.Add(lblBaraja);

        // Línea dorada
        panel.Controls.Add(Franja(16, 54, 258, 2, Dorado));

        // Carta grande centrada
        var marco = new Panel
        {
            Location = new Point(20, 64),
            Size = new Size(250, 170),
            BackColor = Dorado
        };
        _picCartaActual.Location = new Point(3, 3);
        _picCartaActual.Size = new Size(244, 164);
        _picCartaActual.SizeMode = PictureBoxSizeMode.Zoom;
        _picCartaActual.BackColor = Color.FromArgb(50, 38, 20);
        marco.Controls.Add(_picCartaActual);
        panel.Controls.Add(marco);

        // Nombre carta
        _lblCartaActual.Text = "— Ninguna —";
        _lblCartaActual.Font = new Font("Georgia", 10f, FontStyle.Bold);
        _lblCartaActual.ForeColor = TextoClaro;
        _lblCartaActual.Location = new Point(16, 242);
        _lblCartaActual.Size = new Size(258, 22);
        _lblCartaActual.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(_lblCartaActual);

        // Frase
        _lblFrase.Text = string.Empty;
        _lblFrase.Font = new Font("Georgia", 8.5f, FontStyle.Italic);
        _lblFrase.ForeColor = Color.FromArgb(180, 155, 110);
        _lblFrase.Location = new Point(16, 266);
        _lblFrase.Size = new Size(258, 34);
        _lblFrase.TextAlign = ContentAlignment.TopCenter;
        panel.Controls.Add(_lblFrase);

        // Botón cantar — ocupa el ancho completo
        _btnCantarCarta.Text = "▶  CANTAR CARTA";
        _btnCantarCarta.Location = new Point(16, 308);
        _btnCantarCarta.Size = new Size(258, 44);
        _btnCantarCarta.Font = new Font("Georgia", 11f, FontStyle.Bold);
        _btnCantarCarta.BackColor = Rojo;
        _btnCantarCarta.ForeColor = TextoClaro;
        _btnCantarCarta.FlatStyle = FlatStyle.Flat;
        _btnCantarCarta.FlatAppearance.BorderSize = 0;
        _btnCantarCarta.Enabled = false;
        _btnCantarCarta.Cursor = Cursors.Hand;
        panel.Controls.Add(_btnCantarCarta);

        // Cartas restantes
        _lblCartasRestantes.Text = "Cartas restantes: 54";
        _lblCartasRestantes.Font = new Font("Courier New", 8.5f);
        _lblCartasRestantes.ForeColor = Color.FromArgb(150, 130, 90);
        _lblCartasRestantes.AutoSize = true;
        _lblCartasRestantes.Location = new Point(16, 360);
        panel.Controls.Add(_lblCartasRestantes);

        // Voz activa
        _chkTts.Text = "🔊 Voz activa";
        _chkTts.Checked = true;
        _chkTts.AutoSize = true;
        _chkTts.Font = new Font("Georgia", 9f);
        _chkTts.ForeColor = Color.FromArgb(150, 130, 90);
        _chkTts.Location = new Point(16, 382);
        panel.Controls.Add(_chkTts);

        panel.Controls.Add(Franja(16, 408, 258, 1, Color.FromArgb(70, 55, 30)));

        var lblH = new Label
        {
            Text = "HISTORIAL",
            Font = new Font("Georgia", 8f, FontStyle.Bold),
            ForeColor = Dorado,
            AutoSize = true,
            Location = new Point(16, 416)
        };
        panel.Controls.Add(lblH);

        _flpHistorial.Location = new Point(16, 436);
        _flpHistorial.Size = new Size(258, 200);
        _flpHistorial.AutoScroll = true;
        _flpHistorial.BackColor = Color.FromArgb(30, 22, 12);
        _flpHistorial.BorderStyle = BorderStyle.None;
        _flpHistorial.WrapContents = true;
        panel.Controls.Add(_flpHistorial);

        return panel;
    }

    private Panel ConstruirPanelJugadores()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Fondo, Padding = new Padding(8) };

        // Barra superior con mensaje y botón lotería lado a lado
        var barraTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = FondoOscuro
        };

        _lblMensaje.Location = new Point(8, 0);
        _lblMensaje.Size = new Size(500, 54);
        _lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
        _lblMensaje.Font = new Font("Georgia", 9f, FontStyle.Italic);
        _lblMensaje.ForeColor = Color.FromArgb(180, 155, 110);
        barraTop.Controls.Add(_lblMensaje);

        _btnLoteria.Text = "¡ L O T E R Í A !";
        _btnLoteria.Dock = DockStyle.Right;
        _btnLoteria.Width = 200;
        _btnLoteria.Font = new Font("Georgia", 13f, FontStyle.Bold);
        _btnLoteria.BackColor = Verde;
        _btnLoteria.ForeColor = TextoClaro;
        _btnLoteria.FlatStyle = FlatStyle.Flat;
        _btnLoteria.FlatAppearance.BorderSize = 0;
        _btnLoteria.Enabled = false;
        _btnLoteria.Cursor = Cursors.Hand;
        barraTop.Controls.Add(_btnLoteria);

        panel.Controls.Add(barraTop);

        // Línea roja bajo barra
        var linea = new Label { BackColor = Rojo, Dock = DockStyle.Top, Height = 3, Text = "" };
        panel.Controls.Add(linea);

        _tabJugadores.Dock = DockStyle.Fill;
        _tabJugadores.Font = new Font("Georgia", 10f, FontStyle.Bold);
        _tabJugadores.BackColor = FondoPanel;
        panel.Controls.Add(_tabJugadores);

        // Orden de controles con Dock
        panel.Controls.SetChildIndex(_tabJugadores, 0);
        panel.Controls.SetChildIndex(linea, 1);
        panel.Controls.SetChildIndex(barraTop, 2);

        return panel;
    }

    private void IniciarPartida()
    {
        _juego.GenerarTodasLasTablas();
        _juego.IniciarPartida();
        ConstruirTabsJugadores();
        _btnCantarCarta.Enabled = _juego.JuegoActivo;
        _btnLoteria.Enabled = false;
        ActualizarCartasRestantes();
    }

    private void ConstruirTabsJugadores()
    {
        _tabJugadores.TabPages.Clear();
        foreach (var jugador in _juego.Jugadores)
        {
            var tab = new TabPage(jugador.EsGriton ? $"🎤 {jugador.Nombre}" : jugador.Nombre);
            tab.Tag = jugador;
            tab.BackColor = FondoPanel;
            tab.AutoScroll = true;
            tab.Controls.Add(ConstruirVistaTabla(jugador));
            _tabJugadores.TabPages.Add(tab);
        }
    }

    private Panel ConstruirVistaTabla(Jugador jugador)
    {
        var contenedor = new Panel { Dock = DockStyle.Fill };

        var lblInfo = new Label
        {
            Text = $"{jugador.Nombre}" +
                        (jugador.EsGriton ? "  🎤" : "") +
                        $"   ·   {jugador.Victorias} vic.   ·   {DescripcionFormato(_juego.Formato)}",
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Courier New", 9f),
            Padding = new Padding(8, 0, 0, 0),
            ForeColor = TextoCafe,
            BackColor = Color.FromArgb(235, 218, 185)
        };
        contenedor.Controls.Add(lblInfo);

        var grilla = new TableLayoutPanel
        {
            Location = new Point(10, 36),
            ColumnCount = Tabla.Columnas,
            RowCount = Tabla.Filas,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            AutoSize = true
        };
        for (int c = 0; c < Tabla.Columnas; c++)
            grilla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, TamCeldaTabla + 4));
        for (int f = 0; f < Tabla.Filas; f++)
            grilla.RowStyles.Add(new RowStyle(SizeType.Absolute, TamCeldaTabla + 4));

        for (int f = 0; f < Tabla.Filas; f++)
            for (int c = 0; c < Tabla.Columnas; c++)
            {
                var carta = jugador.Tabla.Casillas[f, c];
                grilla.Controls.Add(CrearCeldaCarta(jugador, carta), c, f);
            }

        contenedor.Controls.Add(grilla);
        return contenedor;
    }

    private PictureBox CrearCeldaCarta(Jugador jugador, Carta carta)
    {
        var pic = new PictureBox
        {
            Size = new Size(TamCeldaTabla, TamCeldaTabla),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand,
            Tag = carta,
            BackColor = FondoCelda,
            Margin = new Padding(2)
        };
        var imagen = _imagenes.ObtenerImagenCarta(carta.Numero);
        if (imagen != null) pic.Image = imagen;
        var tt = new ToolTip();
        tt.SetToolTip(pic, $"{carta.Numero} – {carta.Nombre}\n\"{carta.Frase}\"");
        pic.Click += (_, _) => OnToggleMarcarCarta(jugador, carta, pic);
        return pic;
    }

    private void BindearEventos()
    {
        _btnCantarCarta.Click += OnCantarCarta;
        _btnLoteria.Click += OnReclamarLoteria;
        _chkTts.CheckedChanged += (_, _) => _tts.Habilitado = _chkTts.Checked;
        FormClosed += (_, _) => { _tts.Dispose(); _imagenes.Dispose(); };
    }

    private void OnCantarCarta(object sender, EventArgs e)
    {
        var carta = _juego.CantarCarta();
        if (carta == null)
        {
            MostrarMensaje("La baraja se agotó sin ganador.", Naranja);
            _btnCantarCarta.Enabled = false;
            return;
        }
        MostrarCartaActual(carta);
        AgregarAlHistorial(carta);
        ActualizarCartasRestantes();
        ActualizarMarcasEnTablas();
        _tts.CantarCarta(carta.Frase, carta.Nombre);
        _btnLoteria.Enabled = true;
    }

    private void OnToggleMarcarCarta(Jugador jugador, Carta carta, PictureBox pic)
    {
        if (!_juego.JuegoActivo) return;
        if (jugador.CartasMarcadas.Contains(carta.Numero))
        {
            _juego.DesmarcarCarta(jugador, carta.Numero);
            QuitarOverlay(pic);
        }
        else
        {
            _juego.MarcarCarta(jugador, carta.Numero);
            AplicarOverlayMarcado(pic);
        }
    }

    private void OnReclamarLoteria(object sender, EventArgs e)
    {
        if (_tabJugadores.SelectedTab?.Tag is not Jugador jugadorActivo) return;
        var resultado = _juego.ValidarVictoria(jugadorActivo);
        if (resultado.HayTrampa)
        {
            MostrarMensaje($"¡Trampa! {jugadorActivo.Nombre} marcó cartas no cantadas.", Rojo);
            ResaltarTrampas(jugadorActivo, resultado.CartasTramposas);
            return;
        }
        if (resultado.EsVictoria)
        {
            _juego.TerminarPartida(jugadorActivo);
            _btnCantarCarta.Enabled = false;
            _btnLoteria.Enabled = false;
            var formGanador = new FormGanador(jugadorActivo, _juego.Jugadores);
            formGanador.ShowDialog(this);
            if (formGanador.JugarOtraVez) ReiniciarPartida();
            else Close();
        }
        else
        {
            MostrarMensaje($"Falsa alarma — {jugadorActivo.Nombre} aún no cumple el patrón.", Dorado);
        }
    }

    private void MostrarCartaActual(Carta carta)
    {
        _lblCartaActual.Text = $"{carta.Numero} – {carta.Nombre}";
        _lblFrase.Text = carta.Frase;
        _picCartaActual.Image = _imagenes.ObtenerImagenCarta(carta.Numero);
    }

    private void AgregarAlHistorial(Carta carta)
    {
        var pic = new PictureBox
        {
            Size = new Size(TamHistorialCarta, TamHistorialCarta),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(50, 38, 20),
            Margin = new Padding(2)
        };
        var img = _imagenes.ObtenerImagenCarta(carta.Numero);
        if (img != null) pic.Image = img;
        var tt = new ToolTip();
        tt.SetToolTip(pic, $"{carta.Numero} – {carta.Nombre}");
        _flpHistorial.Controls.Add(pic);
        _flpHistorial.ScrollControlIntoView(pic);
    }

    private void ActualizarCartasRestantes()
        => _lblCartasRestantes.Text = $"Cartas restantes: {_juego.CartasRestantes}";

    private void ActualizarMarcasEnTablas()
    {
        var cantadas = _juego.CartasCantadas.Select(c => c.Numero).ToHashSet();
        foreach (TabPage tab in _tabJugadores.TabPages)
        {
            if (tab.Tag is not Jugador) continue;
            foreach (Control ctrl in ObtenerCeldasDeTab(tab))
                if (ctrl is PictureBox pic && pic.Tag is Carta carta)
                    pic.BackColor = cantadas.Contains(carta.Numero)
                        ? Color.FromArgb(200, 230, 195)
                        : FondoCelda;
        }
    }

    private static void AplicarOverlayMarcado(PictureBox pic)
    {
        pic.BackColor = Color.FromArgb(190, 140, 60);
        pic.Paint -= DibujarFichaEncima;
        pic.Paint += DibujarFichaEncima;
        pic.Invalidate();
    }

    private static void QuitarOverlay(PictureBox pic)
    {
        pic.BackColor = Color.FromArgb(240, 228, 196);
        pic.Paint -= DibujarFichaEncima;
        pic.Invalidate();
    }

    private static void DibujarFichaEncima(object? sender, PaintEventArgs e)
    {
        if (sender is not PictureBox pic) return;
        var centro = new Point(pic.Width / 2, pic.Height / 2);
        var radio = Math.Min(pic.Width, pic.Height) / 3;
        using var brush = new SolidBrush(Color.FromArgb(180, 192, 40, 27));
        using var pen = new Pen(Color.FromArgb(220, 220, 80, 20), 2);
        var rect = new Rectangle(centro.X - radio, centro.Y - radio, radio * 2, radio * 2);
        e.Graphics.FillEllipse(brush, rect);
        e.Graphics.DrawEllipse(pen, rect);
    }

    private void ResaltarTrampas(Jugador jugador, IReadOnlyList<int> cartasTramposas)
    {
        var tab = _tabJugadores.TabPages.OfType<TabPage>()
            .FirstOrDefault(t => t.Tag is Jugador j && j == jugador);
        if (tab == null) return;
        foreach (Control ctrl in ObtenerCeldasDeTab(tab))
            if (ctrl is PictureBox pic && pic.Tag is Carta carta && cartasTramposas.Contains(carta.Numero))
            {
                pic.BackColor = Color.FromArgb(230, 150, 140);
                pic.Invalidate();
            }
    }

    private static IEnumerable<Control> ObtenerCeldasDeTab(TabPage tab)
    {
        foreach (Control child in tab.Controls)
        {
            if (child is TableLayoutPanel g)
                foreach (Control c in g.Controls) yield return c;
            else
                foreach (Control sub in child.Controls)
                    if (sub is TableLayoutPanel g2)
                        foreach (Control c in g2.Controls) yield return c;
        }
    }

    private void MostrarMensaje(string texto, Color color)
    {
        _lblMensaje.Text = texto;
        _lblMensaje.ForeColor = color;
    }

    private void ReiniciarPartida()
    {
        _flpHistorial.Controls.Clear();
        _lblCartaActual.Text = "— Ninguna —";
        _lblFrase.Text = string.Empty;
        _picCartaActual.Image = null;
        _lblMensaje.Text = string.Empty;
        _juego.GenerarTodasLasTablas();
        _juego.IniciarPartida();
        ConstruirTabsJugadores();
        _btnCantarCarta.Enabled = true;
        _btnLoteria.Enabled = false;
        ActualizarCartasRestantes();
    }

    private static string DescripcionFormato(FormatoGanador f) => f switch
    {
        FormatoGanador.LineaHorizontal => "Línea H",
        FormatoGanador.LineaVertical => "Línea V",
        FormatoGanador.Diagonal => "Diagonal",
        FormatoGanador.Cruz => "Cruz",
        FormatoGanador.Cruzita => "Cruzita",
        FormatoGanador.TablaLlena => "Llena",
        _ => "—"
    };

    private static Label Franja(int x, int y, int w, int h, Color c) =>
        new() { BackColor = c, Location = new Point(x, y), Size = new Size(w, h), Text = "" };
}