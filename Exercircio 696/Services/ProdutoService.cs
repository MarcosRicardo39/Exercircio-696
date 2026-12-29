using Exercircio_696.Models.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exercircio_696.Services
{
    public class ProdutoService:ProdutoDto
    {
        
        public ProdutoService(int id, string nome, decimal preco)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
        }


    }
}
