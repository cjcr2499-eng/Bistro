# Bistro — Sistema de administración de restaurante

Proyecto académico de Lenguajes Avanzados, Universidad Católica de Costa Rica. Autor: Carlos Josué Sánchez Rojas.

## Requisitos
- Visual Studio 2026 con desarrollo ASP.NET y web, SDK .NET 10.
- SQL Server (Express o superior) y SQL Server Management Studio 22.
- Git para control de versiones.

## Instalación local
1. Clonar el repositorio y abrir `Bistro.slnx`.
2. Conectarse a SQL Server desde SSMS y ejecutar `BistroDB.sql` **solo sobre una instalación nueva**. Crea BistroDB, 11 tablas, roles, categorías y mesas iniciales. No repetir sobre una base ya instalada.
3. En PowerShell, desde la raíz del repositorio, ejecutar:

```powershell
cd Bistro.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:BistroConnection" 'Server=localhost\SQLEXPRESS;Database=BistroDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;'
dotnet restore
dotnet build
dotnet dev-certs https --trust
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --no-launch-profile -- --crear-admin
```

Sustituir `localhost\SQLEXPRESS` por la instancia real. El certificado de servidor SQL se acepta únicamente para desarrollo local. Introducir una contraseña propia de 12 a 128 caracteres cuando la terminal lo solicite. Usuario inicial: `admin`. No compartir contraseñas ni subir archivos de respaldo al repositorio.

4. Ejecutar `dotnet run --launch-profile https` o seleccionar el perfil HTTPS en Visual Studio y ejecutar. Abrir `https://localhost:7147` (o la URL indicada en consola).
5. Crear usuarios de prueba con los roles Mesero, Cocina y Cajero desde el mantenimiento de usuarios.

## Arquitectura
ASP.NET Core MVC en C#; Entity Framework Core 10.0.14 con SQL Server y enfoque Database First; consultas LINQ; Razor, CSS y JavaScript. AJAX mediante Fetch actualiza la cocina cada ocho segundos. No se implementó WCF.

## Seguridad
PBKDF2-HMAC-SHA256 con 600 000 iteraciones, salt aleatorio de 32 bytes, hash de 32 bytes y comparación en tiempo constante. Cookies HTTPS, HttpOnly y SameSite=Lax, duración de 30 minutos renovable; validación de roles y cuentas activas en cada solicitud autenticada, antifalsificación y limitación de login por IP (8 solicitudes/minuto). No existe recuperación de contraseña.

## Operación
Administrador: configuración, usuarios, roles, menú y todos los módulos. Mesero: mesas, clientes, reservas y pedidos. Cocina: comandas y preparación. Cajero: caja y reportes. Los roles personalizados no conceden permisos adicionales automáticamente.

Flujo: Abierto → Preparando → Listo → Entregado → Pagado. Se puede cancelar un pedido abierto. El pago libera la mesa si no existe reserva vigente. Las reservas próximas bloquean pedidos normales dentro de un margen estimado de dos horas. Pagos manuales por efectivo, tarjeta o SINPE; comprobante interno, no factura electrónica. Reportes por fecha y CSV.

## Documentación
- `docs/Diagrama_ER.png`: relaciones de las 11 tablas.
- `docs/Evidencias.sql`: consultas de comprobación de solo lectura.
- `docs/Requerimientos.md`: funcionalidades y criterios de aceptación.

## Imágenes
Las fotografías locales fueron incorporadas durante el desarrollo. Confirmar sus autores, URLs y licencias antes de publicar el repositorio; no se dispone de atribución verificable en el ZIP recibido.

