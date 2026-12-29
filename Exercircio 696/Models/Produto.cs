using System;
using System.Collections.Generic;
using System.Text;

namespace Exercircio_696.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public decimal Preco { get; set; }

        public int Sku { get; set; }

        public double Altura { get; set; }

        public double Largura { get; set; }

        public double Comprimento { get; set; }
    }
}
