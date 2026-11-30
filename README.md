# Práctica 07 - Gestión de Versiones e Integración Continua (GitHub)

## Autora

- **Anahí Rojas** ([rojasanahi1bgub-netizen](https://github.com/rojasanahi1bgub-netizen))

---

## Descripción

En esta práctica se trabaja con GitHub y Visual Studio para gestionar las versiones del proyecto `AD_PA01_2024A` (Prueba Acumulativa 01). Se modificó el código original para centralizar la comunicación cliente-servidor dentro de la clase `Protocolo` y corregir los fallos de conexión y validación del servidor.

---

## Objetivos

- Conocer cómo emplear GitHub para la gestión de versiones.
- Emplear GitHub para gestionar un proyecto de Visual Studio.
- Implementar la clase `Protocolo` con los métodos `HazOperacion` y `ResolverPedido` haciendo uso de `Pedido` y `Respuesta`.
- Modificar `Cliente` y `Servidor` para que usen `Protocolo` directamente.

---

## Cambios realizados

1. **Proyecto `Protocolo` (`Protocolo.cs`):**
   - Se agregó la clase `Protocolo` para manejar internamente las clases `Pedido` y `Respuesta`.
   - Se movió el método `HazOperacion` a `Protocolo` para enviar las solicitudes del cliente por el `NetworkStream` y recibir la respuesta.
   - Se movió el método `ResolverPedido` (junto con `ValidarPlaca`, `ObtenerIndicadorDia` y `ContadorCliente`) a `Protocolo`.

2. **Proyecto `Cliente` (`Form1.cs`):**
   - Se cambió el código para usar `Protocolo.HazOperacion` en lugar de instanciar `Pedido` y `Respuesta` en el formulario.
   - Se quitó el bloque `finally` en `FrmValidador_Load` que cerraba la conexión apenas se abría la ventana.

3. **Proyecto `Servidor` (`Servidor.cs`):**
   - Se cambió `ManipuladorCliente` para llamar a `Protocolo.ResolverPedido`.
   - Se corrigió el mensaje de consola al iniciar el servidor para que muestre el puerto `8080` en vez de `5000`.
   - Se quitó el `Random()` en el comando `INGRESO` para que valide siempre de forma correcta las credenciales `root` y `admin20`.

---

## Tecnologías utilizadas

- C# (.NET Framework 4.7.2)
- Windows Forms
- Sockets TCP (`System.Net.Sockets`)
- Visual Studio 2022
- Git y GitHub

---

## Estructura del proyecto

- **`Protocolo`**: Contiene las clases `Pedido`, `Respuesta` y `Protocolo`.
- **`Servidor`**: Servidor TCP en consola que escucha en el puerto `8080`.
- **`Cliente`**: Interfaz en Windows Forms para el inicio de sesión, consulta de placas y contador de pedidos.

---

## Ejecución del proyecto

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/rojasanahi1bgub-netizen/AD_PA01_2024A.git
   ```
2. Abrir la solución `PruebaAcumulativa01_2024A.sln` en Visual Studio 2022.
3. Compilar la solución.
4. Ejecutar primero el proyecto `Servidor` y luego el proyecto `Cliente`.
5. Iniciar sesión con usuario `root` y contraseña `admin20`.
