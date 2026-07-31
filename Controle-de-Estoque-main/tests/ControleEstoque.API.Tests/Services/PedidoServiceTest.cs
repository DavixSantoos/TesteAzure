using ControleEstoque.API.Data;
using ControleEstoque.API.Models;
using ControleEstoque.API.Services;
using Microsoft.EntityFrameworkCore;

namespace ControleEstoque.API.Tests.Services
{
    public class PedidoServiceTest
    {
        private static AppDbContext CreateContext(string databaseName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CriarPedidoAsync_ComEstoqueSuficiente_DeveCriarPedidoEDeduzirEstoque()
        {
            // Arrange: Popular o banco em memória com cliente, forma de pagamento e prodtuo (estoque = 10)
            using var context = CreateContext(Guid.NewGuid().ToString());
            var service = new PedidoService(context);
            var cliente = new Cliente() { Id = 1, Email = "cliente@mail.com", Perfil = PerfilUsuario.Cliente };
            var formaPagamento = new FormaPagamento() { Id = 1, Nome = "Barra de Ouro", Ativo = true };
            var produto = new Produto() { Id = 1, Nome = "sofa-cama", FornecedorId = 1, QuantidadeEstoque = 10 };

            context.Clientes.Add(cliente);
            context.FormasPagamento.Add(formaPagamento);
            context.Produtos.Add(produto);
            await context.SaveChangesAsync();

            var itens = new List<ItemPedido> { new ItemPedido { ProdutoId = produto.Id, Quantidade = 3 } };

            // Act: Cria pedido compondo 3 unidades do produto
            var pedido = await service.CriarPedidoAsync(cliente.Id, formaPagamento.Id, itens);

            // Assert: Valida que o pedido foi criado e o estoque foi reduzido de 10 para 7
            Assert.NotNull(pedido);
            Assert.Equal("Aberto", pedido.Status);

            var produtoNoBanco = await context.Produtos.FindAsync(produto.Id);
            Assert.NotNull(produtoNoBanco);
            Assert.Equal(7, produtoNoBanco.QuantidadeEstoque);
        }
    }
}
