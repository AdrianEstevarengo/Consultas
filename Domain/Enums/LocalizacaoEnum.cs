using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum LocalizacaoEnum
    {
        [Display(Name = "Interno")]
        Interno,

        [Display(Name = "Externo")]
        Externo,

        [Display(Name = "Finalizado")]
        Finalizado,
    }
}