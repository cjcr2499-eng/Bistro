# Bistro â€” Sistema de administraciÃ³n de restaurante

Proyecto acadÃ©mico de Lenguajes Avanzados, Universidad CatÃ³lica de Costa Rica. Autor: Carlos JosuÃ© SÃ¡nchez Rojas.

## Requisitos
- Visual Studio 2026 con desarrollo ASP.NET y web, SDK .NET 10.
- SQL Server (Express o superior) y SQL Server Management Studio 22.
- Git para control de versiones.

## InstalaciÃ³n local
1. Clonar el repositorio y abrir `Bistro.slnx`.
2. Conectarse a SQL Server desde SSMS y ejecutar `BistroDB.sql` **solo sobre una instalaciÃ³n nueva**. Crea BistroDB, 11 tablas, roles, categorÃ­as y mesas iniciales. No repetir sobre una base ya instalada.
3. En PowerShell, desde la raÃ­z del repositorio, ejecutar:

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

Sustituir `localhost\SQLEXPRESS` por la instancia real. El certificado de servidor SQL se acepta Ãºnicamente para desarrollo local. Introducir una contraseÃ±a propia de 12 a 128 caracteres cuando la terminal lo solicite. Usuario inicial: `admin`. No compartir contraseÃ±as ni subir archivos de respaldo al repositorio.

4. Ejecutar `dotnet run --launch-profile https` o seleccionar el perfil HTTPS en Visual Studio y ejecutar. Abrir `https://localhost:7147` (o la URL indicada en consola).
5. Crear usuarios de prueba con los roles Mesero, Cocina y Cajero desde el mantenimiento de usuarios.

## Arquitectura
ASP.NET Core MVC en C#; Entity Framework Core 10.0.14 con SQL Server y enfoque Database First; consultas LINQ; Razor, CSS y JavaScript. AJAX mediante Fetch actualiza la cocina cada ocho segundos. No se implementÃ³ WCF.

## Seguridad
PBKDF2-HMAC-SHA256 con 600 000 iteraciones, salt aleatorio de 32 bytes, hash de 32 bytes y comparaciÃ³n en tiempo constante. Cookies HTTPS, HttpOnly y SameSite=Lax, duraciÃ³n de 30 minutos renovable; validaciÃ³n de roles y cuentas activas en cada solicitud autenticada, antifalsificaciÃ³n y limitaciÃ³n de login por IP (8 solicitudes/minuto). No existe recuperaciÃ³n de contraseÃ±a.

## OperaciÃ³n
Administrador: configuraciÃ³n, usuarios, roles, menÃº y todos los mÃ³dulos. Mesero: mesas, clientes, reservas y pedidos. Cocina: comandas y preparaciÃ³n. Cajero: caja y reportes. Los roles personalizados no conceden permisos adicionales automÃ¡ticamente.

Flujo: Abierto â†’ Preparando â†’ Listo â†’ Entregado â†’ Pagado. Se puede cancelar un pedido abierto. El pago libera la mesa si no existe reserva vigente. Las reservas prÃ³ximas bloquean pedidos normales dentro de un margen estimado de dos horas. Pagos manuales por efectivo, tarjeta o SINPE; comprobante interno, no factura electrÃ³nica. Reportes por fecha y CSV.

## DocumentaciÃ³n
- `docs/Diagrama_ER.png`: relaciones de las 11 tablas.
- `docs/Evidencias.sql`: consultas de comprobaciÃ³n de solo lectura.
- `docs/Requerimientos.md`: funcionalidades y criterios de aceptaciÃ³n.

## ImÃ¡genes
Las fotografÃ­as locales fueron incorporadas durante el desarrollo. Confirmar sus autores, URLs y licencias antes de publicar el repositorio; no se dispone de atribuciÃ³n verificable en el ZIP recibido.

