class Produto {
    constructor(id, data_cadastro, descricao, quantidade, preco) {
        this.id = id;
        this.data_cadastro = data_cadastro;
        this.descricao = descricao;
        this.quantidade = quantidade;
        this.preco = preco;       
    }
}

module.exports = Produto;