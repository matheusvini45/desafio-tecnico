import { useState } from "react";
import "./App.css";
import PessoasTab from "./components/PessoasTab";
import TransacoesTab from "./components/TransacoesTab";
import TotaisTab from "./components/TotaisTab";

type Aba = "pessoas" | "transacoes" | "totais";

function App() {
  const [aba, setAba] = useState<Aba>("pessoas");

  // Contador incrementado sempre que uma pessoa é criada ou deletada.
  // É usado como dependência em outros componentes (ex: TransacoesTab)
  // para que eles recarreguem a lista de pessoas quando ela mudar.
  const [pessoasVersion, setPessoasVersion] = useState(0);
  const notificarMudancaPessoas = () => setPessoasVersion((v) => v + 1);

  return (
    <div className="app">
      <header className="app-header">
        <h1>Controle de Gastos Residenciais</h1>
        <nav className="tabs">
          <button className={aba === "pessoas" ? "active" : ""} onClick={() => setAba("pessoas")}>
            Pessoas
          </button>
          <button className={aba === "transacoes" ? "active" : ""} onClick={() => setAba("transacoes")}>
            Transações
          </button>
          <button className={aba === "totais" ? "active" : ""} onClick={() => setAba("totais")}>
            Totais
          </button>
        </nav>
      </header>

      <main className="app-content">
        {aba === "pessoas" && <PessoasTab onChange={notificarMudancaPessoas} />}
        {aba === "transacoes" && <TransacoesTab pessoasVersion={pessoasVersion} />}
        {aba === "totais" && <TotaisTab />}
      </main>
    </div>
  );
}

export default App;
