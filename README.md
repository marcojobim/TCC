# Análise Comparativa entre Desserialização JSON Clássica e *Zero-Allocation* em .NET 10

Repositório oficial do Trabalho de Conclusão de Curso (TCC) apresentado ao Instituto de Computação da Universidade Federal de Mato Grosso (IC/UFMT).

O projeto avalia o desempenho computacional, o perfil de alocação na *Managed Heap*, a pressão sobre o *Garbage Collector* (GC) e a estabilidade operacional de duas abordagens de ingestão de telemetria JSON em ASP.NET Core (.NET 10):

- **Rota Clássica (`ClassicTelemetryService`):** desserialização tradicional orientada a objetos utilizando `System.Text.Json.JsonSerializer` para materializar coleções completas (`List<SensorData>`) em memória.
- **Rota Otimizada (`OptimizedTelemetryService`):** leitura orientada a fluxo com `System.IO.Pipelines`, fatiamento contíguo via `Span<T>` / `ReadOnlySpan<byte>`, literais UTF-8 pré-compilados (`u8`) e conversão primitiva direta com `Utf8Parser`, operando com complexidade espacial auxiliar constante ($O(1)$).

---

## Estrutura do Repositório

```text
├── Tcc.Api/             # API ASP.NET Core (.NET 10) e Dockerfile
├── Tcc.Benchmarks/      # Microbenchmarks isolados (BenchmarkDotNet)
├── Tcc.LoadTests/       # Testes de carga HTTP em cenários Open e Closed (NBomber)
├── scripts/             # Gerador determinístico de massas de dados (PayloadGenerator.py)
└── docker-compose.yml   # Orquestração da API com limites de CPU e memória
```

---

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/) e Docker Compose
- [Python 3](https://www.python.org/) (para geração dos arquivos JSON de teste)

---

## Passo a Passo para Execução

### 1. Clonar o repositório

```bash
git clone https://github.com/marcojobim/TCC.git
cd TCC
```

### 2. Gerar as massas de dados JSON

O script `scripts/PayloadGenerator.py` gera arquivos JSON de forma determinística via linha de comando e aceita os seguintes parâmetros:

- `size_mb` *(obrigatório)*: tamanho alvo aproximado do arquivo em megabytes (ex.: `1`, `5`, `20`, `50`).
- `-o`, `--output` *(opcional)*: caminho do arquivo de saída. Caso omitido, salva como `payload_<size_mb>mb.json` no diretório atual.
- `--seed` *(opcional)*: semente do gerador pseudoaleatório (padrão: `42`).

Para gerar as quatro massas de dados avaliadas no trabalho a partir da raiz do projeto:

```bash
python scripts/PayloadGenerator.py 1 -o scripts/payload_1mb.json
python scripts/PayloadGenerator.py 5 -o scripts/payload_5mb.json
python scripts/PayloadGenerator.py 20 -o scripts/payload_20mb.json
python scripts/PayloadGenerator.py 50 -o scripts/payload_50mb.json
```

*(Opcional)* Para utilizar uma semente diferente da padrão:

```bash
python scripts/PayloadGenerator.py 50 -o scripts/payload_50mb.json --seed 123
```

### 3. Configurar o arquivo alvo nos projetos de teste

Antes de executar os testes, aponte manualmente no código-fonte o caminho do arquivo JSON gerado (`scripts/<nome_arquivo.json>`) que deseja avaliar:

- **Microbenchmarks:** ajuste o caminho do arquivo de entrada em `Tcc.Benchmarks/TelemetryBenchmark.cs`.
- **Testes de Carga:** ajuste o caminho do arquivo de entrada e o cenário desejado em `Tcc.LoadTests/Program.cs` (e nas classes em `Tcc.LoadTests/Scenarios/`).

### 4. Executar os Microbenchmarks (BenchmarkDotNet)

Os microbenchmarks devem ser executados obrigatoriamente em modo **`Release`** para ativar as otimizações do compilador JIT:

```bash
dotnet run --project Tcc.Benchmarks -c Release
```

### 5. Subir o contêiner da API e executar os Testes de Carga (NBomber)

1. Suba o contêiner da API (configurado por padrão com limite de `1.0` vCPU e `512M` de RAM na porta `5293`):

```bash
docker compose up --build -d
```

> **Nota sobre isolamento e limites de memória:** Para reproduzir os cenários de contenção extrema (256 MB), altere o parâmetro `memory: 512M` para `memory: 256M` no arquivo `docker-compose.yml` e recrie o contêiner (`docker compose up -d`). Recomenda-se reiniciar o contêiner (`docker compose restart`) entre as baterias de teste para evitar interferência de segmentos residuais na *Managed Heap*.

2. Com a API em execução, dispare a suíte do NBomber em modo **`Release`**:

```bash
dotnet run --project Tcc.LoadTests -c Release
```

3. Ao finalizar os testes, encerre o contêiner:

```bash
docker compose down
```