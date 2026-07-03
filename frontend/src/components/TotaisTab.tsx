import { useEffect, useState } from "react";
import { api } from "../api";
import type { TotaisResponse } from "../types";

function formatarMoeda(valor: number) {
  return valor.toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
}

/**
 * Aba de "Consulta de Totais": lista cada pessoa cadastrada com seu total de
 * receitas, despesas e saldo, e exibe o total geral (soma de todas as pessoas) no rodapé.
 */
export default function TotaisTab() {
  const [totais, setTotais] = useState<TotaisResponse | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  const carregar = async () => {
    try {
      setTotais(await api.obterTotais());
    } catch {
      setErro("Não foi possível carregar os totais.");
    }
  };

  useEffect(() => {
    carregar();
  }, []);

  if (erro) return <p className="erro">{erro}</p>;
  if (!totais) return <p>Carregando...</p>;

  return (
    <div className="card">
      <h2>Consulta de Totais</h2>
      <button onClick={carregar}>Atualizar</button>

      <table>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totais.pessoas.map((p) => (
            <tr key={p.pessoaId}>
              <td>{p.nome}</td>
              <td className="receita">{formatarMoeda(p.totalReceitas)}</td>
              <td className="despesa">{formatarMoeda(p.totalDespesas)}</td>
              <td className={p.saldo >= 0 ? "receita" : "despesa"}>
                {formatarMoeda(p.saldo)}
              </td>
            </tr>
          ))}
          {totais.pessoas.length === 0 && (
            <tr>
              <td colSpan={4}>Nenhuma pessoa cadastrada.</td>
            </tr>
          )}
        </tbody>
        <tfoot>
          <tr>
            <td>
              <strong>Total Geral</strong>
            </td>
            <td className="receita">
              <strong>{formatarMoeda(totais.totalGeralReceitas)}</strong>
            </td>
            <td className="despesa">
              <strong>{formatarMoeda(totais.totalGeralDespesas)}</strong>
            </td>
            <td className={totais.saldoGeral >= 0 ? "receita" : "despesa"}>
              <strong>{formatarMoeda(totais.saldoGeral)}</strong>
            </td>
          </tr>
        </tfoot>
      </table>
    </div>
  );
}
