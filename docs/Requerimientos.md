# Requerimientos funcionales de Bistro

El inicio de sesión no se contabiliza. Los mantenimientos conservan los registros históricos mediante desactivación lógica.

| Código | Requerimiento | Criterio de aceptación | Rol |
|---|---|---|---|
| RF-01 | Registrar usuarios | Guarda cuenta única con salt y hash. | Administrador |
| RF-02 | Consultar y editar usuarios | Busca y modifica datos sin cambiar contraseña. | Administrador |
| RF-03 | Desactivar usuarios | Impide acceso de cuentas inactivas. | Administrador |
| RF-04 | Administrar roles | Crea, consulta, modifica y desactiva roles personalizados. | Administrador |
| RF-05 | Asignar roles | Asocia uno o más roles activos a una cuenta. | Administrador |
| RF-06 | Administrar categorías | Registra, consulta, edita y desactiva categorías. | Administrador |
| RF-07 | Administrar productos | Registra platos, descripción, precio y disponibilidad. | Administrador |
| RF-08 | Consultar catálogo | Busca y filtra productos por categoría. | Administrador |
| RF-09 | Administrar mesas | Registra número único, capacidad y estado activo. | Administrador |
| RF-10 | Consultar disponibilidad | Distingue mesas libres, ocupadas, reservadas e inactivas. | Administrador, Mesero |
| RF-11 | Administrar clientes | Registra, busca, edita y desactiva clientes. | Administrador, Mesero |
| RF-12 | Registrar reservas | Valida capacidad, horario y ausencia de superposición. | Administrador, Mesero |
| RF-13 | Gestionar reservas | Confirma, cancela o atiende reservas válidas. | Administrador, Mesero |
| RF-14 | Abrir pedidos | Crea pedido en mesa disponible sin duplicar pedidos activos. | Administrador, Mesero |
| RF-15 | Gestionar detalles | Agrega, modifica o retira productos y observaciones de pedidos abiertos. | Administrador, Mesero |
| RF-16 | Calcular total | Suma cantidades por precio unitario histórico. | Administrador, Mesero |
| RF-17 | Gestionar estados | Envía a cocina, entrega o cancela según transición válida. | Administrador, Mesero |
| RF-18 | Consultar comandas | Actualiza pedidos de cocina por AJAX y permite marcarlos listos. | Administrador, Cocina |
| RF-19 | Registrar pagos | Valida monto, registra un pago único y libera mesa al cerrar pedido. | Administrador, Cajero |
| RF-20 | Generar comprobante | Muestra recibo interno imprimible e historial de pagos. | Administrador, Cajero |
| RF-21 | Consultar reportes | Filtra ventas por fecha y calcula ingresos, ticket y ranking. | Administrador, Cajero |
| RF-22 | Exportar ventas | Genera CSV con fechas, pedidos cobrados e ingresos. | Administrador, Cajero |
