import type { Pessoa, Transacao, TipoTransacao, TotaisResponse } from "./types";

// URL base da API .NET. Ajuste caso a API rode em outra porta/endereço.
const API_BASE_URL = "http://localhost:5000/api";

/**
 * Trata a resposta HTTP de forma padronizada:
 * - Se a resposta não for OK, lança um erro com a mensagem vinda do back-end
 *   (as validações de regras de negócio retornam texto explicativo no corpo).
 * - Se for 204 (No Content, usado no delete), retorna undefined.
 * - Caso contrário, converte o corpo para JSON.
 */
async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const mensagem = await response.text();
    throw new Error(mensagem || `Erro na requisição (status ${response.status}).`);
  }
  if (response.status === 204) {
    return undefined as T;
  }
  return response.json() as Promise<T>;
}

export const api = {
  // ---------------- Pessoas ----------------

  listarPessoas: (): Promise<Pessoa[]> =>
    fetch(`${API_BASE_URL}/pessoas`).then((r) => handleResponse<Pessoa[]>(r)),

  criarPessoa: (nome: string, idade: number): Promise<Pessoa> =>
    fetch(`${API_BASE_URL}/pessoas`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ nome, idade }),
    }).then((r) => handleResponse<Pessoa>(r)),

  deletarPessoa: (id: string): Promise<void> =>
    fetch(`${API_BASE_URL}/pessoas/${id}`, { method: "DELETE" }).then((r) =>
      handleResponse<void>(r)
    ),

  // ---------------- Transações ----------------

  listarTransacoes: (): Promise<Transacao[]> =>
    fetch(`${API_BASE_URL}/transacoes`).then((r) => handleResponse<Transacao[]>(r)),

  criarTransacao: (
    descricao: string,
    valor: number,
    tipo: TipoTransacao,
    pessoaId: string
  ): Promise<Transacao> =>
    fetch(`${API_BASE_URL}/transacoes`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ descricao, valor, tipo, pessoaId }),
    }).then((r) => handleResponse<Transacao>(r)),

  // ---------------- Totais ----------------

  obterTotais: (): Promise<TotaisResponse> =>
    fetch(`${API_BASE_URL}/totais`).then((r) => handleResponse<TotaisResponse>(r)),
};
