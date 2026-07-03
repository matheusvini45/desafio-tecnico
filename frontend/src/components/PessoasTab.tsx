import { useEffect, useState } from "react";
import { api } from "../api";
import type { Pessoa } from "../types";

interface Props {
  /** Chamado sempre que uma pessoa é criada ou deletada, para outras abas se atualizarem. */
  onChange: () => void;
}

/**
 * Aba de "Cadastro de Pessoas": permite criar, listar e excluir pessoas.
 * Ao excluir uma pessoa, um aviso é exibido informando que as transações
 * associadas também serão removidas (regra de negócio implementada no back-end).
 */
export default function PessoasTab({ onChange }: Props) {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");
  const [erro, setErro] = useState<string | null>(null);
  const [carregando, setCarregando] = useState(false);

  const carregarPessoas = async () => {
    try {
      setPessoas(await api.listarPessoas());
    } catch {
      setErro("Não foi possível carregar as pessoas.");
    }
  };

  useEffect(() => {
    carregarPessoas();
  }, []);

  const handleCriar = async (e: React.FormEvent) => {
    e.preventDefault();
    setErro(null);

    const idadeNumero = Number(idade);
    if (!nome.trim()) {
      setErro("Informe o nome.");
      return;
    }
    if (!Number.isInteger(idadeNumero) || idadeNumero < 0) {
      setErro("Informe uma idade válida.");
      return;
    }

    setCarregando(true);
    try {
      await api.criarPessoa(nome.trim(), idadeNumero);
      setNome("");
      setIdade("");
      await carregarPessoas();
      onChange();
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : "Erro ao cadastrar pessoa.");
    } finally {
      setCarregando(false);
    }
  };

  const handleDeletar = async (id: string) => {
    const confirmar = window.confirm(
      "Excluir esta pessoa também apagará todas as suas transações. Deseja continuar?"
    );
    if (!confirmar) return;

    setErro(null);
    try {
      await api.deletarPessoa(id);
      await carregarPessoas();
      onChange();
    } catch (e: unknown) {
      setErro(e instanceof Error ? e.message : "Erro ao excluir pessoa.");
    }
  };

  return (
    <div className="card">
      <h2>Cadastro de Pessoas</h2>

      <form className="form-row" onSubmit={handleCriar}>
        <input
          type="text"
          placeholder="Nome"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
        />
        <input
          type="number"
          placeholder="Idade"
          value={idade}
          onChange={(e) => setIdade(e.target.value)}
          min={0}
        />
        <button type="submit" disabled={carregando}>
          Adicionar
        </button>
      </form>

      {erro && <p className="erro">{erro}</p>}

      <table>
        <thead>
          <tr>
            <th>Nome</th>
            <th>Idade</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {pessoas.map((p) => (
            <tr key={p.id}>
              <td>{p.nome}</td>
              <td>
                {p.idade}
                {p.idade < 18 ? " (menor de idade)" : ""}
              </td>
              <td>
                <button className="btn-danger" onClick={() => handleDeletar(p.id)}>
                  Excluir
                </button>
              </td>
            </tr>
          ))}
          {pessoas.length === 0 && (
            <tr>
              <td colSpan={3}>Nenhuma pessoa cadastrada.</td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}
