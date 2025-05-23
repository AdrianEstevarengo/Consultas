using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum SubObjetoAtividadeEnum
    {
        [Display(Name = "Rondônia Rural Show")]
        Rondônia_Rural_Show,

        [Display(Name = "Merenda Escolar")]
        Merenda_Escolar,

        [Display(Name = "JOER")]
        JOER,

        [Display(Name = "JIR")]
        JIR,
    }
}