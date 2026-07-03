import { useEffect, useState } from "react";
import { api } from "../api";
import type { Pessoa, Transacao, TipoTransacao } from "../types";

interface Props {
  /** Muda sempre que a lista de pessoas é alterada em outra aba, disparando um novo carregamento. */
  pessoasVersion: number;
}

/**
 * Aba de "Cadastro de Transações": permite criar e listar transações (receita/despesa).
 * Regra de negócio replicada também no front-end (como ajuda visual, mas a validação
 * definitiva sempre ocorre no back-end): se a pessoa selecionada for menor de 18 anos,
 * o tipo é travado em "Despesa".
 */
export default function TransacoesTab({ pessoasVersion }: Props) {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<TipoTransacao>("Despesa");
  const [pessoaId, setPessoaId] = useState("");
  const [erro, setErro] = useState<string | null>(null);
  const [carregando, setCarregando] = useState(false);

  const carregarPessoas = async () => setPessoas(await api.listarPessoas());
  const carregarTransacoes = async () => setTransacoes(await api.listarTransacoes());

  useEffect(() => {
    carregarPessoas();
  }, [pessoasVersion]);

  useEffect(() => {
    carregarTransacoes();
  }, []);

  const pessoaSelecionada = pessoas.find((p) => p.id === pessoaId);
  const pessoaMenorDeIdade = pessoaSelecionada ? pessoaSelecionada.idade < 18 : false;

  // Se a pessoa selecionada for menor de idade, força o tipo para Despesa.
  useEffect(() => {
    if (pessoaMenorDeIdade) {
      setTipo("Despesa");
    }
  }, [pessoaMenorDeIdade]);

  const handleCriar = async (e: React.FormEvent) => {
    e.preventDefault();
    setErro(null);

    const valorNumero = Number(valor);
    if (!descricao.trim()) {
      setErro("Informe a descrição.");
      return;
    }
    if (!valorNumero || valorNumero <= 0) {
      setErro("Informe um valor maior que zero.");
      return;
    }
    if (!pessoaId) {
      setErro("Selecione uma pessoa.");
      return;
    }

    setCarregando(true);
    try {
      await api.criarTransacao(descricao.trim(), valorNumero, tipo, pessoaId);
      setDescricao("");
      setValor("");
      await carregarTransacoes();
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : "Erro ao cadastrar transação.");
    } finally {
      setCarregando(false);
    }
  };

  return (
    <div className="card">
      <h2>Cadastro de Transações</h2>

      <form className="form-column" onSubmit={handleCriar}>
        <div className="form-row">
          <select value={pessoaId} onChange={(e) => setPessoaId(e.target.value)}>
            <option value="">Selecione a pessoa</option>
            {pessoas.map((p) => (
              <option key={p.id} value={p.id}>
                {p.nome} ({p.idade} anos)
              </option>
            ))}
          </select>

          <select
            value={tipo}
            onChange={(e) => setTipo(e.target.value as TipoTransacao)}
            disabled={pessoaMenorDeIdade}
          >
            <option value="Despesa">Despesa</option>
            <option value="Receita">Receita</option>
          </select>
        </div>

        {pessoaMenorDeIdade && (
          <p className="aviso">
            Pessoa menor de idade: apenas transações do tipo Despesa são permitidas.
          </p>
        )}

        <div className="form-row">
          <input
            type="text"
            placeholder="Descrição"
            value={descricao}
            onChange={(e) => setDescricao(e.target.value)}
          />
          <input
            type="number"
            placeholder="Valor"
            value={valor}
            onChange={(e) => setValor(e.target.value)}
            min={0}
            step="0.01"
          />
          <button type="submit" disabled={carregando}>
            Adicionar
          </button>
        </div>
      </form>

      {erro && <p className="erro">{erro}</p>}

      <table>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Descrição</th>
            <th>Tipo</th>
            <th>Valor</th>
          </tr>
        </thead>
        <tbody>
          {transacoes.map((t) => (
            <tr key={t.id}>
              <td>{t.pessoaNome}</td>
              <td>{t.descricao}</td>
              <td className={t.tipo === "Receita" ? "receita" : "despesa"}>{t.tipo}</td>
              <td>
                {Number(t.valor).toLocaleString("pt-BR", {
                  style: "currency",
                  currency: "BRL",
                })}
              </td>
            </tr>
          ))}
          {transacoes.length === 0 && (
            <tr>
              <td colSpan={4}>Nenhuma transação cadastrada.</td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}
