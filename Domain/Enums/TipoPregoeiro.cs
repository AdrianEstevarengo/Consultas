using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum TipoPregoeiro
    {
        [Display(Name = "Pregoeiro")] Pregoeiro,
        [Display(Name = "Pregoeiro Substituto")] PregoeiroSubstituto,
    }
}