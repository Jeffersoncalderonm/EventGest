using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventGest.Models;

namespace EventGest.Services
{
    public class EventService
    {
        // Lista de eventos en memoria
        private readonly List<Event> _events = new();

        // Retorna todos los eventos
        public Task<IReadOnlyList<Event>> GetAllEventsAsync() =>
            Task.FromResult((IReadOnlyList<Event>)_events.AsReadOnly());

        // Agregar un nuevo evento
        public Task AddEventAsync(Event newEvent)
        {
            // Si no tiene Id, asigna uno automáticamente
            if (newEvent.Id == 0)
            {
                int nextId = _events.Count > 0 ? _events.Max(e => e.Id) + 1 : 1;
                newEvent.Id = nextId;
            }

            _events.Add(newEvent);
            return Task.CompletedTask;
        }

        // Obtener un evento por Id
        public Task<Event?> GetEventByIdAsync(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(ev);
        }

        // Eliminar un evento por Id
        public Task<bool> RemoveEventAsync(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev != null)
            {
                _events.Remove(ev);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        // Editar un evento existente
        public Task<bool> UpdateEventAsync(Event updatedEvent)
        {
            var existingEvent = _events.FirstOrDefault(e => e.Id == updatedEvent.Id);
            if (existingEvent != null)
            {
                existingEvent.Title = updatedEvent.Title;
                existingEvent.Description = updatedEvent.Description;
                existingEvent.Date = updatedEvent.Date;
                existingEvent.EventTime = updatedEvent.EventTime;
                existingEvent.Location = updatedEvent.Location;
                existingEvent.MaxAttendees = updatedEvent.MaxAttendees;
                existingEvent.CurrentAttendees = updatedEvent.CurrentAttendees;
                existingEvent.Url = updatedEvent.Url;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}

