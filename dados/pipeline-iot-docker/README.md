# Pipeline de Dados com IoT e Docker

Projeto da disciplina **Disruptive Architectures: IoT, Big Data e IA**.

O objetivo é construir um pipeline de dados que processa leituras de temperatura de dispositivos IoT e armazena os resultados em um PostgreSQL rodando em Docker. Em seguida, os dados são analisados por meio de views SQL e visualizados em um dashboard Streamlit.

## Arquitetura

1. Fonte de dados: Kaggle (Temperature Readings: IoT Devices)
2. Ingestão: script Python com pandas
3. Armazenamento: PostgreSQL em container Docker
4. Camada analítica: 3 views SQL
5. Visualização: Streamlit + Plotly

## Tecnologias

- Python 3.10+ (pandas, SQLAlchemy, psycopg2, python-dotenv)
- PostgreSQL 16 em Docker (Docker Compose)
- SQL (views)
- Streamlit, Plotly e Matplotlib

## Estrutura do projeto

```text
.
├── data/
│   ├── README.md
│   └── temperature_readings.csv
├── docs/
│   ├── relatorio_teorico.pdf
│   └── relatorio_teorico_template.md
├── images/
│   ├── print_01_media_por_dispositivo.png
│   ├── print_02_leituras_por_hora.png
│   └── print_03_temp_max_min_por_dia.png
├── sql/
│   └── views.sql
├── src/
│   ├── apply_views.py
│   ├── config.py
│   ├── dashboard.py
│   ├── export_evidence.py
│   └── ingest_data.py
├── .gitignore
├── docker-compose.yml
├── requirements.txt
└── README.md
```

## Pré-requisitos

- Python 3.10+
- Docker Desktop
- Git

## Como rodar

### 1) Ambiente Python

Crie e ative um ambiente virtual:

```bash
python -m venv .venv
source .venv/bin/activate        # Linux, macOS e Codespaces (Bash)
# .\.venv\Scripts\Activate.ps1  # Windows (PowerShell)
python -m pip install -r requirements.txt
```

### 2) Banco de dados com Docker

Suba o PostgreSQL com o Docker Compose do projeto:

```bash
docker compose up -d
```

O `docker-compose.yml` já define valores padrão para usuário, senha, banco e porta, então ele sobe sem configuração extra. Para usar valores próprios, crie um arquivo `.env` na raiz definindo `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB` e/ou `POSTGRES_PORT` — o `.env` é ignorado pelo Git e não deve ser versionado.

### 3) Dados

- Dataset: https://www.kaggle.com/datasets/atulanandjha/temperature-readings-iot-devices
- O arquivo CSV já está versionado no repositório em `data/temperature_readings.csv`.
- Se quiser baixar novamente, substitua o arquivo local por uma nova cópia do Kaggle.

### 4) Ingestão no PostgreSQL

Com o banco ativo, carregue o CSV do zero:

```bash
python src/ingest_data.py --csv data/temperature_readings.csv --if-exists replace
```

O script lê o CSV, normaliza as colunas (`device_id`, `temperature`, `reading_time`), remove linhas inválidas e carrega os dados na tabela `temperature_readings`.

### 5) Criação das views SQL

```bash
python src/apply_views.py
```

Views criadas:

1. `avg_temp_por_dispositivo`: média de temperatura por dispositivo
2. `leituras_por_hora`: volume de leituras por hora do dia
3. `temp_max_min_por_dia`: máximo, mínimo e média por dia

### 6) Dashboard Streamlit

```bash
python -m streamlit run src/dashboard.py
```

O dashboard exibe os três gráficos de análise, um para cada view. Para gerar evidências visuais (PNG) a partir das views:

```bash
python src/export_evidence.py
```

## Insights do relatório

- Temperatura média global observada: **37.55 °C**
- Pico de leituras por hora: **03:00** com **1324** registros
- Maior temperatura diária: **51.00 °C** em **2018-09-30**
- Menor temperatura diária: **21.00 °C** em **2018-12-03**
- No dataset utilizado, os registros foram consolidados para o dispositivo `Room Admin`

## Evidências

Evidências geradas em `images/` e alinhadas com o relatório:

### Print 1 — Média por dispositivo

![Média por dispositivo](images/print_01_media_por_dispositivo.png)

### Print 2 — Leituras por hora

![Leituras por hora](images/print_02_leituras_por_hora.png)

### Print 3 — Máximo e mínimo por dia

![Máximo e mínimo por dia](images/print_03_temp_max_min_por_dia.png)

## Status

Projeto acadêmico com pipeline completo versionado: ingestão, banco em Docker, views SQL, dashboard e relatório teórico em `docs/relatorio_teorico.pdf`.

## Observações

- Evite credenciais fixas no código; use `.env` para valores próprios.
- Em caso de erro de conexão, verifique se o container `postgres-iot` está ativo.
