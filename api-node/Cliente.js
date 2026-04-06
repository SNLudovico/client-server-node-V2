class Cliente {
    constructor(id, nome, cpf_cnpj, telefone, endereco) {
        this.id = id;
        this.nome = nome;
        this.cpf_cnpj = cpf_cnpj;
        this.telefone = telefone;
        this.endereco = endereco;
    }
}

module.exports = Cliente;