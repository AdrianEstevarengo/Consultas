using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum MotivoSubstituicao
    {
        [Display(Name = "Férias")]
        Ferias,

        [Display(Name = "Licença")]
        Licenca,
        Recesso,
        Atestado,

        [Display(Name = "Capacitação")]
        Capacitacao
    }
}
