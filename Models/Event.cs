using System;
using System.ComponentModel.DataAnnotations;

namespace EventGest.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede tener más de 100 caracteres")]
        public string Title { get; set; } = string.Empty;   // ← Inicializado

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string Description { get; set; } = string.Empty;  // ← Inicializado

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria")]
         public DateTime EventTime { get; set; }

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        public string Location { get; set; } = string.Empty;   // ← Inicializado

        public int MaxAttendees { get; set; }
        
        public int CurrentAttendees { get; set; }

        [Url(ErrorMessage = "Debe ser una URL válida")]
        public string Url { get; set; } = string.Empty;   // ← Inicializado

        public bool IsFullyBooked => CurrentAttendees >= MaxAttendees;
    }
}
