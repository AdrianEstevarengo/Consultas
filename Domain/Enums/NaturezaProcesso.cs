using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum ClasseObjetoEnum
    {
        [Display(Name = "Educação")]
        ProcessosEducacionais,

        [Display(Name = "Especiais")]
        ProcessosEspeciais,

        [Display(Name = "Obras e Infrastrutura")]
        ProcessosObrasInfraestrutura,

        [Display(Name = "Saúde")]
        ProcessosSaude,

        [Display(Name = "Segurança")]
        ProcessosSeguranca,

        [Display(Name = "Outros")]
        ProcessosGenericos
    }
}
