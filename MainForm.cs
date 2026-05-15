namespace MouseIdle;

/// <summary>
/// Formulario principal de la aplicación.
/// Gestiona la interfaz, el timer de movimiento y el icono en la bandeja del sistema.
/// </summary>
public class MainForm : Form
{
    // ── Controles de UI ──────────────────────────────────────────────────────
    private readonly Label _lblMouseStatus;
    private readonly Label _lblIntervalCaption;
    private readonly NumericUpDown _numInterval;
    private readonly Button _btnStart;
    private readonly Button _btnStop;
    private readonly Label _lblRunningStatus;
    private readonly Panel _separator;
    private readonly Label _lblHint;

    // ── Infraestructura ──────────────────────────────────────────────────────
    private readonly System.Windows.Forms.Timer _timer;
    private readonly NotifyIcon _notifyIcon;
    private readonly Icon _appIcon;

    // Estado: si hay mouse físico detectado
    private bool _mouseConnected;

    public MainForm()
    {
        // Crear icono programáticamente (no requiere archivo externo)
        _appIcon = CreateAppIcon();

        // Inicializar controles antes de cualquier lógica
        _lblMouseStatus    = new Label();
        _lblIntervalCaption = new Label();
        _numInterval       = new NumericUpDown();
        _btnStart          = new Button();
        _btnStop           = new Button();
        _lblRunningStatus  = new Label();
        _separator         = new Panel();
        _lblHint           = new Label();

        _timer      = new System.Windows.Forms.Timer();
        _notifyIcon = new NotifyIcon();

        BuildForm();
        BuildTrayIcon();

        _timer.Tick += OnTimerTick;

        // Detectar mouse al iniciar
        CheckMouseConnection();
    }

    // ── Construcción de la UI ────────────────────────────────────────────────

    private void BuildForm()
    {
        // Propiedades del formulario
        Text            = "Mouse Idle";
        Icon            = _appIcon;
        Size            = new Size(370, 310);
        MinimumSize     = Size;
        MaximumSize     = Size;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = Color.FromArgb(245, 245, 245);

        // ── Fila 1: Estado del mouse ─────────────────────────────────────────
        var lblMouseCaption = new Label
        {
            Text      = "Estado del mouse:",
            Location  = new Point(20, 22),
            Size      = new Size(130, 24),
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font(Font.FontFamily, 9.5f)
        };

        _lblMouseStatus.Location  = new Point(158, 22);
        _lblMouseStatus.Size      = new Size(180, 24);
        _lblMouseStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblMouseStatus.Font      = new Font(Font.FontFamily, 9.5f, FontStyle.Bold);

        // ── Fila 2: Intervalo ────────────────────────────────────────────────
        _lblIntervalCaption.Text      = "Intervalo (segundos):";
        _lblIntervalCaption.Location  = new Point(20, 66);
        _lblIntervalCaption.Size      = new Size(150, 26);
        _lblIntervalCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblIntervalCaption.Font      = new Font(Font.FontFamily, 9.5f);

        _numInterval.Location     = new Point(180, 66);
        _numInterval.Size         = new Size(75, 26);
        _numInterval.Minimum      = 1;
        _numInterval.Maximum      = 3600;
        _numInterval.Value        = 60;
        _numInterval.DecimalPlaces = 0;
        _numInterval.Font         = new Font(Font.FontFamily, 9.5f);

        var lblSeconds = new Label
        {
            Text      = "seg",
            Location  = new Point(262, 66),
            Size      = new Size(30, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font(Font.FontFamily, 9f),
            ForeColor = Color.Gray
        };

        // ── Fila 3: Botones ──────────────────────────────────────────────────
        StyleButton(_btnStart, "Iniciar",  new Point(20, 112),  Color.FromArgb(56, 142, 60));
        StyleButton(_btnStop,  "Detener", new Point(190, 112), Color.FromArgb(198, 40, 40));
        _btnStop.Enabled = false;

        _btnStart.Click += OnStartClick;
        _btnStop.Click  += OnStopClick;

        // ── Fila 4: Estado de ejecución ──────────────────────────────────────
        _lblRunningStatus.Text      = "Estado: Detenido";
        _lblRunningStatus.Location  = new Point(20, 164);
        _lblRunningStatus.Size      = new Size(320, 24);
        _lblRunningStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblRunningStatus.Font      = new Font(Font.FontFamily, 9.5f, FontStyle.Italic);
        _lblRunningStatus.ForeColor = Color.Gray;

        // ── Separador visual ─────────────────────────────────────────────────
        _separator.Location  = new Point(20, 200);
        _separator.Size      = new Size(320, 1);
        _separator.BackColor = Color.LightGray;

        // ── Pista inferior ───────────────────────────────────────────────────
        _lblHint.Text      = "Minimizar cierra a la bandeja del sistema.";
        _lblHint.Location  = new Point(20, 212);
        _lblHint.Size      = new Size(320, 20);
        _lblHint.TextAlign = ContentAlignment.MiddleLeft;
        _lblHint.Font      = new Font(Font.FontFamily, 8f);
        _lblHint.ForeColor = Color.Gray;

        // Agregar todos los controles
        Controls.AddRange(new Control[]
        {
            lblMouseCaption, _lblMouseStatus,
            _lblIntervalCaption, _numInterval, lblSeconds,
            _btnStart, _btnStop,
            _lblRunningStatus,
            _separator, _lblHint
        });

        // Eventos del formulario
        FormClosing += OnFormClosing;
        Resize      += OnResize;
    }

    private static void StyleButton(Button btn, string text, Point location, Color color)
    {
        btn.Text      = text;
        btn.Location  = location;
        btn.Size      = new Size(150, 38);
        btn.BackColor = color;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font      = new Font(btn.Font.FontFamily, 9.5f, FontStyle.Bold);
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor    = Cursors.Hand;
    }

    private void BuildTrayIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Restaurar", null, (_, _) => RestoreFromTray());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Salir", null, (_, _) => Application.Exit());

        _notifyIcon.Text             = "Mouse Idle — Detenido";
        _notifyIcon.Icon             = _appIcon;
        _notifyIcon.ContextMenuStrip = menu;
        _notifyIcon.Visible          = true;

        _notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
    }

    // ── Detección de mouse ───────────────────────────────────────────────────

    private void CheckMouseConnection()
    {
        _mouseConnected = MouseDetector.IsMouseConnected();

        if (_mouseConnected)
        {
            _lblMouseStatus.Text      = "Conectado";
            _lblMouseStatus.ForeColor = Color.FromArgb(46, 125, 50);
            _btnStart.Enabled         = true;
        }
        else
        {
            _lblMouseStatus.Text      = "No detectado";
            _lblMouseStatus.ForeColor = Color.FromArgb(183, 28, 28);
            _btnStart.Enabled         = false;

            MessageBox.Show(
                "No se detectó ningún mouse físico conectado al sistema.\n" +
                "El movimiento automático permanecerá deshabilitado.",
                "Mouse Idle — Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // ── Handlers de botones ──────────────────────────────────────────────────

    private void OnStartClick(object? sender, EventArgs e)
    {
        if (!_mouseConnected)
            return;

        _timer.Interval = (int)(_numInterval.Value * 1000);
        _timer.Start();

        _btnStart.Enabled    = false;
        _btnStop.Enabled     = true;
        _numInterval.Enabled = false;

        string msg = $"Estado: Activo — moviendo cada {_numInterval.Value}s";
        _lblRunningStatus.Text      = msg;
        _lblRunningStatus.ForeColor = Color.FromArgb(46, 125, 50);

        _notifyIcon.Text = $"Mouse Idle — Activo ({_numInterval.Value}s)";
    }

    private void OnStopClick(object? sender, EventArgs e)
    {
        _timer.Stop();

        _btnStart.Enabled    = _mouseConnected;
        _btnStop.Enabled     = false;
        _numInterval.Enabled = true;

        _lblRunningStatus.Text      = "Estado: Detenido";
        _lblRunningStatus.ForeColor = Color.Gray;

        _notifyIcon.Text = "Mouse Idle — Detenido";
    }

    // ── Timer ────────────────────────────────────────────────────────────────

    private void OnTimerTick(object? sender, EventArgs e)
    {
        // Ejecutar Nudge en thread de fondo para NO BLOQUEAR el UI thread
        Task.Run(() =>
        {
            try
            {
                MouseMover.Nudge();
            }
            catch
            {
                // Ignorar excepciones silenciosamente
            }
        });
    }

    // ── Bandeja del sistema ──────────────────────────────────────────────────

    private void OnResize(object? sender, EventArgs e)
    {
        if (WindowState != FormWindowState.Minimized)
            return;

        Hide();

        // Globo informativo sólo la primera vez que se minimiza
        _notifyIcon.ShowBalloonTip(
            2500,
            "Mouse Idle",
            "Sigue ejecutándose en segundo plano.",
            ToolTipIcon.Info);
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    // ── Cierre y limpieza ────────────────────────────────────────────────────

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();

        _appIcon.Dispose();
    }

    // ── Icono generado en tiempo de ejecución ────────────────────────────────

    /// <summary>
    /// Crea un icono 16x16 con un círculo azul que representa un cursor de mouse.
    /// Esto evita la dependencia de un archivo .ico externo.
    /// </summary>
    private static Icon CreateAppIcon()
    {
        using var bmp = new Bitmap(16, 16);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);

            // Fondo circular azul oscuro
            using var fill = new SolidBrush(Color.FromArgb(30, 136, 229));
            g.FillEllipse(fill, 1, 1, 13, 13);

            // Borde blanco suave
            using var border = new Pen(Color.White, 1f);
            g.DrawEllipse(border, 1, 1, 13, 13);

            // Punto central blanco para simular un cursor
            using var center = new SolidBrush(Color.White);
            g.FillEllipse(center, 5, 5, 5, 5);
        }

        return Icon.FromHandle(bmp.GetHicon());
    }
}
