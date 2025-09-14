using System;
using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede tener más de 100 caracteres")]
        public string Title { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string Description { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        public string Location { get; set; }

        public int MaxAttendees { get; set; }
        
        public int CurrentAttendees { get; set; }

        public bool IsFullyBooked => CurrentAttendees >= MaxAttendees;
    }
}
