using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum MotivoPrioridadeEnum
    {
        [Display(Name = "Evento")] Evento,
        [Display(Name = "Pedido da unidade")] PedidoUnidade
    }
}