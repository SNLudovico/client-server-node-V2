const db = require('./Database'); // Importa a conexão com o banco

class ClienteController {
    
    // Listar todos os clientes
    async listar(req, res) {
        try {
            const [rows] = await db.query('SELECT * FROM clientes');
            res.status(200).json(rows);
        } catch (error) {
            res.status(500).json({ error: "Erro ao listar clientes: " + error.message });
        }
    }

    // Cadastrar novo cliente
    async cadastrar(req, res) {
        const { nome, cpj_cnpj, telefone, endereco } = req.body; // Campos conforme o DER
        try {
            const sql = 'INSERT INTO clientes (nome, cpj_cnpj, telefone, endereco) VALUES (?, ?, ?, ?)';
            const values = [nome, cpj_cnpj, telefone, endereco];
            const [result] = await db.query(sql, values);
            res.status(201).json({ id: result.insertId, message: "Cliente cadastrado com sucesso." });
        } catch (error) {
            res.status(500).json({ error: "Erro ao cadastrar cliente: " + error.message });
        }
    }

    // Atualizar cliente existente
    async atualizar(req, res) {
        const { id } = req.params;
        const { nome, cpj_cnpj, telefone, endereco } = req.body;
        try {
            const sql = 'UPDATE clientes SET nome = ?, cpj_cnpj = ?, telefone = ?, endereco = ? WHERE id = ?';
            const values = [nome, cpj_cnpj, telefone, endereco, id];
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