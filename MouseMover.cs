using System.Drawing;
using System.Runtime.InteropServices;

namespace MouseIdle;

/// <summary>
/// Mueve el cursor del mouse. Ofrece dos modos:
/// - Nudge(): movimiento mínimo (1 píxel)
/// - DrawText(): traza el texto en pantalla como si escribiera con un lápiz
/// </summary>
internal static class MouseMover
{
    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    /// <summary>
    /// Desplaza el cursor 1 píxel a la derecha y lo regresa inmediatamente.
    /// El movimiento es imperceptible para el usuario pero suficiente para
    /// notificar actividad al sistema operativo y evitar el bloqueo de pantalla.
    /// </summary>
    public static void Nudge()
    {
        if (!GetCursorPos(out POINT original))
            return;

        SetCursorPos(original.X + 1, original.Y);
        Thread.Sleep(50);
        SetCursorPos(original.X, original.Y);
    }

    /// <summary>
    /// Traza un texto en pantalla moviendo el cursor como si escribiera con un lápiz.
    /// Renderiza el texto, extrae los píxeles ocupados y recorre esos puntos suavemente.
    /// </summary>
    /// <param name="text">Texto a dibujar (ej: "EZE GEI")</param>
    /// <param name="startX">Posición X inicial (píxeles desde la izquierda)</param>
    /// <param name="startY">Posición Y inicial (píxeles desde arriba)</param>
    /// <param name="fontSize">Tamaño de fuente en puntos (default 72)</param>
    /// <param name="delayMs">Milisegundos entre movimientos de cursor (default 2 para fluidez)</param>
    public static void DrawText(string text, int startX, int startY, int fontSize = 72, int delayMs = 2)
    {
        var pathPoints = ExtractTextPath(text, fontSize);

        if (pathPoints.Count == 0)
            return;

        // Escalar y desplazar los puntos a la posición inicial deseada
        var adjustedPoints = new List<Point>();
        int minX = pathPoints.Min(p => p.X);
        int minY = pathPoints.Min(p => p.Y);

        foreach (var point in pathPoints)
        {
            adjustedPoints.Add(new Point(
                startX + (point.X - minX),
                startY + (point.Y - minY)
            ));
        }

        // Recorrer suavemente los puntos
        FollowPath(adjustedPoints, delayMs);
    }

    /// <summary>
    /// Extrae los puntos que forman el texto usando GraphicsPath.
    /// Esto produce letras precisas, no solo píxeles dispersos.
    /// </summary>
    private static List<Point> ExtractTextPath(string text, int fontSize)
    {
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        using var font = new Font("Arial", fontSize, FontStyle.Bold);

        // Agregar el texto como ruta de gráficos (obtiene los contornos exactos)
        path.AddString(text, font.FontFamily, (int)FontStyle.Bold, fontSize,
            new PointF(10, 10), StringFormat.GenericDefault);

        // Aplanar la ruta: convierte las curvas Bézier a líneas rectas
        // Tolerancia 0.5: qué tan cerca deben estar los puntos interpolados de la curva original
        path.Flatten(new System.Drawing.Drawing2D.Matrix(), 0.5f);

        var pathPoints = path.PathPoints;

        // Interpolar puntos entre los nodos para que el trazo sea suave y denso
        var interpolated = new List<Point>();

        for (int i = 0; i < pathPoints.Length; i++)
        {
            var current = new Point((int)pathPoints[i].X, (int)pathPoints[i].Y);
            interpolated.Add(current);

            // Interpolar hacia el siguiente punto
            if (i < pathPoints.Length - 1)
            {
                var next = new Point((int)pathPoints[i + 1].X, (int)pathPoints[i + 1].Y);

                // Calcular distancia euclidiana
                int dx = next.X - current.X;
                int dy = next.Y - current.Y;
                int distance = (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy));

                // Generar puntos intermedios para línea suave
                if (distance > 1)
                {
                    for (int s = 1; s < distance; s++)
                    {
                        float t = (float)s / distance;
                        int ix = (int)(current.X + dx * t);
                        int iy = (int)(current.Y + dy * t);
                        interpolated.Add(new Point(ix, iy));
                    }
                }
            }
        }

        return interpolated;
    }

    /// <summary>
    /// Recorre una lista de puntos moviendo suavemente el cursor.
    /// Interpola entre puntos para un movimiento fluido.
    /// </summary>
    private static void FollowPath(List<Point> points, int delayMs = 2)
    {
        if (points.Count == 0)
            return;

        foreach (var point in points)
        {
            SetCursorPos(point.X, point.Y);
            Thread.Sleep(delayMs);
        }
    }
}
