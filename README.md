# Mouse Idle

Una aplicación Windows Forms en C# (.NET 10) que **previene el bloqueo de pantalla** moviendo automáticamente el cursor del mouse a intervalos configurables.

## 🎯 Características

- ✅ **Detección inteligente de mouse**: Verifica si hay un mouse físico conectado usando API de Windows (`GetRawInputDeviceList`)
- ✅ **Movimiento mínimo e imperceptible**: Desplaza el cursor 1 píxel y lo devuelve a la posición original
- ✅ **Intervalo configurable**: Define en segundos con qué frecuencia se mueve el cursor (1-3600 segundos)
- ✅ **Interfaz responsiva**: El hilo de UI nunca se bloquea; puedes controlar manualmente el mouse en cualquier momento
- ✅ **Sistema de bandeja**: Minimiza a la bandeja del sistema y continúa funcionando en segundo plano
- ✅ **Control por teclado**: Usa Tab para navegar y controlar la aplicación sin necesidad del mouse
- ✅ **Indicador de estado**: Muestra si el mouse está conectado y si el programa está activo

## 📋 Requisitos

- **Windows 10/11** (o posterior)
- **.NET 10 Runtime** o **.NET 10 SDK** para compilar
- Un mouse físico conectado al sistema

## 🚀 Instalación

### Opción 1: Ejecutable precompilado (recomendado)

```bash
bin/Release/net10.0-windows/MouseIdle.exe
```

### Opción 2: Compilar desde código

```bash
git clone <repo-url>
cd mouse-idle
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

El ejecutable estará en `bin/Release/net10.0-windows/win-x64/publish/MouseIdle.exe`

## 💻 Cómo usar

1. **Inicia la aplicación**: Abre `MouseIdle.exe`
2. **Verifica la conexión del mouse**: La aplicación muestra "Conectado" (verde) o "No detectado" (rojo)
3. **Configura el intervalo**: Ingresa los segundos entre movimientos (ej: 60 = cada minuto)
4. **Inicia el movimiento**: Presiona el botón **Iniciar**
5. **Detén cuando necesites**: Presiona **Detener** o cierra la aplicación

### Características de la interfaz

| Control | Función |
|---------|---------|
| **Estado del mouse** | Indica si hay mouse físico conectado |
| **Intervalo (seg)** | Campo numérico para configurar segundos entre movimientos |
| **Iniciar** | Activa el movimiento automático del cursor |
| **Detener** | Desactiva el movimiento automático |
| **Estado** | Muestra si está activo o detenido |
| **Bandeja del sistema** | Minimiza a la bandeja; haz clic para restaurar |

## 📁 Estructura del proyecto

```
mouse-idle/
├── MouseIdle.csproj          # Configuración del proyecto (.NET 10, Windows Forms)
├── Program.cs                # Punto de entrada (STAThread)
├── MainForm.cs               # Interfaz principal (UI, timer, bandeja)
├── MouseDetector.cs          # Detección de mouse físico (P/Invoke)
├── MouseMover.cs             # Lógica de movimiento del cursor (SetCursorPos)
├── bin/                      # Binarios compilados
├── obj/                      # Archivos intermedios de compilación
├── .gitignore                # Configuración de Git
└── README.md                 # Este archivo
```

## 🔧 Tecnologías

- **Lenguaje**: C# 12
- **Framework**: .NET 10 (Windows)
- **UI**: Windows Forms
- **P/Invoke**: 
  - `user32.dll::GetRawInputDeviceList` (detección de mouse)
  - `user32.dll::SetCursorPos` (movimiento del cursor)
  - `user32.dll::GetCursorPos` (obtener posición actual)

## 🏗️ Arquitectura

### Threading
- El **timer** dispara la lógica en el hilo de UI
- El **movimiento del cursor** se ejecuta en un **thread de fondo** (`Task.Run()`)
- Esto evita que el UI se bloquee y permite control manual en cualquier momento

### Detección de mouse
- Usa `GetRawInputDeviceList` para listar todos los dispositivos HID (Human Interface Device)
- Filtra por tipo `RIM_TYPEMOUSE` (0) para identificar solo mice físicos
- Rechaza dispositivos virtuales o simulados

### Movimiento del cursor
- `Nudge()`: Desplaza el cursor 1 píxel a la derecha y lo devuelve
- Pausa de 50ms entre movimientos para que Windows registre el evento
- Movimiento imperceptible pero suficiente para evitar el bloqueo de pantalla

## 📝 Uso de la aplicación

### Caso 1: Evitar bloqueo en meetings
```
Intervalo: 30 segundos
Modo: Nudge (automático)
→ El cursor se mueve cada 30s sin interferir con el trabajo
```

### Caso 2: Pausa de trabajo larga
```
Intervalo: 60 segundos
Modo: Nudge (automático)
→ Evita que Windows bloquee la pantalla
```

### Control manual mientras está activo
- ✅ Puedes mover el mouse manualmente en cualquier momento
- ✅ No hay conflictos ni bloqueos
- ✅ La aplicación se mantiene responsiva

## 🛡️ Seguridad

- **Sin permisos administrativos**: Funciona como usuario estándar
- **Sin hooks de teclado/mouse**: No captura entrada del usuario
- **Sin inyección de código**: No modifica procesos ajenos
- **Código abierto**: Transparencia total

## ⚙️ Parámetros ajustables

En `MainForm.cs`, método `OnStartClick()`:
```csharp
_timer.Interval = (int)(_numInterval.Value * 1000);  // Intervalo en ms
```

En `MouseMover.cs`, método `Nudge()`:
```csharp
SetCursorPos(original.X + 1, original.Y);            // Distancia (píxeles)
Thread.Sleep(50);                                      // Duración del movimiento
```

## 🐛 Resolución de problemas

| Problema | Solución |
|----------|----------|
| "Mouse: No detectado" | Conecta un mouse USB o verifica drivers |
| La app se congela | Cierra y reabre; reporta el issue |
| El cursor no se mueve | Verifica que el mouse esté detectado (verde) |
| No puedo mover el mouse manualmente | El threading está funcionando correctamente; el cursor debe responder en 1-2 segundos |

## 📜 Licencia

Este proyecto es software libre. Úsalo libremente en entornos personales y profesionales.

## 👨‍💻 Desarrollo

- **Autor**: Proyecto educativo/personal
- **Versión**: 1.0
- **Fecha**: Mayo 2026
- **Estado**: Estable

## 🤝 Contribuciones

Si encuentras bugs o tienes sugerencias:
1. Documenta el problema en detalle
2. Incluye pasos para reproducir
3. Especifica tu versión de Windows y .NET

---

**Nota**: Este programa es una herramienta de productividad. Úsalo responsablemente en contextos autorizados (home office, estaciones de trabajo propias, etc.).
