const ProdutoRepository = require('./ProdutoRepository');

class ProdutoService {
    async listarTodosProdutos() {
        return await ProdutoRepository.listarTodos();
    }

    async cadastrarNovoProduto(descricao, quantidade, preco) {
        return await ProdutoRepository.salvar(descricao, quantidade, preco);
    }

    async atualizarProduto(id, descricao, quantidade, preco) {
        return await ProdutoRepository.atualizar(id, descricao, quantidade, preco);
    }

    async excluirProduto(id) {
        return await ProdutoRepository.excluir(id);
    }
}

module.exports = new ProdutoService();