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
│   └── EventCard.razor           # Componente para mostrar información de eventos
├── Models/
│   └── Event.cs                  # Modelo de datos principal para los eventos
├── Pages/
│   ├── Index.razor               # Página principal del sistema
│   ├── NewEvent.razor            # Creación de nuevos eventos
│   ├── ListEvent.razor           # Listado general de eventos creados
│   ├── Attendance.razor          # Control de asistencia a eventos
│   ├── Register.razor            # Registro de usuarios o participantes
│   ├── Facilities.razor          # Registro de instalaciones o lugares de eventos
│   ├── Hotel.razor               # Registro y reservas de hoteles para participantes
│   ├── ListInscriptions.razor    # Listado de inscripciones de usuarios
│   ├── Badges.razor              # Generación de escarapelas o identificaciones
│   ├── TypePattern.razor         # Gestión de categorías o tipos de eventos
│   ├── Contact.razor             # Página de contacto o soporte
│   └── NotFound.razor            # Página de error 404 personalizada
├── Services/
│   ├── EventService.cs           # Lógica para manejar eventos
│   └── ISessionService.cs        # Interfaz para manejo de sesión
└── Shared/
    ├── NavMenu.razor             # Menú lateral de navegación
    ├── NavMenu.razor.css         # Estilos del menú de navegación
    └── MainLayout.razor          # Estructura principal de la aplicación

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








