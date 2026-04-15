const db = require('./Database'); // Importa a conexão com o banco

class ClienteController {
    
    // Método PRIVADO para validar CPF (acessível apenas dentro desta classe)
    #validarCPF(cpf) {
        // Remove caracteres não numéricos
        cpf = cpf.replace(/[^\d]+/g, '');

        // Verifica se tem 11 dígitos ou se todos os dígitos são iguais
        if (cpf.length !== 11 || !!cpf.match(/(\d)\1{10}/)) return false;

        const cpfDigitos = cpf.split('').map(el => +el);

        const calcularDigito = (contagemRegressiva) => {
            const soma = cpfDigitos
                .slice(0, contagemRegressiva - 1)
                .reduce((acc, curr, index) => acc + (curr * (contagemRegressiva - index)), 0);
            
            const resto = (soma * 10) % 11;
            return resto === 10 || resto === 11 ? 0 : resto;
        };

        const digito1 = calcularDigito(10);
        const digito2 = calcularDigito(11);

        return digito1 === cpfDigitos[9] && digito2 === cpfDigitos[10];
    }

    // Listar todos os clientes
    async listar(req, res) {
        try {
            const [rows] = await db.query('SELECT * FROM clientes');
            res.status(200).json(rows);
        } catch (error) {
            res.status(500).json({ error: "Erro ao listar clientes: " + error.message });
        }
    }

    // Cadastrar novo cliente com validação privada
    async cadastrar(req, res) {
        const { nome, cpf_cnpj, telefone, endereco } = req.body;

        // Chamada do método privado usando o prefixo #
        if (!this.#validarCPF(cpf_cnpj)) {
            return res.status(400).json({ error: "CPF inválido." });
        }

        try {
            const sql = 'INSERT INTO clientes (nome, cpf_cnpj, telefone, endereco) VALUES (?, ?, ?, ?)';
            const values = [nome, cpf_cnpj, telefone, endereco];
            const [result] = await db.query(sql, values);
            res.status(201).json({ id: result.insertId, message: "Cliente cadastrado com sucesso." });
        } catch (error) {
            res.status(500).json({ error: "Erro ao cadastrar cliente: " + error.message });
        }
    }

    // Atualizar cliente existente com validação privada
    async atualizar(req, res) {
        const { id } = req.params;
        const { nome, cpf_cnpj, telefone, endereco } = req.body;

        if (!this.#validarCPF(cpf_cnpj)) {
            return res.status(400).json({ error: "CPF inválido." });
        }

        try {
            const sql = 'UPDATE clientes SET nome = ?, cpf_cnpj = ?, telefone = ?, endereco = ? WHERE id = ?';
            const values = [nome, cpf_cnpj, telefone, endereco, id];
            const [result] = await db.query(sql, values);

            if (result.affectedRows === 0) {
                return res.status(404).json({ message: "Cliente não encontrado." });
            }
            res.status(200).json({ message: "Cliente atualizado com sucesso." });
        } catch (error) {
            res.status(500).json({ error: "Erro ao atualizar cliente: " + error.message });
        }
    }

    // Deletar cliente
    async deletar(req, res) {
        const { id } = req.params;
        try {
            const [result] = await db.query('DELETE FROM clientes WHERE id = ?', [id]);
            if (result.affectedRows === 0) {
                return res.status(404).json({ message: "Cliente não encontrado." });
            }
            res.status(200).json({ message: "Cliente removido com sucesso." });
        } catch (error) {
            res.status(500).json({ error: "Erro ao remover cliente: " + error.message });
        }
    }
}

module.exports = new ClienteController();