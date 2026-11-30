# Aplicaciones Distribuidas - Práctica 07

# 🚗 Sistema Validador de Restricción Vehicular - Hoy No Circula

<p align="center">
  <a href="https://dotnet.microsoft.com/">
    <img src="https://img.shields.io/badge/.NET_Framework-4.7.2-blue?logo=dotnet" alt=".NET Framework 4.7.2">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/csharp/">
    <img src="https://img.shields.io/badge/C%23-Desktop_%26_Console-239120?logo=csharp&logoColor=white" alt="C#">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/desktop/winforms/">
    <img src="https://img.shields.io/badge/Windows_Forms-Cliente-purple" alt="Windows Forms">
  </a>
  <a href="https://learn.microsoft.com/es-es/dotnet/api/system.net.sockets">
    <img src="https://img.shields.io/badge/TCP_Sockets-Paso_de_Mensajes-orange" alt="TCP Sockets">
  </a>
  <a href="https://visualstudio.microsoft.com/">
    <img src="https://img.shields.io/badge/Visual_Studio-2022-5C2D91?logo=visualstudio&logoColor=white" alt="Visual Studio 2022">
  </a>
  <a href="https://github.com/">
    <img src="https://img.shields.io/badge/Git_%26_GitHub-Control_de_Versiones-181717?logo=github&logoColor=white" alt="Git y GitHub">
  </a>
</p>

---

## 👥 Colaboradores

<div align="center">
  <table>
    <tr>
      <td align="center">
        <a href="https://github.com/miguelba1705">
          <img src="https://github.com/miguelba1705.png" width="80" alt="Miguel Bastidas"/><br/>
          <sub><b>Miguel Bastidas</b></sub>
        </a>
      </td>
      <td align="center">
        <a href="https://github.com/rk2k33">
          <img src="https://github.com/rk2k33.png" width="80" alt="David Mejía"/><br/>
          <sub><b>David Mejía</b></sub>
        </a>
      </td>
    </tr>
  </table>
</div>

---

## 📘 Descripción

Este repositorio contiene el desarrollo y refactorización del sistema distribuido de consulta de restricción vehicular elaborado para la **Práctica 07** de la asignatura **Aplicaciones Distribuidas** en la Escuela Politécnica Nacional, tomando como repositorio canónico base [rk2k33/AD_PA01_2024A](https://github.com/rk2k33/AD_PA01_2024A).

El sistema emplea el paradigma de paso de mensajes usando **sockets TCP**, dividido en una aplicación de consola para el **Servidor**, una aplicación de escritorio Windows Forms para el **Cliente** y una librería compartida llamada **Protocolo** que encapsula la lógica de envío y resolución de pedidos.

---

## 🎯 Objetivo del Sistema

Diseñar, corregir y estructurar una aplicación cliente-servidor que permita:

- 🔐 Validar credenciales de acceso desde el cliente mediante el comando `INGRESO`
- 🚗 Consultar el día de restricción vehicular según el último dígito de la placa mediante el comando `CALCULO`
- ✅ Comprobar el formato de placas ecuatorianas con tres letras mayúsculas y cuatro dígitos numéricos
- 📊 Registrar y consultar el número de solicitudes válidas atendidas por cliente con el comando `CONTADOR`
- 🔌 Centralizar los métodos `HazOperacion` y `ResolverPedido` en la clase `Protocolo` haciendo uso interno de `Pedido` y `Respuesta`
- 🧵 Atender múltiples conexiones simultáneas desde el servidor utilizando hilos independientes
- 🛠️ Gestionar los cambios, ramas y pull requests del proyecto mediante Git y GitHub en Visual Studio

---

## 🛠️ Tecnologías Utilizadas

- [.NET Framework 4.7.2](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472)
- C#
- Windows Forms
- Sockets TCP con `System.Net.Sockets`
- Concurrencia básica con `System.Threading`
- Visual Studio 2022
- Git y GitHub

---

## 👥 Participantes

| Nombre          | Rol                                    |
|-----------------|----------------------------------------|
| David Mejía     | Docente y autor del repositorio base   |
| Miguel Bastidas | Estudiante y autor de la Práctica 07   |

---

## 📁 Estructura del Proyecto

```text
📦 PruebaAcumulativa01_2024A
├── PruebaAcumulativa01_2024A.sln → Solución principal de Visual Studio
├── Protocolo → Librería de clases compartida
│   ├── Protocolo.cs → Clases Pedido, Respuesta y Protocolo con HazOperacion y ResolverPedido
│   ├── Properties → Metadatos del ensamblado
│   └── Protocolo.csproj → Archivo de proyecto
├── Servidor → Aplicación de consola TCP
│   ├── Servidor.cs → Escucha en el puerto 8080 y atiende cada cliente en un hilo
│   ├── App.config → Configuración de ejecución
│   └── Servidor.csproj → Archivo de proyecto
└── Cliente → Aplicación de escritorio Windows Forms
    ├── Program.cs → Punto de entrada de la aplicación cliente
    ├── Form1.cs → Lógica de la ventana FrmValidador conectada al servidor mediante Protocolo
    ├── Form1.Designer.cs → Diseño visual de los controles del formulario
    ├── App.config → Configuración de ejecución
    └── Cliente.csproj → Archivo de proyecto
```

> 🔹 **Protocolo**: Centraliza la construcción de pedidos, el envío y lectura por red en `HazOperacion` y el procesamiento de comandos en `ResolverPedido`.  
> 🔹 **Servidor**: Acepta conexiones entrantes en el puerto `8080`, delega cada cliente a un hilo y resuelve las peticiones usando únicamente la clase `Protocolo`.  
> 🔹 **Cliente**: Ofrece la interfaz gráfica para iniciar sesión, consultar días de restricción por placa y revisar el contador de solicitudes del cliente.

---

## 🚀 Cómo Ejecutar el Proyecto

Sigue estos pasos para ejecutar la solución en tu equipo local:

1. **Clona el repositorio:**

   Abre una terminal y ejecuta:

   ```bash
   git clone https://github.com/miguelba1705/Practica7-AD.git
   ```

2. **Configura el repositorio canónico upstream si deseas sincronizar cambios del proyecto base:**

   ```bash
   git remote add upstream https://github.com/rk2k33/AD_PA01_2024A.git
   ```

3. **Abre la solución en Visual Studio:**

   Abre el archivo `PruebaAcumulativa01_2024A.sln` con Visual Studio 2022 o superior.

4. **Configura los proyectos de inicio múltiples:**

   - Haz clic derecho sobre la solución en el Explorador de soluciones y selecciona **Configurar proyectos de inicio**.
   - Elige **Proyectos de inicio múltiples**.
   - Establece la acción **Iniciar** para `Servidor` y `Cliente`, colocando `Servidor` primero en el orden de arranque.

5. **Compila la solución:**

   Selecciona **Compilar > Recompilar solución** para generar `Protocolo.dll`, `Servidor.exe` y `Cliente.exe`.

6. **Ejecuta y prueba la aplicación:**

   - Inicia la solución para abrir la consola del servidor en el puerto `8080` y la ventana del cliente.
   - Inicia sesión con el usuario `root` y la contraseña `admin20`.
   - Ingresa un modelo, una marca y una placa válida como `ABC1234` para consultar el día de restricción.
   - Presiona **Número de consultas** para comprobar el total de consultas válidas registradas para esa sesión.

---

## 📅 Actividades de la Práctica 07

| Actividad | Descripción                                                                       | Estado       |
|-----------|-----------------------------------------------------------------------------------|--------------|
| 1         | Revisión del curso Introduction to GitHub en Microsoft Learn                      | ✅ Terminado |
| 2         | Clonación del repositorio base `AD_PA01_2024A`                                    | ✅ Terminado |
| 3         | Creación de la clase `Protocolo` usando `Pedido` y `Respuesta`                    | ✅ Terminado |
| 4         | Traslado de `HazOperacion` y `ResolverPedido` a la clase `Protocolo`              | ✅ Terminado |
| 5         | Actualización de `Cliente` y `Servidor` para depender solo de `Protocolo`         | ✅ Terminado |
| 6         | Corrección del puerto mostrado en `Servidor` y cierre prematuro en `Cliente`      | ✅ Terminado |
| 7         | Inclusión de encabezados, comentarios simples y documentación en `README.md`      | ✅ Terminado |
| 8         | Publicación de cambios en GitHub y configuración del repositorio canónico         | ✅ Terminado |

---

## 📝 Notas Adicionales

- Este proyecto tiene fines académicos y corresponde a la asignatura **Aplicaciones Distribuidas** de la carrera en Tecnologías de la Información.
- El repositorio canónico de referencia es [https://github.com/rk2k33/AD_PA01_2024A](https://github.com/rk2k33/AD_PA01_2024A).
- Para reportar errores o sugerir mejoras, utiliza la sección de **[Issues](https://github.com/miguelba1705/Practica7-AD/issues)** en este repositorio.

### 🚀 Instrucciones para Issues

1. **Crear un Issue**: Si detectas un fallo o una mejora pendiente, abre un nuevo **Issue** en el repositorio.
2. **Proveer detalles**: Incluye la información necesaria para entender el caso:
   - Descripción clara del error o la mejora.
   - Pasos para reproducir el problema.
   - Capturas o mensajes de consola si ayudan a ubicar la causa.
3. **Seguimiento**: Actualiza el avance mediante comentarios hasta cerrar el Issue.

### 📋 Seguimiento y Prioridades

- **Baja prioridad**: Ajustes menores de documentación o mejoras opcionales.
- **Alta prioridad**: Fallos de conexión, errores de compilación o problemas en el protocolo de mensajes.

Para contribuir con cambios, trabaja en una rama separada a partir del repositorio canónico y abre un **pull request** con una descripción clara de las modificaciones realizadas.
