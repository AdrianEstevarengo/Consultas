using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum FuncionarioClassificacaoEnum
    {
        [Display(Name = "Pregoeiro")]
        Pregoeiro,
        [Display(Name = "Pregoeiro Substituto")]
        PregoeiroSubstituto,
        [Display(Name = "Fiscal Contrato")]
        FiscalContrato,
        [Display(Name = "Responsavel Contrato")]
        ResponsavelContrato,
    }
}