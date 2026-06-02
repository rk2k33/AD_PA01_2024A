# Práctica 07 - Cliente/Servidor TCP con GitHub

## Integrantes

<table>
    <tr>
        <td align="center">
            <a href="https://github.com/Dylan7535">
                <img src="https://github.com/Dylan7535.png" width="150" alt="Dylan Lopez"/><br>
                <sub><b>Dylan López</b></sub>
            </a>
        </td>
    </tr>
</table>

## Descripción

Esta práctica consiste en el desarrollo de una aplicación Cliente/Servidor utilizando sockets TCP en C# y Visual Studio. Además, se utilizó GitHub para la gestión de versiones del proyecto y el seguimiento de las modificaciones realizadas durante el desarrollo.

## Objetivos

* Conocer cómo emplear GitHub para la gestión de versiones.
* Emplear GitHub para gestionar un proyecto de Visual Studio.

## Tecnologías Utilizadas

* C#
* .NET Framework
* Windows Forms
* TCP/IP
* Visual Studio
* Git
* GitHub

## Modificaciones Realizadas

* Se creó la clase `Protocolo` para centralizar la lógica de comunicación entre cliente y servidor.
* Se implementó el método `HazOperacion()` para gestionar el envío y recepción de mensajes mediante sockets TCP.
* Se implementó el método `ResolverPedido()` para procesar las solicitudes recibidas por el servidor.
* Se añadieron las clases `Pedido` y `Respuesta` para estructurar la comunicación entre cliente y servidor.
* Se incorporó la validación de placas vehiculares utilizando expresiones regulares.
* Se implementó el cálculo automático del día de restricción vehicular según el último dígito de la placa.
* Se añadió un contador de consultas realizadas por cada cliente conectado.
* Se mejoró el manejo de errores mediante excepciones para problemas de conexión y transmisión de datos.
* Se modificó el cliente para utilizar la clase `Protocolo` en lugar de gestionar directamente la comunicación.
* Se modificó el servidor para delegar el procesamiento de solicitudes a la clase `Protocolo`.
* Se reorganizó el código siguiendo buenas prácticas de programación y separación de responsabilidades.

## Resultados

Durante la práctica se logró integrar correctamente GitHub con Visual Studio para gestionar el control de versiones del proyecto. Esto permitió registrar y documentar cada modificación realizada mediante commits, manteniendo un historial organizado de los cambios efectuados durante el desarrollo de la aplicación.

Asimismo, se centralizó la lógica de comunicación entre cliente y servidor mediante la implementación de la clase `Protocolo`. También se incorporaron mecanismos de validación de placas, conteo de consultas por cliente y manejo de excepciones, obteniendo una aplicación más modular, organizada y fácil de mantener.

Las modificaciones realizadas permitieron mejorar significativamente la estructura del sistema, ya que la lógica de procesamiento dejó de estar distribuida entre cliente y servidor para concentrarse en una capa de protocolo reutilizable. Esto facilitó el mantenimiento del código y permitió una mejor separación de responsabilidades entre los diferentes componentes de la aplicación.

## Conclusiones

1. GitHub permitió mantener un control organizado de las versiones del proyecto y registrar cada modificación realizada durante el desarrollo, facilitando el seguimiento de cambios y la recuperación de versiones anteriores cuando fue necesario.

2. La integración de la clase `Protocolo` mejoró la reutilización del código y la separación de responsabilidades entre cliente y servidor, permitiendo una estructura más ordenada y simplificando futuras tareas de mantenimiento.

## Recomendaciones

1. Realizar commits frecuentes y descriptivos para facilitar el seguimiento de cambios y mantener un historial claro de las modificaciones realizadas en el proyecto.

2. Mantener una estructura modular del código, separando claramente las responsabilidades de cada componente para facilitar la depuración, reutilización y mantenimiento de la aplicación.