const db = require('./Database');
const Produto = require('./Produto');

class ProdutoRepository {
    async listarTodos() {
        const sql = "SELECT id, data_cadastro, descricao, quantidade, preco FROM produtos";
        const [rows] = await db.execute(sql);
        
        // Mapeia as linhas do banco para instâncias da classe Produto na ordem correta
        return rows.map(p => new Produto(
            p.id, 
            p.data_cadastro, 
            p.descricao, 
            p.valor, 
            p.quantidade
        ));
    }

    async salvar(descricao, quantidade, preco) {
        // data_cadastro é gerado automaticamente pelo MySQL (DEFAULT CURRENT_TIMESTAMP)
        const sql = "INSERT INTO produtos (descricao, quantidade, preco) VALUES (?, ?, ?)";
        const [result] = await db.execute(sql, [descricao, quantidade, preco]);
        return result.insertId;
    }

    async atualizar(id, descricao, quantidade, preco) {
        const sql = "UPDATE produtos SET descricao = ?, quantidade = ?, preco = ? WHERE id = ?";
        const [result] = await db.execute(sql, [descricao, quantidade, preco, id]);
        return result.affectedRows > 0;
    }

    async excluir(id) {
        const sql = "DELETE FROM produtos WHERE id = ?";
        const [result] = await db.execute(sql, [id]);
        return result.affectedRows > 0;
    }
}

module.exports = new ProdutoRepository();