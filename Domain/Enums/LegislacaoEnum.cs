using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum LegislacaoEnum
    {
        [Display(Name = "14.133/2021")] L14133,
        [Display(Name = "8.666/1993")] L8666,
    }
}