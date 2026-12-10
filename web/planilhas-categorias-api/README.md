# Gestão de Planilhas e Categorias

Aplicação web para gerenciar planilhas e categorias: um backend em **Flask** (`main.py`) que expõe uma API REST em JSON e serve a interface em HTML, CSS e JavaScript que fica em `static/`.

## Estrutura

```text
.
├── main.py            # backend Flask e rotas da API
├── requirements.txt   # dependências Python
├── dados.json         # planilhas salvas
├── categorias.json    # categorias salvas
└── static/
    ├── index.html     # interface "Gestão de Planilhas e Categorias"
    ├── style.css
    ├── app.js
    └── img/
```

Os dados são persistidos nos arquivos JSON da raiz (`dados.json` e `categorias.json`), lidos e gravados pelo backend.

## API

| Método | Rota | Descrição |
|---|---|---|
| GET | `/` | Serve a interface (`static/index.html`) |
| GET | `/api/planilhas` | Lista as planilhas |
| GET | `/api/planilhas/<id>` | Retorna uma planilha |
| POST | `/api/planilhas` | Cria uma planilha |
| PUT | `/api/planilhas/<id>` | Edita uma planilha |
| DELETE | `/api/planilhas/<id>` | Exclui uma planilha |
| DELETE | `/api/planilhas` | Exclui todas as planilhas |
| PUT | `/api/planilhas/<id>/categorias` | Atualiza as categorias de uma planilha |
| GET | `/api/categorias` | Lista as categorias |
| GET | `/api/categorias/<id>` | Retorna uma categoria |
| POST | `/api/categorias` | Cria uma categoria |
| PUT | `/api/categorias/<id>` | Edita uma categoria |
| DELETE | `/api/categorias/<id>` | Exclui uma categoria |
| DELETE | `/api/categorias` | Exclui todas as categorias |
| GET | `/api/teste` | Rota de teste da API |

## Tecnologias

- Python com Flask e flask-cors (gunicorn nas dependências para servir em produção)
- HTML, CSS e JavaScript puros na interface
- Persistência em arquivos JSON

## Como rodar

Pré-requisito: Python 3 instalado.

```bash
python -m venv .venv
source .venv/bin/activate        # Linux/macOS; no Windows: .venv\Scripts\activate
python -m pip install -r requirements.txt
python main.py
```

Depois abra http://localhost:5000 no navegador — o Flask serve a interface e a API na mesma porta.

## Status

Projeto funcional de estudo/prática: interface e API de planilhas e categorias com persistência em JSON.
