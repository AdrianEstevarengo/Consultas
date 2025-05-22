using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;

namespace Domain.DTOs
{
    public class AnexoDuploDto
    {
        public AnexoDuploDto()
        {
            AnexoAlterado = new Anexo();
            AnexoOriginal = new Anexo();
        }

        public Anexo AnexoOriginal { get; set; }
        public Anexo AnexoAlterado { get; set; }
    }
}