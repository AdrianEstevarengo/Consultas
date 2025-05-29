using System.ComponentModel.DataAnnotations;
using AionRhC_.Models.ViewModels;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Aion.ViewModels
{
    public class ProcessoAgendaViewModel
    {
        public ProcessoAgendaViewModel()
        {
            Id = Guid.NewGuid();
            DataCriacao = DateTime.Now;
        }

        public Guid Id { get; set; }

        [Display(Name = "Numero De Processo")]
        public string NumeroProcesso { get; set; } = string.Empty;
        [Display(Name = "Unidade Gestora")]
        public int UnidadeGestoraId { get; set; }
        [Display(Name = "Prioridade")]
        public bool Prioridade { get; set; }
        public string? IdPrioridade { get; set; }
        public MotivoPrioridadeEnum? MotivoPrioridade { get; set; }
        [Display(Name = "Data De Conclusão Interna")]
        public DateTime? DataConclusaoInterna { get; set; }
        [Display(Name = "Data De Conclusão Externa")]
        public DateTime? DataConclusaoExterna { get; set; }
        [Display(Name = "Data De Previsão")]
        public DateTime? DataPrevisao { get; set; }
        [Display(Name = "Data De Criação")]
        public DateTime DataCriacao { get; set; }
        [Display(Name = "Situação")]
        public SituacaoAtividadeEnum Situacao { get; set; }
        [Display(Name = "Objeto")]
        public string Objeto { get; set; }
        public SubObjetoAtividadeEnum? Temas { get; set; }
    }
}
