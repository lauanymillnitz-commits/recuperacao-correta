using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AULA_25._06.Models;

namespace AULA_25._06.Services
{
    public class BancadaState
    {
        // Guarda sempre a ÚLTIMA leitura recebida do sensor
        public EstadoBancada Atual { get; set; } = new EstadoBancada();
    }
}