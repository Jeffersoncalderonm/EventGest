using System.Collections.Generic;
using System.Threading.Tasks;
using EventGest.Models;

namespace EventGest.Services
{
    public interface ISessionService
    {
        Task<string> GetUserNameAsync();
        Task SetUserNameAsync(string name);
        Task<List<Event>> GetRegisteredEventsAsync();
        Task RegisterForEventAsync(Event evt);
        Task<bool> IsRegisteredForEventAsync(int eventId);
    }

    public class SessionService : ISessionService
    {
        private string _userName = string.Empty;   // ← Inicializado para evitar null
        private readonly List<Event> _registeredEvents = new();

        public Task<string> GetUserNameAsync()
        {
            return Task.FromResult(_userName);
        }

        public Task SetUserNameAsync(string name)
        {
            _userName = name;
            return Task.CompletedTask;
        }

        public Task<List<Event>> GetRegisteredEventsAsync()
        {
            return Task.FromResult(_registeredEvents);
        }

        public Task RegisterForEventAsync(Event evt)
        {
            if (!_registeredEvents.Exists(e => e.Id == evt.Id))
            {
                _registeredEvents.Add(evt);
            }
            return Task.CompletedTask;
        }

        public Task<bool> IsRegisteredForEventAsync(int eventId)
        {
            return Task.FromResult(_registeredEvents.Exists(e => e.Id == eventId));
        }
    }
}

