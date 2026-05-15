using System.Runtime.InteropServices;

namespace MouseIdle;

/// <summary>
/// Detecta si hay un mouse físico conectado al sistema usando la API GetRawInputDeviceList
/// de user32.dll. Esta API lista todos los dispositivos de entrada sin procesar (HID),
/// lo que permite distinguir mice físicos de dispositivos virtuales.
/// </summary>
internal static class MouseDetector
{
    // Tipo de dispositivo: mouse físico (no teclado ni HID genérico)
    private const uint RIM_TYPEMOUSE = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct RAWINPUTDEVICELIST
    {
        public IntPtr hDevice;
        public uint dwType;
    }

    /// <summary>
    /// Enumera todos los dispositivos de entrada sin procesar registrados en el sistema.
    /// Primer llamado con pRawInputDeviceList=null devuelve el conteo; el segundo llena el array.
    /// Retorna uint.MaxValue (0xFFFFFFFF) en caso de error.
    /// </summary>
    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetRawInputDeviceList(
        [Out] RAWINPUTDEVICELIST[]? pRawInputDeviceList,
        ref uint puiNumDevices,
        uint cbSize);

    /// <summary>
    /// Devuelve true si al menos un dispositivo de tipo mouse está conectado al sistema.
    /// </summary>
    public static bool IsMouseConnected()
    {
        uint deviceCount = 0;
        uint cbSize = (uint)Marshal.SizeOf<RAWINPUTDEVICELIST>();

        // Primera llamada: obtener la cantidad de dispositivos
        uint result = GetRawInputDeviceList(null, ref deviceCount, cbSize);
        if (result == uint.MaxValue || deviceCount == 0)
            return false;

        // Segunda llamada: llenar el array con los dispositivos
        var devices = new RAWINPUTDEVICELIST[deviceCount];
        result = GetRawInputDeviceList(devices, ref deviceCount, cbSize);
        if (result == uint.MaxValue)
            return false;

        // Filtrar: ¿hay algún dispositivo de tipo mouse?
        return devices.Any(d => d.dwType == RIM_TYPEMOUSE);
    }
}
