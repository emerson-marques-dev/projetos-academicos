# Relatorio Teorico - Pipeline de Dados com IoT e Docker

## 1. Contextualizacao do problema

Dispositivos IoT produzem dados continuamente e, em cenarios reais, esse fluxo precisa ser coletado, tratado, armazenado e apresentado de forma confiavel para apoiar decisao operacional. Neste estudo, o problema central foi construir um pipeline fim a fim para leituras de temperatura, cobrindo desde a ingestao de dados brutos ate a analise visual.

A proposta foi implementar uma arquitetura simples, reproduzivel e escalavel usando Python, PostgreSQL em Docker e Streamlit, com foco em boas praticas de engenharia de dados para um contexto academico com aplicacao profissional.

## 2. Objetivos do projeto

Objetivo geral:
Desenvolver um pipeline de dados IoT capaz de processar e analisar leituras de temperatura em ambiente containerizado.

Objetivos especificos:

- Ler e tratar dados reais de sensores em formato CSV.
- Persistir os dados limpos em banco relacional PostgreSQL.
- Criar views SQL para consultas analiticas.
- Exibir os resultados em dashboard interativo.
- Documentar a solucao com evidencias e insights.

## 3. Tecnologias e justificativas

- Python: linguagem principal do pipeline por produtividade e ecossistema de dados.
- pandas: limpeza e normalizacao de dados tabulares.
- SQLAlchemy + psycopg2-binary: conexao e escrita eficiente no PostgreSQL.
- PostgreSQL: banco relacional robusto para consultas analiticas.
- Docker Compose: padronizacao do ambiente e reproducibilidade.
- Streamlit + Plotly: visualizacao interativa com baixo custo de implementacao.

## 4. Arquitetura da solucao

Fluxo implementado:

1. Fonte de dados Kaggle em CSV.
2. Script de ingestao para padronizacao e carga no banco.
3. Script SQL para criar a camada analitica (views).
4. Dashboard para exploracao visual das metricas.

Separacao por camadas:

- Camada de dados brutos: arquivo CSV em data/.
- Camada de persistencia: tabela temperature_readings no PostgreSQL.
- Camada analitica: views SQL orientadas ao dashboard.
- Camada de apresentacao: Streamlit com tres graficos principais.

## 5. Desenvolvimento passo a passo

### 5.1 Configuracao do ambiente

Etapas executadas:

- Instalacao de Python, Docker e Git.
- Criacao e ativacao de ambiente virtual.
- Instalacao das dependencias do projeto via requirements.

### 5.2 Provisionamento do banco com Docker

O banco PostgreSQL foi executado em container com docker compose, garantindo isolamento do ambiente e facilidade de reproducao em qualquer maquina.

Beneficios observados:

- Rapidez para subir e derrubar ambiente.
- Menor risco de conflito de versoes locais.
- Facilidade para demonstracao e avaliacao.

### 5.3 Ingestao e tratamento dos dados

O script de ingestao implementou tratamento para diferencas de cabecalho comuns no dataset do Kaggle, com mapeamento flexivel de colunas para os campos padrao:

- device_id
- temperature
- reading_time

Regras de qualidade aplicadas:

- Conversao de tipos numericos e data/hora.
- Tratamento de valores invalidos com coercao.
- Remocao de linhas nulas nas colunas obrigatorias.
- Remocao de duplicatas por dispositivo e timestamp.

Resultado da limpeza:

- Registros brutos lidos: 97.606
- Registros validos apos limpeza: 27.920

## 6. Camada analitica com views SQL

Foram criadas tres views para responder perguntas de negocio diferentes.

### 6.1 View 1 - avg_temp_por_dispositivo

Proposito:
Comparar o comportamento medio de temperatura por dispositivo e medir volume de dados por sensor.

Consulta:

```sql
SELECT
	device_id,
	AVG(temperature) AS avg_temp,
	COUNT(*) AS total_leituras
FROM temperature_readings
GROUP BY device_id
ORDER BY avg_temp DESC;
```

Interpretacao:

- Permite identificar sensores com temperatura media atipica.
- Funciona como base para priorizacao de manutencao e calibracao.

Resultado observado no dataset tratado:

- 1 dispositivo consolidado: Room Admin.
- Media de temperatura: 37.55 C.
- Total de leituras: 27.920.

### 6.2 View 2 - leituras_por_hora

Proposito:
Analisar distribuicao temporal das leituras ao longo do dia.

Consulta:

```sql
SELECT
	EXTRACT(HOUR FROM reading_time)::INT AS hora,
	COUNT(*) AS contagem
FROM temperature_readings
GROUP BY EXTRACT(HOUR FROM reading_time)
ORDER BY hora;
```

Interpretacao:

- Mostra concentracao de eventos por faixa horaria.
- Ajuda a entender padrao operacional e janela de maior carga.

Resultado observado:

- Pico de volume em 03:00 com 1.324 leituras.

### 6.3 View 3 - temp_max_min_por_dia

Proposito:
Monitorar extremos e tendencia diaria de temperatura.

Consulta:

```sql
SELECT
	DATE(reading_time) AS data,
	MAX(temperature) AS temp_max,
	MIN(temperature) AS temp_min,
	AVG(temperature) AS temp_media
FROM temperature_readings
GROUP BY DATE(reading_time)
ORDER BY data;
```

Interpretacao:

- Suporta deteccao de dias fora do padrao.
- Facilita criacao futura de alertas de risco.

Resultado observado:

- Maior temperatura diaria: 51.00 C (2018-09-30).
- Menor temperatura diaria: 21.00 C (2018-12-03).
- Periodo analisado: 2018-07-28 a 2018-12-08 (86 dias).
- Amplitude termica: 30.00 C.

## 7. Dashboard e interpretacao visual

O dashboard Streamlit consolidou as tres views em graficos interativos:

- Grafico de barras para media por dispositivo.
- Grafico de linha para leituras por hora.
- Grafico de linha para maximo, minimo e media por dia.

Contribuicao da visualizacao:

- Torna as metricas tecnicas acessiveis para publico nao tecnico.
- Acelera analise exploratoria e comunicacao de resultados.
- Apoia tomada de decisao em monitoramento operacional.

## 8. Evidencias visuais

As evidencias foram geradas a partir das mesmas consultas usadas no dashboard:

1. images/print_01_media_por_dispositivo.png
2. images/print_02_leituras_por_hora.png
3. images/print_03_temp_max_min_por_dia.png

## 9. Insights obtidos

- A temperatura media global no periodo foi 37.55 C.
- O comportamento horario mostrou maior concentracao de leituras na madrugada, com pico as 03:00.
- A variacao termica no periodo foi significativa, com diferenca de 30.00 C entre extremos.
- O dataset tratado ficou concentrado em um unico identificador de dispositivo, limitando comparacoes entre sensores.

## 10. Exemplo de solucao equivalente no mercado

Uma referencia de mercado para pipelines IoT em escala e a combinacao AWS IoT Core + Amazon Timestream + Amazon QuickSight.

Comparacao com este projeto:

- Este trabalho usa stack open source e ambiente local containerizado.
- A solucao de mercado oferece ingestao em tempo real gerenciada e escalabilidade automatica.
- Os principios sao os mesmos: ingestao confiavel, armazenamento estruturado, camada analitica e visualizacao para negocio.

## 11. Limitacoes e melhorias futuras

Limitacoes identificadas:

- Dataset com um unico device_id apos normalizacao.
- Pipeline orientado a processamento em lote (batch), sem streaming continuo.

Melhorias propostas:

- Incluir ingestao em tempo real com broker MQTT.
- Adicionar testes automatizados de qualidade de dados.
- Criar alertas por limiar de temperatura.
- Introduzir particionamento temporal e indices para maior performance.
- Expandir dashboard com filtros por periodo e regras de anomalia.

## 12. Conclusao

O estudo demonstrou a construcao de um pipeline de dados IoT completo, cobrindo ingestao, tratamento, persistencia, modelagem analitica e visualizacao. A solucao atendeu aos requisitos propostos e evidenciou dominio pratico de Docker, PostgreSQL, Python, SQL e Streamlit.

Mesmo em contexto academico, a arquitetura implementada e consistente com cenarios reais e pode evoluir para ambientes produtivos com monitoramento continuo, governanca de dados e analise preditiva.
