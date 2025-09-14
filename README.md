# EventEase - Aplicación de Gestión de Eventos en Blazor

EventEase es una aplicación web moderna desarrollada con Blazor WebAssembly que permite a los usuarios explorar, registrarse y gestionar eventos de manera eficiente.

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
EventManagement/
├── Components/
│   └── EventCard.razor       # Componente reutilizable para mostrar eventos
├── Models/
│   └── Event.cs             # Modelo de datos para eventos
├── Pages/
│   ├── Index.razor          # Página principal con lista de eventos
│   ├── Register.razor       # Formulario de registro
│   └── Attendance.razor     # Página de eventos registrados
├── Services/
│   └── SessionService.cs    # Servicio de gestión de sesión
└── Shared/
    └── NavMenu.razor        # Menú de navegación
```

## 🚀 Instalación y Ejecución

1. **Prerrequisitos**
   ```bash
   # Instalar .NET SDK 10 o superior
   dotnet --version  # Verificar instalación
   ```

2. **Clonar el Repositorio**
   ```bash
   git clone https://github.com/soufian3raki/EventEase-Event-Management-Application-in-Blazor.git
   cd EventEase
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

## 🤝 Contribución

Las contribuciones son bienvenidas. Por favor, sigue estos pasos:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## 👤 Autor

**Soufiane**
- GitHub: [@soufian3raki](https://github.com/soufian3raki)

---

Desarrollado con ❤️ y Blazor
