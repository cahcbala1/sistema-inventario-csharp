# Sistema de Inventario — C# Windows Forms

Aplicación de escritorio para administrar el catálogo de productos y sus categorías y registrar los movimientos de inventario (compras, ventas y ajustes). Con esa información genera el reporte mensual de saldo inicial, entradas, salidas y saldo final de cada producto.

Es el proyecto final de **Desarrollo de Software IV** (Universidad Tecnológica de Panamá, Centro Regional de Bocas del Toro).

![Pantalla principal](Documentacion/Capturas/01_principal.png)

## Tecnologías

| Capa | Tecnología |
|---|---|
| Lenguaje | C# (.NET 11) |
| Interfaz | Windows Forms (formulario MDI) |
| Acceso a datos | ADO.NET (`Microsoft.Data.SqlClient`) |
| Base de datos | SQL Server / LocalDB |
| Arquitectura | Diseño en capas con patrón repositorio |

## Arquitectura

```
SistemaInventario.slnx
├── Inventario.Datos/            Capa de datos
│   ├── Configuracion/           Conexión, creación automática de la BD y manejo de errores
│   ├── Entidades/               Categoria, Producto, Movimiento, MovimientoDetalle…
│   ├── Repositorios/            Sentencias SQL con ADO.NET (un repositorio por tabla)
│   │   └── Interfaces/          IRepositorio<T>, ICategoriaRepositorio, IProductoRepositorio…
│   └── Scripts/InventarioDB.sql Script de la base de datos (embebido en el ensamblado)
├── Inventario.Presentacion/     Capa de presentación
│   ├── Formularios/             MDI principal, catálogos, movimientos, búsqueda y reporte
│   └── Utilidades/              Mensajes y estilo de las grillas
└── Documentacion/               Informe del proyecto y capturas de pantalla
```

Los formularios **no contienen SQL**: trabajan solo con las interfaces de los repositorios. Los catálogos implementan la interfaz genérica `IRepositorio<T>` (`ObtenerTodos`, `ObtenerPorId`, `Insertar`, `Actualizar`, `Eliminar`).

## Funcionalidades

- **Catálogos:** categorías y productos, con validación de campos obligatorios (`ErrorProvider`). No se repiten nombres de categoría ni códigos de producto.
- **Movimientos:** formulario encabezado/detalle para compras, ventas y ajustes de entrada y salida.
- **Búsqueda y anulación** de movimientos.
- **Reporte mensual** de movimientos con vista previa de impresión.

## Reglas de negocio

- El encabezado y el detalle de un movimiento se guardan en una sola transacción (`SqlTransaction`). Si algo falla, se revierte todo.
- Las salidas validan la existencia disponible en el formulario y también en la base de datos (`UPDATE … WHERE Stock >= cantidad`), así que el saldo nunca queda negativo.
- La existencia de un producto solo cambia mediante movimientos. Una compra actualiza además el precio de costo.
- Los movimientos no se editan ni se borran: se anulan, y la anulación revierte su efecto en la existencia. El reporte no toma en cuenta los movimientos anulados.
- No se puede eliminar una categoría o un producto en uso. El sistema lo explica y sugiere desactivarlo.

## Capturas

| Productos | Registro de movimiento |
|---|---|
| ![Productos](Documentacion/Capturas/07_productos.png) | ![Movimiento](Documentacion/Capturas/08_movimiento_registro.png) |
| **Buscar movimiento** | **Reporte** |
| ![Buscar](Documentacion/Capturas/10_buscar_movimiento.png) | ![Reporte](Documentacion/Capturas/12_reporte.png) |

## Cómo ejecutarlo

1. Abrir `SistemaInventario.slnx` en Visual Studio 2026.
2. Establecer `Inventario.Presentacion` como proyecto de inicio.
3. Ejecutar con **F5**. La primera vez, el sistema crea automáticamente la base de datos `InventarioDB` en `(localdb)\MSSQLLocalDB` con datos de ejemplo.

Para usar otra instancia de SQL Server, cambia la propiedad `Servidor` en `Inventario.Datos/Configuracion/Conexion.cs`. El script también se puede ejecutar a mano desde `Inventario.Datos/Scripts/InventarioDB.sql`.

## Documentación

El informe completo está en [`Documentacion/Proyecto_Sistema_Inventario.docx`](Documentacion/Proyecto_Sistema_Inventario.docx).
