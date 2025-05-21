using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum GrauAtendimentoEnum
    {
        [Display(Name = "Urgente")] Urgente,
        [Display(Name = "Médio")] Medio,
        [Display(Name = "Normal")] Normal
    }
}