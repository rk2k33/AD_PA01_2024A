# Aplicaciones Distribuidas - Práctica 07

# 🚗 Sistema Cliente-Servidor "Hoy no Circula" - Proyecto Académico

<p align="center">
  <a href="https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472">
    <img src="https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white" alt=".NET Framework 4.7.2">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/csharp/">
    <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/desktop/winforms/">
    <img src="https://img.shields.io/badge/Windows_Forms-0078D6?logo=windows&logoColor=white" alt="Windows Forms">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/fundamentals/networking/sockets/sockets-overview">
    <img src="https://img.shields.io/badge/TCP_Sockets-Paso_de_Mensajes-0A66C2" alt="TCP Sockets">
  </a>
  <a href="https://visualstudio.microsoft.com/es/">
    <img src="https://img.shields.io/badge/Visual_Studio-2022-5C2D91?logo=visualstudio&logoColor=white" alt="Visual Studio 2022">
  </a>
  <a href="https://github.com/">
    <img src="https://img.shields.io/badge/GitHub-Control_de_Versiones-181717?logo=github&logoColor=white" alt="GitHub">
  </a>
</p>

---

## 👥 Colaboradores

<div align="center">
  <table>
    <tr>
      <td align="center">
        <a href="https://github.com/quintanaeliseocnm-crypto">
          <img src="https://github.com/quintanaeliseocnm-crypto.png" width="80" alt="Eliseo Quintana"/><br/>
          <sub><b>Eliseo Quintana</b></sub>
        </a>
      </td>
    </tr>
  </table>
</div>

---

## 📘 Descripción

Este repositorio contiene la resolución y refactorización de la **Prueba Acumulativa 01** como parte de la **Práctica 07 (Gestión de Versiones e Integración Continua con GitHub)** de la asignatura **Aplicaciones Distribuidas** en la Escuela Politécnica Nacional.

El sistema distribuido implementa una arquitectura **Cliente-Servidor** empleando el paradigma de **paso de mensajes sobre sockets TCP**, desacoplando por completo la capa de protocolo mediante la biblioteca de clases **`Protocolo`** para que ni el cliente ni el servidor dependan directamente de las estructuras internas `Pedido` y `Respuesta`.

---

## 🎯 Objetivo del Sistema

Implementar y gestionar con control de versiones una aplicación distribuida que permita:

- 🔐 Autenticar el ingreso de usuarios desde el cliente hacia el servidor mediante el comando `INGRESO`.
- 🚘 Validar el formato reglamentario de placas vehiculares (`AAA0000`) y determinar el día de restricción del sistema **Hoy no Circula** mediante indicadores binarios (`CALCULO`).
- 🔢 Contabilizar de manera concurrente y segura el número de consultas válidas realizadas por cada cliente conectado (`CONTADOR`).
- 🧩 Centralizar las operaciones `HazOperacion` y `ResolverPedido` dentro de la clase `Protocolo`, eliminando el acoplamiento directo de `Cliente` y `Servidor` con `Pedido` y `Respuesta`.
- 🛡️ Manejar de forma robusta desconexiones inesperadas, errores de red y liberación segura de recursos TCP.

---

## 🛠️ Tecnologías Utilizadas

- [.NET Framework 4.7.2](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472)
- Lenguaje **C#** aplicando convenciones de estilo, constantes simbólicas y documentación por secciones
- **System.Net.Sockets** (`TcpListener`, `TcpClient` y `NetworkStream`)
- **System.Threading** para atención multihilo concurrente en el servidor
- **Windows Forms** para la interfaz gráfica de usuario del cliente
- **Visual Studio 2022**
- **Git y GitHub** para gestión de versiones, bifurcación (*fork*) y *pull requests*

---

## Estructura del Proyecto

```text
📦 PruebaAcumulativa01_2024A
├── Cliente → Aplicación de escritorio Windows Forms (.NET Framework 4.7.2)
│   ├── Form1.cs → Lógica de eventos de la ventana FrmValidador usando Protocolo
│   ├── Form1.Designer.cs → Definición de controles de interfaz de usuario
│   └── Program.cs → Punto de entrada de la aplicación cliente
│
├── Protocolo → Biblioteca de clases compartida (.NET Framework 4.7.2)
│   └── Protocolo.cs → Clases Pedido, Respuesta y clase principal Protocolo
│
├── Servidor → Aplicación de consola multihilo (.NET Framework 4.7.2)
│   └── Servidor.cs → Escucha TCP en puerto 5000 y atención de clientes concurrentes
│
└── PruebaAcumulativa01_2024A.sln → Archivo de solución de Visual Studio
```

> 🔹 **Servidor**: Gestiona las conexiones TCP entrantes en hilos independientes y delega el procesamiento de mensajes a `Protocolo.ResolverPedido`.  
> 🔹 **Cliente**: Presenta el formulario *Hoy no Circula* y se comunica con el servidor a través de `Protocolo.HazOperacion`.  
> 🔹 **Protocolo**: Encapsula internamente `Pedido` y `Respuesta`, la validación de placas y el registro sincronizado de consultas por cliente.

---

## 📡 Comandos del Protocolo

| Comando | Parámetros | Ejemplo de Envío | Respuesta Exitosa | Respuesta de Error |
| :--- | :--- | :--- | :--- | :--- |
| `INGRESO` | `<usuario> <clave>` | `INGRESO root admin20` | `OK ACCESO_CONCEDIDO` | `NOK ACCESO_NEGADO` |
| `CALCULO` | `<modelo> <marca> <placa>` | `CALCULO Aveo Chevrolet PBA1234` | `OK PBA1234 16` | `NOK Placa no válida` |
| `CONTADOR` | *(ninguno)* | `CONTADOR` | `OK 1` | `NOK No hay solicitudes previas` |

---

## 🚀 Cómo Ejecutar el Proyecto

Sigue estos pasos para compilar y ejecutar el sistema en tu entorno local:

1. **Clona el repositorio:**

   Abre una terminal o usa la ventana de inicio de Visual Studio 2022 para clonar el repositorio:

   ```bash
   git clone https://github.com/quintanaeliseocnm-crypto/AD_PA01_2024A.git
   ```

2. **Abre la solución en Visual Studio 2022:**

   Ingresa a la carpeta clonada y abre el archivo `PruebaAcumulativa01_2024A.sln`.

3. **Configura múltiples proyectos de inicio:**

   Para ejecutar el **Servidor** y el **Cliente** simultáneamente:
   - Haz clic derecho sobre la solución **`PruebaAcumulativa01_2024A`** en el *Explorador de soluciones* y elige **Configurar proyectos de inicio...** (*Set Startup Projects...*).
   - Marca la opción **Proyectos de inicio múltiples** (*Multiple startup projects*).
   - Cambia la acción de **Servidor** a *Iniciar* y la de **Cliente** a *Iniciar* (asegurándote de que **Servidor** aparezca primero).
   - Haz clic en **Aceptar**.

4. **Compila la solución:**

   Selecciona **Compilar > Recompilar solución** (`Ctrl + Shift + B`) y verifica que los proyectos `Protocolo`, `Servidor` y `Cliente` compilen sin errores.

5. **Ejecuta y prueba la aplicación:**

   Presiona **Iniciar** (`F5`):
   - Inicia sesión con el usuario `root` y contraseña `admin20` *(el servidor simula una aprobación aleatoria del 50 %, por lo que si rechaza el intento inicial basta con volver a pulsar **Iniciar**)*.
   - Ingresa el modelo, la marca y una placa válida (por ejemplo, `PBA1234`) y haz clic en **Consultar** para visualizar el día de restricción correspondiente.
   - Haz clic en **Número de consultas** para verificar cuántas solicitudes válidas registra tu sesión actual.

---

### 📅 Actividades y Mejoras Implementadas

| # | Actividad / Mejora | Estado |
| :--- | :--- | :--- |
| 1 | Creación de la clase `Protocolo` usando internamente `Pedido` y `Respuesta` | ✅ Terminado |
| 2 | Implementación de `HazOperacion` y `ResolverPedido` dentro de `Protocolo` | ✅ Terminado |
| 3 | Actualización de `Cliente` y `Servidor` para depender únicamente de `Protocolo` | ✅ Terminado |
| 4 | Unificación de puerto libre (`5000`), manejo de `IOException` y sincronización con `lock` en el servidor | ✅ Terminado |
| 5 | Corrección del cierre prematuro de sockets en bloques `finally` del cliente | ✅ Terminado |
| 6 | Aplicación de convenciones de codificación, constantes simbólicas y comentarios por secciones | ✅ Terminado |

---

### 📝 Notas Adicionales

- Este proyecto tiene fines académicos y forma parte de la asignatura **Aplicaciones Distribuidas** (Carrera en Tecnologías de la Información - Facultad de Ingeniería Eléctrica y Electrónica - EPN).
- El repositorio se mantiene sincronizado como bifurcación (*fork*) del repositorio canónico **[rk2k33/AD_PA01_2024A](https://github.com/rk2k33/AD_PA01_2024A)**.
- Para **reportar errores** o sugerir **mejoras**, utiliza la sección de **[Issues](https://github.com/quintanaeliseocnm-crypto/AD_PA01_2024A/issues)** de este repositorio.

### 🚀 Instrucciones para Issues

1. **Crear un Issue**: Si detectas un fallo o propones una mejora, abre un nuevo **Issue** en el repositorio.
2. **Proveer detalles**: Incluye la mayor claridad posible:
   - Descripción puntual del problema o mejora propuesta.
   - Pasos para reproducir el comportamiento observado (si aplica).
   - Capturas de pantalla o fragmentos de salida de consola relevantes.
3. **Seguimiento**: Actualiza los comentarios del Issue conforme avances en su revisión o solución.

### 📋 Contribución y Pull Requests

- **Baja prioridad**: Ajustes de formato, documentación o mejoras visuales menores.
- **Alta prioridad**: Errores que afecten la comunicación por sockets, el protocolo o la estabilidad del servidor.

Para contribuir hacia el repositorio canónico, verifica que el código compile limpiamente, respete las convenciones de estilo definidas en la asignatura y envía un **Pull Request** describiendo los cambios realizados.
