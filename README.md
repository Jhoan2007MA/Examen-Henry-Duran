*Implementacion de Busqueda Avanzada y Paginacion*

*Objetivo*

Implementar busqueda avanzada y paginacion en los modulos de Clientes y Vehiculos, garantizando una respuesta uniforme
mediante el uso de la cabecera HTTP X-Total-Count, la cual devuelve el total de registros encontrados antes de aplicar
la paginacion.

*Cambios Implementados*

*Clientes*

Se extendio el endpoint de consulta de clientes para soportar filtros y paginacion.

*Ordenamiento*

Los resultados se ordenan de forma ascendente por nombre del cliente.

*Vehiculos*

Se extendio el endpoint de consulta de vehiculos para soportar filtros y paginacion.

*Ordenamiento*

Los resultados se ordenan por:

1.Marca
2.Modelo

*Cabecera X-Total-Count*

Se implemento el envio de la Cabecera :

X-Total-Count.

Esta Cabecera retoma el total de registros encontrados antes de aplicar la paginacion.

*Se Modifico la Arquitectura*

Application

.GetClientesPaged
.GetVehiculosPaged
.Handlers correspondientes

Infrastructure

.ClienteRepository
.VehiculoRepository

Api

.ClientesController
.VehiculoController
