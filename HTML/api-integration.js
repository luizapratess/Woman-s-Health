// ==========================================
// API Integration for Woman's Health
// ==========================================

const API_CONFIG = {
    BASE_URL: 'http://localhost:5241/api',
    TOKEN_KEY: 'womans_health_token',
    USER_KEY: 'womans_health_user'
};

// ==========================================
// Utility Functions
// ==========================================

function getToken() {
    return localStorage.getItem(API_CONFIG.TOKEN_KEY);
}

function saveToken(token) {
    localStorage.setItem(API_CONFIG.TOKEN_KEY, token);
}

function getUser() {
    const userStr = localStorage.getItem(API_CONFIG.USER_KEY);
    return userStr ? JSON.parse(userStr) : null;
}

function saveUser(user) {
    localStorage.setItem(API_CONFIG.USER_KEY, JSON.stringify(user));
}

function clearAuth() {
    localStorage.removeItem(API_CONFIG.TOKEN_KEY);
    localStorage.removeItem(API_CONFIG.USER_KEY);
}

function isAuthenticated() {
    return !!getToken();
}

// ==========================================
// API Calls
// ==========================================

// Cadastro de Cliente
async function cadastrarCliente(dados) {
    try {
        const response = await fetch(`${API_CONFIG.BASE_URL}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                nome: dados.nome,
                email: dados.email,
                cpf: dados.cpf,
                telefone: dados.telefone,
                dataNascimento: dados.dataNascimento,
                password: dados.password
            })
        });

        const result = await response.json();

        if (response.ok) {
            saveToken(result.token);
            saveUser({
                id: result.clienteId,
                nome: result.nome,
                email: result.email
            });
            return { success: true, data: result };
        } else {
            return { success: false, error: result.message || 'Erro ao cadastrar' };
        }
    } catch (error) {
        console.error('Erro ao cadastrar:', error);
        return { success: false, error: 'Erro ao conectar com o servidor' };
    }
}

// Login de Cliente
async function fazerLogin(email, password) {
    try {
        const response = await fetch(`${API_CONFIG.BASE_URL}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ email, password })
        });

        const result = await response.json();

        if (response.ok) {
            saveToken(result.token);
            saveUser({
                id: result.clienteId,
                nome: result.nome,
                email: result.email
            });
            return { success: true, data: result };
        } else {
            return { success: false, error: result.message || 'Credenciais inválidas' };
        }
    } catch (error) {
        console.error('Erro ao fazer login:', error);
        return { success: false, error: 'Erro ao conectar com o servidor' };
    }
}

// Criar Agendamento
async function criarAgendamento(dados) {
    const token = getToken();
    if (!token) {
        return { success: false, error: 'Você precisa fazer login primeiro' };
    }

    try {
        const payload = {
            tipoExame: dados.tipoExame,
            dataHora: dados.dataHora,
            observacoes: dados.observacoes || ''
        };

        console.log('📤 Enviando agendamento:', payload);
        console.log('🔑 Token:', token.substring(0, 20) + '...');

        const response = await fetch(`${API_CONFIG.BASE_URL}/agendamentos`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(payload)
        });

        console.log('📥 Status da resposta:', response.status);

        const responseText = await response.text();
        console.log('📥 Resposta do servidor:', responseText);

        let result;
        try {
            result = JSON.parse(responseText);
        } catch {
            result = { message: responseText };
        }

        if (response.ok) {
            return { success: true, data: result };
        } else {
            if (response.status === 401) {
                clearAuth();
                return { success: false, error: 'Sessão expirada. Faça login novamente.' };
            }
            console.error('❌ Erro da API:', result);
            return { success: false, error: result.message || result.error || 'Erro ao criar agendamento' };
        }
    } catch (error) {
        console.error('❌ Erro ao criar agendamento:', error);
        return { success: false, error: 'Erro ao conectar com o servidor: ' + error.message };
    }
}

// Listar Agendamentos
async function listarAgendamentos() {
    const token = getToken();
    if (!token) {
        return { success: false, error: 'Você precisa fazer login primeiro' };
    }

    try {
        const response = await fetch(`${API_CONFIG.BASE_URL}/agendamentos`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (response.ok) {
            return { success: true, data: result };
        } else {
            if (response.status === 401) {
                clearAuth();
                return { success: false, error: 'Sessão expirada. Faça login novamente.' };
            }
            return { success: false, error: 'Erro ao listar agendamentos' };
        }
    } catch (error) {
        console.error('Erro ao listar agendamentos:', error);
        return { success: false, error: 'Erro ao conectar com o servidor' };
    }
}

// Cancelar Agendamento
async function cancelarAgendamento(agendamentoId) {
    const token = getToken();
    if (!token) {
        return { success: false, error: 'Você precisa fazer login primeiro' };
    }

    try {
        const response = await fetch(`${API_CONFIG.BASE_URL}/agendamentos/${agendamentoId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        if (response.ok) {
            return { success: true };
        } else {
            if (response.status === 401) {
                clearAuth();
                return { success: false, error: 'Sessão expirada. Faça login novamente.' };
            }
            return { success: false, error: 'Erro ao cancelar agendamento' };
        }
    } catch (error) {
        console.error('Erro ao cancelar agendamento:', error);
        return { success: false, error: 'Erro ao conectar com o servidor' };
    }
}

// Listar Prontuários
async function listarProntuarios() {
    const token = getToken();
    if (!token) {
        return { success: false, error: 'Você precisa fazer login primeiro' };
    }

    try {
        const response = await fetch(`${API_CONFIG.BASE_URL}/prontuarios`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (response.ok) {
            return { success: true, data: result };
        } else {
            if (response.status === 401) {
                clearAuth();
                return { success: false, error: 'Sessão expirada. Faça login novamente.' };
            }
            return { success: false, error: 'Erro ao listar prontuários' };
        }
    } catch (error) {
        console.error('Erro ao listar prontuários:', error);
        return { success: false, error: 'Erro ao conectar com o servidor' };
    }
}

// Fazer Logout
function fazerLogout() {
    clearAuth();
    return { success: true };
}

// ==========================================
// Export functions (se usar módulos)
// ==========================================

// Se não usar módulos ES6, as funções já estão disponíveis globalmente
