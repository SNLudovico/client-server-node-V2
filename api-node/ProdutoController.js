const ProdutoService = require('./ProdutoService');

class ProdutoController {
    async listar(req, res) {
        try {
            const produtos = await ProdutoService.listarTodosProdutos();
            res.status(200).json(produtos);
        } catch (error) {
            res.status(500).json({ message: "Erro ao listar: " + error.message });
        }
    }

    async cadastrar(req, res) {
        try {
            const { descricao, quantidade, preco } = req.body;
            const id = await ProdutoService.cadastrarNovoProduto(descricao, quantidade, preco);
            res.status(201).json({ message: "Produto salvo!", id });
        } catch (error) {
            res.status(500).json({ message: "Erro ao salvar: " + error.message });
        }
    }

    async atualizar(req, res) {
        try {
            const { id } = req.params;
            const { descricao, quantidade, preco } = req.body;
            const ok = await ProdutoService.atualizarProduto(id, descricao, quantidade, preco);
            ok ? res.status(200).json({ message: "Atualizado!" }) : res.status(404).json({ message: "Não encontrado" });
        } catch (error) {
            res.status(500).json({ message: "Erro ao atualizar: " + error.message });
        }
    }

    async deletar(req, res) {
        try {
            const { id } = req.params;
            const ok = await ProdutoService.excluirProduto(id);
            ok ? res.status(200).json({ message: "Excluído!" }) : res.status(404).json({ message: "Não encontrado" });
        } catch (error) {
            res.status(500).json({ message: "Erro ao excluir: " + error.message });
        }
    }
}

module.exports = new ProdutoController();