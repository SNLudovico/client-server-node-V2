const express = require('express');
const AuthController = require('./AuthController');
const ProdutoController = require('./ProdutoController');
const ClienteController = require('./ClienteController');

const app = express();
app.use(express.json());
//####################################################################
// Módulo Login
app.post('/login', (req, res) => AuthController.login(req, res));

//####################################################################
// Módulo usuários (Acesso restrito a Gerentes)
app.get('/usuarios', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => AuthController.listar(req, res));
app.post('/usuarios', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => AuthController.cadastrar(req, res));
app.put('/usuarios/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => AuthController.atualizar(req, res));
app.delete('/usuarios/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => AuthController.deletar(req, res));

//###################################################################
// Módulo produtos (Acesso restrito a Gerentes)
app.get('/produtos', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ProdutoController.listar(req, res));
app.post('/produtos', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ProdutoController.cadastrar(req, res));
app.put('/produtos/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ProdutoController.atualizar(req, res));
app.delete('/produtos/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ProdutoController.deletar(req, res));

//###################################################################
// Módulo clientes (Acesso restrito a Gerentes)
app.get('/clientes', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ClienteController.listar(req, res));
app.post('/clientes', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ClienteController.cadastrar(req, res));
app.put('/clientes/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ClienteController.atualizar(req, res));
app.delete('/clientes/:id', AuthController.verificarToken, AuthController.autorizarGerente, (req, res) => ClienteController.deletar(req, res));
//Api
app.listen(3000, '0.0.0.0', () => {
    console.log("Servidor rodando na porta 3000");
});