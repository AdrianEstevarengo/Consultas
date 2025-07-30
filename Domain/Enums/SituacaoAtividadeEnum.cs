using System.ComponentModel.DataAnnotations;

namespace Domain.Enums
{
    public enum SituacaoAtividadeEnum
    {
        [Display(Name = "Em andamento")]
        Andamento,

        [Display(Name = "Nenhuma proposta recebida")]
        Deserto,

        [Display(Name = "Finalizado com sucesso")]
        Exito,

        [Display(Name = "Parcialmente finalizado")]
        Finalizado_parcial,

        [Display(Name = "Nenhuma proposta válida")]
        Fracassado,

        [Display(Name = "Etapa anterior reaberta")]
        Retorno_de_fase,

        [Display(Name = "Cancelado oficialmente")]
        Revogado,

        [Display(Name = "Temporariamente suspenso")]
        Suspenso,

        [Display(Name = "Termo de Encerramento")]
        Termo_de_Encerramento,
    }
}                                   