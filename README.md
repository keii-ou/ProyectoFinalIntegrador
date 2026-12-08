# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Proyecto Integrador · Informática, 3.er semestre · Tecnológico Nacional de México  
Asignaturas evaluadas: Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)

**Integrantes:** _Lia Kei Uchino Bonney_ y _Elizabeth Anabely García_  
**Docentes:** _Rubén Miguel Riojas_ y _Mayela Valdez Zamarron_

## 1. Descripción

Aplicación de escritorio en **C# con Windows Forms** (diseñada con el diseñador de Visual Studio) que administra la recepción de paquetes, el despacho priorizado hacia una flota de vehículos y el cálculo de rutas de entrega sobre una red logística modelada como grafo ponderado.

Todas las estructuras de datos están **implementadas desde cero**: no se usan `Stack<T>`, `Queue<T>`, `PriorityQueue<T>`, `Dictionary`, `SortedDictionary` ni `Array.Sort` dentro de la lógica del sistema (las colecciones nativas solo se usan para listas de apoyo en la capa de presentación y como referencia dentro de las pruebas).

## 2. Requisitos

| Requisito | Versión |
| --- | --- |
| Sistema operativo | Windows 10 u 11 |
| Visual Studio | 2022 (17.8 o superior) con la carga de trabajo **Desarrollo de escritorio con .NET** |
| SDK | .NET 8 |

No se necesitan paquetes NuGet ni conexión a internet.

## 3. Cómo abrir y ejecutar

1. Descomprime el archivo `.zip`.
2. Abre `LogisticaEnvios.sln` con Visual Studio.
3. Presiona **F5** (o *Depurar > Iniciar depuración*). La solución ya está configurada con `LogisticaEnvios` como proyecto de inicio.
4. Para ver los formularios en el diseñador, haz doble clic en cualquier archivo `Form*.cs` desde el Explorador de soluciones.

Compilación desde terminal (opcional):

```
dotnet build LogisticaEnvios.sln -c Release
dotnet run --project LogisticaEnvios
```

## 4. Estructura de la solución

```
LogisticaEnvios.sln
LogisticaEnvios/
├── Program.cs
├── FormPrincipal / FormRecepcion / FormDespacho / FormCatalogo
│   FormRutas / FormOrdenamiento / FormPruebas   (cada uno con .cs y .Designer.cs)
├── Modelos/        Paquete, Cliente, Pedido, Vehiculo, NodoDistribucion, AristaVial,
│                   RegistroAuditoria, HojaRuta, enumeraciones
├── Estructuras/    ColaPrioridad (montículo), PilaEnlazada, ColaCircular,
│                   ArbolBinarioBusqueda, TablaHash, GrafoPonderado (+ Dijkstra)
├── Algoritmos/     Ordenamiento (QuickSort, MergeSort, Inserción), BancoPruebas
├── Servicios/      SistemaLogistico (reglas de negocio), PlanificadorRutas
├── Controles/      GraficaLineas y MapaRed (controles propios dibujados con GDI+)
├── Excepciones/    Excepciones propias del dominio
├── Pruebas/        Suite de pruebas unitarias, de borde, de integración y de estrés
└── Utilidades/     Ayudante para enlazar datos a las tablas
```

Arquitectura en capas: los formularios (presentación) solo llaman a `SistemaLogistico` y a las estructuras; las reglas de negocio viven en `Servicios`, y las estructuras no dependen de la interfaz.

## 5. Módulos de la aplicación

| Módulo (botón del menú) | Qué demuestra |
| --- | --- |
| **Recepción y almacén** | Alta de pedidos con validación; buffer de recepción como cola circular de tamaño fijo (justificación de memoria en pantalla); cancelación de pedidos. |
| **Despacho y flota** | Cola de prioridad (montículo binario): express antes que estándar y, en empate, orden de llegada. Carga de vehículos respetando capacidad, hoja de ruta con Dijkstra y pila de auditoría con **deshacer**. |
| **Catálogo y búsqueda** | Índices por número de guía en ABB y tabla hash; búsqueda secuencial para comparar; banco de rendimiento con 10,000, 50,000 y 100,000 claves. |
| **Red logística y rutas** | Mapa del grafo, Dijkstra con traza paso a paso, tabla de distancias, reconstrucción recursiva del camino y **cambio dinámico de vías** (agregar, modificar peso o cerrar). |
| **Ordenamiento y rendimiento** | QuickSort sobre pedidos reales (peso, código postal, urgencia) y banco de pruebas con tiempos de reloj y de CPU, curva empírica y curva teórica. |
| **Pruebas del sistema** | Ejecuta 52 casos y muestra aprobados/fallidos con su detalle. |

Notas de uso:

- El botón **Demo x8** de Recepción genera pedidos aleatorios para probar rápido.
- *Rancho El Sauz* queda desconectado a propósito: sirve para ver el caso de grafo no conexo. En *Red logística y rutas* puedes conectarlo con **Agregar o actualizar vía**.
- **Reiniciar datos** (menú principal) devuelve el sistema a su estado inicial.

### Reglas de negocio relevantes

- Un pedido pasa por: `Recibido` (buffer) → `EnCola` (despacho) → `Cargado` (vehículo) → `Entregado`.
- Al cargar un vehículo se respeta estrictamente la prioridad: si el siguiente pedido no cabe, la carga se detiene (no se salta a uno más ligero).
- La pila de auditoría permite deshacer **registro, encolado y despacho**. Entregas y cancelaciones no son reversibles; si están en la cima, el sistema lo informa.
- La hoja de ruta usa el criterio del vecino más cercano: en cada parada se ejecuta Dijkstra y se visita el destino pendiente más próximo. Los destinos sin ruta se reportan aparte.

## 6. Estructuras de datos y complejidad

| Estructura | Uso en el sistema | Operaciones principales | Espacio |
| --- | --- | --- | --- |
| Montículo binario (`ColaPrioridad`) | Despacho express/estándar; cola de Dijkstra | Encolar y desencolar `O(log n)`, frente `O(1)`, remover `O(n)` | `O(n)` |
| Pila enlazada (`PilaEnlazada`) | Auditoría y deshacer | Apilar y desapilar `O(1)` | `O(n)` |
| Cola circular (`ColaCircular`) | Buffer de recepción | Encolar y desencolar `O(1)`, remover `O(n)` | `O(c)`, `c` = capacidad fija |
| ABB (`ArbolBinarioBusqueda`) | Índice por guía | Insertar, buscar y eliminar `O(log n)` promedio, `O(n)` peor caso | `O(n)` |
| Tabla hash (`TablaHash`) | Índice por guía | Insertar, buscar y eliminar `O(1)` promedio (encadenamiento, factor de carga 0.75) | `O(n)` |
| Grafo con listas de adyacencia | Red de distribución | Dijkstra `O((V + E) log V)` | `O(V + E)` |
| QuickSort | Clasificación de lotes | `O(n log n)` promedio; mediana de tres y partición de Hoare para evitar el peor caso | `O(log n)` |
| MergeSort | Comparativa | `O(n log n)` | `O(n)` |
| Inserción | Línea base cuadrática | `O(n²)` | `O(1)` |

## 7. Pruebas

Desde **Pruebas del sistema** se ejecuta la suite integrada (no requiere paquetes externos):

- **Unitarias** de cada estructura y algoritmo.
- **Borde**: pila y cola vacías, buffer lleno, claves duplicadas, grafo no conexo, pesos inválidos, arreglos vacíos, ordenados, invertidos y con todos los elementos iguales.
- **Integración**: registro → buffer → cola → vehículo → hoja de ruta, deshacer y cancelación.
- **Estrés**: 50,000 claves en ABB y hash, 50,000 elementos en el montículo y 100,000 operaciones en la pila.

## 8. Convenciones del código

- C# con Windows Forms; la interfaz está construida en el diseñador (archivos `.Designer.cs`), no solo en código.
- Sin comentarios de documentación XML (`summary`); comentarios breves con `//` solo donde aportan.
- Nombres en español, una clase por archivo (salvo excepciones y registros de resultados pequeños).

## 9. Entrega

- Repositorio en GitHub: _[enlace]_
- Documento técnico (PDF): incluido en la entrega.
- Video en YouTube: _[enlace]_
