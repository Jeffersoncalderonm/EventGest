# Eventgest - Aplicación de Gestión de Eventos en Blazor

Eventgest es una aplicación web moderna desarrollada con Blazor WebAssembly que permite a los usuarios explorar, registrarse y gestionar eventos de manera eficiente.

## 🌟 Características Principales

- **Exploración de Eventos**: Lista de eventos con virtualización para rendimiento óptimo
- **Registro de Usuario**: Formulario con validación de datos
- **Gestión de Asistencia**: Seguimiento de eventos registrados
- **Interfaz Responsiva**: Diseño adaptable para todos los dispositivos
- **Validación de Datos**: Implementación robusta de validaciones
- **Estado Persistente**: Gestión de sesión de usuario

## 🛠️ Tecnologías Utilizadas

- **Blazor WebAssembly**: Framework principal
- **C# / .NET 10**: Lenguaje y plataforma
- **Bootstrap**: Framework CSS para el diseño
- **LocalStorage**: Persistencia de datos del lado del cliente

## 📁 Estructura del Proyecto

```
EventGest/
├── Components/
│   └── EventCard.razor           # Componente reutilizable para mostrar eventos
├── Models/
│   └── Event.cs                 # Modelo de datos para eventos
├── Pages/
│   ├── Index.razor              # Página principal con resumen del sistema
│   ├── CreateEvent.razor        # Formulario para crear nuevos eventos
│   ├── ListEvent.razor          # Listado general de eventos registrados
│   ├── Attendance.razor         # Página para ver eventos a los que el usuario está inscrito
│   ├── Register.razor           # Registro de participantes o usuarios
│   ├── Badges.razor             # Generación de escarapelas para los asistentes
│   ├── TypePattern.razor        # Gestión de tipos o categorías de eventos
│   ├── Hotels.razor             # Gestión de hoteles asociados
│   ├── Airlines.razor           # Control de aerolíneas y logística de vuelos
│   ├── Commissions.razor        # Módulo de gestión de comisiones o cotizaciones
│   └── Audit.razor              # Página para auditoría y control de roles
├── Services/
│   └── SessionService.cs        # Servicio de gestión de sesión y almacenamiento local
└── Shared/
    ├── NavMenu.razor            # Menú lateral de navegación
    └── MainLayout.razor         # Estructura general con barra superior y contenido principal
```

## 🚀 Instalación y Ejecución

1. **Prerrequisitos**
   ```bash
   # Instalar .NET SDK 10 o superior
   dotnet --version  # Verificar instalación
   ```

2. **Clonar el Repositorio**
   ```bash
   git clone https://github.com
   cd EventGest
   ```

3. **Ejecutar la Aplicación**
   ```bash
   dotnet restore
   dotnet watch run
   ```

## 💡 Características Detalladas

### Componente EventCard
- Visualización clara de la información del evento
- Indicador de disponibilidad
- Botón de registro integrado
- Validación de estado de registro

### Formulario de Registro
- Validación en tiempo real
- Mensajes de error informativos
- Campos requeridos:
  - Nombre
  - Email (con validación de formato)

### Sistema de Sesión
- Persistencia de datos del usuario
- Gestión de eventos registrados
- Verificación de estado de registro

## 🔄 Flujo de Trabajo

1. **Exploración de Eventos**
   - Los usuarios pueden ver todos los eventos disponibles
   - La lista se carga de manera eficiente con virtualización

2. **Registro de Usuario**
   - Formulario simple pero efectivo
   - Validaciones inmediatas
   - Redirección automática

3. **Gestión de Eventos**
   - Registro en eventos
   - Visualización de eventos registrados
   - Control de capacidad

## 🎯 Mejoras Futuras Planificadas

- [ ] Integración con backend para persistencia de datos
- [ ] Sistema de autenticación completo
- [ ] Filtros de búsqueda de eventos
- [ ] Notificaciones en tiempo real
- [ ] Calendario de eventos
- [ ] Exportación de eventos a calendario personal








